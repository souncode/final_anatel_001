using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Test_app
{
    public class FormSpecEditor : Form
    {
        private readonly SpecStore _store;
        private readonly string _path;

        private readonly DataGridView _grid = new DataGridView();
        private readonly Button _btnSave = new Button();
        private readonly Button _btnCancel = new Button();

        // Unit options
        private readonly string[] _units = new[] { "raw", "mH", "uH", "mOhm" };

        public FormSpecEditor(SpecStore store, string path)
        {
            _store = store;
            _path = path;

            Text = "Setup Spec Limits (Units auto-convert)";
            Width = 950;
            Height = 620;
            StartPosition = FormStartPosition.CenterParent;

            _grid.Dock = DockStyle.Top;
            _grid.Height = 520;
            _grid.AllowUserToAddRows = false;
            _grid.RowHeadersVisible = false;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            _grid.Columns.Add("Key", "Key");
            _grid.Columns.Add("Min", "Min");
            _grid.Columns.Add("Max", "Max");

            var colUnit = new DataGridViewComboBoxColumn();
            colUnit.Name = "Unit";
            colUnit.HeaderText = "Unit";
            colUnit.DataSource = _units;
            _grid.Columns.Add(colUnit);

            // Load rows with default unit per key + convert display
            foreach (var kv in _store.Limits.OrderBy(k => k.Key))
            {
                string key = kv.Key;
                var lim = kv.Value;

                string defaultUnit = DefaultUnitForKey(key);

                double minDisplay = ToDisplayValue(key, lim.min, defaultUnit);
                double maxDisplay = ToDisplayValue(key, lim.max, defaultUnit);

                int idx = _grid.Rows.Add(
                    key,
                    minDisplay.ToString("G9", CultureInfo.InvariantCulture),
                    maxDisplay.ToString("G9", CultureInfo.InvariantCulture),
                    defaultUnit
                );

                // lock key column editing
                _grid.Rows[idx].Cells[0].ReadOnly = true;
            }

            _grid.CellValueChanged += new DataGridViewCellEventHandler(OnCellValueChanged);
            _grid.CurrentCellDirtyStateChanged += new EventHandler(OnDirtyChanged);

            _btnSave.Text = "Save";
            _btnSave.Left = 10;
            _btnSave.Top = 535;
            _btnSave.Width = 120;
            _btnSave.Click += new EventHandler(OnSave);

            _btnCancel.Text = "Cancel";
            _btnCancel.Left = 140;
            _btnCancel.Top = 535;
            _btnCancel.Width = 120;
            _btnCancel.Click += delegate { DialogResult = DialogResult.Cancel; Close(); };

            Controls.Add(_grid);
            Controls.Add(_btnSave);
            Controls.Add(_btnCancel);
        }

        private void OnDirtyChanged(object sender, EventArgs e)
        {
            if (_grid.IsCurrentCellDirty)
                _grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        // When unit changes, auto convert min/max display to new unit
        private void OnCellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // Unit column index = 3
            if (e.ColumnIndex == 3)
            {
                var row = _grid.Rows[e.RowIndex];
                string key = Safe(row.Cells[0].Value);
                string unit = Safe(row.Cells[3].Value);

                double minV, maxV;
                if (!TryParseCell(row.Cells[1].Value, out minV)) return;
                if (!TryParseCell(row.Cells[2].Value, out maxV)) return;

                // Convert displayed -> base using old unit? We don't know old unit here reliably,
                // so we do conversion by using stored base from _store (authoritative) if exists.
                // If key exists in _store, reload from base using new unit.
                LimitRange lim;
                if (_store.Limits.TryGetValue(key, out lim))
                {
                    double minDisplay = ToDisplayValue(key, lim.min, unit);
                    double maxDisplay = ToDisplayValue(key, lim.max, unit);
                    row.Cells[1].Value = minDisplay.ToString("G9", CultureInfo.InvariantCulture);
                    row.Cells[2].Value = maxDisplay.ToString("G9", CultureInfo.InvariantCulture);
                }
            }
        }

        private void OnSave(object sender, EventArgs e)
        {
            try
            {
                // Build a new limits dict from grid (convert to base units before save)
                var newLimits = new Dictionary<string, LimitRange>();

                foreach (DataGridViewRow row in _grid.Rows)
                {
                    string key = Safe(row.Cells[0].Value);
                    if (string.IsNullOrEmpty(key)) continue;

                    string unit = Safe(row.Cells[3].Value);
                    if (string.IsNullOrEmpty(unit)) unit = DefaultUnitForKey(key);

                    double minDisplay, maxDisplay;
                    if (!TryParseCell(row.Cells[1].Value, out minDisplay))
                        throw new Exception("Invalid MIN for " + key);
                    if (!TryParseCell(row.Cells[2].Value, out maxDisplay))
                        throw new Exception("Invalid MAX for " + key);

                    // Convert display -> base
                    double minBase = FromDisplayValue(key, minDisplay, unit);
                    double maxBase = FromDisplayValue(key, maxDisplay, unit);

                    if (minBase > maxBase)
                        throw new Exception("MIN > MAX for " + key);

                    newLimits[key] = new LimitRange { min = minBase, max = maxBase };
                }

                _store.Limits = newLimits;
                _store.Save(_path);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Save failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string Safe(object v)
        {
            return v == null ? "" : v.ToString().Trim();
        }

        private static bool TryParseCell(object v, out double d)
        {
            d = 0;
            string s = Safe(v);
            return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out d);
        }

        private static string DefaultUnitForKey(string key)
        {
            if (key == "L12_H") return "mH";
            if (key == "LK12_H") return "uH";
            if (key != null && key.StartsWith("DCR", StringComparison.OrdinalIgnoreCase)) return "mOhm";
            return "raw";
        }

        // Base means:
        //  - *_H   => base = H
        //  - *_OHM => base = Ohm
        //  - TURN_* => raw
        private static bool IsHenryKey(string key) { return key != null && key.EndsWith("_H", StringComparison.OrdinalIgnoreCase); }
        private static bool IsOhmKey(string key) { return key != null && key.EndsWith("_OHM", StringComparison.OrdinalIgnoreCase); }
        private static bool IsTurnKey(string key) { return key != null && key.StartsWith("TURN_", StringComparison.OrdinalIgnoreCase); }

        private static double ToDisplayValue(string key, double baseValue, string unit)
        {
            if (IsTurnKey(key)) return baseValue; // raw

            if (IsHenryKey(key))
            {
                if (unit == "mH") return baseValue * 1000.0;
                if (unit == "uH") return baseValue * 1_000_000.0;
                return baseValue; // raw (H)
            }

            if (IsOhmKey(key))
            {
                if (unit == "mOhm") return baseValue * 1000.0;
                return baseValue; // raw (Ohm)
            }

            // default
            return baseValue;
        }

        private static double FromDisplayValue(string key, double displayValue, string unit)
        {
            if (IsTurnKey(key)) return displayValue; // raw

            if (IsHenryKey(key))
            {
                if (unit == "mH") return displayValue / 1000.0;
                if (unit == "uH") return displayValue / 1_000_000.0;
                return displayValue; // raw as H
            }

            if (IsOhmKey(key))
            {
                if (unit == "mOhm") return displayValue / 1000.0;
                return displayValue; // raw as Ohm
            }

            return displayValue;
        }
    }
}