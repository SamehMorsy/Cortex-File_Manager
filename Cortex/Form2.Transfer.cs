using Cortex.Searching;
using Cortex.Transfere;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Cortex
{
    // Member 2 part of Form_Main: Copy / Cut / Paste / Duplicate / Search with BackgroundWorker.
    // Kept in its own file so Ziad's Form2.cs and Form2.Designer.cs stay almost untouched.
    // The only change needed in Form2.cs: call InitTransferFeature(); right after InitializeComponent();
    public partial class Form_Main
    {
        private List<string> _clipPaths = new List<string>();
        private bool _clipIsCut;

        private BackgroundWorker _transferWorker;
        private BackgroundWorker _searchWorker;
        private Form_TransferProgress _progressForm;
        private TransferJob _currentJob;
        private bool _busy;
        private bool _transferInitialized;

        private const int MaxSearchResults = 5000;

        private void InitTransferFeature()
        {
            if (_transferInitialized)
                return;                       // calling it twice must not wire everything twice
            _transferInitialized = true;

            // -= first: if the same handler was also wired in the Designer, it still fires once.
            Btn_Copy.Click -= Btn_Copy_Click;
            Btn_Copy.Click += Btn_Copy_Click;
            Btn_Cut.Click -= Btn_Cut_Click;
            Btn_Cut.Click += Btn_Cut_Click;
            Btn_Paste.Click -= Btn_Paste_Click;
            Btn_Paste.Click += Btn_Paste_Click;
            Btn_Duplicate.Click -= Btn_Duplicate_Click;
            Btn_Duplicate.Click += Btn_Duplicate_Click;
            Btn_Search.Click -= Btn_Search_Click;
            Btn_Search.Click += Btn_Search_Click;
            Lvw_Content.KeyDown += Lvw_Content_TransferKeyDown;
            FormClosing += Form_Main_TransferClosing;

            _transferWorker = new BackgroundWorker();
            _transferWorker.WorkerReportsProgress = true;
            _transferWorker.WorkerSupportsCancellation = true;
            _transferWorker.DoWork += TransferWorker_DoWork;
            _transferWorker.ProgressChanged += Worker_ProgressChanged;
            _transferWorker.RunWorkerCompleted += TransferWorker_Completed;

            _searchWorker = new BackgroundWorker();
            _searchWorker.WorkerReportsProgress = true;
            _searchWorker.WorkerSupportsCancellation = true;
            _searchWorker.DoWork += SearchWorker_DoWork;
            _searchWorker.ProgressChanged += Worker_ProgressChanged;
            _searchWorker.RunWorkerCompleted += SearchWorker_Completed;
        }

        // Esc or F5 in the list: leave the search results and show the current folder again.
        private void Lvw_Content_TransferKeyDown(object sender, KeyEventArgs e)
        {
            if (!_busy && (e.KeyCode == Keys.Escape || e.KeyCode == Keys.F5))
            {
                RefreshCurrentFolder();
                e.Handled = true;
            }
        }

        // Closing the window while a copy or move runs would kill it half way.
        private void Form_Main_TransferClosing(object sender, FormClosingEventArgs e)
        {
            if (_busy)
            {
                MessageBox.Show("An operation is still running. Cancel it or wait until it finishes, then close the window.");
                e.Cancel = true;
            }
        }

        // ---- the two values the transfer code needs from the UI ----

        // Full paths of the selected rows. Hidden items have Tag == null and are skipped.
        private List<string> GetSelectedPaths()
        {
            var paths = new List<string>();
            foreach (ListViewItem item in Lvw_Content.SelectedItems)
            {
                if (item.Tag != null)
                    paths.Add(item.Tag.ToString());
            }
            return paths;
        }

        private string GetCurrentFolder()
        {
            return CurrentPath;
        }

        // The one place to call the team's OperationManager / logger (Member 4) once it exists.
        // Do not create a second log or counter here.
        private void LogOperation(string text)
        {
            Debug.WriteLine("[Transfer] " + text);
        }

        // ---- toolbar buttons ----

        private void Btn_Copy_Click(object sender, EventArgs e)
        {
            StoreClipboard(false);
        }

        private void Btn_Cut_Click(object sender, EventArgs e)
        {
            StoreClipboard(true);
        }

        private void StoreClipboard(bool isCut)
        {
            List<string> paths = GetSelectedPaths();
            if (paths.Count == 0)
            {
                MessageBox.Show("Select one or more items first.");
                return;
            }
            _clipPaths = paths;
            _clipIsCut = isCut;
            LogOperation((isCut ? "Cut " : "Copied ") + paths.Count + " item(s) to the clipboard.");
        }

        private void Btn_Paste_Click(object sender, EventArgs e)
        {
            if (_busy)
            {
                MessageBox.Show("Another operation is still running.");
                return;
            }
            if (_clipPaths.Count == 0)
            {
                MessageBox.Show("Nothing to paste. Use Copy or Cut first.");
                return;
            }
            string folder = GetCurrentFolder();
            if (string.IsNullOrEmpty(folder) || !Directory.Exists(folder))
            {
                MessageBox.Show("Open a folder first, then paste.");
                return;
            }

            var job = new TransferJob();
            job.Items = new List<string>(_clipPaths);
            job.DestFolder = folder;
            job.IsMove = _clipIsCut;
            StartTransfer(job, _clipIsCut ? "Moving..." : "Copying...");
        }

        private void Btn_Duplicate_Click(object sender, EventArgs e)
        {
            if (_busy)
            {
                MessageBox.Show("Another operation is still running.");
                return;
            }
            List<string> paths = GetSelectedPaths();
            if (paths.Count == 0)
            {
                MessageBox.Show("Select one or more items first.");
                return;
            }

            var job = new TransferJob();
            job.Items = paths;
            job.IsDuplicate = true;
            StartTransfer(job, "Duplicating...");
        }

        // ---- copy / move / duplicate worker ----

        private void StartTransfer(TransferJob job, string title)
        {
            _busy = true;
            _currentJob = job;
            LogOperation(title + " " + job.Items.Count + " item(s).");

            _progressForm = new Form_TransferProgress(title, false);
            _progressForm.CancelRequested += delegate { _transferWorker.CancelAsync(); };
            _progressForm.Show(this);

            _transferWorker.RunWorkerAsync(job);
        }

        // Runs on the worker thread: no controls are touched here.
        private void TransferWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            var worker = (BackgroundWorker)sender;
            var job = (TransferJob)e.Argument;
            e.Result = TransferRunner.Run(
                job,
                delegate { return worker.CancellationPending; },
                delegate (int percent, string text) { worker.ReportProgress(percent, text); });
        }

        private void Worker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            if (_progressForm != null && !_progressForm.IsDisposed)
                _progressForm.SetProgress(e.ProgressPercentage, e.UserState as string);
        }

        private void TransferWorker_Completed(object sender, RunWorkerCompletedEventArgs e)
        {
            CloseProgressForm();
            _busy = false;

            if (e.Error != null)
            {
                MessageBox.Show("The operation failed: " + e.Error.Message);
                RefreshCurrentFolder();
                return;
            }

            var result = (TransferResult)e.Result;

            // Cut: forget only items the runner reported as really moved (CompletedSources).
            // Failed, skipped, cancelled and not-yet-reached items stay on the clipboard so Paste can be retried.
            if (_currentJob != null && _currentJob.IsMove)
            {
                _clipPaths.RemoveAll(delegate (string p)
                {
                    foreach (string done in result.CompletedSources)
                    {
                        if (TransferRunner.SamePath(p, done))
                            return true;
                    }
                    return false;
                });
            }

            LogOperation("Finished: " + result.Succeeded + " ok, " + result.Failed + " failed, "
                + result.Skipped + " skipped" + (result.Cancelled ? ", cancelled." : "."));

            RefreshCurrentFolder();
            ShowTransferSummary(result);
        }

        private void ShowTransferSummary(TransferResult result)
        {
            var sb = new StringBuilder();
            if (result.Cancelled)
                sb.AppendLine("Cancelled. Items already finished were kept.");
            sb.AppendLine("Done: " + result.Succeeded + " of " + result.Total);
            if (result.Failed > 0)
                sb.AppendLine("Failed: " + result.Failed);
            if (result.Skipped > 0)
                sb.AppendLine("Skipped (already in this folder): " + result.Skipped);

            int shown = 0;
            foreach (string error in result.Errors)
            {
                if (shown == 5)
                {
                    sb.AppendLine("...and " + (result.Errors.Count - 5) + " more.");
                    break;
                }
                sb.AppendLine("- " + error);
                shown++;
            }

            bool problem = result.Failed > 0 || result.Cancelled || result.Skipped > 0 || result.Succeeded < result.Total;
            MessageBox.Show(sb.ToString(), "Transfer",
                MessageBoxButtons.OK, problem ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
        }

        // ---- search ----

        private void Btn_Search_Click(object sender, EventArgs e)
        {
            if (_busy)
            {
                MessageBox.Show("Another operation is still running.");
                return;
            }
            string folder = GetCurrentFolder();
            if (string.IsNullOrEmpty(folder) || !Directory.Exists(folder))
            {
                MessageBox.Show("Open a folder first, then search inside it.");
                return;
            }

            string keyword = Form_TextPrompt.Ask(this, "Search", "Search in " + folder + " (name or keyword, * and ? allowed). Esc in the list returns to the folder:");
            if (string.IsNullOrEmpty(keyword))
                return;

            _busy = true;
            LogOperation("Search \"" + keyword + "\" in " + folder);

            _progressForm = new Form_TransferProgress("Searching...", true);
            _progressForm.CancelRequested += delegate { _searchWorker.CancelAsync(); };
            _progressForm.Show(this);

            _searchWorker.RunWorkerAsync(new string[] { folder, keyword });
        }

        private void SearchWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            var worker = (BackgroundWorker)sender;
            var args = (string[])e.Argument;
            var clock = Stopwatch.StartNew();
            long lastReport = 0;

            e.Result = SearchOperations.Search(
                args[0], args[1], true, MaxSearchResults,
                delegate { return worker.CancellationPending; },
                delegate (string dir, int count)
                {
                    // At most ~5 status updates per second, so the UI queue never floods.
                    if (clock.ElapsedMilliseconds - lastReport >= 200)
                    {
                        lastReport = clock.ElapsedMilliseconds;
                        worker.ReportProgress(0, "Folders searched: " + count + "  " + dir);
                    }
                });
        }

        private void SearchWorker_Completed(object sender, RunWorkerCompletedEventArgs e)
        {
            CloseProgressForm();
            _busy = false;

            if (e.Error != null)
            {
                MessageBox.Show("Search failed: " + e.Error.Message);
                return;
            }

            var outcome = (SearchOutcome)e.Result;
            ShowSearchResults(outcome);

            string note = outcome.Items.Count + " match(es), " + outcome.FoldersVisited + " folder(s) searched.";
            if (outcome.Cancelled) note += " Search was cancelled, results are partial.";
            if (outcome.Truncated) note += " Stopped at " + MaxSearchResults + " results, use a more specific search.";
            if (outcome.Errors.Count > 0) note += " " + outcome.Errors.Count + " folder(s) could not be read.";
            LogOperation(note);

            if (outcome.Cancelled || outcome.Truncated || outcome.Errors.Count > 0 || outcome.Items.Count == 0)
                MessageBox.Show(note, "Search");
        }

        // Fills the same list the folder view uses, so double-click (open file / enter folder) and
        // Copy / Cut / Duplicate on the selected rows still work (each row's Tag is its full path).
        // CurrentPath stays the folder that was searched, so Paste goes there.
        // Esc or F5 returns to the folder view.
        private void ShowSearchResults(SearchOutcome outcome)
        {
            Txt_Search.Text = "Search results in " + CurrentPath + "   (Esc = back to the folder)";
            Lvw_Content.BeginUpdate();
            try
            {
                Lvw_Content.Items.Clear();
                foreach (var found in outcome.Items)
                {
                    var row = new ListViewItem(found.Name);
                    row.SubItems.Add(found.LastModified.ToString());
                    row.SubItems.Add(found.IsDirectory ? "File Folder" : Path.GetExtension(found.Name).ToUpper() + " File");
                    row.SubItems.Add(found.IsDirectory ? "" : Format_Size(found.SizeBytes));
                    row.SubItems.Add(found.DirectoryPath);   // last column shows where the match lives
                    row.Tag = found.FullPath;
                    Lvw_Content.Items.Add(row);
                }
            }
            finally
            {
                Lvw_Content.EndUpdate();
            }
        }

        // ---- helpers ----

        private void CloseProgressForm()
        {
            if (_progressForm != null)
            {
                _progressForm.Close();
                _progressForm.Dispose();
                _progressForm = null;
            }
        }

        private void RefreshCurrentFolder()
        {
            if (!string.IsNullOrEmpty(CurrentPath) && Directory.Exists(CurrentPath))
                Load_Directory(CurrentPath);
        }
    }
}
