using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace FileManagerApp.Dialogs
{
    public partial class FileEditorDialog : Form
    {
        private readonly string _initialContent;
        private readonly bool _readOnly;

        private Label lblFilePath = null!;
        private TextBox txtContent = null!;
        private Label lblStats = null!;
        private Button btnSave = null!;
        private Button btnCancel = null!;

        public string FilePath { get; }
        public string UpdatedContent => txtContent.Text;
        public bool HasChanges => !string.Equals(_initialContent, txtContent.Text, StringComparison.Ordinal);

        public FileEditorDialog(string filePath, string initialContent, bool readOnly = false)
        {
            FilePath = filePath;
            _initialContent = initialContent ?? string.Empty;
            _readOnly = readOnly;
            BuildLayout();
        }

        private void BuildLayout()
        {
            SuspendLayout();

            string fileName = Path.GetFileName(FilePath);
            Text = _readOnly ? $"View File - {fileName} (Read-Only)" : $"Edit File - {fileName}";
            ClientSize = new Size(760, 480);
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(520, 340);

            lblFilePath = new Label
            {
                Text = $"Path: {FilePath}",
                Location = new Point(16, 12),
                Size = new Size(728, 20),
                ForeColor = Color.DimGray,
                AutoEllipsis = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            txtContent = new TextBox
            {
                Text = _initialContent,
                Location = new Point(16, 38),
                Size = new Size(728, 386),
                Multiline = true,
                ScrollBars = ScrollBars.Both,
                WordWrap = false,
                AcceptsTab = true,
                ReadOnly = _readOnly,
                Font = new Font("Consolas", 10.5F),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            txtContent.TextChanged += (s, e) => UpdateStats();

            lblStats = new Label
            {
                Location = new Point(16, 438),
                Size = new Size(460, 22),
                ForeColor = Color.DimGray,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            UpdateStats();

            btnSave = new Button
            {
                Text = "Save",
                Location = new Point(574, 434),
                Size = new Size(82, 30),
                Enabled = !_readOnly,
                Visible = !_readOnly,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };
            btnSave.Click += (s, e) =>
            {
                DialogResult = DialogResult.OK;
                Close();
            };

            btnCancel = new Button
            {
                Text = _readOnly ? "Close" : "Cancel",
                Location = new Point(662, 434),
                Size = new Size(82, 30),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };
            btnCancel.Click += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            Controls.AddRange(new Control[]
            {
                lblFilePath, txtContent, lblStats, btnSave, btnCancel
            });

            CancelButton = btnCancel;
            FormClosing += FileEditorDialog_FormClosing;

            ResumeLayout(false);
            PerformLayout();
        }

        private void UpdateStats()
        {
            lblStats.Text = $"Characters: {txtContent.Text.Length}  |  Lines: {txtContent.Lines.Length}";
        }

        private void FileEditorDialog_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (!_readOnly && DialogResult != DialogResult.OK && HasChanges)
            {
                var confirm = MessageBox.Show(
                    "You have unsaved changes. Discard changes and close?",
                    "Unsaved Changes",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes)
                {
                    e.Cancel = true;
                }
            }
        }
    }
}