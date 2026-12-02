
using Cortex.Concurrency;
using Cortex.Models;
using Cortex.Searching;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Cortex
{
    // Member 2 - Copy / Cut / Paste / Duplicate / Search integration.
    //
    // Updated by Member 3:
    // - Replaced the separate Transfer and Search BackgroundWorkers with the shared OperationManager.
    // - Each transfer item is now submitted as an independent operation.
    // - Search is submitted as one operation per search request.
    // - OperationManager handles BackgroundWorkers, progress, cancellation, and logging.
    // - The existing UI behavior and Search Results ListView are preserved.
    //
    // InitTransferFeature() must be called after InitializeComponent().

    public partial class Form_Main
    {
        private List<string> _clipPaths = new List<string>();
        private bool _clipIsCut;

        private bool _transferInitialized;

        private const int MaxSearchResults = 5000;

        // Tracks transfer operations so successful Cut operations
        // can be removed from the clipboard.
        private class TransferOperationInfo
        {
            public string SourcePath;
            public bool IsMove;
        }

        private Dictionary<Guid, TransferOperationInfo> _transferOperations
            = new Dictionary<Guid, TransferOperationInfo>();

        // Tracks Search operations separately from transfer operations.
        private HashSet<Guid> _searchOperations = new HashSet<Guid>();

        private void InitTransferFeature()
        {
            if (_transferInitialized)
                return;

            _transferInitialized = true;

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

            FormClosing -= Form_Main_TransferClosing;
            FormClosing += Form_Main_TransferClosing;

            // Member 3 integration:
            // Subscribe to the shared OperationManager instead of creating separate
            // BackgroundWorkers or progress forms for transfers and searches.
            operationManager.OperationUpdated += OperationManager_OperationUpdated;
        }

        // --------------------------------------------------
        // Keyboard shortcuts
        // --------------------------------------------------

        private void Lvw_Content_TransferKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.F5)
            {
                RefreshCurrentFolder();
                e.Handled = true;
            }
        }

        // --------------------------------------------------
        // Form closing
        // --------------------------------------------------

        private void Form_Main_TransferClosing(
            object sender,
            FormClosingEventArgs e)
        {
            if (operationManager != null &&
                operationManager.ActiveOperationCount > 0)
            {
                MessageBox.Show(
                    "An operation is still running. Wait until all operations finish before closing the window.");

                e.Cancel = true;
            }
        }

        // --------------------------------------------------
        // UI helpers
        // --------------------------------------------------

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

        private void LogOperation(string text)
        {
            System.Diagnostics.Debug.WriteLine("[Transfer] " + text);
        }

        private void RefreshCurrentFolder()
        {
            if (!string.IsNullOrEmpty(CurrentPath) &&
                Directory.Exists(CurrentPath))
            {
                Load_Directory(CurrentPath);
            }
        }

        // --------------------------------------------------
        // Copy / Cut
        // --------------------------------------------------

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

            LogOperation(
                (isCut ? "Cut " : "Copied ") +
                paths.Count + " item(s) to the clipboard.");
        }

        // --------------------------------------------------
        // Paste
        // --------------------------------------------------

        private void Btn_Paste_Click(object sender, EventArgs e)
        {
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

            int submitted = 0;
            int skipped = 0;

            // Each item gets its own independent Operation.
            List<string> paths = new List<string>(_clipPaths);

            foreach (string source in paths)
            {
                if (!File.Exists(source) && !Directory.Exists(source))
                    continue;

                // Moving an item into its current parent folder is skipped.
                if (_clipIsCut && IsSameFolder(source, folder))
                {
                    skipped++;
                    continue;
                }

                OperationType type;

                if (File.Exists(source))
                {
                    type = _clipIsCut
                        ? OperationType.MoveFile
                        : OperationType.CopyFile;
                }
                else
                {
                    type = _clipIsCut
                        ? OperationType.MoveDirectory
                        : OperationType.CopyDirectory;
                }

                string destination = Path.Combine(
                    folder,
                    Path.GetFileName(source));

                SubmitTransferOperation(
                    type,
                    source,
                    destination,
                    _clipIsCut);

                submitted++;
            }

            if (submitted == 0 && skipped == 0)
            {
                MessageBox.Show("The selected clipboard items no longer exist.");
                return;
            }

            if (skipped > 0)
            {
                MessageBox.Show(
                    skipped + " item(s) were skipped because they are already in this folder.");
            }

            LogOperation(
                "Submitted " + submitted + " transfer operation(s).");
        }

        // --------------------------------------------------
        // Duplicate
        // --------------------------------------------------

        private void Btn_Duplicate_Click(object sender, EventArgs e)
        {
            List<string> paths = GetSelectedPaths();

            if (paths.Count == 0)
            {
                MessageBox.Show("Select one or more items first.");
                return;
            }

            int submitted = 0;

            foreach (string source in paths)
            {
                bool isFile = File.Exists(source);
                bool isDirectory = Directory.Exists(source);

                if (!isFile && !isDirectory)
                    continue;

                string destination = GetUniqueDuplicatePath(source, isFile);

                OperationType type = isFile
                    ? OperationType.CopyFile
                    : OperationType.CopyDirectory;

                SubmitTransferOperation(
                    type,
                    source,
                    destination,
                    false);

                submitted++;
            }

            if (submitted == 0)
            {
                MessageBox.Show("The selected items no longer exist.");
                return;
            }

            LogOperation(
                "Submitted " + submitted + " duplicate operation(s).");
        }

        // --------------------------------------------------
        // Submit transfer operation
        // --------------------------------------------------

        private void SubmitTransferOperation(
            OperationType type,
            string source,
            string destination,
            bool isMove)
        {
            string operationName =
                (isMove ? "Move: " : "Copy: ") +
                Path.GetFileName(source);

            Guid operationId = operationManager.SubmitOperation(
                type,
                source,
                destination,
                name: operationName);

            _transferOperations[operationId] =
                new TransferOperationInfo
                {
                    SourcePath = source,
                    IsMove = isMove
                };
        }

        // --------------------------------------------------
        // Operation Manager updates
        // --------------------------------------------------

        private void OperationManager_OperationUpdated(
            object sender,
            OperationUpdatedEventArgs e)
        {
            OperationTask operation = e.Operation;

            if (operation == null)
                return;

            bool isFinished =
                operation.Status == OperationStatus.Completed ||
                operation.Status == OperationStatus.Failed ||
                operation.Status == OperationStatus.Cancelled;

            if (!isFinished)
                return;

            // Handle transfer operations.
            if (_transferOperations.ContainsKey(operation.Id))
            {
                TransferOperationInfo info =
                    _transferOperations[operation.Id];

                if (info.IsMove &&
                    operation.Status == OperationStatus.Completed &&
                    operation.Result != null &&
                    operation.Result.Success &&
                    !operation.Result.Skipped)
                {
                    // Remove only the item that was actually moved.
                    _clipPaths.RemoveAll(
                        delegate (string path)
                        {
                            return SamePath(path, info.SourcePath);
                        });

                    if (_clipPaths.Count == 0)
                        _clipIsCut = false;
                }

                _transferOperations.Remove(operation.Id);

                RefreshCurrentFolder();
            }

            // Handle Search operations.
            if (_searchOperations.Contains(operation.Id))
            {
                _searchOperations.Remove(operation.Id);

                OperationResult result = operation.Result;

                if (result == null)
                    return;

                var outcome = new SearchOutcome
                {
                    Items = result.SearchResults,
                    Errors = result.Errors,
                    Cancelled = result.WasCancelled,
                    Truncated = result.Truncated,
                    FoldersVisited = result.FoldersVisited
                };

                ShowSearchResults(outcome);

                string note = result.Message;

                if (operation.Status == OperationStatus.Failed)
                {
                    note = "Search failed: " + result.ErrorMessage;
                }

                LogOperation(note);

                if (operation.Status == OperationStatus.Failed ||
                    outcome.Cancelled ||
                    outcome.Truncated ||
                    outcome.Errors.Count > 0 ||
                    outcome.Items.Count == 0)
                {
                    MessageBox.Show(note, "Search");
                }
            }
        }

        // --------------------------------------------------
        // Search
        // --------------------------------------------------

        private void Btn_Search_Click(object sender, EventArgs e)
        {
            string folder = GetCurrentFolder();

            if (string.IsNullOrEmpty(folder) || !Directory.Exists(folder))
            {
                MessageBox.Show("Open a folder first, then search inside it.");
                return;
            }

            string keyword = Form_TextPrompt.Ask(
                this,
                "Search",
                "Search in " + folder +
                " (name or keyword, * and ? allowed). Esc in the list returns to the folder:");

            if (string.IsNullOrEmpty(keyword))
                return;

            Guid operationId = operationManager.SubmitOperation(
                OperationType.SearchFiles,
                folder,
                searchPattern: keyword,
                name: "Search: " + keyword);

            _searchOperations.Add(operationId);

            LogOperation(
                "Submitted search operation: " + keyword);
        }

        // --------------------------------------------------
        // Search results
        // --------------------------------------------------

        private void ShowSearchResults(SearchOutcome outcome)
        {
            Txt_Search.Text =
                "Search results in " + CurrentPath +
                "   (Esc = back to the folder)";

            Lvw_Content.BeginUpdate();

            try
            {
                Lvw_Content.Items.Clear();

                foreach (SearchResultItem found in outcome.Items)
                {
                    var row = new ListViewItem(found.Name);

                    row.SubItems.Add(found.LastModified.ToString());

                    row.SubItems.Add(
                        found.IsDirectory
                            ? "File Folder"
                            : Path.GetExtension(found.Name).ToUpper() + " File");

                    row.SubItems.Add(
                        found.IsDirectory
                            ? ""
                            : Format_Size(found.SizeBytes));

                    row.SubItems.Add(found.DirectoryPath);

                    row.Tag = found.FullPath;

                    Lvw_Content.Items.Add(row);
                }
            }
            finally
            {
                Lvw_Content.EndUpdate();
            }
        }

        // --------------------------------------------------
        // Path helpers
        // --------------------------------------------------

        private bool IsSameFolder(string source, string destinationFolder)
        {
            string sourceParent = Path.GetDirectoryName(
                Path.GetFullPath(source));

            string destination = Path.GetFullPath(destinationFolder);

            return string.Equals(
                sourceParent,
                destination,
                StringComparison.OrdinalIgnoreCase);
        }

        private bool SamePath(string first, string second)
        {
            try
            {
                return string.Equals(
                    Path.GetFullPath(first).TrimEnd('\\'),
                    Path.GetFullPath(second).TrimEnd('\\'),
                    StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        private string GetUniqueDuplicatePath(string source, bool isFile)
        {
            string parent = Path.GetDirectoryName(source);
            string name = Path.GetFileNameWithoutExtension(source);
            string extension = isFile
                ? Path.GetExtension(source)
                : "";

            string candidate = Path.Combine(
                parent,
                name + " - Copy" + extension);

            int counter = 2;

            while (File.Exists(candidate) || Directory.Exists(candidate))
            {
                candidate = Path.Combine(
                    parent,
                    name + " - Copy (" + counter + ")" + extension);

                counter++;
            }

            return candidate;
        }
    }
}
