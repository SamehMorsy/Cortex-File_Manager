namespace Cortex
{
    partial class Form_Create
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
            this.Lbl_Function = new System.Windows.Forms.Label();
            this.Lbl_Name = new System.Windows.Forms.Label();
            this.Txt_Name = new System.Windows.Forms.TextBox();
            this.Btn_Create = new System.Windows.Forms.Button();
            this.btn_Cancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Lbl_Function
            // 
            this.Lbl_Function.AutoSize = true;
            this.Lbl_Function.Location = new System.Drawing.Point(13, 22);
            this.Lbl_Function.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.Lbl_Function.Name = "Lbl_Function";
            this.Lbl_Function.Size = new System.Drawing.Size(70, 28);
            this.Lbl_Function.TabIndex = 0;
            this.Lbl_Function.Text = "label1";
            // 
            // Lbl_Name
            // 
            this.Lbl_Name.AutoSize = true;
            this.Lbl_Name.Location = new System.Drawing.Point(13, 69);
            this.Lbl_Name.Name = "Lbl_Name";
            this.Lbl_Name.Size = new System.Drawing.Size(68, 28);
            this.Lbl_Name.TabIndex = 1;
            this.Lbl_Name.Text = "Name";
            // 
            // Txt_Name
            // 
            this.Txt_Name.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(39)))), ((int)(((byte)(45)))));
            this.Txt_Name.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Txt_Name.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(159)))), ((int)(((byte)(69)))));
            this.Txt_Name.Location = new System.Drawing.Point(18, 101);
            this.Txt_Name.Name = "Txt_Name";
            this.Txt_Name.Size = new System.Drawing.Size(439, 34);
            this.Txt_Name.TabIndex = 2;
            // 
            // Btn_Create
            // 
            this.Btn_Create.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(27)))), ((int)(((byte)(32)))));
            this.Btn_Create.Location = new System.Drawing.Point(55, 160);
            this.Btn_Create.Name = "Btn_Create";
            this.Btn_Create.Size = new System.Drawing.Size(109, 40);
            this.Btn_Create.TabIndex = 3;
            this.Btn_Create.Text = "Create";
            this.Btn_Create.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.Btn_Create.UseVisualStyleBackColor = false;
            this.Btn_Create.Click += new System.EventHandler(this.Btn_Create_Click);
            // 
            // btn_Cancel
            // 
            this.btn_Cancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(27)))), ((int)(((byte)(32)))));
            this.btn_Cancel.Location = new System.Drawing.Point(313, 160);
            this.btn_Cancel.Name = "btn_Cancel";
            this.btn_Cancel.Size = new System.Drawing.Size(109, 40);
            this.btn_Cancel.TabIndex = 4;
            this.btn_Cancel.Text = "Cancel";
            this.btn_Cancel.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_Cancel.UseVisualStyleBackColor = false;
            this.btn_Cancel.Click += new System.EventHandler(this.btn_Cancel_Click);
            // 
            // Form_Create
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 28F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(27)))), ((int)(((byte)(32)))));
            this.ClientSize = new System.Drawing.Size(480, 221);
            this.Controls.Add(this.btn_Cancel);
            this.Controls.Add(this.Btn_Create);
            this.Controls.Add(this.Txt_Name);
            this.Controls.Add(this.Lbl_Name);
            this.Controls.Add(this.Lbl_Function);
            this.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(227)))), ((int)(((byte)(106)))));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form_Create";
            this.Text = "Create New Item";
            this.Load += new System.EventHandler(this.Form_Create_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Lbl_Function;
        private System.Windows.Forms.Label Lbl_Name;
        private System.Windows.Forms.TextBox Txt_Name;
        private System.Windows.Forms.Button Btn_Create;
        private System.Windows.Forms.Button btn_Cancel;
    }
}