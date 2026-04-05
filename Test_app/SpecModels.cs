using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;

namespace Test_app
{
    public class LimitRange
    {
        public double min { get; set; }
        public double max { get; set; }

        public bool InRange(double v) { return v >= min && v <= max; }
        public override string ToString() { return "[" + min + " .. " + max + "]"; }
    }

    public class SpecStore
    {
        public Dictionary<string, LimitRange> Limits { get; set; }

        public SpecStore()
        {
            Limits = new Dictionary<string, LimitRange>();
        }

        public static SpecStore LoadOrCreate(string path)
        {
            if (File.Exists(path))
            {
                var json = File.ReadAllText(path);
                var store = JsonSerializer.Deserialize<SpecStore>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                if (store != null && store.Limits != null) return store;
            }

            var def = CreateDefault();
            def.Save(path);
            return def;
        }

        public void Save(string path)
        {
            var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json);
        }

        public static SpecStore CreateDefault()
        {
            var s = new SpecStore();

            // TURNS RATIO: 30 : 3 : 3
            s.Limits["TURN_N12"] = new LimitRange { min = 29.7, max = 30.3 };   // +/-1%
            s.Limits["TURN_N34"] = new LimitRange { min = 2.97, max = 3.03 };   // +/-1%
            s.Limits["TURN_N35"] = new LimitRange { min = 2.97, max = 3.03 };
            s.Limits["TURN_N68"] = new LimitRange { min = 2.97, max = 3.03 };
            s.Limits["TURN_N78"] = new LimitRange { min = 2.97, max = 3.03 };

            // INDUCTANCE: 9.4mH +/- 3mH  => 6.4..12.4 mH
            s.Limits["L12_H"] = new LimitRange { min = 0.0064, max = 0.0124 };

            // LEAKAGE: 30uH .. 37.5uH
            s.Limits["LK12_H"] = new LimitRange { min = 30e-6, max = 37.5e-6 };

            // DCR
            s.Limits["DCR12_OHM"] = new LimitRange { min = 0.0, max = 0.056 };    // 56 mΩ max
            s.Limits["DCR34_OHM"] = new LimitRange { min = 0.0, max = 0.0048 };   // 4.8 mΩ max
            s.Limits["DCR35_OHM"] = new LimitRange { min = 0.0, max = 0.0048 };
            s.Limits["DCR68_OHM"] = new LimitRange { min = 0.0, max = 0.0048 };
            s.Limits["DCR78_OHM"] = new LimitRange { min = 0.0, max = 0.0048 };

            return s;
        }
    }

    public class MeasurementResult
    {
        public string ProductId { get; set; }
        public DateTime Timestamp { get; set; }

        public double? TurnN12 { get; set; }
        public double? TurnN34 { get; set; }
        public double? TurnN35 { get; set; }
        public double? TurnN68 { get; set; }
        public double? TurnN78 { get; set; }

        public double? L12_H { get; set; }
        public double? LK12_H { get; set; }

        public double? DCR12_Ohm { get; set; }
        public double? DCR34_Ohm { get; set; }
        public double? DCR35_Ohm { get; set; }
        public double? DCR68_Ohm { get; set; }
        public double? DCR78_Ohm { get; set; }

        public string Verdict { get; set; }
        public string NgReason { get; set; }

        public MeasurementResult()
        {
            ProductId = "";
            Verdict = "NG";
            NgReason = "";
        }
    }

    public static class IdManager
    {
        public static string NextId(string idTxtPath)
        {
            var dir = Path.GetDirectoryName(idTxtPath);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

            int last = 0;
            if (File.Exists(idTxtPath))
            {
                var t = File.ReadAllText(idTxtPath).Trim();
                int.TryParse(t, NumberStyles.Integer, CultureInfo.InvariantCulture, out last);
            }

            int next = last + 1;
            File.WriteAllText(idTxtPath, next.ToString("D4",CultureInfo.InvariantCulture));
            return next.ToString("D4", CultureInfo.InvariantCulture);
        }
    }

    public static class CsvDb
    {
        public static void Append(string csvPath, MeasurementResult r)
        {
            var dir = Path.GetDirectoryName(csvPath);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

            bool newFile = !File.Exists(csvPath);

            using (var sw = new StreamWriter(csvPath, true, Encoding.UTF8))
            {
                if (newFile)
                {
                    sw.WriteLine(string.Join(",",
                        "Timestamp",
                        "ProductId",
                        "Verdict",
                        "NgReason",
                        "TurnN12",
                        "TurnN34",
                        "TurnN35",
                        "TurnN68",
                        "TurnN78",
                        "L12_mH",
                        "LK12_uH",
                        "DCR12_mOhm",
                        "DCR34_mOhm",
                        "DCR35_mOhm",
                        "DCR68_mOhm",
                        "DCR78_mOhm"
                    ));
                }

                string L12_mH = r.L12_H.HasValue ? (r.L12_H.Value * 1000.0).ToString("0.###", CultureInfo.InvariantCulture) : "";
                string LK12_uH = r.LK12_H.HasValue ? (r.LK12_H.Value * 1_000_000.0).ToString("0.###", CultureInfo.InvariantCulture) : "";

                string D(double? ohm) { return ohm.HasValue ? (ohm.Value * 1000.0).ToString("0.###", CultureInfo.InvariantCulture) : ""; }
                string F(double? v) { return v.HasValue ? v.Value.ToString("G9", CultureInfo.InvariantCulture) : ""; }

                sw.WriteLine(string.Join(",",
                    r.Timestamp.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture),
                    r.ProductId,
                    r.Verdict,
                    EscapeCsv(r.NgReason),
                    F(r.TurnN12),
                    F(r.TurnN34),
                    F(r.TurnN35),
                    F(r.TurnN68),
                    F(r.TurnN78),
                    L12_mH,
                    LK12_uH,
                    D(r.DCR12_Ohm),
                    D(r.DCR34_Ohm),
                    D(r.DCR35_Ohm),
                    D(r.DCR68_Ohm),
                    D(r.DCR78_Ohm)
                ));
            }
        }

        private static string EscapeCsv(string s)
        {
            if (s == null) return "";
            if (s.IndexOf(',') >= 0 || s.IndexOf('"') >= 0 || s.IndexOf('\n') >= 0)
                return "\"" + s.Replace("\"", "\"\"") + "\"";
            return s;
        }
    }
}