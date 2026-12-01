using System;
using System.Collections.Generic;
using System.IO;
using FileManagerApp.Models;

namespace FileManagerApp.Core
{
    public static class PathValidator
    {
        private static readonly HashSet<string> ReservedWindowsNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "CON", "PRN", "AUX", "NUL",
            "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9",
            "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9"
        };

        public static OperationResult ValidateFullPath(string path, string operationName)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return OperationResult.Fail(
                    OperationStatus.InvalidPath,
                    operationName,
                    path ?? string.Empty,
                    "Path cannot be empty.");
            }

            if (path.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
            {
                return OperationResult.Fail(
                    OperationStatus.InvalidPath,
                    operationName,
                    path,
                    "Path contains invalid characters.");
            }

            if (!Path.IsPathRooted(path))
            {
                return OperationResult.Fail(
                    OperationStatus.InvalidPath,
                    operationName,
                    path,
                    "Path must be a valid rooted Windows path (e.g., C:\\Folder\\file.txt).");
            }

            try
            {
                string fullPath = Path.GetFullPath(path);
                string trimmed = fullPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
                string? root = Path.GetPathRoot(fullPath)?.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

                // If it's not a drive root, validate the leaf file/folder name
                if (!string.Equals(trimmed, root, StringComparison.OrdinalIgnoreCase))
                {
                    string itemName = Path.GetFileName(trimmed);
                    OperationResult nameCheck = ValidateItemName(itemName, operationName);
                    if (!nameCheck.Success)
                    {
                        return OperationResult.Fail(
                            OperationStatus.InvalidPath,
                            operationName,
                            path,
                            nameCheck.Message);
                    }
                }
            }
            catch (Exception ex) when (ex is ArgumentException || ex is NotSupportedException || ex is PathTooLongException)
            {
                return OperationResult.Fail(
                    OperationStatus.InvalidPath,
                    operationName,
                    path,
                    $"Invalid path format: {ex.Message}",
                    ex);
            }

            return OperationResult.Ok(operationName, path, "Path is valid.");
        }

        public static OperationResult ValidateItemName(string itemName, string operationName)
        {
            if (string.IsNullOrWhiteSpace(itemName))
            {
                return OperationResult.Fail(
                    OperationStatus.InvalidPath,
                    operationName,
                    string.Empty,
                    "Name cannot be empty.");
            }

            if (itemName == "." || itemName == "..")
            {
                return OperationResult.Fail(
                    OperationStatus.InvalidPath,
                    operationName,
                    itemName,
                    "Name cannot be '.' or '..'.");
            }

            if (itemName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            {
                return OperationResult.Fail(
                    OperationStatus.InvalidPath,
                    operationName,
                    itemName,
                    "Name contains illegal characters (\\ / : * ? \" < > |).");
            }

            if (itemName.EndsWith(" ") || itemName.EndsWith("."))
            {
                return OperationResult.Fail(
                    OperationStatus.InvalidPath,
                    operationName,
                    itemName,
                    "Name cannot end with a space or a period.");
            }

            string nameWithoutExt = Path.GetFileNameWithoutExtension(itemName);
            if (ReservedWindowsNames.Contains(nameWithoutExt))
            {
                return OperationResult.Fail(
                    OperationStatus.InvalidPath,
                    operationName,
                    itemName,
                    $"'{nameWithoutExt}' is a reserved Windows device name.");
            }

            return OperationResult.Ok(operationName, itemName, "Name is valid.");
        }
    }
}