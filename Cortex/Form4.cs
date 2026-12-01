using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Cortex
{
    public partial class Form_Properties : System.Windows.Forms.Form
    {

        String[] Icons = new String[] { "▰", "📁", "📄"};
        private string SelectedPath;
        public Form_Properties()
        {
            InitializeComponent();
        }
        public Form_Properties(string Path) : this()
        {
            ;
            SelectedPath = Path;
        }
        private bool IsDrive(string path)
        {
            string fullPath = Path.GetFullPath(path);
            string root = Path.GetPathRoot(fullPath);
            return string.Equals(
                fullPath,
                root,
                StringComparison.OrdinalIgnoreCase
            );
        }
        private long GetDirectorySize(DirectoryInfo directory)
        {
            long size = 0;
            try
            {
                // Add file sizes.
                FileInfo[] files = directory.GetFiles();
                foreach (FileInfo file in files)
                {
                    size += file.Length;
                }
                // Add subdirectory sizes.
                DirectoryInfo[] dirs = directory.GetDirectories();
                foreach (DirectoryInfo dir in dirs)
                {
                    size += GetDirectorySize(dir);
                }
            }
            catch (UnauthorizedAccessException)
            {
                // Some folders may not be accessible.
            }
            return size;
        }
        private string Format_Size(long Bytes)
        {
            string[] Units = { "B", "KB", "MB", "GB", "TB" };
            double Size = Bytes;
            int Unit = 0;
            while (Size >= 1024 && Unit < Units.Length - 1)
            {
                Size /= 1024;
                Unit++;
            }
            return $"{Size:F2} {Units[Unit]}";
        }
        private void ShowDriveDetails()
        {
            Pnl_DriveDetails.Visible = true;
            Pnl_FileDetails.Visible = false;
            Pnl_FolderDetails.Visible = false;
        }
        private void ShowFileDetails()
        {
            Pnl_DriveDetails.Visible = false;
            Pnl_FileDetails.Visible = true;
            Pnl_FolderDetails.Visible = false;
        }
        private void ShowFolderDetails()
        {
            Pnl_DriveDetails.Visible = false;
            Pnl_FileDetails.Visible = false;
            Pnl_FolderDetails.Visible = true;
        }
        private void LoadDriveProperties()
        {
            DriveInfo drive = new DriveInfo(SelectedPath);
            if (!drive.IsReady)
            {
                MessageBox.Show("This drive is not ready.");
                this.Close();
                return;
            }
            Lbl_Icon.Text = Icons[0];
            Lbl_Name.Text = drive.Name;
            Lbl_Type.Text = "Drive";
            Lbl_Name_Value.Text = drive.Name;
            Lbl_Type_Value.Text = "Drive";
            Lbl_Location_Value.Text = drive.Name;
            Lbl_Size_Value.Text = Format_Size(drive.TotalSize);
            Lbl_Created_Value.Text = "—";
            Lbl_Modified_Value.Text = "—";
            Lbl_DriveType_Value.Text = drive.DriveType.ToString();
            Lbl_FileSystem_Value.Text = drive.DriveFormat;
            Lbl_TotalSize_Value.Text = Format_Size(drive.TotalSize);
            Lbl_FreeSpace_Value.Text = Format_Size(drive.AvailableFreeSpace);
            long usedSpace = drive.TotalSize - drive.AvailableFreeSpace;
            Lbl_UsedSpace_Value.Text = Format_Size(usedSpace);
            Storage_Progress_Bar.Value = drive.TotalSize > 0 ? (int)((double)usedSpace / drive.TotalSize * 100) : 0;
            Lbl_VolumeLabel_Value.Text = drive.VolumeLabel;
        }
        private void LoadFileProperties()
        {
            FileInfo file = new FileInfo(SelectedPath);
            Lbl_Icon.Text = Icons[2];
            Lbl_Name.Text = file.Name;
            Lbl_Type.Text = file.Extension.ToUpper() + " File";
            Lbl_Name_Value.Text = file.Name;
            Lbl_Type_Value.Text = "File";
            Lbl_Location_Value.Text = Path.GetFullPath(file.FullName);
            Lbl_Size_Value.Text = Format_Size(file.Length);
            Lbl_Created_Value.Text = file.CreationTime.ToString();
            Lbl_Modified_Value.Text = file.LastWriteTime.ToString();
            Lbl_Extension_Value.Text = string.IsNullOrEmpty(file.Extension) ? "—" : file.Extension;
            Lbl_File_LastAccessed_Value.Text = file.LastAccessTime.ToString();
            Lbl_IsReadOnly_Value.Text = file.IsReadOnly ? "Yes" : "No";
            Lbl_IsHidden_Value.Text = file.Attributes.HasFlag(FileAttributes.Hidden) ? "Yes" : "No";
            Lbl_IsSystem_Value.Text = file.Attributes.HasFlag(FileAttributes.System) ? "Yes" : "No";
            Lbl_File_Attributes_Value.Text = file.Attributes.ToString();
        }
        private void LoadFolderProperties()
        {
            DirectoryInfo folder = new DirectoryInfo(SelectedPath);
            int filesCount = 0;
            int foldersCount = 0;
            try
            {
                filesCount = folder.GetFiles("*", SearchOption.AllDirectories).Length;
                foldersCount = folder.GetDirectories("*", SearchOption.AllDirectories).Length;
            }
            catch (UnauthorizedAccessException)
            {
                // Some folders may not be accessible.
            }
            Lbl_Icon.Text = Icons[1];
            Lbl_Name.Text = folder.Name;
            Lbl_Type.Text = "Folder";
            Lbl_Name_Value.Text = folder.Name;
            Lbl_Type_Value.Text = "Folder";
            Lbl_Location_Value.Text = Path.GetFullPath(folder.FullName);
            Lbl_Size_Value.Text = Format_Size(GetDirectorySize(folder));
            Lbl_Created_Value.Text = folder.CreationTime.ToString();
            Lbl_Modified_Value.Text = folder.LastWriteTime.ToString();
            Lbl_FilesCount_Value.Text = filesCount.ToString();
            Lbl_FoldersCount_Value.Text = foldersCount.ToString();
            Lbl_TotalSize_Value.Text = Format_Size(GetDirectorySize(folder));
            Lbl_Folder_LastAccessed_Value.Text = folder.LastAccessTime.ToString();
            Lbl_Folder_Attributes_Value.Text = folder.Attributes.ToString();
        }
        private void LoadProperties()
        {
            if (string.IsNullOrWhiteSpace(SelectedPath))
            {
                return;
            }
            if (IsDrive(SelectedPath))
            {
                LoadDriveProperties();
                ShowDriveDetails();
            }
            else if (File.Exists(SelectedPath))
            {
                LoadFileProperties();
                ShowFileDetails();
            }
            else if (Directory.Exists(SelectedPath))
            {
                LoadFolderProperties();
                ShowFolderDetails();
            }
            else
            {
                MessageBox.Show("The selected item no longer exists.");
                this.Close();
            }
        }
        private void Btn_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form_Properties_Load(object sender, EventArgs e)
        {
            LoadProperties();
        }
    }
}
