
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Cortex.Concurrency;

namespace Cortex
{
    public partial class Form_Operation_Center : Form
    {
        private readonly OperationManager operationManager;
        private readonly LogManager logManager;
        private void OperationManager_OperationUpdated(object sender, OperationUpdatedEventArgs e)
        {
            RefreshOperations();
            UpdateSelectedOperationProgress();
        }

        private void OperationManager_ProgressUpdated(object sender, ProgressUpdatedEventArgs e)
        {
            UpdateOperationRowProgress(e.OperationId, e.Progress.Percentage);
        }
        private void LogManager_LogAdded(object sender, LogEntryEventArgs e)
        {
            if (RTB_Logs.IsDisposed || !RTB_Logs.IsHandleCreated)
                return;

            if (RTB_Logs.InvokeRequired)
            {
                RTB_Logs.BeginInvoke(new Action(() =>
                {
                    AppendLog(e.Entry);
                }));
            }
            else
            {
                AppendLog(e.Entry);
            }
        }
        public Form_Operation_Center(OperationManager operationManager, LogManager logManager)
        {
            InitializeComponent();
            if (operationManager == null)
                throw new ArgumentNullException("operationManager");
            if (logManager == null)
                throw new ArgumentNullException("logManager");

            this.operationManager = operationManager;
            this.logManager = logManager;
            this.operationManager.OperationUpdated += OperationManager_OperationUpdated;
            this.operationManager.ProgressUpdated += OperationManager_ProgressUpdated;
            this.logManager.LogAdded += LogManager_LogAdded;
            this.Load += Form_Operation_Center_Load;
            Btn_Refresh_Operation.Click += Btn_Refresh_Operation_Click;
        }

        private void Form_Operation_Center_Load(object sender, EventArgs e)
        {
            RefreshOperations();
            RefreshLogs();
        }
        private void Btn_Refresh_Operation_Click(object sender, EventArgs e)
        {
            RefreshOperations();
        }
        private void RefreshOperations()
        {
            Guid? selectedOperationId = null;

            if (DGV_Operations.SelectedRows.Count > 0)
            {
                selectedOperationId =
                    DGV_Operations.SelectedRows[0].Tag as Guid?;
            }

            List<OperationTask> operations = operationManager.GetAllOperations();

            if (operations == null)
                operations = new List<OperationTask>();

            DGV_Operations.Rows.Clear();

            int runningCount = 0;
            int completedCount = 0;
            int selectedRowIndex = -1;

            foreach (OperationTask task in operations)
            {
                if (task == null)
                    continue;

                if (task.Status == OperationStatus.Running)
                    runningCount++;

                if (task.Status == OperationStatus.Completed)
                    completedCount++;

                string destination = string.IsNullOrEmpty(task.DestinationPath)
                    ? "-"
                    : task.DestinationPath;

                string message = "-";

                if (task.Result != null)
                {
                    if (!string.IsNullOrEmpty(task.Result.Message))
                        message = task.Result.Message;
                    else if (!string.IsNullOrEmpty(task.Result.ErrorMessage))
                        message = task.Result.ErrorMessage;
                }

                string completedTime = task.CompletionTime.HasValue
                    ? task.CompletionTime.Value.ToString("g")
                    : "-";

                int rowIndex = DGV_Operations.Rows.Add(
                    task.Name,
                    task.SourcePath,
                    destination,
                    task.Status.ToString(),
                    task.ProgressPercentage + "%",
                    task.StartTime.ToString("g"),
                    completedTime,
                    message
                );

                DGV_Operations.Rows[rowIndex].Tag = task.Id;

                if (selectedOperationId.HasValue &&
                    selectedOperationId.Value == task.Id)
                {
                    selectedRowIndex = rowIndex;
                }
            }

            if (selectedRowIndex >= 0)
            {
                DGV_Operations.Rows[selectedRowIndex].Selected = true;
                DGV_Operations.CurrentCell =
                    DGV_Operations.Rows[selectedRowIndex].Cells[0];
            }

            Lbl_Total.Text = operations.Count.ToString();
            Lbl_Running.Text = runningCount.ToString();
            Lbl_Completed.Text = completedCount.ToString();
        }
        private void UpdateSelectedOperationProgress()
        {
            if (DGV_Operations.SelectedRows.Count == 0)
            {
                Operation_Progress_Bar.Value = 0;
                return;
            }

            DataGridViewRow selectedRow = DGV_Operations.SelectedRows[0];
            if (selectedRow.Tag == null)
                return;

            Guid operationId = (Guid)selectedRow.Tag;
            OperationTask selectedOperation = operationManager.GetAllOperations()
                .Find(operation => operation.Id == operationId);
            if (selectedOperation == null)
                return;

            int progress = selectedOperation.ProgressPercentage;
            progress = Math.Max(0, Math.Min(100, progress));
            Operation_Progress_Bar.Value = progress;
        }
        private void RefreshLogs()
        {
            List<LogEntry> logs = logManager.GetAllLogs();

            RTB_Logs.Clear();

            foreach (LogEntry log in logs)
            {
                string operationType = log.OperationType.HasValue
                    ? log.OperationType.Value.ToString()
                    : "System";

                RTB_Logs.AppendText(
                    "[" + log.Timestamp.ToString("g") + "] " +
                    "[" + operationType + "] " +
                    log.Message +
                    Environment.NewLine
                );
            }

            RTB_Logs.SelectionStart = RTB_Logs.TextLength;
            RTB_Logs.ScrollToCaret();
        }
        private void AppendLog(LogEntry log)
        {
            if (log == null)
                return;

            string operationType = log.OperationType.HasValue
                ? log.OperationType.Value.ToString()
                : "System";

            RTB_Logs.AppendText(
                "[" + log.Timestamp.ToString("g") + "] " +
                "[" + operationType + "] " +
                log.Message +
                Environment.NewLine
            );

            RTB_Logs.SelectionStart = RTB_Logs.TextLength;
            RTB_Logs.ScrollToCaret();
        }
        private void UpdateOperationRowProgress(Guid operationId, int progress)
        {
            progress = Math.Max(0, Math.Min(100, progress));

            foreach (DataGridViewRow row in DGV_Operations.Rows)
            {
                if (row.Tag is Guid id && id == operationId)
                {
                    row.Cells[4].Value = progress + "%";

                    if (row.Selected)
                        Operation_Progress_Bar.Value = progress;

                    break;
                }
            }
        }
        private void Btn_Cancel_Operation_Click(object sender, EventArgs e)
        {
            if (DGV_Operations.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select an operation first.",
                    "No Operation Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }
            DataGridViewRow selectedRow = DGV_Operations.SelectedRows[0];
            Guid operationId = (Guid)selectedRow.Tag;
            bool cancelled = operationManager.CancelOperation(operationId);
            if (!cancelled)
            {
                MessageBox.Show(
                    "This operation cannot be cancelled.",
                    "Cancellation Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            RefreshOperations();
        }

        private void DGV_Operations_SelectionChanged(object sender, EventArgs e)
        {
            UpdateSelectedOperationProgress();
        }

        private void Btn_Refresh_Logs_Click(object sender, EventArgs e)
        {
            RefreshLogs();
        }

        private void Btn_Clear_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
        "Are you sure you want to clear all activity logs?",
        "Clear Activity History",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            logManager.ClearLogs();

            RTB_Logs.Clear();
        }
    }
}
