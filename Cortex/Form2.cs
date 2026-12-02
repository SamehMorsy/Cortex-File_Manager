using Cortex.Concurrency;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cortex
{
    public partial class Form_Main : System.Windows.Forms.Form
    {
        private string CurrentPath;
        private List<string> BackHistory = new List<string>();
        private List<string> ForwardHistory = new List<string>();

        private LogManager logManager;
        private OperationManager operationManager;
        private void Load_Drives()
        {
            DriveInfo[] Drives = DriveInfo.GetDrives();
            foreach (DriveInfo Drive in Drives)
            {
                if (Drive.IsReady)
                {
                    Button Btn_Drive = new Button();
                    Btn_Drive.Text = Drive.Name;
                    Btn_Drive.Width = 130;
                    Btn_Drive.Height = 30;
                    Btn_Drive.Tag = Drive.Name;
                    string DriveName = string.IsNullOrWhiteSpace(Drive.VolumeLabel) ? "Local Disk" : Drive.VolumeLabel;
                    Btn_Drive.Text = $"{DriveName} ({Drive.Name.TrimEnd('\\')})";
                    Btn_Drive.Click += Btn_Drive_Click;
                    Btn_Drive.MouseDown += Btn_Drive_MouseDown;
                    Btn_Drive.Location = new Point(10, Pnl_Drives.Controls.Count * 35);
                    Pnl_Drives.Controls.Add(Btn_Drive);
                }
            }
        }
        private void Load_Directory(string Path)
        {
            Lvw_Content.Items.Clear();
            CurrentPath = Path;
            Txt_Search.Text = Path;
            try
            {
                // Load Folders
                foreach (string Folder in Directory.GetDirectories(Path))
                {
                    DirectoryInfo Info = new DirectoryInfo(Folder);
                    ListViewItem Item = new ListViewItem(Info.Name);
                    Item.SubItems.Add(Info.LastWriteTime.ToString());
                    Item.SubItems.Add("File Folder");
                    Item.SubItems.Add("");
                    Item.SubItems.Add(Info.Attributes.ToString());
                    Item.Tag = Folder;
                    if (Info.Attributes.HasFlag(FileAttributes.Hidden))
                    {
                        Item.ForeColor = ColorTranslator.FromHtml("#9B7BB5");
                        Item.Tag = null;
                    }
                    Lvw_Content.Items.Add(Item);
                }
                // Load Files
                foreach (string File in Directory.GetFiles(Path))
                {
                    FileInfo Info = new FileInfo(File);
                    ListViewItem Item = new ListViewItem(Info.Name);
                    Item.SubItems.Add(Info.LastWriteTime.ToString());
                    Item.SubItems.Add(Info.Extension.ToUpper() + " File");
                    Item.SubItems.Add(Format_Size(Info.Length));
                    Item.SubItems.Add(Info.Attributes.ToString());
                    Item.Tag = File;
                    if (Info.Attributes.HasFlag(FileAttributes.Hidden))
                    {
                        Item.ForeColor = ColorTranslator.FromHtml("#9B7BB5");
                        Item.Tag = null;
                    }
                    Lvw_Content.Items.Add(Item);
                }
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Access Denied!");
            }
            catch (IOException)
            {
                MessageBox.Show("Unable to access this directory.");
            }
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
        private void Navigate_To(string Path)
        {
            if (Path == CurrentPath)
                return;
            if (!string.IsNullOrEmpty(CurrentPath))
                BackHistory.Add(CurrentPath);
            ForwardHistory.Clear();
            Load_Directory(Path);
            Update_Navigation_Buttons();
            Update_New_Delete_Buttons();
        }

        private void Update_Navigation_Buttons()
        {
            Btn_Back.Enabled = BackHistory.Count > 0;
            Btn_Forward.Enabled = ForwardHistory.Count > 0;
        }
        private void Update_ReadWrite_Buttons()
        {
            bool isTxtFile = false;
            if (Lvw_Content.SelectedItems.Count > 0)
            {
                string filePath = Lvw_Content.SelectedItems[0].Tag?.ToString();
                if (!string.IsNullOrEmpty(filePath))
                {
                    isTxtFile = Path.GetExtension(filePath)
                        .Equals(".txt", StringComparison.OrdinalIgnoreCase);
                }
            }
            Btn_Read.Enabled = isTxtFile;
            Btn_Write.Enabled = isTxtFile;
        }
        private void Update_New_Delete_Buttons()
        {
            bool isValidDirectory = Directory.Exists(CurrentPath);
            bool isItemSelected = Lvw_Content.SelectedItems.Count > 0;
            Btn_New_File.Enabled = isValidDirectory;
            Btn_New_Folder.Enabled = isValidDirectory;
            Btn_Delete.Enabled = isValidDirectory && isItemSelected;
        }

        public Form_Main()
        {
            InitializeComponent();
            logManager = new LogManager();
            operationManager = new OperationManager(logManager);
            operationManager.OperationUpdated += FileOperation_OperationUpdated;
            InitTransferFeature();
        }

        private void FileOperation_OperationUpdated(object sender, OperationUpdatedEventArgs e)
        {
            if (e.Operation == null)
                return;

            OperationType type = e.Operation.Type;

            bool isFileOperation =
                type == OperationType.CreateFile ||
                type == OperationType.CreateDirectory ||
                type == OperationType.DeleteFile ||
                type == OperationType.DeleteDirectory;

            if (!isFileOperation)
                return;

            bool isFinished =
                e.Operation.Status == OperationStatus.Completed ||
                e.Operation.Status == OperationStatus.Failed ||
                e.Operation.Status == OperationStatus.Cancelled;

            if (!isFinished)
                return;

            if (e.Operation.Status == OperationStatus.Completed &&
                e.Operation.Result.Success)
            {
                RefreshCurrentFolder();
            }
            else if (e.Operation.Status == OperationStatus.Failed)
            {
                MessageBox.Show(
                    e.Operation.Result.ErrorMessage ??
                    e.Operation.Result.Message,
                    "Operation Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void Form_Main_Load(object sender, EventArgs e)
        {
            Load_Drives();
            Update_Navigation_Buttons();
            Btn_Desktop.Tag = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            Btn_Download.Tag = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                "Downloads"
            );
            Btn_Documents.Tag = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            Btn_Pictures.Tag = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
            Btn_Music.Tag = Environment.GetFolderPath(Environment.SpecialFolder.MyMusic);
            Btn_Videos.Tag = Environment.GetFolderPath(Environment.SpecialFolder.MyVideos);
            Btn_Write.Enabled = false;
            Btn_Read.Enabled = false;
            Btn_New_File.Enabled = false;
            Btn_New_Folder.Enabled = false;
            Btn_Delete.Enabled = false;
        }
        private void Btn_Drive_Click(object sender, EventArgs e)
        {
            Button Btn_Drive = (Button)sender;
            string DrivePath = Btn_Drive.Tag.ToString();
            Navigate_To(DrivePath);
        }
        private void Btn_Drive_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                Button SelectedButton = (Button)sender;
                string SelectedPath = SelectedButton.Tag.ToString();
                Form_Properties PropertiesForm = new Form_Properties(SelectedPath);
                PropertiesForm.ShowDialog();
            }
        }
        private void Lvw_Content_DoubleClick_1(object sender, EventArgs e)
        {
            if (Lvw_Content.SelectedItems.Count == 0 || Lvw_Content.SelectedItems[0].Tag == null)
                return;
            string SelectedPath = Lvw_Content.SelectedItems[0].Tag.ToString();
            if (Directory.Exists(SelectedPath))
            {
                Navigate_To(SelectedPath);
            }
            else if (File.Exists(SelectedPath))
            {
                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = SelectedPath,
                        UseShellExecute = true
                    });
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(
               $"Unable to open file.\n{Ex.Message}");
                }
            }
        }
        private void Lvw_Content_SelectedIndexChanged(object sender, EventArgs e)
        {
            Update_ReadWrite_Buttons();
            Update_New_Delete_Buttons();
        }
        private void Lvw_Content_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                ListViewHitTestInfo Hit = Lvw_Content.HitTest(e.Location);
                if (Hit.Item == null || Hit.Item.Tag == null)
                    return;
                string SelectedPath = Hit.Item.Tag.ToString();
                Form_Properties PropertiesForm = new Form_Properties(SelectedPath);
                PropertiesForm.ShowDialog();
            }
        }
        private void Btn_Back_Click(object sender, EventArgs e)
        {
            if (BackHistory.Count == 0)
                return;
            ForwardHistory.Add(CurrentPath);
            string PreviousPath = BackHistory[BackHistory.Count - 1];
            BackHistory.RemoveAt(BackHistory.Count - 1);
            Load_Directory(PreviousPath);
            Update_Navigation_Buttons();
        }
        private void Btn_Forward_Click(object sender, EventArgs e)
        {
            if (ForwardHistory.Count == 0)
                return;
            BackHistory.Add(CurrentPath);
            string NextPath = ForwardHistory[ForwardHistory.Count - 1];
            ForwardHistory.RemoveAt(ForwardHistory.Count - 1);
            Load_Directory(NextPath);
            Update_Navigation_Buttons();
        }
        private void Btn_Desktop_Click(object sender, EventArgs e)
        {
            Navigate_To(Environment.GetFolderPath(Environment.SpecialFolder.Desktop));
        }
        private void Btn_Desktop_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                Button SelectedButton = (Button)sender;
                string SelectedPath = SelectedButton.Tag.ToString();
                Form_Properties PropertiesForm = new Form_Properties(SelectedPath);
                PropertiesForm.ShowDialog();
            }
        }
        private void Btn_Download_Click(object sender, EventArgs e)
        {
            Navigate_To(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + "\\Downloads");
        }
        private void Btn_Download_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                Button SelectedButton = (Button)sender;
                string SelectedPath = SelectedButton.Tag.ToString();
                Form_Properties PropertiesForm = new Form_Properties(SelectedPath);
                PropertiesForm.ShowDialog();
            }
        }
        private void Btn_Documents_Click(object sender, EventArgs e)
        {
            Navigate_To(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments));
        }
        private void Btn_Documents_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                Button SelectedButton = (Button)sender;
                string SelectedPath = SelectedButton.Tag.ToString();
                Form_Properties PropertiesForm = new Form_Properties(SelectedPath);
                PropertiesForm.ShowDialog();
            }
        }
        private void Btn_Pictures_Click(object sender, EventArgs e)
        {
            Navigate_To(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures));
        }
        private void Btn_Pictures_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                Button SelectedButton = (Button)sender;
                string SelectedPath = SelectedButton.Tag.ToString();
                Form_Properties PropertiesForm = new Form_Properties(SelectedPath);
                PropertiesForm.ShowDialog();
            }
        }
        private void Btn_Music_Click(object sender, EventArgs e)
        {
            Navigate_To(Environment.GetFolderPath(Environment.SpecialFolder.MyMusic));
        }
        private void Btn_Music_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                Button SelectedButton = (Button)sender;
                string SelectedPath = SelectedButton.Tag.ToString();
                Form_Properties PropertiesForm = new Form_Properties(SelectedPath);
                PropertiesForm.ShowDialog();
            }
        }
        private void Btn_Videos_Click(object sender, EventArgs e)
        {
            Navigate_To(Environment.GetFolderPath(Environment.SpecialFolder.MyVideos));
        }
        private void Btn_Videos_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                Button SelectedButton = (Button)sender;
                string SelectedPath = SelectedButton.Tag.ToString();
                Form_Properties PropertiesForm = new Form_Properties(SelectedPath);
                PropertiesForm.ShowDialog();
            }
        }
        private void Btn_OperationCenter_Click(object sender, EventArgs e)
        {
            Form_Operation_Center operationCenter = new Form_Operation_Center(operationManager, logManager);
            operationCenter.Show();
        }

        private void Btn_Read_Click(object sender, EventArgs e)
        {
            string path = Lvw_Content.SelectedItems[0].Tag.ToString();

            Form_RW form_RW = new Form_RW("Read", path, operationManager);
            form_RW.Show();
        }

        private void Btn_Write_Click(object sender, EventArgs e)
        {
            string path = Lvw_Content.SelectedItems[0].Tag.ToString();

            Form_RW form_RW = new Form_RW("Write", path, operationManager);
            form_RW.Show();
        }
        private void Btn_New_File_Click(object sender, EventArgs e)
        {
            using (Form_Create dialog = new Form_Create("New File", CurrentPath))
            {
                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                operationManager.SubmitOperation(
                    OperationType.CreateFile,
                    dialog.CreatedPath,
                    name: "Create File");
            }
        }
        private void Btn_New_Folder_Click(object sender, EventArgs e)
        {
            using (Form_Create dialog = new Form_Create("New Folder", CurrentPath))
            {
                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                operationManager.SubmitOperation(
                    OperationType.CreateDirectory,
                    dialog.CreatedPath,
                    name: "Create Folder");
            }
        }
        private void Btn_Delete_Click(object sender, EventArgs e)
        {
            if (Lvw_Content.SelectedItems.Count == 0)
                return;

            string path = Lvw_Content.SelectedItems[0].Tag?.ToString();

            if (string.IsNullOrWhiteSpace(path))
                return;
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this item?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            if (File.Exists(path))
            {
                operationManager.SubmitOperation(
                    OperationType.DeleteFile,
                    path,
                    name: "Delete File");
            }
            else if (Directory.Exists(path))
            {
                operationManager.SubmitOperation(
                    OperationType.DeleteDirectory,
                    path,
                    name: "Delete Folder");
            }
            else
            {
                MessageBox.Show("The selected item no longer exists.");
            }
        }
        private void Form2_FormClosing(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
