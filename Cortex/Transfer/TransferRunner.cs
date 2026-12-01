using Cortex.Models;
using System;
using System.Collections.Generic;
using System.IO;

namespace Cortex.Transfere
{
    public class TransferJob
    {
        public List<string> Items = new List<string>();   // full paths (files and/or folders)
        public string DestFolder;                         // ignored for Duplicate
        public bool IsMove;                               // true = Cut + Paste
        public bool IsDuplicate;                          // true = copy next to the original
    }

    
    public class TransferResult
    {
        public int Total;
        public int Succeeded;
        public int Failed;
        public int Skipped;
        public bool Cancelled;
        public List<string> Errors = new List<string>();
        public List<string> CompletedSources = new List<string>();
    }

    // Runs a TransferJob item by item using the methods in TransferOperations.
    // No WinForms code in here, so it is safe to call from a BackgroundWorker.
    // Cancel is checked BETWEEN items only: an item that has started always finishes.
    public static class TransferRunner
    {
        public static TransferResult Run(TransferJob job, Func<bool> isCancelled, Action<int, string> report)
        {
            var result = new TransferResult();
            List<string> items = NormalizeItems(job.Items);
            result.Total = items.Count;

            for (int i = 0; i < items.Count; i++)
            {
                if (isCancelled())
                {
                    result.Cancelled = true;
                    break;
                }

                string item = items[i];
                string name = Path.GetFileName(item);
                report(i * 100 / result.Total, name);

                if (string.IsNullOrEmpty(name) || name.EndsWith(":"))
                {
                    result.Failed++;
                    result.Errors.Add(item + ": drive roots cannot be copied or moved.");
                    continue;
                }

                bool isFile = File.Exists(item);
                bool isDir = !isFile && Directory.Exists(item);
                if (!isFile && !isDir)
                {
                    result.Failed++;
                    result.Errors.Add(name + ": no longer exists.");
                    continue;
                }

                if (isDir && IsReparsePoint(item))
                {
                    result.Failed++;
                    result.Errors.Add(name + ": links and junctions are not supported.");
                    continue;
                }

                string destFolder = job.IsDuplicate ? Path.GetDirectoryName(item) : job.DestFolder;

                if (job.IsMove && SamePath(Path.GetDirectoryName(item), destFolder))
                {
                    result.Skipped++;   // moving into the folder it is already in
                    continue;
                }

                if (isDir && !job.IsDuplicate && IsSameOrInside(destFolder, item))
                {
                    result.Failed++;
                    result.Errors.Add(name + ": a folder cannot be copied or moved into itself.");
                    continue;
                }

                string err = "";
                bool ok = false;
                try
                {
                    if (isFile)
                    {
                        string dest = Path.Combine(destFolder, name);
                        if (job.IsDuplicate)
                            dest = UniquePath(dest, true, true);   // "a - Copy.txt", "a - Copy (2).txt"
                        ok = job.IsMove
                            ? TransferOperations.MoveFile(item, dest, DuplicateAction.Rename, out err)
                            : TransferOperations.CopyFile(item, dest, DuplicateAction.Rename, out err);
                    }
                    else
                    {
                        // MoveFolder refuses an existing destination, so always pick a free name first.
                        string dest = UniquePath(Path.Combine(destFolder, name), false, job.IsDuplicate);
                        ok = job.IsMove
                            ? TransferOperations.MoveFolder(item, dest, DuplicateAction.Rename, out err)
                            : TransferOperations.CopyFolder(item, dest, DuplicateAction.Rename, out err);
                    }


                }
                catch (Exception ex)   // anything TransferOperations does not catch (long path, bad name, ...)
                {
                    ok = false;
                    err = ex.Message;
                }

                if (ok)
                {
                    result.Succeeded++;
                    result.CompletedSources.Add(item);
                }
                else
                {
                    result.Failed++;
                    result.Errors.Add(name + ": " + (string.IsNullOrEmpty(err) ? "failed." : err));
                }
            }

            // Selected items that were skipped by NormalizeItems (duplicates, or inside a selected folder)
            // count as done only when the folder that covers them was really transferred.
            foreach (string p in job.Items)
            {
                string full;
                try { full = Norm(p); }
                catch (ArgumentException) { continue; }
                catch (NotSupportedException) { continue; }

                bool alreadyListed = false;
                bool covered = false;
                foreach (string done in result.CompletedSources)
                {
                    if (SamePath(done, full)) alreadyListed = true;
                    if (IsSameOrInside(full, done)) covered = true;
                }
                if (covered && !alreadyListed)
                    result.CompletedSources.Add(full);
            }

            report(100, "");
            return result;
        }

        // Removes duplicates and any item that lies inside another selected folder
        // (possible with search results), so nothing is copied or moved twice.
        private static List<string> NormalizeItems(List<string> raw)
        {
            var full = new List<string>();
            foreach (string p in raw)
            {
                try
                {
                    string f = Norm(p);
                    if (f.Length > 0 && !full.Exists(x => string.Equals(x, f, StringComparison.OrdinalIgnoreCase)))
                        full.Add(f);
                }
                catch (ArgumentException) { }
                catch (NotSupportedException) { }
            }

            var kept = new List<string>();
            foreach (string f in full)
            {
                bool inside = false;
                foreach (string other in full)
                {
                    if (!string.Equals(other, f, StringComparison.OrdinalIgnoreCase) && IsSameOrInside(f, other))
                    {
                        inside = true;
                        break;
                    }
                }
                if (!inside)
                    kept.Add(f);
            }
            return kept;
        }

        // Full path without a trailing separator (a drive root keeps its separator).
        private static string Norm(string path)
        {
            string full = Path.GetFullPath(path);
            if (full == Path.GetPathRoot(full))
                return full;
            return full.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        }

        // True when child is the same folder as parent or somewhere below it.
        private static bool IsSameOrInside(string child, string parent)
        {
            try
            {
                string c = Norm(child);
                string p = Norm(parent);
                string prefix = p.EndsWith(Path.DirectorySeparatorChar.ToString()) ? p : p + Path.DirectorySeparatorChar;
                return c.Equals(p, StringComparison.OrdinalIgnoreCase)
                    || c.StartsWith(prefix, StringComparison.OrdinalIgnoreCase);
            }
            catch (ArgumentException) { return false; }
            catch (NotSupportedException) { return false; }
        }

        private static bool IsReparsePoint(string path)
        {
            try
            {
                return (File.GetAttributes(path) & FileAttributes.ReparsePoint) == FileAttributes.ReparsePoint;
            }
            catch (IOException) { return true; }
            catch (UnauthorizedAccessException) { return true; }
        }

        public static bool SamePath(string a, string b)
        {
            try
            {
                return string.Equals(
                    Norm(a),
                    Norm(b),
                    StringComparison.OrdinalIgnoreCase);
            }
            catch (ArgumentException) { return false; }
            catch (NotSupportedException) { return false; }
        }

        // Picks a name that does not exist yet.
        // alwaysSuffix = false: use the path as it is when free (folder paste).
        // alwaysSuffix = true: always add " - Copy" (Duplicate). Extension stays at the end for files.
        // Taken names get "name - Copy", "name - Copy (2)", ...
        private static string UniquePath(string path, bool isFile, bool alwaysSuffix)
        {
            string folder = Path.GetDirectoryName(path);
            string baseName = isFile ? Path.GetFileNameWithoutExtension(path) : Path.GetFileName(path);
            string ext = isFile ? Path.GetExtension(path) : "";

            if (!alwaysSuffix && !Exists(path))
                return path;

            string candidate = Path.Combine(folder, baseName + " - Copy" + ext);
            int n = 2;
            while (Exists(candidate))
            {
                candidate = Path.Combine(folder, baseName + " - Copy (" + n + ")" + ext);
                n++;
            }
            return candidate;
        }

        private static bool Exists(string path)
        {
            return File.Exists(path) || Directory.Exists(path);
        }
    }
}
