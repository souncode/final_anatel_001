using S7.Net;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Test_app
{
    public partial class Form1 : Form
    {
        bool isTesting = false;
        string lastProductID = "";
        private Plc plc;
        bool isRunning = false;
        bool isDone = true;
        bool isConnected = false;
        bool isPassed = false;

        private volatile bool _cycleBusy = false;
        private volatile bool _isShowingComLostMessage = false;

        private const int SENSOR_TIMEOUT_MS = 10000;
        private const int LASER_TIMEOUT_MS = 15000;
        private const int MEASURE_TOTAL_TIMEOUT_MS = 12000;
        private const int MEASURE_IDLE_GAP_MS = 800;

        const string plcIP = "192.168.1.82";
        private readonly object _ioLock = new object();
        private readonly object _plcLock = new object();

        private const string DEFAULT_COM = "COM3";
        private const int DEFAULT_BAUD = 9600;

        private static readonly string APP_DIR = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
            "Anrwei_2910_App"
        );

        private static readonly string SPEC_JSON_PATH = Path.Combine(APP_DIR, "spec_limits.json");
        private static readonly string DB_CSV_PATH = Path.Combine(APP_DIR, "database.csv");
        private static readonly string PRODUCT_ID_PATH = Path.Combine(APP_DIR, "product_id.txt");
        private static readonly string PRODUCT_LOG_PATH = Path.Combine(APP_DIR, "product_log.txt");

        private static readonly string DUMP_DIR = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
            "Anrwei_2910_Dumps"
        );

        private string _detectedCom = null;
        private int _detectedBaud = DEFAULT_BAUD;

        // ===== CYLINDER SENSOR CONFIG =====
        private const string CYL_DOWN_SENSOR = "I0.3";
        private const string CYL_UP_SENSOR = "I0.2";
        private const string CYL_OUTPUT = "M0.0";

        private bool _cylinderCommandUp = false; // false = Down, true = Up
        private System.Windows.Forms.Timer _plcMonitorTimer;
        private bool _isPollingCylinder = false;

        // ===== OFFSET MAP =====
        private static readonly OffsetMap MAP = new OffsetMap
        {
            Turn_N12 = 40,
            Turn_N34 = 44,
            Turn_N35 = 48,
            Turn_N68 = 52,
            Turn_N78 = 56,

            L_12 = 200,
            LK_12 = 360,

            DCR_12 = 680,
            DCR_34 = 684,
            DCR_35 = 688,
            DCR_68 = 692,
            DCR_78 = 696,

            ACR_12 = null,
            Z_12 = null,
            Cp_12 = null,
            Q_12 = null,
        };

        private sealed class OffsetMap
        {
            public int? Turn_N12, Turn_N34, Turn_N35, Turn_N68, Turn_N78;
            public int? L_12, LK_12;
            public int? DCR_12, DCR_34, DCR_35, DCR_68, DCR_78;
            public int? ACR_12, Z_12, Cp_12, Q_12;
        }

        public Form1()
        {
            InitializeComponent();

            textBox_console.Multiline = true;
            textBox_console.ScrollBars = ScrollBars.Vertical;

            ConfigureSerialPort();
            InitPlcMonitorTimer();
        }

        // ================= SERIAL CONFIG =================
        private void ConfigureSerialPort()
        {
            serialPort1.PortName = DEFAULT_COM;
            serialPort1.BaudRate = DEFAULT_BAUD;
            serialPort1.Parity = Parity.None;
            serialPort1.DataBits = 8;
            serialPort1.StopBits = StopBits.One;

            serialPort1.NewLine = "\r\n";
            serialPort1.Encoding = Encoding.ASCII;

            serialPort1.Handshake = Handshake.None;
            serialPort1.DtrEnable = false;
            serialPort1.RtsEnable = false;

            serialPort1.ReadTimeout = 300;
            serialPort1.WriteTimeout = 3000;
            serialPort1.ReceivedBytesThreshold = 1;
        }

        // ================= LOG =================
        private void Log(string msg)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => Log(msg)));
                return;
            }

            textBox_console.AppendText($"[{DateTime.Now:HH:mm:ss.fff}] {msg}{Environment.NewLine}");
            textBox_console.SelectionStart = textBox_console.Text.Length;
            textBox_console.ScrollToCaret();
        }

        private void SetStatusSafe(string text)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => SetStatusSafe(text)));
                return;
            }

            lbStatus.Text = text;
        }

        private void ShowComLostMessage(string detail)
        {
            if (_isShowingComLostMessage) return;
            _isShowingComLostMessage = true;

            try
            {
                if (InvokeRequired)
                {
                    BeginInvoke(new Action(() => ShowComLostMessage(detail)));
                    return;
                }

                MessageBox.Show(
                    "Mất kết nối tới cổng COM của máy test điện.\r\n\r\nChi tiết: " + detail,
                    "COM Disconnected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            finally
            {
                _isShowingComLostMessage = false;
            }
        }

        private bool IsSerialHealthy()
        {
            try
            {
                return serialPort1 != null && serialPort1.IsOpen;
            }
            catch
            {
                return false;
            }
        }

        private void EnsureOpen()
        {
            if (!IsSerialHealthy())
                throw new IOException("Serial port is not open.");
        }

        private void ClearInputBufferOnly()
        {
            try { serialPort1.DiscardInBuffer(); } catch { }
        }

        private void ClearBuffers()
        {
            try { serialPort1.DiscardInBuffer(); } catch { }
            try { serialPort1.DiscardOutBuffer(); } catch { }
        }

        private void Tx(string cmd)
        {
            try
            {
                EnsureOpen();
                Log($"TX > {cmd}");
                serialPort1.WriteLine(cmd);
            }
            catch (Exception ex)
            {
                Log("TX ERROR: " + ex.Message);
                throw;
            }
        }

        private void OpenSerialPort()
        {
            lock (_ioLock)
            {
                if (serialPort1.IsOpen) return;

                if (!string.IsNullOrWhiteSpace(_detectedCom))
                    serialPort1.PortName = _detectedCom;
                else
                    serialPort1.PortName = DEFAULT_COM;

                serialPort1.BaudRate = _detectedBaud > 0 ? _detectedBaud : DEFAULT_BAUD;
                ConfigureSerialPort();
                serialPort1.PortName = !string.IsNullOrWhiteSpace(_detectedCom) ? _detectedCom : DEFAULT_COM;
                serialPort1.BaudRate = _detectedBaud > 0 ? _detectedBaud : DEFAULT_BAUD;

                serialPort1.Open();

                try { serialPort1.DiscardInBuffer(); } catch { }
                try { serialPort1.DiscardOutBuffer(); } catch { }

                Log("OPEN OK: " + serialPort1.PortName + " @ " + serialPort1.BaudRate);
            }
        }

        private bool TryReopenSerialPort(out string errorMessage)
        {
            errorMessage = null;

            lock (_ioLock)
            {
                try
                {
                    try
                    {
                        if (serialPort1.IsOpen)
                            serialPort1.Close();
                    }
                    catch { }

                    Thread.Sleep(300);

                    ConfigureSerialPort();
                    serialPort1.PortName = !string.IsNullOrWhiteSpace(_detectedCom) ? _detectedCom : DEFAULT_COM;
                    serialPort1.BaudRate = _detectedBaud > 0 ? _detectedBaud : DEFAULT_BAUD;

                    serialPort1.Open();

                    try { serialPort1.DiscardInBuffer(); } catch { }
                    try { serialPort1.DiscardOutBuffer(); } catch { }

                    Log("COM reopened OK: " + serialPort1.PortName + " @ " + serialPort1.BaudRate);
                    return true;
                }
                catch (Exception ex)
                {
                    errorMessage = ex.Message;
                    Log("COM reopen FAIL: " + ex.Message);
                    return false;
                }
            }
        }

        private bool HandleSerialFailureAndTryRecover(Exception ex)
        {
            string msg = ex.Message;
            Log("SERIAL FAILURE: " + msg);
            SetStatusSafe("COM disconnected");

            string reopenError;
            bool reopened = TryReopenSerialPort(out reopenError);

            if (!reopened)
            {
                ShowComLostMessage(reopenError ?? msg);
                return false;
            }

            Log("COM recovered successfully.");
            return true;
        }

        // ================= PLC MONITOR =================
        private void InitPlcMonitorTimer()
        {
            _plcMonitorTimer = new System.Windows.Forms.Timer();
            _plcMonitorTimer.Interval = 200;
            _plcMonitorTimer.Tick += PlcMonitorTimer_Tick;
        }

        private void StartPlcMonitor()
        {
            if (_plcMonitorTimer != null && !_plcMonitorTimer.Enabled)
                _plcMonitorTimer.Start();
        }

        private void StopPlcMonitor()
        {
            if (_plcMonitorTimer != null && _plcMonitorTimer.Enabled)
                _plcMonitorTimer.Stop();
        }

        private async void PlcMonitorTimer_Tick(object sender, EventArgs e)
        {
            await UpdateCylinderFeedbackAsync();
        }

        private async Task UpdateCylinderFeedbackAsync()
        {
            if (_isPollingCylinder) return;
            _isPollingCylinder = true;

            try
            {
                if (plc == null || !plc.IsConnected)
                {
                    UpdateCylinderButtonUi(false, false, false);
                    return;
                }

                bool downSensor = await ReadPlcBitSafeAsync(CYL_DOWN_SENSOR);
                bool upSensor = await ReadPlcBitSafeAsync(CYL_UP_SENSOR);

                UpdateCylinderButtonUi(true, downSensor, upSensor);
            }
            catch (Exception ex)
            {
                Log("UpdateCylinderFeedbackAsync error: " + ex.Message);
            }
            finally
            {
                _isPollingCylinder = false;
            }
        }

        private async Task<bool> ReadPlcBitSafeAsync(string address)
        {
            return await Task.Run(() =>
            {
                try
                {
                    lock (_plcLock)
                    {
                        if (plc == null || !plc.IsConnected) return false;

                        object val = plc.Read(address);
                        return val != null && Convert.ToBoolean(val);
                    }
                }
                catch
                {
                    return false;
                }
            });
        }

        private void UpdateCylinderButtonUi(bool plcOnline, bool downSensor, bool upSensor)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => UpdateCylinderButtonUi(plcOnline, downSensor, upSensor)));
                return;
            }

            if (!plcOnline)
            {
                button2.BackColor = SystemColors.Control;
                button2.Text = "Cylinder (PLC Off)";
                return;
            }

            if (_cylinderCommandUp)
            {
                if (upSensor)
                {
                    button2.BackColor = Color.LightGreen;
                    button2.Text = "Cylinder Up";
                }
                else
                {
                    button2.BackColor = Color.Khaki;
                    button2.Text = "Moving";
                }
            }
            else
            {
                if (downSensor)
                {
                    button2.BackColor = Color.LightGreen;
                    button2.Text = "Cylinder Down";
                }
                else
                {
                    button2.BackColor = Color.Khaki;
                    button2.Text = "Moving Down...";
                }
            }
        }

        private void WritePlcBitSafe(string address, bool value)
        {
            lock (_plcLock)
            {
                if (plc != null && plc.IsConnected)
                    plc.Write(address, value);
            }
        }

        // ========== BUTTON OPEN COM ==========
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                OpenSerialPort();

                button1.Text = "Connected";
                button1.BackColor = Color.LightGreen;
                buttonTrigFetch.Enabled = true;
            }
            catch (Exception ex)
            {
                Log("OPEN FAIL: " + ex.Message);
                SetStatusSafe("COM open fail");
                MessageBox.Show(ex.Message, "COM Open Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ========== BUTTON IDN SCAN ==========
        private async void button3_Click(object sender, EventArgs e)
        {
            await Task.Run(() =>
            {
                lock (_ioLock)
                {
                    try
                    {
                        string foundCom;
                        string foundIdn;

                        bool ok = TryDetect2910ByIdn(out foundCom, out foundIdn);

                        if (!ok)
                        {
                            Log("IDN SCAN: NOT FOUND (no COM responded with 2910 IDN).");
                            BeginInvoke(new Action(() => textBox_result.Text = "NOT FOUND"));
                            return;
                        }

                        _detectedCom = foundCom;
                        Log("IDN SCAN FOUND: " + _detectedCom);
                        Log("RX < " + foundIdn);

                        BeginInvoke(new Action(() =>
                        {
                            textBox_result.Text = foundIdn + Environment.NewLine + "DETECTED COM: " + _detectedCom;
                        }));
                    }
                    catch (Exception ex)
                    {
                        Log("IDN SCAN ERROR: " + ex.Message);
                    }
                }
            });
        }

        private bool TryDetect2910ByIdn(out string foundCom, out string foundIdn)
        {
            foundCom = null;
            foundIdn = null;

            string[] ports = SerialPort.GetPortNames();
            Array.Sort(ports, StringComparer.OrdinalIgnoreCase);

            if (ports.Length == 0)
            {
                Log("IDN SCAN: no COM ports.");
                return false;
            }

            Log("IDN SCAN ports: " + string.Join(", ", ports));

            for (int i = 0; i < ports.Length; i++)
            {
                string p = ports[i];
                try
                {
                    using (SerialPort sp = new SerialPort())
                    {
                        sp.PortName = p;
                        sp.BaudRate = _detectedBaud;
                        sp.Parity = Parity.None;
                        sp.DataBits = 8;
                        sp.StopBits = StopBits.One;
                        sp.NewLine = "\r\n";
                        sp.Encoding = Encoding.ASCII;
                        sp.Handshake = Handshake.None;
                        sp.DtrEnable = false;
                        sp.RtsEnable = false;
                        sp.ReadTimeout = 300;
                        sp.WriteTimeout = 1500;

                        sp.Open();

                        try { sp.DiscardInBuffer(); } catch { }
                        try { sp.DiscardOutBuffer(); } catch { }

                        Log("IDN SCAN TX > *IDN? @ " + p);
                        sp.WriteLine("*IDN?");

                        string line = ReadAsciiLineFromPort(sp, 1500);

                        if (!string.IsNullOrEmpty(line))
                        {
                            Log("IDN SCAN RX < " + line + " @ " + p);

                            if (line.StartsWith("2910;", StringComparison.OrdinalIgnoreCase) &&
                                line.IndexOf("Suzhou", StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                foundCom = p;
                                foundIdn = line;
                                return true;
                            }
                        }
                    }
                }
                catch (TimeoutException)
                {
                    Log("IDN SCAN TIMEOUT @ " + p);
                }
                catch (Exception ex)
                {
                    Log("IDN SCAN FAIL @ " + p + " : " + ex.Message);
                }
            }

            return false;
        }

        private string ReadAsciiLineFromPort(SerialPort sp, int totalTimeoutMs)
        {
            Stopwatch sw = Stopwatch.StartNew();
            StringBuilder sb = new StringBuilder();

            while (sw.ElapsedMilliseconds < totalTimeoutMs)
            {
                try
                {
                    int ch = sp.ReadChar();
                    if (ch < 0) continue;

                    char c = (char)ch;
                    sb.Append(c);

                    if (c == '\n' || c == '\r')
                    {
                        string line = sb.ToString().Trim();
                        if (!string.IsNullOrEmpty(line))
                            return line;

                        sb.Length = 0;
                    }
                }
                catch (TimeoutException)
                {
                }

                Thread.Sleep(2);
            }

            throw new TimeoutException("IDN scan read timeout.");
        }

        // ========== SERIAL MEASURE CORE ==========
        private bool TryMeasureOnce(out byte[] frame, out string reason)
        {
            frame = null;
            reason = null;

            lock (_ioLock)
            {
                try
                {
                    EnsureOpen();

                    ClearInputBufferOnly();

                    Tx("TRIG:SOUR BUS");
                    Thread.Sleep(120);

                    Tx("TRIG");
                    Thread.Sleep(500);

                    Tx("FETC?");
                    frame = ReadFrameRaw(MEASURE_TOTAL_TIMEOUT_MS, MEASURE_IDLE_GAP_MS);

                    if (frame == null || frame.Length == 0)
                    {
                        reason = "No data returned from tester.";
                        return false;
                    }

                    Log("RX FRAME LEN = " + frame.Length);
                    return true;
                }
                catch (Exception ex)
                {
                    reason = ex.Message;
                    throw;
                }
            }
        }

        private bool PerformMeasurementWithRecovery(out byte[] frame, out string failReason)
        {
            frame = null;
            failReason = null;

            try
            {
                string reason1;
                bool ok = TryMeasureOnce(out frame, out reason1);
                if (ok) return true;

                Log("Measure retry because first attempt returned no data.");
                Thread.Sleep(300);

                string reason2;
                ok = TryMeasureOnce(out frame, out reason2);
                failReason = ok ? null : (reason2 ?? reason1 ?? "Unknown measure error");
                return ok;
            }
            catch (Exception ex)
            {
                bool recovered = HandleSerialFailureAndTryRecover(ex);
                if (!recovered)
                {
                    failReason = ex.Message;
                    return false;
                }

                try
                {
                    Log("Retry measure after COM reopen...");
                    string retryReason;
                    bool ok = TryMeasureOnce(out frame, out retryReason);
                    failReason = ok ? null : (retryReason ?? "No data after COM reopen.");
                    if (!ok)
                        ShowComLostMessage(failReason);
                    return ok;
                }
                catch (Exception ex2)
                {
                    failReason = ex2.Message;
                    ShowComLostMessage(failReason);
                    return false;
                }
            }
        }

        // ========== TRIG + FETC + SAVE + DECODE ==========
        private async void button2_Click(object sender, EventArgs e)
        {
            bool measurementSuccess = false;
            string finalFailReason = null;

            try
            {
                await Task.Run(() =>
                {
                    try
                    {
                        byte[] frame;
                        string failReason;

                        bool ok = PerformMeasurementWithRecovery(out frame, out failReason);
                        if (!ok)
                        {
                            finalFailReason = failReason ?? "Measure failed";
                            measurementSuccess = false;
                            return;
                        }

                        Directory.CreateDirectory(DUMP_DIR);

                        string stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");
                        string baseName = $"FETC_{stamp}_{frame.Length}B";
                        string binPath = Path.Combine(DUMP_DIR, baseName + ".bin");
                        string hexPath = Path.Combine(DUMP_DIR, baseName + ".hex.txt");
                        string csvPath = Path.Combine(DUMP_DIR, baseName + ".float_offsets.csv");

                        File.WriteAllBytes(binPath, frame);
                        File.WriteAllText(hexPath, ToHex(frame, maxBytes: frame.Length));

                        var floats = ScanFloat32Aligned(frame);
                        ExportFloatCsv(csvPath, floats);

                        Log($"SAVED: {binPath}");
                        Log($"SAVED: {hexPath}");
                        Log($"SAVED: {csvPath}");

                        float? n12 = GetF(frame, MAP.Turn_N12);
                        float? n34 = GetF(frame, MAP.Turn_N34);
                        float? n35 = GetF(frame, MAP.Turn_N35);
                        float? n68 = GetF(frame, MAP.Turn_N68);
                        float? n78 = GetF(frame, MAP.Turn_N78);

                        float? L12 = GetF(frame, MAP.L_12);
                        float? LK12 = GetF(frame, MAP.LK_12);

                        float? d12 = GetF(frame, MAP.DCR_12);
                        float? d34 = GetF(frame, MAP.DCR_34);
                        float? d35 = GetF(frame, MAP.DCR_35);
                        float? d68 = GetF(frame, MAP.DCR_68);
                        float? d78 = GetF(frame, MAP.DCR_78);

                        SpecStore spec = SpecStore.LoadOrCreate(SPEC_JSON_PATH);

                        string report = BuildReportWithStatus(
                            spec,
                            (n12.HasValue ? (double?)n12.Value : null),
                            (n34.HasValue ? (double?)n34.Value : null),
                            (n35.HasValue ? (double?)n35.Value : null),
                            (n68.HasValue ? (double?)n68.Value : null),
                            (n78.HasValue ? (double?)n78.Value : null),
                            (L12.HasValue ? (double?)L12.Value : null),
                            (LK12.HasValue ? (double?)LK12.Value : null),
                            (d12.HasValue ? (double?)d12.Value : null),
                            (d34.HasValue ? (double?)d34.Value : null),
                            (d35.HasValue ? (double?)d35.Value : null),
                            (d68.HasValue ? (double?)d68.Value : null),
                            (d78.HasValue ? (double?)d78.Value : null)
                        );

                        bool ok_n12 = CheckValue("TURN_N12", n12.HasValue ? (double?)n12.Value : null, spec);
                        bool ok_n34 = CheckValue("TURN_N34", n34.HasValue ? (double?)n34.Value : null, spec);
                        bool ok_n35 = CheckValue("TURN_N35", n35.HasValue ? (double?)n35.Value : null, spec);
                        bool ok_n68 = CheckValue("TURN_N68", n68.HasValue ? (double?)n68.Value : null, spec);
                        bool ok_n78 = CheckValue("TURN_N78", n78.HasValue ? (double?)n78.Value : null, spec);

                        bool ok_L12 = CheckValue("L12_H", L12.HasValue ? (double?)L12.Value : null, spec);
                        bool ok_LK12 = CheckValue("LK12_H", LK12.HasValue ? (double?)LK12.Value : null, spec);

                        bool ok_d12 = CheckValue("DCR12_OHM", d12.HasValue ? (double?)d12.Value : null, spec);
                        bool ok_d34 = CheckValue("DCR34_OHM", d34.HasValue ? (double?)d34.Value : null, spec);
                        bool ok_d35 = CheckValue("DCR35_OHM", d35.HasValue ? (double?)d35.Value : null, spec);
                        bool ok_d68 = CheckValue("DCR68_OHM", d68.HasValue ? (double?)d68.Value : null, spec);
                        bool ok_d78 = CheckValue("DCR78_OHM", d78.HasValue ? (double?)d78.Value : null, spec);

                        BeginInvoke(new Action(() =>
                        {
                            textBox_N_12.Text = n12?.ToString("0.####") ?? "N/A";
                            textBox_N_34.Text = n34?.ToString("0.####") ?? "N/A";
                            textBox_N_35.Text = n35?.ToString("0.####") ?? "N/A";
                            textBox_N_68.Text = n68?.ToString("0.####") ?? "N/A";
                            textBox_N_78.Text = n78?.ToString("0.####") ?? "N/A";

                            textBox_L_12.Text = L12.HasValue ? (L12.Value * 1000).ToString("0.###") : "N/A";
                            textBox_Lk_12.Text = LK12.HasValue ? (LK12.Value * 1_000_000).ToString("0.###") : "N/A";

                            textBox_DCR_12.Text = d12.HasValue ? (d12.Value * 1000).ToString("0.###") : "N/A";
                            textBox_DCR_34.Text = d34.HasValue ? (d34.Value * 1000).ToString("0.###") : "N/A";
                            textBox_DCR_35.Text = d35.HasValue ? (d35.Value * 1000).ToString("0.###") : "N/A";
                            textBox_DCR_68.Text = d68.HasValue ? (d68.Value * 1000).ToString("0.###") : "N/A";
                            textBox_DCR_78.Text = d78.HasValue ? (d78.Value * 1000).ToString("0.###") : "N/A";

                            SetTextboxStatus(textBox_N_12, ok_n12);
                            SetTextboxStatus(textBox_N_34, ok_n34);
                            SetTextboxStatus(textBox_N_35, ok_n35);
                            SetTextboxStatus(textBox_N_68, ok_n68);
                            SetTextboxStatus(textBox_N_78, ok_n78);

                            SetTextboxStatus(textBox_L_12, ok_L12);
                            SetTextboxStatus(textBox_Lk_12, ok_LK12);

                            SetTextboxStatus(textBox_DCR_12, ok_d12);
                            SetTextboxStatus(textBox_DCR_34, ok_d34);
                            SetTextboxStatus(textBox_DCR_35, ok_d35);
                            SetTextboxStatus(textBox_DCR_68, ok_d68);
                            SetTextboxStatus(textBox_DCR_78, ok_d78);
                        }));

                        MeasurementResult eval = EvaluateAndSave(
                            (n12.HasValue ? (double?)n12.Value : null),
                            (n34.HasValue ? (double?)n34.Value : null),
                            (n35.HasValue ? (double?)n35.Value : null),
                            (n68.HasValue ? (double?)n68.Value : null),
                            (n78.HasValue ? (double?)n78.Value : null),
                            (L12.HasValue ? (double?)L12.Value : null),
                            (LK12.HasValue ? (double?)LK12.Value : null),
                            (d12.HasValue ? (double?)d12.Value : null),
                            (d34.HasValue ? (double?)d34.Value : null),
                            (d35.HasValue ? (double?)d35.Value : null),
                            (d68.HasValue ? (double?)d68.Value : null),
                            (d78.HasValue ? (double?)d78.Value : null)
                        );

                        lastProductID = eval.ProductId;

                        report += Environment.NewLine + Environment.NewLine
                               + "PRODUCT ID: " + eval.ProductId + Environment.NewLine
                               + "VERDICT: " + eval.Verdict + Environment.NewLine;

                        isPassed = eval.Verdict == "OK";

                        BeginInvoke(new Action(() => textBox_result.Text = report));

                        Log("PARSE OK.");
                        measurementSuccess = true;
                    }
                    catch (TimeoutException ex)
                    {
                        Log("RX TIMEOUT: " + ex.Message);
                        finalFailReason = ex.Message;
                        measurementSuccess = false;
                    }
                    catch (Exception ex)
                    {
                        Log("ERROR: " + ex.Message);
                        finalFailReason = ex.Message;
                        measurementSuccess = false;
                    }
                });

                if (measurementSuccess)
                {
                    SetStatusSafe("On electric measured");
                    isDone = true;
                    await CheckResultAsync();
                }
                else
                {
                    isDone = true;
                    _cycleBusy = false;
                    SetStatusSafe("Measure failed");

                    if (!string.IsNullOrWhiteSpace(finalFailReason))
                    {
                        MessageBox.Show(
                            "Không nhận được dữ liệu đo từ máy test điện.\r\n\r\nChi tiết: " + finalFailReason,
                            "Measurement Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                Log("button2_Click fatal: " + ex.Message);
                isDone = true;
                _cycleBusy = false;
                SetStatusSafe("Measure error");

                MessageBox.Show(
                    ex.Message,
                    "Fatal Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void buttonTrigFetch_Click_1(object sender, EventArgs e)
        {
            button2_Click(sender, e);
        }

        private string ReadAsciiLine(int totalTimeoutMs)
        {
            var sw = Stopwatch.StartNew();
            var sb = new StringBuilder();

            while (sw.ElapsedMilliseconds < totalTimeoutMs)
            {
                try
                {
                    int ch = serialPort1.ReadChar();
                    if (ch < 0) continue;

                    char c = (char)ch;
                    sb.Append(c);

                    if (c == '\n' || c == '\r')
                    {
                        string line = sb.ToString().Trim();
                        if (!string.IsNullOrEmpty(line)) return line;
                        sb.Clear();
                    }
                }
                catch (TimeoutException) { }

                Thread.Sleep(2);
            }

            throw new TimeoutException("ASCII line timeout.");
        }

        private byte[] ReadFrameRaw(int waitTotalMs, int idleGapMs)
        {
            var sw = Stopwatch.StartNew();
            var bytes = new List<byte>();
            long lastDataTick = -1;

            while (sw.ElapsedMilliseconds < waitTotalMs)
            {
                try
                {
                    EnsureOpen();

                    int n = serialPort1.BytesToRead;
                    if (n > 0)
                    {
                        byte[] buf = new byte[n];
                        int r = serialPort1.Read(buf, 0, n);
                        if (r > 0)
                        {
                            bytes.AddRange(buf.Take(r));
                            lastDataTick = sw.ElapsedMilliseconds;
                        }
                    }
                }
                catch (TimeoutException)
                {
                }

                if (bytes.Count > 0 && lastDataTick >= 0)
                {
                    if ((sw.ElapsedMilliseconds - lastDataTick) >= idleGapMs)
                        break;
                }

                Thread.Sleep(20);
            }

            return bytes.ToArray();
        }

        private static List<(int Offset, float Value)> ScanFloat32Aligned(byte[] frame)
        {
            var list = new List<(int Offset, float Value)>();
            for (int i = 0; i + 4 <= frame.Length; i += 4)
            {
                float f = BitConverter.ToSingle(frame, i);
                if (float.IsNaN(f) || float.IsInfinity(f)) continue;
                list.Add((i, f));
            }
            return list;
        }

        private static void ExportFloatCsv(string path, List<(int Offset, float Value)> floats)
        {
            var sb = new StringBuilder();
            sb.AppendLine("offset,value_float,abs_value,hex_bytes_le");

            foreach (var x in floats)
            {
                byte[] b = BitConverter.GetBytes(x.Value);
                string hex = BitConverter.ToString(b).Replace("-", " ");
                sb.AppendLine($"{x.Offset},{x.Value.ToString("G9", CultureInfo.InvariantCulture)},{Math.Abs(x.Value).ToString("G9", CultureInfo.InvariantCulture)},{hex}");
            }

            File.WriteAllText(path, sb.ToString());
        }

        private static float? GetF(byte[] frame, int? offset)
        {
            if (!offset.HasValue) return null;
            int off = offset.Value;
            if (off < 0 || off + 4 > frame.Length) return null;
            return BitConverter.ToSingle(frame, off);
        }

        private static string ToHex(byte[] data, int maxBytes = 200)
        {
            int n = Math.Min(data.Length, maxBytes);
            var hex = BitConverter.ToString(data, 0, n).Replace("-", " ");
            return data.Length > n ? $"{hex} ... (len={data.Length})" : $"{hex} (len={data.Length})";
        }

        private static string ToSafePreview(byte[] data)
        {
            if (data.Length == 0) return "(empty)";
            char c = (data[0] >= 32 && data[0] <= 126) ? (char)data[0] : '.';
            return $"{c} ... ({data.Length} bytes)";
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            try
            {
                StopPlcMonitor();
                if (_plcMonitorTimer != null)
                {
                    _plcMonitorTimer.Tick -= PlcMonitorTimer_Tick;
                    _plcMonitorTimer.Dispose();
                    _plcMonitorTimer = null;
                }
            }
            catch { }

            try { if (serialPort1.IsOpen) serialPort1.Close(); } catch { }
            base.OnFormClosing(e);
        }

        private MeasurementResult EvaluateAndSave(
            double? n12, double? n34, double? n35, double? n68, double? n78,
            double? l12H, double? lk12H,
            double? d12, double? d34, double? d35, double? d68, double? d78)
        {
            Directory.CreateDirectory(APP_DIR);

            SpecStore spec = SpecStore.LoadOrCreate(SPEC_JSON_PATH);

            MeasurementResult r = new MeasurementResult();
            r.Timestamp = DateTime.Now;
            r.ProductId = DailyIdManager.NextId(APP_DIR);

            r.TurnN12 = n12;
            r.TurnN34 = n34;
            r.TurnN35 = n35;
            r.TurnN68 = n68;
            r.TurnN78 = n78;

            r.L12_H = l12H;
            r.LK12_H = lk12H;

            r.DCR12_Ohm = d12;
            r.DCR34_Ohm = d34;
            r.DCR35_Ohm = d35;
            r.DCR68_Ohm = d68;
            r.DCR78_Ohm = d78;

            List<string> ng = new List<string>();

            Action<string, double?> check = delegate (string key, double? val)
            {
                LimitRange lim;
                if (!spec.Limits.TryGetValue(key, out lim))
                {
                    ng.Add(key + ": NO_SPEC");
                    return;
                }
                if (!val.HasValue)
                {
                    ng.Add(key + ": NO_VALUE");
                    return;
                }
                if (!lim.InRange(val.Value))
                {
                    ng.Add(key + ": " + val.Value.ToString("G9", CultureInfo.InvariantCulture) + " not in " + lim.ToString());
                }
            };

            check("TURN_N12", r.TurnN12);
            check("TURN_N34", r.TurnN34);
            check("TURN_N35", r.TurnN35);
            check("TURN_N68", r.TurnN68);
            check("TURN_N78", r.TurnN78);

            check("L12_H", r.L12_H);
            check("LK12_H", r.LK12_H);

            check("DCR12_OHM", r.DCR12_Ohm);
            check("DCR34_OHM", r.DCR34_Ohm);
            check("DCR35_OHM", r.DCR35_Ohm);
            check("DCR68_OHM", r.DCR68_Ohm);
            check("DCR78_OHM", r.DCR78_Ohm);

            r.Verdict = ng.Count == 0 ? "OK" : "NG";
            r.NgReason = string.Join(" | ", ng.ToArray());

            CsvDb.Append(DB_CSV_PATH, r);

            Log("SPEC: " + SPEC_JSON_PATH);
            Log("ID: " + r.ProductId + " => " + r.Verdict);
            if (r.Verdict == "NG") Log("NG_REASON: " + r.NgReason);
            Log("DB: " + DB_CSV_PATH);
            Log("PRODUCT_ID_FILE: " + PRODUCT_ID_PATH);

            return r;
        }

        private void buttonSpec_Click(object sender, EventArgs e)
        {
            Directory.CreateDirectory(APP_DIR);
            SpecStore store = SpecStore.LoadOrCreate(SPEC_JSON_PATH);
            using (FormSpecEditor f = new FormSpecEditor(store, SPEC_JSON_PATH))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    Log("SPEC saved: " + SPEC_JSON_PATH);
                }
            }
        }

        private static string Arrow(bool ok) => ok ? "-> OK" : "-> NG";

        private static string FmtRange(LimitRange lim, string unit)
        {
            if (lim == null) return "(no spec)";
            return lim.min.ToString("G9", CultureInfo.InvariantCulture) + " .. " +
                   lim.max.ToString("G9", CultureInfo.InvariantCulture) + " " + unit;
        }

        private static string LineWithStatus(
            SpecStore spec,
            string key,
            string label,
            double? value,
            Func<double, string> fmtValue,
            string unitForSpec)
        {
            LimitRange lim;
            bool hasSpec = spec.Limits.TryGetValue(key, out lim);

            if (!value.HasValue)
                return string.Format("  {0,-7}: N/A {1}", label, Arrow(false));

            if (!hasSpec || lim == null)
                return string.Format("  {0,-7}: {1} {2} (NO_SPEC)", label, fmtValue(value.Value), Arrow(false));

            bool ok = lim.InRange(value.Value);
            if (ok)
                return string.Format("  {0,-7}: {1} {2}", label, fmtValue(value.Value), Arrow(true));

            return string.Format("  {0,-7}: {1} {2} (spec {3})",
                label, fmtValue(value.Value), Arrow(false), FmtRange(lim, unitForSpec));
        }

        private static string BuildReportWithStatus(
            SpecStore spec,
            double? n12, double? n34, double? n35, double? n68, double? n78,
            double? l12H, double? lk12H,
            double? d12Ohm, double? d34Ohm, double? d35Ohm, double? d68Ohm, double? d78Ohm)
        {
            var sb = new StringBuilder();

            sb.AppendLine("X-15910-001 RESULT");
            sb.AppendLine("-------------------------------------");

            sb.AppendLine("TURNS RATIO:");
            sb.AppendLine(LineWithStatus(spec, "TURN_N12", "N1-2", n12, v => v.ToString("0.####", CultureInfo.InvariantCulture), ""));
            sb.AppendLine(LineWithStatus(spec, "TURN_N34", "N3-4", n34, v => v.ToString("0.####", CultureInfo.InvariantCulture), ""));
            sb.AppendLine(LineWithStatus(spec, "TURN_N35", "N3-5", n35, v => v.ToString("0.####", CultureInfo.InvariantCulture), ""));
            sb.AppendLine(LineWithStatus(spec, "TURN_N68", "N6-8", n68, v => v.ToString("0.####", CultureInfo.InvariantCulture), ""));
            sb.AppendLine(LineWithStatus(spec, "TURN_N78", "N7-8", n78, v => v.ToString("0.####", CultureInfo.InvariantCulture), ""));

            sb.AppendLine();
            sb.AppendLine("INDUCTANCE:");
            sb.AppendLine(LineWithStatus(
                spec, "L12_H", "L1-2",
                l12H,
                v => (v * 1000.0).ToString("0.###", CultureInfo.InvariantCulture) + " mH",
                "H"
            ));

            sb.AppendLine();
            sb.AppendLine("LEAKAGE INDUCTANCE:");
            sb.AppendLine(LineWithStatus(
                spec, "LK12_H", "LK1-2",
                lk12H,
                v => (v * 1_000_000.0).ToString("0.###", CultureInfo.InvariantCulture) + " uH",
                "H"
            ));

            sb.AppendLine();
            sb.AppendLine("DC RESISTANCE:");
            sb.AppendLine(LineWithStatus(spec, "DCR12_OHM", "DCR1-2", d12Ohm, v => (v * 1000.0).ToString("0.###", CultureInfo.InvariantCulture) + " mΩ", "Ω"));
            sb.AppendLine(LineWithStatus(spec, "DCR34_OHM", "DCR3-4", d34Ohm, v => (v * 1000.0).ToString("0.###", CultureInfo.InvariantCulture) + " mΩ", "Ω"));
            sb.AppendLine(LineWithStatus(spec, "DCR35_OHM", "DCR3-5", d35Ohm, v => (v * 1000.0).ToString("0.###", CultureInfo.InvariantCulture) + " mΩ", "Ω"));
            sb.AppendLine(LineWithStatus(spec, "DCR68_OHM", "DCR6-8", d68Ohm, v => (v * 1000.0).ToString("0.###", CultureInfo.InvariantCulture) + " mΩ", "Ω"));
            sb.AppendLine(LineWithStatus(spec, "DCR78_OHM", "DCR7-8", d78Ohm, v => (v * 1000.0).ToString("0.###", CultureInfo.InvariantCulture) + " mΩ", "Ω"));

            return sb.ToString().TrimEnd();
        }

        private void SetTextboxStatus(TextBox tb, bool ok)
        {
            if (tb.InvokeRequired)
            {
                tb.BeginInvoke(new Action(() => SetTextboxStatus(tb, ok)));
                return;
            }

            tb.BackColor = ok ? Color.LightGreen : Color.LightCoral;
            tb.ForeColor = Color.Black;
        }

        private bool CheckValue(string key, double? value, SpecStore spec)
        {
            LimitRange lim;
            if (!spec.Limits.TryGetValue(key, out lim)) return false;
            if (!value.HasValue) return false;
            return lim.InRange(value.Value);
        }

        private async Task<bool> WaitPlcBitAsync(string address, int timeoutMs, int pollMs = 50)
        {
            Stopwatch sw = Stopwatch.StartNew();

            while (sw.ElapsedMilliseconds < timeoutMs)
            {
                try
                {
                    bool bit = await ReadPlcBitSafeAsync(address);
                    if (bit) return true;
                }
                catch (Exception ex)
                {
                    Log("PLC read " + address + " error: " + ex.Message);
                }

                await Task.Delay(pollMs);
            }

            return false;
        }

        void connectPLC()
        {
            plc = new Plc(CpuType.S71500, plcIP, 0, 0);
            plc.Open();

            string plcIp = plc.IP;
            tbPLCIP.Text = plcIp;

            if (plc.IsConnected)
            {
                MessageBox.Show("PLC Connected");
                btn_ConnectPLC.Text = "Connected";
                isConnected = true;
                btnReset.Enabled = true;
                btnStart.Enabled = true;
                button2.Enabled = true;
                btn_ConnectPLC.BackColor = Color.LightGreen;

                StartPlcMonitor();
                _ = UpdateCylinderFeedbackAsync();
            }
            else
            {
                MessageBox.Show("Fail to connect to PLC");
                isConnected = false;
            }
        }

        private void btn_ConnectPLC_Click(object sender, EventArgs e)
        {
            if (!isConnected)
            {
                connectPLC();
                btnReset.PerformClick();
            }
        }

        private void btn_ResetPLC_Click(object sender, EventArgs e)
        {
            if (plc == null || !plc.IsConnected) return;

            WritePlcBitSafe("M0.0", false);
            WritePlcBitSafe("M0.2", false);
        }

        private async Task CheckResultAsync()
        {
            if (plc == null || !plc.IsConnected)
            {
                SetStatusSafe("PLC disconnected");
                _cycleBusy = false;
                return;
            }

            if (isPassed)
            {
                Directory.CreateDirectory(APP_DIR);

                WritePlcBitSafe("M0.2", true);
                WritePlcBitSafe("M0.3", false);
                lbPass.Text = "PASS";
                lbPass.BackColor = Color.LightGreen;

                File.AppendAllText(PRODUCT_LOG_PATH, lastProductID + Environment.NewLine, Encoding.UTF8);

                WritePlcBitSafe("M0.1", true);

                SetStatusSafe("Waiting laser done...");
                Log("Waiting for done Laser...");

                bool laserDone = await WaitPlcBitAsync("I0.0", LASER_TIMEOUT_MS, 50);

                if (laserDone)
                {
                    Log("Done Laser...");
                    SetStatusSafe("Done Marking");
                    resetState();

                    if (InvokeRequired)
                    {
                        BeginInvoke(new Action(() =>
                        {
                            tbID.Text = lastProductID;
                        }));
                    }
                    else
                    {
                        tbID.Text = lastProductID;
                    }
                }
                else
                {
                    Log("Laser done timeout.");
                    SetStatusSafe("Laser timeout");
                    resetState();

                    MessageBox.Show(
                        "Timeout waiting for laser done signal I0.0",
                        "Warning",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            else
            {
                lbPass.Text = "Fail";
                lbPass.BackColor = Color.Red;
                if (plc != null && plc.IsConnected)
                {
                    WritePlcBitSafe("M0.2", false);
                    WritePlcBitSafe("M0.3", true);
                    WritePlcBitSafe("M0.5", true);
                }

                SetStatusSafe("Electrical fail");

                DialogResult result = MessageBox.Show(
                    "Electrical fail please take product out the machine",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.OK)
                {
                    resetState();
                }
            }

            SetStatusSafe("Ready");
            _cycleBusy = false;
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            if (_cycleBusy) return;
            if (!isDone) return;

            if (plc == null || !plc.IsConnected)
            {
                MessageBox.Show("PLC is not connected.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsSerialHealthy())
            {
                string reopenError;
                bool reopened = TryReopenSerialPort(out reopenError);
                if (!reopened)
                {
                    ShowComLostMessage(reopenError ?? "COM is not open.");
                    return;
                }
            }

            _cycleBusy = true;
            isDone = false;

            try
            {
                WritePlcBitSafe("M0.0", true);
                WritePlcBitSafe("M0.4", true);

                SetStatusSafe("Waiting sensor...");
                Log("Waiting for sensor I0.2...");

                bool sensorReady = await WaitPlcBitAsync("I0.2", SENSOR_TIMEOUT_MS, 50);

                if (!sensorReady)
                {
                    Log("Sensor I0.2 timeout.");
                    SetStatusSafe("Sensor timeout");

                    resetState();
                    isDone = true;
                    _cycleBusy = false;

                    MessageBox.Show("Timeout waiting for sensor I0.2", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SetStatusSafe("On electric measuring");
                buttonTrigFetch.PerformClick();
            }
            catch (Exception ex)
            {
                Log("Start cycle error: " + ex.Message);
                SetStatusSafe("Start error");

                resetState();
                isDone = true;
                _cycleBusy = false;

                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            isRunning = false;
            _cycleBusy = false;
            isDone = true;

            resetState();
            SetStatusSafe("Stopped");
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            Console.WriteLine("Reset...");
            resetState();

            SetStatusSafe("Ready");
            _cycleBusy = false;
            isDone = true;
        }

        private void resetState()
        {
            try
            {
                if (plc != null && plc.IsConnected)
                {
                    WritePlcBitSafe("M0.0", false);
                    WritePlcBitSafe("M0.1", false);
                    WritePlcBitSafe("M0.2", true);
                    WritePlcBitSafe("M0.3", false);
                    WritePlcBitSafe("M0.4", false);
                    WritePlcBitSafe("M0.5", false);
                }
            }
            catch (Exception ex)
            {
                Log("resetState error: " + ex.Message);
            }

            if (InvokeRequired)
            {
                BeginInvoke(new Action(() =>
                {
                    tbID.Text = DailyIdManager.PeekNextId(APP_DIR);
                }));
            }
            else
            {
                tbID.Text = DailyIdManager.PeekNextId(APP_DIR);
            }

            _ = UpdateCylinderFeedbackAsync();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Directory.CreateDirectory(APP_DIR);

            tbID.Text = DailyIdManager.PeekNextId(APP_DIR);
            lbStatus.Text = "Ready";

            buttonTrigFetch.Enabled = false;
            btnReset.Enabled = false;
            btnStart.Enabled = false;
            button2.Enabled = false;

            button2.Text = "Cylinder Down";
            button2.BackColor = SystemColors.Control;
        }

        // ===== BUTTON CYLINDER MANUAL =====
        private async void button2_Click_1(object sender, EventArgs e)
        {
            if (plc == null || !plc.IsConnected) return;

            try
            {
                if (isTesting)
                {
                    WritePlcBitSafe(CYL_OUTPUT, false);
                    _cylinderCommandUp = false;
                    isTesting = false;
                }
                else
                {
                    WritePlcBitSafe(CYL_OUTPUT, true);
                    _cylinderCommandUp = true;
                    isTesting = true;
                }

                await UpdateCylinderFeedbackAsync();
            }
            catch (Exception ex)
            {
                Log("button2_Click_1 error: " + ex.Message);
                MessageBox.Show(ex.Message, "Cylinder Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    internal static class DailyIdManager
    {
        private const string STATE_FILE_NAME = "daily_id_state.txt";
        private const string PRODUCT_ID_FILE_NAME = "product_id.txt";
        private const string MUTEX_NAME = @"Global\ANRWEI_2910_DAILY_ID_MUTEX";

        private sealed class DailyIdState
        {
            public DateTime Date;
            public int LastId;
        }

        public static string NextId(string appDir)
        {
            Directory.CreateDirectory(appDir);

            string statePath = Path.Combine(appDir, STATE_FILE_NAME);
            string productIdPath = Path.Combine(appDir, PRODUCT_ID_FILE_NAME);

            using (Mutex mutex = new Mutex(false, MUTEX_NAME))
            {
                bool hasLock = false;
                try
                {
                    hasLock = mutex.WaitOne(TimeSpan.FromSeconds(10));
                    if (!hasLock)
                        throw new TimeoutException("Cannot acquire ID mutex.");

                    DailyIdState state = LoadState(statePath);
                    DateTime today = DateTime.Now.Date;

                    if (state.Date != today)
                    {
                        state.Date = today;
                        state.LastId = 0;
                    }

                    state.LastId++;

                    if (state.LastId > 9999)
                        throw new InvalidOperationException("Daily ID exceeded 9999.");

                    string newId = state.LastId.ToString("D4");

                    SaveStateAtomic(statePath, state);
                    SaveTextAtomic(productIdPath, newId);

                    return newId;
                }
                finally
                {
                    if (hasLock)
                    {
                        try { mutex.ReleaseMutex(); } catch { }
                    }
                }
            }
        }

        public static string PeekNextId(string appDir)
        {
            Directory.CreateDirectory(appDir);

            string statePath = Path.Combine(appDir, STATE_FILE_NAME);
            string productIdPath = Path.Combine(appDir, PRODUCT_ID_FILE_NAME);

            using (Mutex mutex = new Mutex(false, MUTEX_NAME))
            {
                bool hasLock = false;
                try
                {
                    hasLock = mutex.WaitOne(TimeSpan.FromSeconds(10));
                    if (!hasLock)
                        return ReadCurrentIdOrDefault(productIdPath, "0001");

                    DailyIdState state = LoadState(statePath);
                    DateTime today = DateTime.Now.Date;

                    string nextId;
                    if (state.Date != today)
                    {
                        nextId = "0001";
                    }
                    else
                    {
                        int next = state.LastId + 1;
                        if (next > 9999) next = 9999;
                        nextId = next.ToString("D4");
                    }

                    SaveTextAtomic(productIdPath, nextId);

                    return nextId;
                }
                finally
                {
                    if (hasLock)
                    {
                        try { mutex.ReleaseMutex(); } catch { }
                    }
                }
            }
        }

        public static string GetCurrentId(string appDir)
        {
            Directory.CreateDirectory(appDir);
            string productIdPath = Path.Combine(appDir, PRODUCT_ID_FILE_NAME);
            return ReadCurrentIdOrDefault(productIdPath, "0001");
        }

        private static string ReadCurrentIdOrDefault(string productIdPath, string defaultValue)
        {
            try
            {
                if (!File.Exists(productIdPath))
                    return defaultValue;

                string txt = File.ReadAllText(productIdPath, Encoding.UTF8).Trim();
                if (string.IsNullOrWhiteSpace(txt))
                    return defaultValue;

                return txt;
            }
            catch
            {
                return defaultValue;
            }
        }

        private static DailyIdState LoadState(string path)
        {
            try
            {
                if (!File.Exists(path))
                {
                    return new DailyIdState
                    {
                        Date = DateTime.Now.Date,
                        LastId = 0
                    };
                }

                string[] lines = File.ReadAllLines(path);
                if (lines.Length < 2)
                {
                    return new DailyIdState
                    {
                        Date = DateTime.Now.Date,
                        LastId = 0
                    };
                }

                DateTime d;
                int last;

                bool okDate = DateTime.TryParseExact(
                    lines[0].Trim(),
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out d
                );

                bool okLast = int.TryParse(lines[1].Trim(), out last);

                if (!okDate || !okLast || last < 0)
                {
                    return new DailyIdState
                    {
                        Date = DateTime.Now.Date,
                        LastId = 0
                    };
                }

                return new DailyIdState
                {
                    Date = d.Date,
                    LastId = last
                };
            }
            catch
            {
                return new DailyIdState
                {
                    Date = DateTime.Now.Date,
                    LastId = 0
                };
            }
        }

        private static void SaveStateAtomic(string path, DailyIdState state)
        {
            string tempPath = path + ".tmp";

            string content =
                state.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + Environment.NewLine +
                state.LastId.ToString(CultureInfo.InvariantCulture);

            File.WriteAllText(tempPath, content, Encoding.UTF8);

            if (File.Exists(path))
            {
                try { File.Delete(path); } catch { }
            }

            File.Move(tempPath, path);
        }

        private static void SaveTextAtomic(string path, string content)
        {
            string tempPath = path + ".tmp";

            File.WriteAllText(tempPath, content, Encoding.UTF8);

            if (File.Exists(path))
            {
                try { File.Delete(path); } catch { }
            }

            File.Move(tempPath, path);
        }
    }
}