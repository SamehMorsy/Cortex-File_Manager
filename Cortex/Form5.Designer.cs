namespace Cortex
{
    partial class Form_RW
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Pnl_Header = new System.Windows.Forms.Panel();
            this.Lbl_ReadingWriting = new System.Windows.Forms.Label();
            this.Lbl_Path = new System.Windows.Forms.Label();
            this.Lbl_RW = new System.Windows.Forms.Label();
            this.Pnl_TextArea = new System.Windows.Forms.Panel();
            this.RTB_ReadWrite = new System.Windows.Forms.RichTextBox();
            this.Btn_Save = new System.Windows.Forms.Button();
            this.Pnl_Header.SuspendLayout();
            this.Pnl_TextArea.SuspendLayout();
            this.SuspendLayout();
            // 
            // Pnl_Header
            // 
            this.Pnl_Header.Controls.Add(this.Lbl_ReadingWriting);
            this.Pnl_Header.Controls.Add(this.Lbl_Path);
            this.Pnl_Header.Controls.Add(this.Lbl_RW);
            this.Pnl_Header.Dock = System.Windows.Forms.DockStyle.Top;
            this.Pnl_Header.Location = new System.Drawing.Point(0, 0);
            this.Pnl_Header.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Pnl_Header.Name = "Pnl_Header";
            this.Pnl_Header.Size = new System.Drawing.Size(617, 83);
            this.Pnl_Header.TabIndex = 0;
            // 
            // Lbl_ReadingWriting
            // 
            this.Lbl_ReadingWriting.AutoSize = true;
            this.Lbl_ReadingWriting.Location = new System.Drawing.Point(13, 45);
            this.Lbl_ReadingWriting.Name = "Lbl_ReadingWriting";
            this.Lbl_ReadingWriting.Size = new System.Drawing.Size(51, 20);
            this.Lbl_ReadingWriting.TabIndex = 2;
            this.Lbl_ReadingWriting.Text = "label1";
            // 
            // Lbl_Path
            // 
            this.Lbl_Path.AutoSize = true;
            this.Lbl_Path.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(159)))), ((int)(((byte)(69)))));
            this.Lbl_Path.Location = new System.Drawing.Point(102, 45);
            this.Lbl_Path.Name = "Lbl_Path";
            this.Lbl_Path.Size = new System.Drawing.Size(51, 20);
            this.Lbl_Path.TabIndex = 1;
            this.Lbl_Path.Text = "label1";
            // 
            // Lbl_RW
            // 
            this.Lbl_RW.AutoSize = true;
            this.Lbl_RW.Location = new System.Drawing.Point(13, 9);
            this.Lbl_RW.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Lbl_RW.Name = "Lbl_RW";
            this.Lbl_RW.Size = new System.Drawing.Size(51, 20);
            this.Lbl_RW.TabIndex = 0;
            this.Lbl_RW.Text = "label1";
            // 
            // Pnl_TextArea
            // 
            this.Pnl_TextArea.Controls.Add(this.RTB_ReadWrite);
            this.Pnl_TextArea.Dock = System.Windows.Forms.DockStyle.Top;
            this.Pnl_TextArea.Location = new System.Drawing.Point(0, 83);
            this.Pnl_TextArea.Name = "Pnl_TextArea";
            this.Pnl_TextArea.Size = new System.Drawing.Size(617, 440);
            this.Pnl_TextArea.TabIndex = 1;
            // 
            // RTB_ReadWrite
            // 
            this.RTB_ReadWrite.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(39)))), ((int)(((byte)(45)))));
            this.RTB_ReadWrite.Dock = System.Windows.Forms.DockStyle.Fill;
            this.RTB_ReadWrite.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(159)))), ((int)(((byte)(69)))));
            this.RTB_ReadWrite.Location = new System.Drawing.Point(0, 0);
            this.RTB_ReadWrite.Name = "RTB_ReadWrite";
            this.RTB_ReadWrite.Size = new System.Drawing.Size(617, 440);
            this.RTB_ReadWrite.TabIndex = 0;
            this.RTB_ReadWrite.Text = "";
            // 
            // Btn_Save
            // 
            this.Btn_Save.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(27)))), ((int)(((byte)(32)))));
            this.Btn_Save.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_Save.Location = new System.Drawing.Point(212, 539);
            this.Btn_Save.Name = "Btn_Save";
            this.Btn_Save.Size = new System.Drawing.Size(140, 34);
            this.Btn_Save.TabIndex = 2;
            this.Btn_Save.Text = "Save";
            this.Btn_Save.UseVisualStyleBackColor = false;
            // 
            // Form_RW
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(27)))), ((int)(((byte)(32)))));
            this.ClientSize = new System.Drawing.Size(617, 585);
            this.Controls.Add(this.Btn_Save);
            this.Controls.Add(this.Pnl_TextArea);
            this.Controls.Add(this.Pnl_Header);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(227)))), ((int)(((byte)(106)))));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form_RW";
            this.Text = "Read Write Interface";
            this.Load += new System.EventHandler(this.Form_RW_Load);
            this.Pnl_Header.ResumeLayout(false);
            this.Pnl_Header.PerformLayout();
            this.Pnl_TextArea.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel Pnl_Header;
        private System.Windows.Forms.Label Lbl_RW;
        private System.Windows.Forms.Label Lbl_Path;
        private System.Windows.Forms.Panel Pnl_TextArea;
        private System.Windows.Forms.RichTextBox RTB_ReadWrite;
        private System.Windows.Forms.Label Lbl_ReadingWriting;
        private System.Windows.Forms.Button Btn_Save;
    }
}