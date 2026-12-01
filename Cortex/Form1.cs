using Cortex.Models;
using Cortex.Transfere;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cortex
{
    public partial class Form1 : Form
    {
        private BackgroundWorker worker;
        private string[] filesToCopy;
        private string destFolder;

        public Form1()
        {
            InitializeComponent();
        }

        private void SetupWorker()
        {
            worker = new BackgroundWorker();
            worker.WorkerReportsProgress = true;
            worker.WorkerSupportsCancellation = true;
            worker.DoWork += Worker_DoWork;
            worker.ProgressChanged += Worker_ProgressChanged;
            worker.RunWorkerCompleted += Worker_Completed;
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (worker == null) SetupWorker();
            if (worker.IsBusy) return;

            // TEMP test values: replace with your real UI input
            filesToCopy = Directory.GetFiles(@"C:\test\Stardew Valley");
            destFolder = @"C:\test\out";

            progressBar1.Value = 0;
            lblStatus.Text = "Starting...";
            worker.RunWorkerAsync();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (worker != null && worker.IsBusy) worker.CancelAsync();
        }

        private void Worker_DoWork(object sender, DoWorkEventArgs e)
        {
            int failed = 0;
            for (int i = 0; i < filesToCopy.Length; i++)
            {
                if (worker.CancellationPending) { e.Cancel = true; return; }

                string dest = Path.Combine(destFolder, Path.GetFileName(filesToCopy[i]));
                bool ok = TransferOperations.CopyFolder(filesToCopy[i], dest, DuplicateAction.Rename, out string err);
                if (!ok || !string.IsNullOrEmpty(err)) failed++;

                worker.ReportProgress((i + 1) * 100 / filesToCopy.Length, Path.GetFileName(filesToCopy[i]));
            }
            e.Result = failed;
        }

        private void Worker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            progressBar1.Value = e.ProgressPercentage;
            lblStatus.Text = "Copying " + e.UserState;
        }

        private void Worker_Completed(object sender, RunWorkerCompletedEventArgs e)
        {
            if (e.Cancelled) lblStatus.Text = "Cancelled";
            else if (e.Error != null) lblStatus.Text = "Error: " + e.Error.Message;
            else
            {
                int failed = (int)e.Result;
                lblStatus.Text = failed == 0 ? "Done" : "Done with " + failed + " failed file(s)";
            }
        }

        private void Form1_Load(object sender, EventArgs e) { }


    }
}