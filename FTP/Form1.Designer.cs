namespace FTP
{
    partial class Form1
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panel1 = new Panel();
            label1 = new Label();
            sideTop_panel = new Panel();
            panel9 = new Panel();
            ShowDateTime = new Label();
            username_handller = new Label();
            StopBtn = new Button();
            StartBtn = new Button();
            panel2 = new Panel();
            Excludedbtn = new Button();
            Includedbtn = new Button();
            label5 = new Label();
            Excluded = new CheckedListBox();
            Included = new CheckedListBox();
            panel5 = new Panel();
            label4 = new Label();
            showremaingintime = new Label();
            minutes = new RadioButton();
            duration = new TextBox();
            daily = new RadioButton();
            hourly = new RadioButton();
            notifyIcon = new NotifyIcon(components);
            Closed = new Button();
            label3 = new Label();
            pictureBox1 = new PictureBox();
            panel3 = new Panel();
            panel_marquee = new Panel();
            label_marquee = new Label();
            minimized = new Button();
            t = new System.Windows.Forms.Timer(components);
            panel4 = new Panel();
            getappBuild = new Label();
            copyright = new Label();
            create_Profile1 = new Create_Profile();
            explorer1 = new Explorer();
            ftP_ViewGrid1 = new FTP_ViewGrid();
            panel1.SuspendLayout();
            panel9.SuspendLayout();
            panel2.SuspendLayout();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel3.SuspendLayout();
            panel_marquee.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(236, 249, 255);
            panel1.Controls.Add(label1);
            panel1.ForeColor = SystemColors.ControlLightLight;
            panel1.Location = new Point(0, 61);
            panel1.Name = "panel1";
            panel1.RightToLeft = RightToLeft.Yes;
            panel1.Size = new Size(213, 138);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.BackColor = Color.FromArgb(99, 171, 242);
            label1.BorderStyle = BorderStyle.FixedSingle;
            label1.FlatStyle = FlatStyle.Flat;
            label1.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.FromArgb(244, 255, 255);
            label1.Location = new Point(0, 1);
            label1.Name = "label1";
            label1.Size = new Size(213, 23);
            label1.TabIndex = 0;
            label1.Text = "PROFILE";
            label1.TextAlign = ContentAlignment.MiddleRight;
            label1.Click += label1_Click;
            label1.Paint += label1_Paint;
            // 
            // sideTop_panel
            // 
            sideTop_panel.BackColor = Color.FromArgb(236, 249, 255);
            sideTop_panel.Location = new Point(-1, 28);
            sideTop_panel.Name = "sideTop_panel";
            sideTop_panel.Size = new Size(214, 34);
            sideTop_panel.TabIndex = 50;
            // 
            // panel9
            // 
            panel9.BackColor = Color.FromArgb(236, 249, 255);
            panel9.Controls.Add(ShowDateTime);
            panel9.Controls.Add(username_handller);
            panel9.Controls.Add(StopBtn);
            panel9.Controls.Add(StartBtn);
            panel9.Location = new Point(217, 26);
            panel9.Name = "panel9";
            panel9.Size = new Size(808, 36);
            panel9.TabIndex = 52;
            // 
            // ShowDateTime
            // 
            ShowDateTime.AutoSize = true;
            ShowDateTime.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point);
            ShowDateTime.ForeColor = Color.FromArgb(99, 171, 242);
            ShowDateTime.Location = new Point(475, 10);
            ShowDateTime.Name = "ShowDateTime";
            ShowDateTime.Size = new Size(63, 15);
            ShowDateTime.TabIndex = 5;
            ShowDateTime.Text = "datetime";
            ShowDateTime.TextAlign = ContentAlignment.MiddleCenter;
            ShowDateTime.Click += ShowDateTime_Click;
            // 
            // username_handller
            // 
            username_handller.AutoSize = true;
            username_handller.Location = new Point(885, 34);
            username_handller.Name = "username_handller";
            username_handller.Size = new Size(0, 15);
            username_handller.TabIndex = 4;
            // 
            // StopBtn
            // 
            StopBtn.BackColor = Color.FromArgb(224, 242, 251);
            StopBtn.Enabled = false;
            StopBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            StopBtn.ForeColor = Color.FromArgb(79, 79, 79);
            StopBtn.Location = new Point(103, 3);
            StopBtn.Name = "StopBtn";
            StopBtn.Size = new Size(100, 30);
            StopBtn.TabIndex = 1;
            StopBtn.Text = "Cancel";
            StopBtn.UseVisualStyleBackColor = false;
            StopBtn.Click += StopBtn_Click;
            StopBtn.Paint += StopBtn_Paint;
            // 
            // StartBtn
            // 
            StartBtn.BackColor = Color.FromArgb(224, 242, 251);
            StartBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            StartBtn.ForeColor = Color.FromArgb(79, 79, 79);
            StartBtn.Location = new Point(1, 3);
            StartBtn.Name = "StartBtn";
            StartBtn.Size = new Size(100, 30);
            StartBtn.TabIndex = 0;
            StartBtn.Text = "Start";
            StartBtn.UseVisualStyleBackColor = false;
            StartBtn.Click += StartBtn_Click_1;
            StartBtn.Paint += StartBtn_Paint;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(236, 249, 255);
            panel2.Controls.Add(Excludedbtn);
            panel2.Controls.Add(Includedbtn);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(Excluded);
            panel2.Controls.Add(Included);
            panel2.Controls.Add(panel5);
            panel2.Controls.Add(showremaingintime);
            panel2.Controls.Add(minutes);
            panel2.Controls.Add(duration);
            panel2.Controls.Add(daily);
            panel2.Controls.Add(hourly);
            panel2.ForeColor = SystemColors.ControlLightLight;
            panel2.Location = new Point(0, 200);
            panel2.Name = "panel2";
            panel2.RightToLeft = RightToLeft.No;
            panel2.Size = new Size(213, 480);
            panel2.TabIndex = 1;
            // 
            // Excludedbtn
            // 
            Excludedbtn.Enabled = false;
            Excludedbtn.FlatStyle = FlatStyle.Flat;
            Excludedbtn.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point);
            Excludedbtn.ForeColor = Color.FromArgb(79, 79, 79);
            Excludedbtn.Location = new Point(107, 274);
            Excludedbtn.Margin = new Padding(0);
            Excludedbtn.Name = "Excludedbtn";
            Excludedbtn.Size = new Size(106, 23);
            Excludedbtn.TabIndex = 11;
            Excludedbtn.Text = ">> Excluded ";
            Excludedbtn.UseVisualStyleBackColor = true;
            Excludedbtn.Click += Excludedbtn_Click;
            Excludedbtn.Paint += DisabledBTN_Paint;
            // 
            // Includedbtn
            // 
            Includedbtn.Enabled = false;
            Includedbtn.FlatStyle = FlatStyle.Flat;
            Includedbtn.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point);
            Includedbtn.ForeColor = Color.FromArgb(79, 79, 79);
            Includedbtn.Location = new Point(1, 274);
            Includedbtn.Margin = new Padding(0);
            Includedbtn.Name = "Includedbtn";
            Includedbtn.Size = new Size(105, 23);
            Includedbtn.TabIndex = 10;
            Includedbtn.Text = "Included <<";
            Includedbtn.UseVisualStyleBackColor = true;
            Includedbtn.Click += Includedbtn_Click;
            Includedbtn.Paint += DisabledBTN_Paint;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.FromArgb(138, 91, 222);
            label5.Location = new Point(25, 279);
            label5.Name = "label5";
            label5.Size = new Size(54, 15);
            label5.TabIndex = 8;
            label5.Text = "Excluded";
            // 
            // Excluded
            // 
            Excluded.BackColor = Color.FromArgb(236, 249, 255);
            Excluded.CheckOnClick = true;
            Excluded.Enabled = false;
            Excluded.ForeColor = Color.FromArgb(79, 79, 79);
            Excluded.FormattingEnabled = true;
            Excluded.IntegralHeight = false;
            Excluded.Location = new Point(107, 297);
            Excluded.Name = "Excluded";
            Excluded.Size = new Size(106, 184);
            Excluded.TabIndex = 7;
            Excluded.ThreeDCheckBoxes = true;
            // 
            // Included
            // 
            Included.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Included.BackColor = Color.FromArgb(236, 249, 255);
            Included.CheckOnClick = true;
            Included.Enabled = false;
            Included.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point);
            Included.ForeColor = Color.FromArgb(79, 79, 79);
            Included.FormattingEnabled = true;
            Included.IntegralHeight = false;
            Included.Location = new Point(0, 297);
            Included.Name = "Included";
            Included.Size = new Size(106, 184);
            Included.TabIndex = 6;
            Included.ThreeDCheckBoxes = true;
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(224, 242, 251);
            panel5.Controls.Add(label4);
            panel5.ForeColor = Color.FromArgb(126, 128, 227);
            panel5.Location = new Point(0, 234);
            panel5.Name = "panel5";
            panel5.Size = new Size(213, 40);
            panel5.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point);
            label4.ForeColor = Color.FromArgb(79, 79, 79);
            label4.Location = new Point(39, 9);
            label4.Name = "label4";
            label4.Size = new Size(143, 23);
            label4.TabIndex = 0;
            label4.Text = "File Exlusion/Inclusion";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            label4.UseCompatibleTextRendering = true;
            // 
            // showremaingintime
            // 
            showremaingintime.FlatStyle = FlatStyle.System;
            showremaingintime.Font = new Font("Niagara Engraved", 65.25F, FontStyle.Bold, GraphicsUnit.Point);
            showremaingintime.ForeColor = Color.FromArgb(43, 43, 63);
            showremaingintime.Location = new Point(3, 137);
            showremaingintime.Margin = new Padding(0);
            showremaingintime.Name = "showremaingintime";
            showremaingintime.Size = new Size(207, 93);
            showremaingintime.TabIndex = 0;
            showremaingintime.Text = "NOT SET!";
            showremaingintime.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // minutes
            // 
            minutes.Enabled = false;
            minutes.FlatAppearance.BorderColor = Color.MintCream;
            minutes.FlatAppearance.CheckedBackColor = Color.MintCream;
            minutes.FlatAppearance.MouseOverBackColor = Color.MintCream;
            minutes.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            minutes.ForeColor = Color.FromArgb(79, 79, 79);
            minutes.Location = new Point(110, 51);
            minutes.Name = "minutes";
            minutes.RightToLeft = RightToLeft.No;
            minutes.Size = new Size(83, 28);
            minutes.TabIndex = 4;
            minutes.TabStop = true;
            minutes.Text = "Minute";
            minutes.UseVisualStyleBackColor = true;
            minutes.Paint += DisabledBTN_Paint;
            // 
            // duration
            // 
            duration.BackColor = SystemColors.InactiveCaption;
            duration.BorderStyle = BorderStyle.None;
            duration.Enabled = false;
            duration.Font = new Font("Segoe UI Black", 15F, FontStyle.Bold, GraphicsUnit.Point);
            duration.Location = new Point(112, 96);
            duration.MaxLength = 2;
            duration.Name = "duration";
            duration.ShortcutsEnabled = false;
            duration.Size = new Size(70, 27);
            duration.TabIndex = 0;
            duration.TextAlign = HorizontalAlignment.Center;
            duration.TextChanged += duration_TextChanged;
            duration.KeyPress += duration_KeyPress;
            // 
            // daily
            // 
            daily.Enabled = false;
            daily.FlatAppearance.BorderColor = Color.MintCream;
            daily.FlatAppearance.CheckedBackColor = Color.MintCream;
            daily.FlatAppearance.MouseOverBackColor = Color.MintCream;
            daily.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            daily.ForeColor = Color.FromArgb(79, 79, 79);
            daily.Location = new Point(12, 96);
            daily.Name = "daily";
            daily.Size = new Size(78, 28);
            daily.TabIndex = 2;
            daily.TabStop = true;
            daily.Text = "Daily";
            daily.UseVisualStyleBackColor = true;
            daily.Paint += DisabledBTN_Paint;
            // 
            // hourly
            // 
            hourly.Enabled = false;
            hourly.FlatAppearance.BorderColor = Color.MintCream;
            hourly.FlatAppearance.CheckedBackColor = Color.MintCream;
            hourly.FlatAppearance.MouseOverBackColor = Color.MintCream;
            hourly.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point);
            hourly.ForeColor = Color.FromArgb(79, 79, 79);
            hourly.Location = new Point(13, 51);
            hourly.Name = "hourly";
            hourly.Size = new Size(78, 28);
            hourly.TabIndex = 0;
            hourly.TabStop = true;
            hourly.Text = "Hourly";
            hourly.UseVisualStyleBackColor = true;
            hourly.CheckedChanged += hourly_CheckedChanged;
            hourly.Paint += DisabledBTN_Paint;
            // 
            // notifyIcon
            // 
            notifyIcon.BalloonTipIcon = ToolTipIcon.Info;
            notifyIcon.Icon = (Icon)resources.GetObject("notifyIcon.Icon");
            notifyIcon.Text = "Megaworld FTP";
            notifyIcon.Visible = true;
            notifyIcon.DoubleClick += notifyIcon_DoubleClick;
            notifyIcon.MouseDoubleClick += notifyIcon_MouseDoubleClick;
            // 
            // Closed
            // 
            Closed.FlatStyle = FlatStyle.Flat;
            Closed.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            Closed.ForeColor = Color.FromArgb(79, 79, 79);
            Closed.Location = new Point(991, 3);
            Closed.Name = "Closed";
            Closed.Size = new Size(33, 23);
            Closed.TabIndex = 0;
            Closed.Text = "X";
            Closed.UseVisualStyleBackColor = true;
            Closed.Click += Closed_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            label3.ForeColor = Color.FromArgb(43, 43, 63);
            label3.Location = new Point(45, 5);
            label3.Name = "label3";
            label3.Size = new Size(138, 17);
            label3.TabIndex = 3;
            label3.Text = "Megaworld Auto FTP";
            label3.MouseClick += label3_MouseClick;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(13, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(26, 23);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(224, 242, 251);
            panel3.Controls.Add(panel_marquee);
            panel3.Controls.Add(minimized);
            panel3.Controls.Add(pictureBox1);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(Closed);
            panel3.Location = new Point(-1, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(1026, 28);
            panel3.TabIndex = 56;
            panel3.MouseClick += panel3_MouseClick;
            // 
            // panel_marquee
            // 
            panel_marquee.Controls.Add(label_marquee);
            panel_marquee.Location = new Point(218, 0);
            panel_marquee.Name = "panel_marquee";
            panel_marquee.Size = new Size(711, 28);
            panel_marquee.TabIndex = 2;
            panel_marquee.MouseClick += panel_marquee_MouseClick;
            // 
            // label_marquee
            // 
            label_marquee.AutoSize = true;
            label_marquee.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label_marquee.ForeColor = Color.Red;
            label_marquee.Location = new Point(527, 7);
            label_marquee.Name = "label_marquee";
            label_marquee.Size = new Size(856, 15);
            label_marquee.TabIndex = 0;
            label_marquee.Text = "DAILY SUBMISSION MUST BE COMPLETED IMMEDIATELY AFTER THE END-OF-DAY PROCESS, OR NOT LATER THAN 12:00 NOON OF THE FOLLOWING DAY.";
            label_marquee.MouseClick += label_marquee_MouseClick;
            // 
            // minimized
            // 
            minimized.FlatStyle = FlatStyle.Flat;
            minimized.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            minimized.ForeColor = Color.FromArgb(43, 43, 63);
            minimized.Location = new Point(956, 3);
            minimized.Name = "minimized";
            minimized.Size = new Size(33, 23);
            minimized.TabIndex = 5;
            minimized.Text = "---";
            minimized.UseVisualStyleBackColor = true;
            minimized.Click += minimized_Click;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(236, 249, 255);
            panel4.Controls.Add(getappBuild);
            panel4.Controls.Add(copyright);
            panel4.Location = new Point(-1, 689);
            panel4.Name = "panel4";
            panel4.Size = new Size(1026, 43);
            panel4.TabIndex = 57;
            // 
            // getappBuild
            // 
            getappBuild.AutoSize = true;
            getappBuild.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point);
            getappBuild.ForeColor = Color.FromArgb(79, 79, 79);
            getappBuild.Location = new Point(915, 12);
            getappBuild.Name = "getappBuild";
            getappBuild.Size = new Size(90, 19);
            getappBuild.TabIndex = 1;
            getappBuild.Text = "Version: 1.0.7";
            getappBuild.Click += getappBuild_Click;
            // 
            // copyright
            // 
            copyright.AutoSize = true;
            copyright.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point);
            copyright.ForeColor = Color.FromArgb(79, 79, 79);
            copyright.Location = new Point(4, 12);
            copyright.Name = "copyright";
            copyright.Size = new Size(88, 19);
            copyright.TabIndex = 0;
            copyright.Text = "Copyright @";
            // 
            // create_Profile1
            // 
            create_Profile1.Location = new Point(216, 62);
            create_Profile1.Name = "create_Profile1";
            create_Profile1.Size = new Size(807, 620);
            create_Profile1.TabIndex = 58;
            // 
            // explorer1
            // 
            explorer1.Location = new Point(217, 62);
            explorer1.Name = "explorer1";
            explorer1.Size = new Size(808, 620);
            explorer1.TabIndex = 59;
            // 
            // ftP_ViewGrid1
            // 
            ftP_ViewGrid1.BackColor = Color.FromArgb(169, 172, 196);
            ftP_ViewGrid1.Location = new Point(216, 62);
            ftP_ViewGrid1.Name = "ftP_ViewGrid1";
            ftP_ViewGrid1.Size = new Size(809, 620);
            ftP_ViewGrid1.TabIndex = 60;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightCyan;
            ClientSize = new Size(1024, 736);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel9);
            Controls.Add(sideTop_panel);
            Controls.Add(panel1);
            Controls.Add(ftP_ViewGrid1);
            Controls.Add(explorer1);
            Controls.Add(create_Profile1);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MEGAWORLD FTP CLIENT";
            Load += Form1_Load;
            Resize += Form1_Resize;
            panel1.ResumeLayout(false);
            panel9.ResumeLayout(false);
            panel9.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel_marquee.ResumeLayout(false);
            panel_marquee.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel sideTop_panel;
        private Panel panel9;
        private Label ShowDateTime;
        private Label username_handller;
        private Panel panel2;
        private Label label1;
        private Button Closed;
        private Label label3;
        private PictureBox pictureBox1;
        private Panel panel3;
        private Button minimized;
        private System.Windows.Forms.Timer t;
        public Button StopBtn;
        private TextBox textBox1;
        private Panel panel4;
        private Label copyright;
        private Label getappBuild;
        public NotifyIcon notifyIcon;
        private RadioButton radioButton2;
        private RadioButton radioButton1;
        private Panel panel5;
        private Label label4;
        private Label label5;
        private Button Excludedbtn;
        private Button Includedbtn;
        private Create_Profile create_Profile1;
        private Explorer explorer1;
        private FTP_ViewGrid ftP_ViewGrid1;
        private Panel panel_marquee;
        private Label label_marquee;
        private CheckedListBox Excluded;
        public Button StartBtn;
        public RadioButton hourly;
        public RadioButton daily;
        public TextBox duration;
        public RadioButton minutes;
        public Label showremaingintime;
        public CheckedListBox Included;
    }
}