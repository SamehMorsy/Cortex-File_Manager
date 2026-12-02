using Cortex.Models;
using System;
using System.Collections.Generic;

namespace Cortex.Concurrency
{
    public enum OperationType
    {
        CreateFile,
        DeleteFile,
        RenameFile,
        CreateDirectory,
        DeleteDirectory,
        RenameDirectory,
        ReadFile,
        WriteFile,
        CopyFile,
        MoveFile,
        CopyDirectory,
        MoveDirectory,
        SearchFiles
    }

    public enum OperationStatus
    {
        Pending,
        Running,
        Completed,
        Failed,
        Cancelled
    }

    public class OperationResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string ErrorMessage { get; set; }
        public string Content { get; set; }

        public List<string> FoundPaths { get; set; } = new List<string>();
        // Add any additional properties or methods as needed for operation results.
        public bool WasCancelled { get; set; }
        public bool Skipped { get; set; }
        public bool Truncated { get; set; }
        public int FoldersVisited { get; set; }

        public List<string> Errors { get; set; } = new List<string>();

        public List<SearchResultItem> SearchResults { get; set; }
            = new List<SearchResultItem>();
    }

    public class OperationProgress
    {
        public int Percentage { get; set; }
        public string StatusMessage { get; set; } = string.Empty;
    }

    public class OperationTask
    {
        public Guid Id { get; set; }
        public OperationType Type { get; set; }
        public string Name { get; set; } = string.Empty;
        public string SourcePath { get; set; } = string.Empty;
        public string DestinationPath { get; set; }
        public string WriteContent { get; set; }
        public string SearchPattern { get; set; }
        public OperationStatus Status { get; set; }
        public int ProgressPercentage { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime? CompletionTime { get; set; }

        public OperationResult Result { get; set; } = new OperationResult();

        public bool SupportsCancellation { get; set; }
        public bool CancelRequested { get; set; }

        // Call while holding OperationManager's lock when copying a live operation.
        public OperationTask Clone()
        {
            return new OperationTask
            {
                Id = Id,
                Type = Type,
                Name = Name,
                SourcePath = SourcePath,
                DestinationPath = DestinationPath,
                WriteContent = WriteContent,
                SearchPattern = SearchPattern,
                Status = Status,
                ProgressPercentage = ProgressPercentage,
                StartTime = StartTime,
                CompletionTime = CompletionTime,
                SupportsCancellation = SupportsCancellation,
                CancelRequested = CancelRequested,
                // Added deep copy for Result to avoid shared references
                Result = new OperationResult
                {
                    Success = Result.Success,
                    Message = Result.Message,
                    ErrorMessage = Result.ErrorMessage,
                    Content = Result.Content,

                    WasCancelled = Result.WasCancelled,
                    Skipped = Result.Skipped,
                    Truncated = Result.Truncated,
                    FoldersVisited = Result.FoldersVisited,

                    FoundPaths = new List<string>(Result.FoundPaths),
                    Errors = new List<string>(Result.Errors),

                    SearchResults = Result.SearchResults.ConvertAll(item =>
                        new SearchResultItem
                        {
                            Name = item.Name,
                            FullPath = item.FullPath,
                            DirectoryPath = item.DirectoryPath,
                            IsDirectory = item.IsDirectory,
                            SizeBytes = item.SizeBytes,
                            LastModified = item.LastModified
                        })
                }
            };
        }
    }

    public class OperationContext
    {
        private readonly Func<bool> isCancelled;
        private readonly Action<int, string> reportProgress;

        public OperationTask Operation { get; }

        public OperationResult Result { get; } = new OperationResult
        {
            Success = true,
            Message = "Operation completed successfully."
        };

        public OperationContext(
            OperationTask operation,
            Func<bool> isCancelled,
            Action<int, string> reportProgress)
        {
            if (operation == null)
                throw new ArgumentNullException(nameof(operation));

            if (isCancelled == null)
                throw new ArgumentNullException(nameof(isCancelled));

            if (reportProgress == null)
                throw new ArgumentNullException(nameof(reportProgress));

            Operation = operation;
            this.isCancelled = isCancelled;
            this.reportProgress = reportProgress;
        }

        public bool IsCancelled
        {
            get { return isCancelled(); }
        }

        public void ReportProgress(int percentage, string message)
        {
            reportProgress(percentage, message);
        }

        // Call before delete, overwrite, or another point of no return.
        public void ThrowIfCancelled()
        {
            if (isCancelled())
            {
                throw new OperationCanceledException();
            }
        }
    }

    public class OperationUpdatedEventArgs : EventArgs
    {
        public OperationTask Operation { get; }

        public OperationUpdatedEventArgs(OperationTask operation)
        {
            if (operation == null)
                throw new ArgumentNullException(nameof(operation));

            Operation = operation;
        }
    }

    public class ProgressUpdatedEventArgs : EventArgs
    {
        public Guid OperationId { get; }
        public OperationProgress Progress { get; }

        public ProgressUpdatedEventArgs(
            Guid operationId,
            OperationProgress progress)
        {
            if (progress == null)
                throw new ArgumentNullException(nameof(progress));

            OperationId = operationId;
            Progress = progress;
        }
    }
}
