using System;
using System.Windows.Forms;
using System.IO;

namespace Cortex
{
    public partial class Form_Create : Form
    {
        private string Function;
        private string Path;

        public string CreatedPath { get; private set; }

        public Form_Create()
        {
            InitializeComponent();
        }

        public Form_Create(string function, string path) : this()
        {
            Function = function;
            Path = path;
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

            string name = Txt_Name.Text.Trim();

            if (name.IndexOfAny(System.IO.Path.GetInvalidFileNameChars()) >= 0)
            {
                MessageBox.Show("The name contains invalid characters.");
                return;
            }

            CreatedPath = System.IO.Path.Combine(Path, name);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
