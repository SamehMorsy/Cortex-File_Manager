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
    public partial class Form_RW : System.Windows.Forms.Form
    {
        string Mode;
        string Path;



        public Form_RW()
        {
            InitializeComponent();
        }
        public Form_RW(string RW, string path) : this()
        {
            this.Mode = RW;
            this.Path = path;
        }
        private void Form_RW_Load(object sender, EventArgs e)
        {
           if (Mode == "Read")
            {
                Lbl_RW.Text = "Read Mode";
                Lbl_ReadingWriting.Text = "Reading At:";
                Lbl_Path.Text = Path;
                RTB_ReadWrite.ReadOnly = true;
            }
           else if (Mode == "Write")
            {
                Lbl_RW.Text = "Write Mode";
                Lbl_ReadingWriting.Text = "Writing In:";
                Lbl_Path.Text = Path;
                RTB_ReadWrite.ReadOnly = false;
            }
        }

    }
}
