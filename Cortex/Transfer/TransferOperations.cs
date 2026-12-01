using Cortex.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Cortex.Transfere
{
    public static class TransferOperations
    {
        public static bool CopyFile(string source, string dest, DuplicateAction action, out string error)
        {
            error = "";
            if (string.IsNullOrEmpty(source) || !File.Exists(source))
            {
                error = "Source file does not exist.";
                return false;
            }


            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(dest));
                if (File.Exists(dest))
                {
                    switch (action)
                    {
                        case DuplicateAction.Skip:
                            error = "skipped";
                            return false;
                        case DuplicateAction.Overwrite:
                            break;

                        case DuplicateAction.Rename:
                            dest = GetUniqueFileName(dest);
                            break;

                    }
                }
                File.Copy(source, dest, action == DuplicateAction.Overwrite);
                return true;
            }
            catch (IOException ex)
            {
                error = ex.Message;
                return false;
            }
            catch (UnauthorizedAccessException ex)
            {
                error = ex.Message;
                return false;
            }

        }
        private static string GetUniqueFileName(string path)
        {
            string folder = Path.GetDirectoryName(path);
            string filename = Path.GetFileNameWithoutExtension(path);
            string extension = Path.GetExtension(path);
            int counter = 1;

            string uniquePath = Path.Combine(folder, $"{filename}{extension}");

            while (File.Exists(uniquePath))
            {
                uniquePath = Path.Combine(folder, $"{filename} ({counter}){extension}");
                counter++;
            }

            return uniquePath;
        }
        public static bool MoveFile(string source, string dest, DuplicateAction action, out string error)
        {
            error = "";
            if (string.IsNullOrEmpty(source) || !File.Exists(source))
            {
                error = "Source file does not exist.";
                return false;
            }

            try
            {
                if (Path.GetFullPath(source).Equals(Path.GetFullPath(dest), StringComparison.OrdinalIgnoreCase))
                {
                    error = "Source and destination paths are the same.";
                    return false;
                }
                Directory.CreateDirectory(Path.GetDirectoryName(dest));
                if (File.Exists(dest))
                {
                    switch (action)
                    {
                        case DuplicateAction.Skip:
                            error = "skipped";
                            return false;
                        case DuplicateAction.Overwrite:
                            // Step 1: move the source aside. Step 2: delete the old dest. Step 3: move into place.
                            // If step 2 or 3 fails, put the source back so it is never stranded as a .tmp file.
                            string tempPath = Path.GetFullPath(dest) + "." + Guid.NewGuid().ToString("N") + ".tmp";
                            File.Move(source, tempPath);
                            try
                            {
                                File.Delete(dest);
                                File.Move(tempPath, dest);
                                return true;
                            }
                            catch (Exception ex)
                            {
                                error = ex.Message;
                                try
                                {
                                    if (!File.Exists(dest))
                                        File.Move(tempPath, dest);       // old dest is gone: finish the move
                                    else
                                        File.Move(tempPath, source);     // old dest still there: undo, source returns
                                }
                                catch (Exception)
                                {
                                    error += " (the data is saved in: " + tempPath + ")";
                                }
                                return false;
                            }

                        case DuplicateAction.Rename:
                            dest = GetUniqueFileName(dest);
                            break;
                    }
                }
                File.Move(source, dest);
                return true;
            }
            catch (IOException ex)
            {
                error = ex.Message;
                return false;
            }
            catch (UnauthorizedAccessException ex)
            {
                error = ex.Message;
                return false;
            }
        }
        public static bool CopyFolder(string sourceDir, string destDir, DuplicateAction action, out string error)
        {
            error = "";
            if (string.IsNullOrEmpty(sourceDir) || !Directory.Exists(sourceDir))
            {
                error = "Source directory does not exist.";
                return false;
            }

            string src = Path.GetFullPath(sourceDir).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            string dst = Path.GetFullPath(destDir).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            if (dst.Equals(src, StringComparison.OrdinalIgnoreCase) ||
                dst.StartsWith(src + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            {
                error = "Cannot copy a folder into itself.";
                return false;
            }

            var errors = new List<string>();
            try
            {
                Directory.CreateDirectory(destDir);

                foreach (string file in Directory.GetFiles(sourceDir))
                {
                    string destFile = Path.Combine(destDir, Path.GetFileName(file));
                    if (!CopyFile(file, destFile, action, out string fileError) && fileError != "skipped")
                        errors.Add(fileError);
                }

                foreach (string dir in Directory.GetDirectories(sourceDir))
                {
                    if ((File.GetAttributes(dir) & FileAttributes.ReparsePoint) == FileAttributes.ReparsePoint)
                    {
                        errors.Add(Path.GetFileName(dir) + ": links and junctions are not copied.");
                        continue;
                    }
                    string destSub = Path.Combine(destDir, Path.GetFileName(dir));
                    if (!CopyFolder(dir, destSub, action, out string subError) && !string.IsNullOrEmpty(subError))
                        errors.Add(subError);
                }
            }
            catch (IOException ex) { errors.Add(ex.Message); }
            catch (UnauthorizedAccessException ex) { errors.Add(ex.Message); }

            error = string.Join("; ", errors);
            return errors.Count == 0;
        }

        public static bool MoveFolder(string sourceDir, string destDir, DuplicateAction action, out string error)
        {
            error = "";
            if (Directory.Exists(destDir))
            {
                error = "Destination already exists.";
                return false;
            }

            if (!CopyFolder(sourceDir, destDir, action, out error))
            {
                error += " The source folder was NOT deleted. A partial copy may exist at: " + destDir;
                return false;
            }

            try
            {
                Directory.Delete(sourceDir, true);
                return true;
            }
            catch (IOException ex) { error = "Copied to " + destDir + " but the source could not be fully deleted: " + ex.Message; return false; }
            catch (UnauthorizedAccessException ex) { error = "Copied to " + destDir + " but the source could not be fully deleted: " + ex.Message; return false; }
        }
    }
}
