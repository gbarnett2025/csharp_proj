namespace TestProject
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBox_messages = new TextBox();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            tableLayoutPanel1 = new TableLayoutPanel();
            textBox_send = new TextBox();
            btn_clear = new Button();
            btn_term_send = new Button();
            tabPage2 = new TabPage();
            btn_serPort_Close = new Button();
            btn_serPort_Open = new Button();
            comboBox_serPort_ports = new ComboBox();
            btn_serPort_GetPorts = new Button();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            tabPage2.SuspendLayout();
            SuspendLayout();
            // 
            // textBox_messages
            // 
            tableLayoutPanel1.SetColumnSpan(textBox_messages, 2);
            textBox_messages.Dock = DockStyle.Fill;
            textBox_messages.Location = new Point(3, 3);
            textBox_messages.Multiline = true;
            textBox_messages.Name = "textBox_messages";
            textBox_messages.ScrollBars = ScrollBars.Both;
            textBox_messages.Size = new Size(962, 526);
            textBox_messages.TabIndex = 0;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(982, 803);
            tabControl1.TabIndex = 1;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(tableLayoutPanel1);
            tabPage1.Location = new Point(4, 32);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(974, 767);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Terminal";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(btn_clear, 1, 1);
            tableLayoutPanel1.Controls.Add(btn_term_send, 0, 3);
            tableLayoutPanel1.Controls.Add(textBox_send, 0, 2);
            tableLayoutPanel1.Controls.Add(textBox_messages, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(3, 3);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 4;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 70F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.Size = new Size(968, 761);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // textBox_send
            // 
            tableLayoutPanel1.SetColumnSpan(textBox_send, 2);
            textBox_send.Dock = DockStyle.Bottom;
            textBox_send.Location = new Point(3, 651);
            textBox_send.Name = "textBox_send";
            textBox_send.Size = new Size(962, 30);
            textBox_send.TabIndex = 2;
            // 
            // btn_clear
            // 
            btn_clear.Dock = DockStyle.Right;
            btn_clear.Location = new Point(871, 535);
            btn_clear.Margin = new Padding(3, 3, 3, 10);
            btn_clear.Name = "btn_clear";
            btn_clear.Size = new Size(94, 63);
            btn_clear.TabIndex = 4;
            btn_clear.Text = "Clear";
            btn_clear.UseVisualStyleBackColor = true;
            btn_clear.Click += btn_clear_Click;
            // 
            // btn_term_send
            // 
            btn_term_send.Location = new Point(3, 687);
            btn_term_send.Name = "btn_term_send";
            btn_term_send.Size = new Size(111, 40);
            btn_term_send.TabIndex = 1;
            btn_term_send.Text = "Send";
            btn_term_send.UseVisualStyleBackColor = true;
            btn_term_send.Click += btn_term_send_Click;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(btn_serPort_Close);
            tabPage2.Controls.Add(btn_serPort_Open);
            tabPage2.Controls.Add(comboBox_serPort_ports);
            tabPage2.Controls.Add(btn_serPort_GetPorts);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(974, 770);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Serial Port";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // btn_serPort_Close
            // 
            btn_serPort_Close.Location = new Point(98, 229);
            btn_serPort_Close.Name = "btn_serPort_Close";
            btn_serPort_Close.Size = new Size(149, 35);
            btn_serPort_Close.TabIndex = 3;
            btn_serPort_Close.Text = "Close";
            btn_serPort_Close.UseVisualStyleBackColor = true;
            btn_serPort_Close.Click += btn_serPort_Close_Click;
            // 
            // btn_serPort_Open
            // 
            btn_serPort_Open.Location = new Point(98, 160);
            btn_serPort_Open.Name = "btn_serPort_Open";
            btn_serPort_Open.Size = new Size(149, 36);
            btn_serPort_Open.TabIndex = 2;
            btn_serPort_Open.Text = "Open";
            btn_serPort_Open.UseVisualStyleBackColor = true;
            btn_serPort_Open.Click += btn_serPort_Open_Click;
            // 
            // comboBox_serPort_ports
            // 
            comboBox_serPort_ports.FormattingEnabled = true;
            comboBox_serPort_ports.Location = new Point(293, 93);
            comboBox_serPort_ports.Name = "comboBox_serPort_ports";
            comboBox_serPort_ports.Size = new Size(291, 31);
            comboBox_serPort_ports.TabIndex = 1;
            // 
            // btn_serPort_GetPorts
            // 
            btn_serPort_GetPorts.Location = new Point(98, 83);
            btn_serPort_GetPorts.Name = "btn_serPort_GetPorts";
            btn_serPort_GetPorts.Size = new Size(149, 41);
            btn_serPort_GetPorts.TabIndex = 0;
            btn_serPort_GetPorts.Text = "Get COM Ports";
            btn_serPort_GetPorts.UseVisualStyleBackColor = true;
            btn_serPort_GetPorts.Click += btn_serPort_GetPorts_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 803);
            Controls.Add(tabControl1);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MaximumSize = new Size(1000, 850);
            MinimumSize = new Size(1000, 850);
            Name = "MainForm";
            RightToLeftLayout = true;
            Text = "Serial COM test project";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            tabPage2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TextBox textBox_messages;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Button btn_serPort_Close;
        private Button btn_serPort_Open;
        private ComboBox comboBox_serPort_ports;
        private Button btn_serPort_GetPorts;
        private TextBox textBox_send;
        private Button btn_term_send;
        private TableLayoutPanel tableLayoutPanel1;
        private Button btn_clear;
    }
}
