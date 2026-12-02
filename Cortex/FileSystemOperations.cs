using System;
using System.IO;
using System.Text;
using System.Linq;
using Cortex.Concurrency;

namespace Cortex
{
    internal class FileSystemOperations
    {
        private const long MaxReadableTextFileBytes = 10 * 1024 * 1024;

        // 1. Create File
        public OperationResult CreateFile(string filePath, bool overwrite = false)
        {
            return Execute(() =>
            {
                FileInfo fileInfo = new FileInfo(filePath);

                if (fileInfo.Directory == null || !fileInfo.Directory.Exists)
                    throw new DirectoryNotFoundException("Parent folder does not exist.");

                if (Directory.Exists(filePath))
                    throw new IOException("A folder with the same name already exists.");

                if (fileInfo.Exists && !overwrite)
                    throw new IOException("File already exists. Confirmation is required to overwrite.");

                if (fileInfo.Exists && fileInfo.IsReadOnly)
                    throw new UnauthorizedAccessException("Cannot overwrite a Read-Only file.");

                using (FileStream fs = File.Create(filePath))
            });
        }

        // 2. Create Folder
        public OperationResult CreateFolder(string folderPath)
        {
            return Execute(() =>
            {
                DirectoryInfo dirInfo = new DirectoryInfo(folderPath);

                if (File.Exists(folderPath))
                    throw new IOException("A file with the same name already exists.");

                if (dirInfo.Exists)
                    throw new IOException("Folder already exists.");

                if (dirInfo.Parent == null || !dirInfo.Parent.Exists)
                    throw new DirectoryNotFoundException("Parent folder does not exist.");

                Directory.CreateDirectory(folderPath);
            });
        }

        // 3. Delete File
        public OperationResult DeleteFile(string filePath)
        {
            return Execute(() =>
            {
                FileInfo fileInfo = new FileInfo(filePath);

                if (!fileInfo.Exists)
                    throw new FileNotFoundException("File not found.");

                if (IsProtectedSystemPath(filePath))
                    throw new UnauthorizedAccessException(
                        "Cannot delete files inside protected Windows system locations.");

                if (fileInfo.IsReadOnly)
                    throw new UnauthorizedAccessException("Cannot delete a Read-Only file.");

                fileInfo.Delete();
            });
        }

        // 4. Delete Folder
        public OperationResult DeleteFolder(string folderPath, bool recursive = false)
        {
            return Execute(() =>
            {
                DirectoryInfo dirInfo = new DirectoryInfo(folderPath);

                if (!dirInfo.Exists)
                    throw new DirectoryNotFoundException("Folder not found.");

                if (dirInfo.Parent == null)
                    throw new UnauthorizedAccessException("Cannot delete a root drive.");

                if (IsProtectedSystemPath(folderPath))
                    throw new UnauthorizedAccessException(
                        "Cannot delete protected Windows system folders.");

                bool hasItems = Directory.EnumerateFileSystemEntries(folderPath).Any();

                if (hasItems && !recursive)
                    throw new IOException(
                        "Folder is not empty. Confirmation is required to delete all contents.");

                dirInfo.Delete(recursive);
            });
        }

        // 5. Read File
        public OperationResult ReadFile(
            string filePath,
            Action<int> reportProgress = null,
            Func<bool> isCancelled = null)
        {
            try
            {
                FileInfo fileInfo = new FileInfo(filePath);

                if (!fileInfo.Exists)
                    throw new FileNotFoundException("File not found.");

                if (fileInfo.Length > MaxReadableTextFileBytes)
                    throw new IOException("File is too large to open. Maximum size is 10 MB.");

                long totalBytes = fileInfo.Length;
                StringBuilder contentBuilder = new StringBuilder();

                using (FileStream fs = new FileStream(
                    filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                using (StreamReader reader = new StreamReader(
                    fs, Encoding.UTF8, true))
                {
                    char[] buffer = new char[4096];
                    int charsRead;
                    int lastPercent = -1;

                    while ((charsRead = reader.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        if (isCancelled != null && isCancelled())
                        {
                            return Failure("Read operation was cancelled.");
                        }

                        contentBuilder.Append(buffer, 0, charsRead);

                        if (totalBytes > 0 && reportProgress != null)
                        {
                            int percent = (int)Math.Min(
                                100, (fs.Position * 100) / totalBytes);

                            if (percent > lastPercent)
                            {
                                lastPercent = percent;
                                reportProgress(percent);
                            }
                        }
                    }
                }

                reportProgress?.Invoke(100);

                return new OperationResult
                {
                    Success = true,
                    Content = contentBuilder.ToString(),
                    Message = "File read successfully."
                };
            }
            catch (Exception ex)
            {
                return Failure(ex.Message);
            }
        }

        // 6. Write File (Append)
        public OperationResult WriteFile(
            string filePath,
            string content,
            Action<int> reportProgress = null,
            Func<bool> isCancelled = null)
        {
            try
            {
                FileInfo fileInfo = new FileInfo(filePath);

                if (fileInfo.Directory == null || !fileInfo.Directory.Exists)
                    throw new DirectoryNotFoundException("Parent folder does not exist.");

                if (Directory.Exists(filePath))
                    throw new IOException("A folder with the same name already exists.");

                if (fileInfo.Exists && fileInfo.IsReadOnly)
                    throw new UnauthorizedAccessException("Cannot write to a Read-Only file.");

                char[] buffer = (content ?? string.Empty).ToCharArray();
                int totalChars = buffer.Length;
                const int chunkSize = 4096;

                using (FileStream fs = new FileStream(
                    filePath, FileMode.Append, FileAccess.Write, FileShare.None))
                using (StreamWriter writer = new StreamWriter(fs, Encoding.UTF8))
                {
                    int offset = 0;
                    int lastPercent = -1;

                    while (offset < totalChars)
                    {
                        if (isCancelled != null && isCancelled())
                        {
                            return Failure("Write operation was cancelled.");
                        }

                        int count = Math.Min(chunkSize, totalChars - offset);

                        writer.Write(buffer, offset, count);
                        offset += count;

                        if (reportProgress != null)
                        {
                            int percent = (int)(((long)offset * 100) / totalChars);

                            if (percent > lastPercent)
                            {
                                lastPercent = percent;
                                reportProgress(percent);
                            }
                        }
                    }

                    writer.Flush();
                }

                reportProgress?.Invoke(100);

                return new OperationResult
                {
                    Success = true,
                    Message = "Content appended successfully."
                };
            }
            catch (Exception ex)
            {
                return Failure(ex.Message);
            }
        }

        // Check protected Windows locations
        private bool IsProtectedSystemPath(string path)
        {
            string fullPath = Path.GetFullPath(path)
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

            string windowsPath = Environment.GetFolderPath(
                Environment.SpecialFolder.Windows)
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

            return fullPath.Equals(
                       windowsPath,
                       StringComparison.OrdinalIgnoreCase)
                   || fullPath.StartsWith(
                       windowsPath + Path.DirectorySeparatorChar,
                       StringComparison.OrdinalIgnoreCase);
        }

        // Shared execution
        private OperationResult Execute(Action operation)
        {
            try
            {
                operation();

                return new OperationResult
                {
                    Success = true,
                    Message = "Operation completed successfully."
                };
            }
            catch (Exception ex)
            {
                return Failure(ex.Message);
            }
        }

        // Shared failure result
        private OperationResult Failure(string message)
        {
            return new OperationResult
            {
                Success = false,
                Message = message,
                ErrorMessage = message
            };
        }
    }
}
