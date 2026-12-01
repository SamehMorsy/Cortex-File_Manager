using System;
using System.Drawing;
using System.Windows.Forms;

namespace Cortex
{
    // Small progress window for Copy / Move / Duplicate / Search.
    // Built in code, so it needs no Designer file and no .resx.
    public class Form_TransferProgress : Form
    {
        private Label _lblStatus;
        private ProgressBar _bar;
        private Button _btnCancel;

        public event EventHandler CancelRequested;

        public Form_TransferProgress(string title, bool unknownLength)
        {
            Text = title;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            ControlBox = false;
            ShowInTaskbar = false;
            ClientSize = new Size(420, 120);
            BackColor = Color.FromArgb(17, 27, 32);
            ForeColor = Color.FromArgb(234, 242, 237);

            _lblStatus = new Label();
            _lblStatus.AutoSize = false;
            _lblStatus.AutoEllipsis = true;
            _lblStatus.Location = new Point(12, 12);
            _lblStatus.Size = new Size(396, 22);
            _lblStatus.Text = "Starting...";

            _bar = new ProgressBar();
            _bar.Location = new Point(12, 40);
            _bar.Size = new Size(396, 22);
            _bar.Minimum = 0;
            _bar.Maximum = 100;
            _bar.Style = unknownLength ? ProgressBarStyle.Marquee : ProgressBarStyle.Continuous;

            _btnCancel = new Button();
            _btnCancel.Text = "Cancel";
            _btnCancel.Location = new Point(333, 76);
            _btnCancel.Size = new Size(75, 28);
            _btnCancel.ForeColor = Color.Black;
            _btnCancel.Click += BtnCancel_Click;

            Controls.Add(_lblStatus);
            Controls.Add(_bar);
            Controls.Add(_btnCancel);
        }

        // Call on the UI thread only (from ProgressChanged / RunWorkerCompleted).
        public void SetProgress(int percent, string text)
        {
            if (_bar.Style == ProgressBarStyle.Continuous)
                _bar.Value = Math.Max(0, Math.Min(100, percent));
            if (!string.IsNullOrEmpty(text) && _btnCancel.Enabled)
                _lblStatus.Text = text;
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            _btnCancel.Enabled = false;
            _lblStatus.Text = "Cancelling... the current item will finish first.";
            EventHandler handler = CancelRequested;
            if (handler != null)
                handler(this, EventArgs.Empty);
        }
    }

    // One-line text prompt (used by Search).
    public static class Form_TextPrompt
    {
        public static string Ask(IWin32Window owner, string title, string label)
        {
            using (var form = new Form())
            {
                form.Text = title;
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.StartPosition = FormStartPosition.CenterParent;
                form.MinimizeBox = false;
                form.MaximizeBox = false;
                form.ShowInTaskbar = false;
                form.ClientSize = new Size(420, 110);

                var lbl = new Label();
                lbl.AutoSize = false;
                lbl.Location = new Point(12, 12);
                lbl.Size = new Size(396, 20);
                lbl.Text = label;

                var txt = new TextBox();
                txt.Location = new Point(12, 36);
                txt.Size = new Size(396, 24);

                var ok = new Button();
                ok.Text = "Search";
                ok.Location = new Point(252, 72);
                ok.Size = new Size(75, 28);
                ok.DialogResult = DialogResult.OK;

                var cancel = new Button();
                cancel.Text = "Cancel";
                cancel.Location = new Point(333, 72);
                cancel.Size = new Size(75, 28);
                cancel.DialogResult = DialogResult.Cancel;

                form.Controls.Add(lbl);
                form.Controls.Add(txt);
                form.Controls.Add(ok);
                form.Controls.Add(cancel);
                form.AcceptButton = ok;
                form.CancelButton = cancel;

                if (form.ShowDialog(owner) == DialogResult.OK)
                    return txt.Text.Trim();
                return null;
            }
        }
    }
}
