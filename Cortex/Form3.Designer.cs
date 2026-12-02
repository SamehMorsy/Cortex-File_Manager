namespace Cortex
{
    partial class Form_Operation_Center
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
            this.Tab_Control = new System.Windows.Forms.TabControl();
            this.Tab_Page_Monitor = new System.Windows.Forms.TabPage();
            this.Pnl_Main = new System.Windows.Forms.Panel();
            this.DGV_Operations = new System.Windows.Forms.DataGridView();
            this.Clm_Operation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Clm_Source = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Clm_Destination = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Clm_Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Clm_Progress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Clm_Started = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Clm_Completed = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Clm_Message = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Pnl_Footer = new System.Windows.Forms.Panel();
            this.Btn_Refresh_Operation = new System.Windows.Forms.Button();
            this.Btn_Cancel_Operation = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.Operation_Progress_Bar = new System.Windows.Forms.ProgressBar();
            this.Pnl_Header = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.Lbl_Total = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.Lbl_Completed = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.Lbl_Running = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.Lbl_Operation_Title = new System.Windows.Forms.Label();
            this.Tab_Page_History = new System.Windows.Forms.TabPage();
            this.Pnl_Log_Main = new System.Windows.Forms.Panel();
            this.RTB_Logs = new System.Windows.Forms.RichTextBox();
            this.Pnl_Log_Header = new System.Windows.Forms.Panel();
            this.Btn_Refresh_Logs = new System.Windows.Forms.Button();
            this.Btn_Clear = new System.Windows.Forms.Button();
            this.Tab_Control.SuspendLayout();
            this.Tab_Page_Monitor.SuspendLayout();
            this.Pnl_Main.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Operations)).BeginInit();
            this.Pnl_Footer.SuspendLayout();
            this.Pnl_Header.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.Tab_Page_History.SuspendLayout();
            this.Pnl_Log_Main.SuspendLayout();
            this.Pnl_Log_Header.SuspendLayout();
            this.SuspendLayout();
            // 
            // Tab_Control
            // 
            this.Tab_Control.Controls.Add(this.Tab_Page_Monitor);
            this.Tab_Control.Controls.Add(this.Tab_Page_History);
            this.Tab_Control.Location = new System.Drawing.Point(13, 8);
            this.Tab_Control.Name = "Tab_Control";
            this.Tab_Control.SelectedIndex = 0;
            this.Tab_Control.Size = new System.Drawing.Size(978, 616);
            this.Tab_Control.TabIndex = 0;
            // 
            // Tab_Page_Monitor
            // 
            this.Tab_Page_Monitor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(27)))), ((int)(((byte)(32)))));
            this.Tab_Page_Monitor.Controls.Add(this.Pnl_Main);
            this.Tab_Page_Monitor.Controls.Add(this.Pnl_Footer);
            this.Tab_Page_Monitor.Controls.Add(this.Pnl_Header);
            this.Tab_Page_Monitor.Location = new System.Drawing.Point(4, 32);
            this.Tab_Page_Monitor.Name = "Tab_Page_Monitor";
            this.Tab_Page_Monitor.Padding = new System.Windows.Forms.Padding(3);
            this.Tab_Page_Monitor.Size = new System.Drawing.Size(970, 580);
            this.Tab_Page_Monitor.TabIndex = 0;
            this.Tab_Page_Monitor.Text = "Task Monitor";
            // 
            // Pnl_Main
            // 
            this.Pnl_Main.Controls.Add(this.DGV_Operations);
            this.Pnl_Main.Location = new System.Drawing.Point(7, 125);
            this.Pnl_Main.Name = "Pnl_Main";
            this.Pnl_Main.Size = new System.Drawing.Size(952, 355);
            this.Pnl_Main.TabIndex = 2;
            // 
            // DGV_Operations
            // 
            this.DGV_Operations.AllowUserToAddRows = false;
            this.DGV_Operations.AllowUserToDeleteRows = false;
            this.DGV_Operations.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DGV_Operations.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(27)))), ((int)(((byte)(32)))));
            this.DGV_Operations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_Operations.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Clm_Operation,
            this.Clm_Source,
            this.Clm_Destination,
            this.Clm_Status,
            this.Clm_Progress,
            this.Clm_Started,
            this.Clm_Completed,
            this.Clm_Message});
            this.DGV_Operations.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DGV_Operations.Location = new System.Drawing.Point(0, 0);
            this.DGV_Operations.Name = "DGV_Operations";
            this.DGV_Operations.RowHeadersWidth = 51;
            this.DGV_Operations.RowTemplate.Height = 24;
            this.DGV_Operations.Size = new System.Drawing.Size(952, 355);
            this.DGV_Operations.TabIndex = 0;
            this.DGV_Operations.SelectionChanged += new System.EventHandler(this.DGV_Operations_SelectionChanged);
            // 
            // Clm_Operation
            // 
            this.Clm_Operation.HeaderText = "Operation";
            this.Clm_Operation.MinimumWidth = 6;
            this.Clm_Operation.Name = "Clm_Operation";
            this.Clm_Operation.ReadOnly = true;
            // 
            // Clm_Source
            // 
            this.Clm_Source.HeaderText = "Source";
            this.Clm_Source.MinimumWidth = 6;
            this.Clm_Source.Name = "Clm_Source";
            this.Clm_Source.ReadOnly = true;
            // 
            // Clm_Destination
            // 
            this.Clm_Destination.HeaderText = "Destination";
            this.Clm_Destination.MinimumWidth = 6;
            this.Clm_Destination.Name = "Clm_Destination";
            this.Clm_Destination.ReadOnly = true;
            // 
            // Clm_Status
            // 
            this.Clm_Status.HeaderText = "Status";
            this.Clm_Status.MinimumWidth = 6;
            this.Clm_Status.Name = "Clm_Status";
            this.Clm_Status.ReadOnly = true;
            // 
            // Clm_Progress
            // 
            this.Clm_Progress.HeaderText = "Progress";
            this.Clm_Progress.MinimumWidth = 6;
            this.Clm_Progress.Name = "Clm_Progress";
            this.Clm_Progress.ReadOnly = true;
            // 
            // Clm_Started
            // 
            this.Clm_Started.HeaderText = "Started";
            this.Clm_Started.MinimumWidth = 6;
            this.Clm_Started.Name = "Clm_Started";
            this.Clm_Started.ReadOnly = true;
            // 
            // Clm_Completed
            // 
            this.Clm_Completed.HeaderText = "Completed";
            this.Clm_Completed.MinimumWidth = 6;
            this.Clm_Completed.Name = "Clm_Completed";
            this.Clm_Completed.ReadOnly = true;
            // 
            // Clm_Message
            // 
            this.Clm_Message.HeaderText = "Message";
            this.Clm_Message.MinimumWidth = 6;
            this.Clm_Message.Name = "Clm_Message";
            this.Clm_Message.ReadOnly = true;
            // 
            // Pnl_Footer
            // 
            this.Pnl_Footer.Controls.Add(this.Btn_Refresh_Operation);
            this.Pnl_Footer.Controls.Add(this.Btn_Cancel_Operation);
            this.Pnl_Footer.Controls.Add(this.label4);
            this.Pnl_Footer.Controls.Add(this.Operation_Progress_Bar);
            this.Pnl_Footer.Location = new System.Drawing.Point(6, 486);
            this.Pnl_Footer.Name = "Pnl_Footer";
            this.Pnl_Footer.Size = new System.Drawing.Size(953, 80);
            this.Pnl_Footer.TabIndex = 1;
            // 
            // Btn_Refresh_Operation
            // 
            this.Btn_Refresh_Operation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(27)))), ((int)(((byte)(32)))));
            this.Btn_Refresh_Operation.Location = new System.Drawing.Point(703, 19);
            this.Btn_Refresh_Operation.Name = "Btn_Refresh_Operation";
            this.Btn_Refresh_Operation.Size = new System.Drawing.Size(193, 39);
            this.Btn_Refresh_Operation.TabIndex = 3;
            this.Btn_Refresh_Operation.Text = "Refresh Operations";
            this.Btn_Refresh_Operation.UseVisualStyleBackColor = false;
            // 
            // Btn_Cancel_Operation
            // 
            this.Btn_Cancel_Operation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(27)))), ((int)(((byte)(32)))));
            this.Btn_Cancel_Operation.Location = new System.Drawing.Point(500, 19);
            this.Btn_Cancel_Operation.Name = "Btn_Cancel_Operation";
            this.Btn_Cancel_Operation.Size = new System.Drawing.Size(167, 39);
            this.Btn_Cancel_Operation.TabIndex = 2;
            this.Btn_Cancel_Operation.Text = "Cancel Operation";
            this.Btn_Cancel_Operation.UseVisualStyleBackColor = false;
            this.Btn_Cancel_Operation.Click += new System.EventHandler(this.Btn_Cancel_Operation_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(16, 8);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(157, 23);
            this.label4.TabIndex = 1;
            this.label4.Text = "Current Operation";
            // 
            // Operation_Progress_Bar
            // 
            this.Operation_Progress_Bar.Location = new System.Drawing.Point(9, 44);
            this.Operation_Progress_Bar.Name = "Operation_Progress_Bar";
            this.Operation_Progress_Bar.Size = new System.Drawing.Size(434, 23);
            this.Operation_Progress_Bar.TabIndex = 0;
            // 
            // Pnl_Header
            // 
            this.Pnl_Header.Controls.Add(this.panel3);
            this.Pnl_Header.Controls.Add(this.panel2);
            this.Pnl_Header.Controls.Add(this.panel1);
            this.Pnl_Header.Controls.Add(this.Lbl_Operation_Title);
            this.Pnl_Header.Location = new System.Drawing.Point(7, 7);
            this.Pnl_Header.Name = "Pnl_Header";
            this.Pnl_Header.Size = new System.Drawing.Size(952, 111);
            this.Pnl_Header.TabIndex = 0;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.Lbl_Total);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Location = new System.Drawing.Point(739, 31);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(203, 69);
            this.panel3.TabIndex = 2;
            // 
            // Lbl_Total
            // 
            this.Lbl_Total.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(245)))), ((int)(((byte)(233)))));
            this.Lbl_Total.Location = new System.Drawing.Point(100, 4);
            this.Lbl_Total.Name = "Lbl_Total";
            this.Lbl_Total.Size = new System.Drawing.Size(56, 56);
            this.Lbl_Total.TabIndex = 2;
            this.Lbl_Total.Text = "label6";
            this.Lbl_Total.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(3, 4);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(49, 23);
            this.label3.TabIndex = 1;
            this.label3.Text = "Total";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.Lbl_Completed);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Location = new System.Drawing.Point(372, 31);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(203, 69);
            this.panel2.TabIndex = 2;
            // 
            // Lbl_Completed
            // 
            this.Lbl_Completed.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(245)))), ((int)(((byte)(233)))));
            this.Lbl_Completed.Location = new System.Drawing.Point(108, 4);
            this.Lbl_Completed.Name = "Lbl_Completed";
            this.Lbl_Completed.Size = new System.Drawing.Size(56, 56);
            this.Lbl_Completed.TabIndex = 2;
            this.Lbl_Completed.Text = "label5";
            this.Lbl_Completed.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(3, 4);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(99, 23);
            this.label2.TabIndex = 1;
            this.label2.Text = "Completed";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.Lbl_Running);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(9, 31);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(203, 69);
            this.panel1.TabIndex = 1;
            // 
            // Lbl_Running
            // 
            this.Lbl_Running.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(245)))), ((int)(((byte)(233)))));
            this.Lbl_Running.Location = new System.Drawing.Point(100, 4);
            this.Lbl_Running.Name = "Lbl_Running";
            this.Lbl_Running.Size = new System.Drawing.Size(56, 56);
            this.Lbl_Running.TabIndex = 1;
            this.Lbl_Running.Text = "label4";
            this.Lbl_Running.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(4, 4);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(77, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "Running";
            // 
            // Lbl_Operation_Title
            // 
            this.Lbl_Operation_Title.AutoSize = true;
            this.Lbl_Operation_Title.Location = new System.Drawing.Point(5, 5);
            this.Lbl_Operation_Title.Name = "Lbl_Operation_Title";
            this.Lbl_Operation_Title.Size = new System.Drawing.Size(168, 23);
            this.Lbl_Operation_Title.TabIndex = 0;
            this.Lbl_Operation_Title.Text = "Operations Monitor";
            // 
            // Tab_Page_History
            // 
            this.Tab_Page_History.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(27)))), ((int)(((byte)(32)))));
            this.Tab_Page_History.Controls.Add(this.Pnl_Log_Main);
            this.Tab_Page_History.Controls.Add(this.Pnl_Log_Header);
            this.Tab_Page_History.Location = new System.Drawing.Point(4, 32);
            this.Tab_Page_History.Name = "Tab_Page_History";
            this.Tab_Page_History.Padding = new System.Windows.Forms.Padding(3);
            this.Tab_Page_History.Size = new System.Drawing.Size(970, 580);
            this.Tab_Page_History.TabIndex = 1;
            this.Tab_Page_History.Text = "Activity History";
            // 
            // Pnl_Log_Main
            // 
            this.Pnl_Log_Main.Controls.Add(this.RTB_Logs);
            this.Pnl_Log_Main.Location = new System.Drawing.Point(7, 80);
            this.Pnl_Log_Main.Name = "Pnl_Log_Main";
            this.Pnl_Log_Main.Size = new System.Drawing.Size(951, 494);
            this.Pnl_Log_Main.TabIndex = 1;
            // 
            // RTB_Logs
            // 
            this.RTB_Logs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(39)))), ((int)(((byte)(45)))));
            this.RTB_Logs.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.RTB_Logs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.RTB_Logs.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(242)))), ((int)(((byte)(237)))));
            this.RTB_Logs.Location = new System.Drawing.Point(0, 0);
            this.RTB_Logs.Name = "RTB_Logs";
            this.RTB_Logs.ReadOnly = true;
            this.RTB_Logs.Size = new System.Drawing.Size(951, 494);
            this.RTB_Logs.TabIndex = 0;
            this.RTB_Logs.Text = "";
            // 
            // Pnl_Log_Header
            // 
            this.Pnl_Log_Header.Controls.Add(this.Btn_Refresh_Logs);
            this.Pnl_Log_Header.Controls.Add(this.Btn_Clear);
            this.Pnl_Log_Header.Location = new System.Drawing.Point(7, 6);
            this.Pnl_Log_Header.Name = "Pnl_Log_Header";
            this.Pnl_Log_Header.Size = new System.Drawing.Size(981, 68);
            this.Pnl_Log_Header.TabIndex = 0;
            // 
            // Btn_Refresh_Logs
            // 
            this.Btn_Refresh_Logs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(27)))), ((int)(((byte)(32)))));
            this.Btn_Refresh_Logs.Location = new System.Drawing.Point(576, 12);
            this.Btn_Refresh_Logs.Name = "Btn_Refresh_Logs";
            this.Btn_Refresh_Logs.Size = new System.Drawing.Size(212, 40);
            this.Btn_Refresh_Logs.TabIndex = 1;
            this.Btn_Refresh_Logs.Text = "Refreh Logs";
            this.Btn_Refresh_Logs.UseVisualStyleBackColor = false;
            this.Btn_Refresh_Logs.Click += new System.EventHandler(this.Btn_Refresh_Logs_Click);
            // 
            // Btn_Clear
            // 
            this.Btn_Clear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(27)))), ((int)(((byte)(32)))));
            this.Btn_Clear.Location = new System.Drawing.Point(195, 12);
            this.Btn_Clear.Name = "Btn_Clear";
            this.Btn_Clear.Size = new System.Drawing.Size(212, 40);
            this.Btn_Clear.TabIndex = 0;
            this.Btn_Clear.Text = "Clear Logs";
            this.Btn_Clear.UseVisualStyleBackColor = false;
            this.Btn_Clear.Click += new System.EventHandler(this.Btn_Clear_Click);
            // 
            // Form_Operation_Center
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(27)))), ((int)(((byte)(32)))));
            this.ClientSize = new System.Drawing.Size(994, 629);
            this.Controls.Add(this.Tab_Control);
            this.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(183)))), ((int)(((byte)(227)))), ((int)(((byte)(106)))));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form_Operation_Center";
            this.Text = "Operation Center";
            this.Tab_Control.ResumeLayout(false);
            this.Tab_Page_Monitor.ResumeLayout(false);
            this.Pnl_Main.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DGV_Operations)).EndInit();
            this.Pnl_Footer.ResumeLayout(false);
            this.Pnl_Footer.PerformLayout();
            this.Pnl_Header.ResumeLayout(false);
            this.Pnl_Header.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.Tab_Page_History.ResumeLayout(false);
            this.Pnl_Log_Main.ResumeLayout(false);
            this.Pnl_Log_Header.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl Tab_Control;
        private System.Windows.Forms.TabPage Tab_Page_Monitor;
        private System.Windows.Forms.TabPage Tab_Page_History;
        private System.Windows.Forms.Panel Pnl_Main;
        private System.Windows.Forms.Panel Pnl_Footer;
        private System.Windows.Forms.Panel Pnl_Header;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label Lbl_Operation_Title;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label Lbl_Total;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label Lbl_Completed;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label Lbl_Running;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView DGV_Operations;
        private System.Windows.Forms.DataGridViewTextBoxColumn Clm_Operation;
        private System.Windows.Forms.DataGridViewTextBoxColumn Clm_Source;
        private System.Windows.Forms.DataGridViewTextBoxColumn Clm_Destination;
        private System.Windows.Forms.DataGridViewTextBoxColumn Clm_Status;
        private System.Windows.Forms.DataGridViewTextBoxColumn Clm_Progress;
        private System.Windows.Forms.DataGridViewTextBoxColumn Clm_Started;
        private System.Windows.Forms.DataGridViewTextBoxColumn Clm_Completed;
        private System.Windows.Forms.DataGridViewTextBoxColumn Clm_Message;
        private System.Windows.Forms.Button Btn_Cancel_Operation;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ProgressBar Operation_Progress_Bar;
        private System.Windows.Forms.Button Btn_Refresh_Operation;
        private System.Windows.Forms.Panel Pnl_Log_Main;
        private System.Windows.Forms.Panel Pnl_Log_Header;
        private System.Windows.Forms.RichTextBox RTB_Logs;
        private System.Windows.Forms.Button Btn_Refresh_Logs;
        private System.Windows.Forms.Button Btn_Clear;
    }
}