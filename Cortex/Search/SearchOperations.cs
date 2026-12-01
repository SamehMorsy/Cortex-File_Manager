using Cortex.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace Cortex.Searching
{
    public class SearchOutcome
    {
        public List<SearchResultItem> Items = new List<SearchResultItem>();
        public List<string> Errors = new List<string>();   // folders that could not be read
        public bool Cancelled;
        public bool Truncated;                              // stopped at maxResults
        public int FoldersVisited;
    }

    // Recursive search by name or keyword. No WinForms code, safe on a BackgroundWorker.
    public static class SearchOperations
    {
        // keyword: plain text = "name contains it" (case-insensitive).
        //          * and ? work as wildcards, for example *.txt
        // onFolder is called for every folder entered (the caller decides how often to update the UI).
        public static SearchOutcome Search(string root, string keyword, bool includeSubfolders,
            int maxResults, Func<bool> isCancelled, Action<string, int> onFolder)
        {
            var outcome = new SearchOutcome();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                outcome.Errors.Add("Search text is empty.");
                return outcome;
            }
            if (string.IsNullOrEmpty(root) || !Directory.Exists(root))
            {
                outcome.Errors.Add("Search folder does not exist.");
                return outcome;
            }

            keyword = keyword.Trim();
            Regex wildcard = null;
            if (keyword.IndexOf('*') >= 0 || keyword.IndexOf('?') >= 0)
            {
                string pattern = "^" + Regex.Escape(keyword).Replace("\\*", ".*").Replace("\\?", ".") + "$";
                wildcard = new Regex(pattern, RegexOptions.IgnoreCase);
            }

            var pending = new Stack<string>();
            pending.Push(root);

            while (pending.Count > 0)
            {
                if (isCancelled())
                {
                    outcome.Cancelled = true;
                    return outcome;
                }

                string dir = pending.Pop();
                outcome.FoldersVisited++;
                onFolder(dir, outcome.FoldersVisited);

                string[] subDirs;
                string[] files;
                try
                {
                    subDirs = Directory.GetDirectories(dir);
                    files = Directory.GetFiles(dir);
                }
                catch (UnauthorizedAccessException)
                {
                    outcome.Errors.Add(dir + ": access denied.");
                    continue;
                }
                catch (IOException ex)
                {
                    outcome.Errors.Add(dir + ": " + ex.Message);
                    continue;
                }

                foreach (string sub in subDirs)
                {
                    if (Matches(Path.GetFileName(sub), keyword, wildcard))
                    {
                        if (!AddItem(outcome, sub, true, maxResults))
                            return outcome;
                    }
                    if (includeSubfolders && !IsReparsePoint(sub))   // skip links so we cannot loop forever
                        pending.Push(sub);
                }

                foreach (string file in files)
                {
                    if (Matches(Path.GetFileName(file), keyword, wildcard))
                    {
                        if (!AddItem(outcome, file, false, maxResults))
                            return outcome;
                    }
                }
            }
            return outcome;
        }

        private static bool Matches(string name, string keyword, Regex wildcard)
        {
            if (wildcard != null)
                return wildcard.IsMatch(name);
            return name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        // Returns false when the result limit is reached.
        private static bool AddItem(SearchOutcome outcome, string path, bool isDirectory, int maxResults)
        {
            if (outcome.Items.Count >= maxResults)
            {
                outcome.Truncated = true;
                return false;
            }

            var item = new SearchResultItem();
            item.Name = Path.GetFileName(path);
            item.FullPath = path;
            item.DirectoryPath = Path.GetDirectoryName(path);
            item.IsDirectory = isDirectory;
            try
            {
                if (isDirectory)
                {
                    item.LastModified = new DirectoryInfo(path).LastWriteTime;
                }
                else
                {
                    var info = new FileInfo(path);
                    item.SizeBytes = info.Length;
                    item.LastModified = info.LastWriteTime;
                }
            }
            catch (IOException) { }                    // keep the match, just without size/date
            catch (UnauthorizedAccessException) { }

            outcome.Items.Add(item);
            return true;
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
    }
}
