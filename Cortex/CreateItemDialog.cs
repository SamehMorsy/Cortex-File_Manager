using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using FileManagerApp.Core;
using FileManagerApp.Models;

namespace FileManagerApp.Dialogs
{
    public enum CreateItemType
    {
        File,
        Folder
    }

    public partial class CreateItemDialog : Form
    {
        private readonly CreateItemType _itemType;
        private readonly string _targetDirectory;

        private Label lblLocation = null!;
        private Label lblPrompt = null!;
        private TextBox txtName = null!;
        private Label lblError = null!;
        private Button btnCreate = null!;
        private Button btnCancel = null!;

        public string ItemName { get; private set; } = string.Empty;
        public string FullPath { get; private set; } = string.Empty;

        public CreateItemDialog(CreateItemType itemType, string targetDirectory)
        {
            _itemType = itemType;
            _targetDirectory = targetDirectory;
            BuildLayout();
        }

        private void BuildLayout()
        {
            SuspendLayout();

            string typeLabel = _itemType == CreateItemType.File ? "File" : "Folder";

            Text = $"New {typeLabel}";
            ClientSize = new Size(424, 180);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;

            lblLocation = new Label
            {
                Text = $"Location: {_targetDirectory}",
                Location = new Point(16, 14),
                Size = new Size(392, 20),
                ForeColor = Color.DimGray,
                AutoEllipsis = true
            };

            lblPrompt = new Label
            {
                Text = $"Enter {typeLabel.ToLower()} name:",
                Location = new Point(16, 42),
                Size = new Size(392, 20)
            };

            txtName = new TextBox
            {
                Location = new Point(16, 66),
                Size = new Size(392, 26),
                Font = new Font("Segoe UI", 10F)
            };

            lblError = new Label
            {
                Text = string.Empty,
                Location = new Point(16, 98),
                Size = new Size(392, 32),
                ForeColor = Color.Firebrick
            };

            btnCreate = new Button
            {
                Text = "Create",
                Location = new Point(242, 136),
                Size = new Size(80, 30)
            };
            btnCreate.Click += BtnCreate_Click;

            btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(328, 136),
                Size = new Size(80, 30),
                DialogResult = DialogResult.Cancel
            };

            Controls.AddRange(new Control[]
            {
                lblLocation, lblPrompt, txtName, lblError, btnCreate, btnCancel
            });

            AcceptButton = btnCreate;
            CancelButton = btnCancel;

            ResumeLayout(false);
            PerformLayout();
        }

        private void BtnCreate_Click(object? sender, EventArgs e)
        {
            string enteredName = txtName.Text.Trim();
            string opName = _itemType == CreateItemType.File ? "CreateFile" : "CreateFolder";

            OperationResult check = PathValidator.ValidateItemName(enteredName, opName);
            if (!check.Success)
            {
                lblError.Text = check.Message;
                txtName.Focus();
                return;
            }

            ItemName = enteredName;
            FullPath = Path.Combine(_targetDirectory, enteredName);

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}