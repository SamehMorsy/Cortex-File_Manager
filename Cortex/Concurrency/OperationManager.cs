using Cortex.Models;
using Cortex.Searching;
using Cortex.Transfere;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;

namespace Cortex.Concurrency
{
    public class OperationManager
    {
        private readonly Dictionary<Guid, OperationTask> operations =
            new Dictionary<Guid, OperationTask>();

        private readonly Dictionary<Guid, BackgroundWorker> workers =
            new Dictionary<Guid, BackgroundWorker>();

        private readonly LogManager logManager;
        private readonly SynchronizationContext uiContext;

        // Protects both dictionaries, the operation state, and the active counter.
        private readonly object lockObject = new object();

        private int activeOperationCount;

        public event EventHandler<OperationUpdatedEventArgs> OperationUpdated;
        public event EventHandler<ProgressUpdatedEventArgs> ProgressUpdated;

        // Create this manager on the WinForms UI thread.
        public OperationManager(LogManager logManager = null)
        {
            this.logManager = logManager ?? new LogManager();
            uiContext = SynchronizationContext.Current;
        }

        // Includes operations in Pending and Running states only.
        public int ActiveOperationCount
        {
            get
            {
                lock (lockObject)
                {
                    return activeOperationCount;
                }
            }
        }

        public Guid SubmitOperation(
            OperationType type,
            string sourcePath,
            string destinationPath = null,
            bool supportsCancellation = true,
            string writeContent = null,
            string searchPattern = null,
            string name = null)
        {
            if (sourcePath == null)
                throw new ArgumentNullException(nameof(sourcePath));

            Guid operationId = Guid.NewGuid();

            OperationTask operation = new OperationTask
            {
                Id = operationId,
                Type = type,
                Name = string.IsNullOrWhiteSpace(name) ? type.ToString() : name,
                SourcePath = sourcePath,
                DestinationPath = destinationPath,
                WriteContent = writeContent,
                SearchPattern = searchPattern,
                Status = OperationStatus.Pending,
                ProgressPercentage = 0,
                SupportsCancellation = supportsCancellation
            };

            BackgroundWorker worker = new BackgroundWorker
            {
                WorkerReportsProgress = true,
                WorkerSupportsCancellation = supportsCancellation
            };

            worker.DoWork += Worker_DoWork;
            worker.ProgressChanged += Worker_ProgressChanged;
            worker.RunWorkerCompleted += Worker_RunWorkerCompleted;

            lock (lockObject)
            {
                operations.Add(operationId, operation);
                workers.Add(operationId, worker);
                activeOperationCount++;
            }

            logManager.AddLog("Operation submitted.", operation);
            OnOperationUpdated(operation);

            worker.RunWorkerAsync(operation);

            return operationId;
        }

        // Supports cancellation while an operation is Pending or Running.
        public bool CancelOperation(Guid operationId)
        {
            OperationTask operation;
            BackgroundWorker worker;

            lock (lockObject)
            {
                if (!operations.TryGetValue(operationId, out operation) ||
                    !workers.TryGetValue(operationId, out worker))
                {
                    return false;
                }

                bool canBeCancelled =
                    operation.Status == OperationStatus.Pending ||
                    operation.Status == OperationStatus.Running;

                if (!operation.SupportsCancellation || !canBeCancelled)
                {
                    return false;
                }

                // This also remembers a request made before DoWork starts.
                operation.CancelRequested = true;
                worker.CancelAsync();
            }

            logManager.AddLog("Cancellation requested.", operation);

            return true;
        }

        // The list and every item in it are independent snapshots.
        public List<OperationTask> GetAllOperations()
        {
            lock (lockObject)
            {
                List<OperationTask> snapshots = new List<OperationTask>();

                foreach (OperationTask operation in operations.Values)
                {
                    snapshots.Add(operation.Clone());
                }

                return snapshots;
            }
        }

        // Runs on a background thread.
        private void Worker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            OperationTask operation = e.Argument as OperationTask;

            if (worker == null || operation == null)
                return;

            lock (lockObject)
            {
                if (operation.CancelRequested || worker.CancellationPending)
                {
                    e.Cancel = true;
                    return;
                }

                operation.Status = OperationStatus.Running;
                operation.StartTime = DateTime.Now;
            }

            logManager.AddLog("Operation started.", operation);
            OnOperationUpdated(operation);

            worker.ReportProgress(0, "Operation started.");

            OperationContext context = new OperationContext(
                operation,
                () => IsCancellationRequested(operation, worker),
                (percentage, message) => worker.ReportProgress(
                    Math.Max(0, Math.Min(100, percentage)), message));

            try
            {
                e.Result = ExecuteOperation(context);
            }
            catch (OperationCanceledException)
            {
                e.Cancel = true;
            }
            catch (Exception ex)
            {
                e.Result = new OperationResult
                {
                    Success = false,
                    Message = "Operation failed.",
                    ErrorMessage = ex.GetType().Name + ": " + ex.Message
                };
            }
        }

        private bool IsCancellationRequested(
            OperationTask operation,
            BackgroundWorker worker)
        {
            lock (lockObject)
            {
                return operation.CancelRequested || worker.CancellationPending;
            }
        }

        // BackgroundWorker sends this event to the thread that started it.
        private void Worker_ProgressChanged(
            object sender,
            ProgressChangedEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;

            if (worker == null)
                return;

            OperationTask operation = GetOperationByWorker(worker);

            if (operation == null)
                return;

            lock (lockObject)
            {
                operation.ProgressPercentage = e.ProgressPercentage;
            }

            string progressMessage =
                e.UserState != null ? e.UserState.ToString() : string.Empty;

            logManager.AddLog(
                "Progress: " + e.ProgressPercentage + "% - " + progressMessage,
                operation);

            OnProgressUpdated(operation.Id, new OperationProgress
            {
                Percentage = e.ProgressPercentage,
                StatusMessage = progressMessage
            });
        }

        // BackgroundWorker sends this event to the thread that started it.
        private void Worker_RunWorkerCompleted(
            object sender,
            RunWorkerCompletedEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;

            if (worker == null)
                return;

            OperationTask operation = GetOperationByWorker(worker);

            if (operation == null)
            {
                worker.Dispose();
                return;
            }

            string logMessage;

            lock (lockObject)
            {
                if (e.Cancelled)
                {
                    operation.Status = OperationStatus.Cancelled;

                    operation.Result = new OperationResult
                    {
                        Success = false,
                        WasCancelled = true,
                        Message = "Operation was cancelled."
                    };

                    logMessage = "Operation cancelled.";
                }
                else if (e.Error != null)
                {
                    operation.Status = OperationStatus.Failed;

                    operation.Result = new OperationResult
                    {
                        Success = false,
                        Message = "Operation failed.",
                        ErrorMessage = e.Error.GetType().Name + ": " + e.Error.Message
                    };

                    logMessage = "Operation failed: " +
                                 operation.Result.ErrorMessage;
                }
                else
                {
                    operation.Result = e.Result as OperationResult ??
                        new OperationResult
                        {
                            Success = false,
                            Message = "Operation failed.",
                            ErrorMessage = "No operation result was returned."
                        };

                    if (operation.Result.WasCancelled)
                    {
                        operation.Status = OperationStatus.Cancelled;
                        logMessage = "Operation cancelled; partial results preserved.";
                    }
                    else
                    {
                        operation.Status = operation.Result.Success
                            ? OperationStatus.Completed
                            : OperationStatus.Failed;

                        if (operation.Status == OperationStatus.Completed)
                        {
                            operation.ProgressPercentage = 100;
                            logMessage = "Operation completed successfully.";
                        }
                        else
                        {
                            logMessage = "Operation failed: " +
                                         operation.Result.ErrorMessage;
                        }
                    }
                }

                operation.CompletionTime = DateTime.Now;

                if (activeOperationCount > 0)
                    activeOperationCount--;

                workers.Remove(operation.Id);
            }

            worker.Dispose();

            logManager.AddLog(logMessage, operation);
            OnOperationUpdated(operation);
        }

        // Backend members plug their real file-system code in these clearly marked cases.
        // Added
        private static OperationResult ExecuteOperation(OperationContext context)
        {
            context.ThrowIfCancelled();

            switch (context.Operation.Type)
            {
                case OperationType.CopyFile:
                case OperationType.MoveFile:
                case OperationType.CopyDirectory:
                case OperationType.MoveDirectory:
                    return ExecuteTransfer(context);

                case OperationType.SearchFiles:
                    return ExecuteSearch(context);

                case OperationType.CreateFile:
                    return ExecuteCreateFile(context);

                case OperationType.CreateDirectory:
                    return ExecuteCreateDirectory(context);

                case OperationType.DeleteFile:
                    return ExecuteDeleteFile(context);

                case OperationType.DeleteDirectory:
                    return ExecuteDeleteDirectory(context);

                case OperationType.ReadFile:
                    return ExecuteReadFile(context);

                case OperationType.WriteFile:
                    return ExecuteWriteFile(context);

                case OperationType.RenameFile:
                case OperationType.RenameDirectory:
                    throw new NotSupportedException(
                        "Rename operation is not implemented yet.");

                default:
                    throw new NotSupportedException(
                        "Unsupported operation type.");
            }
        }
        // Added Execute methods

        private static OperationResult ExecuteCreateFile(OperationContext context)
        {
            string path = context.Operation.SourcePath;

            context.ThrowIfCancelled();

            if (string.IsNullOrWhiteSpace(path))
                return FailedResult("File path is missing.");

            string fullPath = Path.GetFullPath(path);
            string parent = Path.GetDirectoryName(fullPath);

            if (string.IsNullOrEmpty(parent) || !Directory.Exists(parent))
                return FailedResult("Parent folder does not exist.");

            if (File.Exists(fullPath) || Directory.Exists(fullPath))
                return FailedResult("An item with the same name already exists.");

            context.ReportProgress(20, "Creating file...");

            context.ThrowIfCancelled();

            using (File.Create(fullPath))
            {
            }

            context.ReportProgress(100, "File created successfully.");

            return new OperationResult
            {
                Success = true,
                Message = "File created successfully."
            };
        }

        private static OperationResult ExecuteCreateDirectory(OperationContext context)
        {
            string path = context.Operation.SourcePath;

            context.ThrowIfCancelled();

            if (string.IsNullOrWhiteSpace(path))
                return FailedResult("Folder path is missing.");

            string fullPath = Path.GetFullPath(path);
            string parent = Path.GetDirectoryName(fullPath);

            if (string.IsNullOrEmpty(parent) || !Directory.Exists(parent))
                return FailedResult("Parent folder does not exist.");

            if (Directory.Exists(fullPath) || File.Exists(fullPath))
                return FailedResult("An item with the same name already exists.");

            context.ReportProgress(20, "Creating folder...");

            context.ThrowIfCancelled();

            Directory.CreateDirectory(fullPath);

            context.ReportProgress(100, "Folder created successfully.");

            return new OperationResult
            {
                Success = true,
                Message = "Folder created successfully."
            };
        }

        private static OperationResult ExecuteDeleteFile(OperationContext context)
        {
            string path = context.Operation.SourcePath;

            context.ThrowIfCancelled();

            if (string.IsNullOrWhiteSpace(path))
                return FailedResult("File path is missing.");

            string fullPath = Path.GetFullPath(path);

            if (!File.Exists(fullPath))
                return FailedResult("File does not exist.");

            if (IsProtectedWindowsPath(fullPath))
                return FailedResult("Cannot delete files inside Windows system folders.");

            context.ReportProgress(20, "Deleting file...");

            context.ThrowIfCancelled();

            File.Delete(fullPath);

            context.ReportProgress(100, "File deleted successfully.");

            return new OperationResult
            {
                Success = true,
                Message = "File deleted successfully."
            };
        }

        private static OperationResult ExecuteDeleteDirectory(OperationContext context)
        {
            string path = context.Operation.SourcePath;

            context.ThrowIfCancelled();

            if (string.IsNullOrWhiteSpace(path))
                return FailedResult("Folder path is missing.");

            string fullPath = Path.GetFullPath(path);

            if (!Directory.Exists(fullPath))
                return FailedResult("Folder does not exist.");

            if (Path.GetDirectoryName(fullPath) == null)
                return FailedResult("Cannot delete a drive root.");

            if (IsProtectedWindowsPath(fullPath))
                return FailedResult("Cannot delete Windows system folders.");

            if (Directory.GetFileSystemEntries(fullPath).Length > 0)
                return FailedResult("Folder is not empty.");

            context.ReportProgress(20, "Deleting folder...");

            context.ThrowIfCancelled();

            Directory.Delete(fullPath, false);

            context.ReportProgress(100, "Folder deleted successfully.");

            return new OperationResult
            {
                Success = true,
                Message = "Folder deleted successfully."
            };
        }

        private static OperationResult ExecuteReadFile(OperationContext context)
        {
            string path = context.Operation.SourcePath;

            context.ThrowIfCancelled();

            if (string.IsNullOrWhiteSpace(path))
                return FailedResult("File path is missing.");

            if (!File.Exists(path))
                return FailedResult("File does not exist.");

            const long maxFileSize = 10 * 1024 * 1024;

            FileInfo info = new FileInfo(path);

            if (info.Length > maxFileSize)
                return FailedResult("File is too large to read. Maximum size is 10 MB.");

            StringBuilder content = new StringBuilder();

            using (FileStream stream = new FileStream(
                path, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (StreamReader reader = new StreamReader(stream, Encoding.UTF8, true))
            {
                char[] buffer = new char[4096];
                int charsRead;
                int lastProgress = -1;

                while ((charsRead = reader.Read(buffer, 0, buffer.Length)) > 0)
                {
                    context.ThrowIfCancelled();

                    content.Append(buffer, 0, charsRead);

                    int progress = stream.Length == 0
                        ? 100
                        : (int)(stream.Position * 100 / stream.Length);

                    if (progress > lastProgress)
                    {
                        lastProgress = progress;
                        context.ReportProgress(progress, "Reading file...");
                    }
                }
            }

            context.ThrowIfCancelled();

            return new OperationResult
            {
                Success = true,
                Content = content.ToString(),
                Message = "File read successfully."
            };
        }
        private static OperationResult ExecuteWriteFile(OperationContext context)
        {
            string path = context.Operation.SourcePath;
            string content = context.Operation.WriteContent ?? string.Empty;

            context.ThrowIfCancelled();

            if (string.IsNullOrWhiteSpace(path))
                return FailedResult("File path is missing.");

            string fullPath = Path.GetFullPath(path);
            string parent = Path.GetDirectoryName(fullPath);

            if (string.IsNullOrEmpty(parent) || !Directory.Exists(parent))
                return FailedResult("Parent folder does not exist.");

            if (Directory.Exists(fullPath))
                return FailedResult("A folder with the same name already exists.");

            context.ReportProgress(10, "Preparing to append content...");

            context.ThrowIfCancelled();

            File.AppendAllText(fullPath, content, Encoding.UTF8);

            context.ReportProgress(100, "Content appended successfully.");

            return new OperationResult
            {
                Success = true,
                Message = "Content appended successfully."
            };
        }
        private static bool IsProtectedWindowsPath(string path)
        {
            string fullPath = Path.GetFullPath(path)
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

            string windowsPath = Environment.GetFolderPath(
                Environment.SpecialFolder.Windows)
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

            return fullPath.Equals(
                       windowsPath,
                       StringComparison.OrdinalIgnoreCase)
                   ||
                   fullPath.StartsWith(
                       windowsPath + Path.DirectorySeparatorChar,
                       StringComparison.OrdinalIgnoreCase);
        }
        // Added Execute Transfer
        private static OperationResult ExecuteTransfer(OperationContext context)
        {
            OperationTask operation = context.Operation;

            string source = operation.SourcePath;
            string destination = operation.DestinationPath;

            context.ThrowIfCancelled();

            if (string.IsNullOrWhiteSpace(source) ||
                string.IsNullOrWhiteSpace(destination))
                return FailedResult("Source or destination path is missing.");

            bool isFile = File.Exists(source);
            bool isDirectory = Directory.Exists(source);

            if (!isFile && !isDirectory)
                return FailedResult("Source item does not exist.");

            string fullSource = Path.GetFullPath(source);
            string fullDestination = Path.GetFullPath(destination);

            string root = Path.GetPathRoot(fullSource);

            if (string.Equals(
                fullSource.TrimEnd('\\'),
                root.TrimEnd('\\'),
                StringComparison.OrdinalIgnoreCase))
                return FailedResult("Drive roots cannot be copied or moved.");

            if (isDirectory && IsReparsePoint(fullSource))
                return FailedResult("Links and junctions are not supported.");

            bool isMove =
                operation.Type == OperationType.MoveFile ||
                operation.Type == OperationType.MoveDirectory;

            if (isMove &&
                string.Equals(
                    Path.GetDirectoryName(fullSource),
                    Path.GetDirectoryName(fullDestination),
                    StringComparison.OrdinalIgnoreCase))
            {
                return new OperationResult
                {
                    Success = true,
                    Skipped = true,
                    Message = "Item is already in the destination folder."
                };
            }

            if (isDirectory && IsSameOrInside(fullDestination, fullSource))
                return FailedResult("A folder cannot be copied or moved into itself.");

            context.ReportProgress(5, "Preparing transfer...");

            string error;
            bool success;

            if (isFile)
            {
                string destinationFolder = Path.GetDirectoryName(fullDestination);

                if (string.IsNullOrEmpty(destinationFolder))
                    return FailedResult("Invalid destination path.");

                Directory.CreateDirectory(destinationFolder);

                context.ThrowIfCancelled();

                success = isMove
                    ? TransferOperations.MoveFile(
                        fullSource, fullDestination,
                        DuplicateAction.Rename, out error)
                    : TransferOperations.CopyFile(
                        fullSource, fullDestination,
                        DuplicateAction.Rename, out error);
            }
            else
            {
                fullDestination = GetAvailableFolderPath(fullDestination);

                context.ThrowIfCancelled();

                success = isMove
                    ? TransferOperations.MoveFolder(
                        fullSource, fullDestination,
                        DuplicateAction.Rename, out error)
                    : TransferOperations.CopyFolder(
                        fullSource, fullDestination,
                        DuplicateAction.Rename, out error);
            }

            context.ReportProgress(
                success ? 100 : 95,
                success ? "Transfer completed." : "Transfer failed.");

            return new OperationResult
            {
                Success = success,
                Message = success ? "Transfer completed successfully." : "Transfer failed.",
                ErrorMessage = success ? null : error
            };
        }
        // Added Execute Search
        private static OperationResult ExecuteSearch(OperationContext context)
        {
            OperationTask operation = context.Operation;

            SearchOutcome outcome = SearchOperations.Search(
                operation.SourcePath,
                operation.SearchPattern,
                true,
                5000,
                () => context.IsCancelled,
                (folder, count) =>
                {
                    context.ReportProgress(
                        0,
                        "Folders searched: " + count + " | " + folder);
                });

            OperationResult result = new OperationResult
            {
                Success = !outcome.Cancelled,
                WasCancelled = outcome.Cancelled,
                Truncated = outcome.Truncated,
                FoldersVisited = outcome.FoldersVisited,
                SearchResults = outcome.Items,
                Errors = outcome.Errors,
                FoundPaths = outcome.Items.ConvertAll(item => item.FullPath),
                Message = outcome.Items.Count + " match(es), " +
                          outcome.FoldersVisited + " folder(s) searched."
            };

            if (outcome.Cancelled)
                result.Message += " Search cancelled; partial results are available.";

            if (outcome.Truncated)
                result.Message += " Maximum result limit reached.";

            if (outcome.Errors.Count > 0)
                result.Message += " Some folders could not be read.";

            return result;
        }
        // Added Helper Methods
        private static OperationResult FailedResult(string message)
        {
            return new OperationResult
            {
                Success = false,
                Message = message,
                ErrorMessage = message
            };
        }

        private static bool IsReparsePoint(string path)
        {
            try
            {
                return (File.GetAttributes(path) & FileAttributes.ReparsePoint)
                    == FileAttributes.ReparsePoint;
            }
            catch (IOException)
            {
                return true;
            }
            catch (UnauthorizedAccessException)
            {
                return true;
            }
        }

        private static bool IsSameOrInside(string child, string parent)
        {
            string fullChild = Path.GetFullPath(child)
                .TrimEnd(Path.DirectorySeparatorChar);

            string fullParent = Path.GetFullPath(parent)
                .TrimEnd(Path.DirectorySeparatorChar);

            return fullChild.Equals(
                       fullParent, StringComparison.OrdinalIgnoreCase)
                   ||
                   fullChild.StartsWith(
                       fullParent + Path.DirectorySeparatorChar,
                       StringComparison.OrdinalIgnoreCase);
        }

        private static string GetAvailableFolderPath(string path)
        {
            if (!Directory.Exists(path) && !File.Exists(path))
                return path;

            string parent = Path.GetDirectoryName(path);
            string name = Path.GetFileName(path);

            string candidate = Path.Combine(parent, name + " - Copy");
            int counter = 2;

            while (Directory.Exists(candidate) || File.Exists(candidate))
            {
                candidate = Path.Combine(
                    parent,
                    name + " - Copy (" + counter + ")");

                counter++;
            }

            return candidate;
        }
        // Simulate Work Deleted

        private OperationTask GetOperationByWorker(BackgroundWorker worker)
        {
            lock (lockObject)
            {
                foreach (KeyValuePair<Guid, BackgroundWorker> item in workers)
                {
                    if (item.Value == worker)
                    {
                        OperationTask operation;

                        if (operations.TryGetValue(item.Key, out operation))
                        {
                            return operation;
                        }
                    }
                }
            }

            return null;
        }

        private void OnOperationUpdated(OperationTask operation)
        {
            OperationTask snapshot;

            lock (lockObject)
            {
                snapshot = operation.Clone();
            }

            DispatchSafely(
                OperationUpdated,
                new OperationUpdatedEventArgs(snapshot));
        }

        private void OnProgressUpdated(
            Guid operationId,
            OperationProgress progress)
        {
            OperationProgress snapshot = new OperationProgress
            {
                Percentage = progress.Percentage,
                StatusMessage = progress.StatusMessage
            };

            DispatchSafely(
                ProgressUpdated,
                new ProgressUpdatedEventArgs(operationId, snapshot));
        }

        // This method never touches WinForms controls.
        private void DispatchSafely<T>(
            EventHandler<T> handler,
            T args) where T : EventArgs
        {
            EventHandler<T> handlers = handler;

            if (handlers == null)
                return;

            Action raiseAll = delegate
            {
                foreach (Delegate subscriber in handlers.GetInvocationList())
                {
                    try
                    {
                        ((EventHandler<T>)subscriber)(this, args);
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine(
                            "Event subscriber failed: " + ex.Message);
                    }
                }
            };

            if (uiContext != null &&
                SynchronizationContext.Current != uiContext)
            {
                uiContext.Post(delegate
                {
                    raiseAll();
                }, null);
            }
            else
            {
                raiseAll();
            }
        }
    }
}
