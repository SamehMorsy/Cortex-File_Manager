
using System;
using System.Windows.Forms;
using Cortex.Concurrency;

namespace Cortex
{
    public partial class Form_RW : Form
    {
        private string Mode;
        private string Path;

        private OperationManager operationManager;
        private Guid pendingOperationId;
        private bool isSaving;

        public Form_RW()
        {
            InitializeComponent();

            Btn_Save.Click += Btn_Save_Click;
            this.FormClosed += Form_RW_FormClosed;
        }

        public Form_RW(string RW, string path, OperationManager manager) : this()
        {
            Mode = RW;
            Path = path;
            operationManager = manager;
        }

        private void Form_RW_Load(object sender, EventArgs e)
        {
            if (operationManager == null)
            {
                MessageBox.Show("Operation Manager is not available.");
                Close();
                return;
            }

            operationManager.OperationUpdated += OperationManager_OperationUpdated;

            if (Mode == "Read")
            {
                Lbl_RW.Text = "Read Mode";
                Lbl_ReadingWriting.Text = "Reading At:";
                Lbl_Path.Text = Path;

                RTB_ReadWrite.ReadOnly = true;
                Btn_Save.Visible = false;

                pendingOperationId = operationManager.SubmitOperation(
                    OperationType.ReadFile,
                    Path,
                    name: "Read File");
            }
            else if (Mode == "Write")
            {
                Lbl_RW.Text = "Write Mode";
                Lbl_ReadingWriting.Text = "Writing In:";
                Lbl_Path.Text = Path;

                RTB_ReadWrite.ReadOnly = false;
                Btn_Save.Visible = true;
            }
        }

        private void Btn_Save_Click(object sender, EventArgs e)
        {
            if (Mode != "Write" || isSaving)
                return;

            isSaving = true;
            Btn_Save.Enabled = false;

            pendingOperationId = operationManager.SubmitOperation(
                OperationType.WriteFile,
                Path,
                writeContent: RTB_ReadWrite.Text,
                name: "Write File");

        }

        private void OperationManager_OperationUpdated(
            object sender, OperationUpdatedEventArgs e)
        {
            if (e.Operation == null ||
                e.Operation.Id != pendingOperationId)
                return;

            if (e.Operation.Status != OperationStatus.Completed &&
                e.Operation.Status != OperationStatus.Failed &&
                e.Operation.Status != OperationStatus.Cancelled)
                return;

            if (Mode == "Read")
            {
                if (e.Operation.Status == OperationStatus.Completed &&
                    e.Operation.Result.Success)
                {
                    RTB_ReadWrite.Text =
                        e.Operation.Result.Content ?? string.Empty;
                }
                else
                {
                    MessageBox.Show(
                        e.Operation.Result.ErrorMessage ??
                        e.Operation.Result.Message,
                        "Read Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            else if (Mode == "Write")
            {
                if (e.Operation.Status == OperationStatus.Completed &&
                    e.Operation.Result.Success)
                {
                    MessageBox.Show(
                        "File saved successfully.",
                        "Save",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    Close();
                }
                else
                {
                    isSaving = false;
                    Btn_Save.Enabled = true;

                    MessageBox.Show(
                        e.Operation.Result.ErrorMessage ??
                        e.Operation.Result.Message,
                        "Save Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }
        private void Form_RW_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (operationManager != null)
            {
                operationManager.OperationUpdated -=
                    OperationManager_OperationUpdated;
            }
        }
    }
}
