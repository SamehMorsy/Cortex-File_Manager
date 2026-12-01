using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cortex
{
    public partial class Form_Create : System.Windows.Forms.Form
    {
        string Function;
        string Path;
        private void CreateFile(string path, string name)
        {
            //TODO: Implement file creation logic here
        }
        private void CreateFolder(string path, string name)
        {
            //TODO: Implement folder creation logic here
        }
        public Form_Create()
        {
            InitializeComponent();
        }
        public Form_Create(string function, string path) : this()
        {
            this.Function = function;
            this.Path = path;
        }
        private void Form_Create_Load(object sender, EventArgs e)
        {
            Lbl_Function.Text = Function;
        }
        private void Btn_Create_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Txt_Name.Text))
            {
                MessageBox.Show("Please enter a valid name.");
                return;
            }
            string Name = Txt_Name.Text;
            if (Function == "New File")
            {
                CreateFile(Path, Name);
            }
            else if (Function == "New Folder")
            {
                CreateFolder(Path, Name);
            }
            MessageBox.Show($"{Function} '{Name}' created successfully at '{Path}'.");
        }
        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
