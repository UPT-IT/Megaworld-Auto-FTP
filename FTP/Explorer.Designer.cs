namespace FTP
{
    partial class Explorer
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            splitContainer1 = new SplitContainer();
            localviewdir = new ListView();
            ftpDataGrid = new DataGridView();
            imageList1 = new ImageList(components);
            textBox1 = new TextBox();
            folderBrowserDialog1 = new FolderBrowserDialog();
            panel1 = new Panel();
            button3 = new Button();
            detination = new TextBox();
            button4 = new Button();
            forward2 = new Button();
            back2 = new Button();
            local_browsDir = new Button();
            localpath = new TextBox();
            button2 = new Button();
            forward = new Button();
            back = new Button();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ftpDataGrid).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.BackColor = Color.FromArgb(236, 249, 255);
            splitContainer1.IsSplitterFixed = true;
            splitContainer1.Location = new Point(0, 29);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.BackColor = Color.MintCream;
            splitContainer1.Panel1.Controls.Add(localviewdir);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.BackColor = Color.MintCream;
            splitContainer1.Panel2.Controls.Add(ftpDataGrid);
            splitContainer1.Size = new Size(1000, 591);
            splitContainer1.SplitterDistance = 481;
            splitContainer1.SplitterWidth = 40;
            splitContainer1.TabIndex = 0;
            // 
            // localviewdir
            // 
            localviewdir.BackColor = Color.MintCream;
            localviewdir.Dock = DockStyle.Fill;
            localviewdir.Location = new Point(0, 0);
            localviewdir.Name = "localviewdir";
            localviewdir.Size = new Size(481, 591);
            localviewdir.TabIndex = 0;
            localviewdir.UseCompatibleStateImageBehavior = false;
            // 
            // ftpDataGrid
            // 
            ftpDataGrid.AllowUserToAddRows = false;
            ftpDataGrid.AllowUserToDeleteRows = false;
            ftpDataGrid.AllowUserToResizeColumns = false;
            ftpDataGrid.AllowUserToResizeRows = false;
            ftpDataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            ftpDataGrid.BackgroundColor = Color.MintCream;
            ftpDataGrid.BorderStyle = BorderStyle.None;
            ftpDataGrid.CellBorderStyle = DataGridViewCellBorderStyle.None;
            ftpDataGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            ftpDataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ftpDataGrid.Dock = DockStyle.Fill;
            ftpDataGrid.Location = new Point(0, 0);
            ftpDataGrid.Name = "ftpDataGrid";
            ftpDataGrid.ReadOnly = true;
            ftpDataGrid.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            ftpDataGrid.RowHeadersVisible = false;
            ftpDataGrid.RowTemplate.Height = 25;
            ftpDataGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            ftpDataGrid.Size = new Size(479, 591);
            ftpDataGrid.TabIndex = 0;
            ftpDataGrid.CellDoubleClick += ftpDataGrid_CellDoubleClick;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageSize = new Size(32, 32);
            imageList1.TransparentColor = Color.Transparent;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(480, 3);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(40, 23);
            textBox1.TabIndex = 0;
            textBox1.Visible = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(236, 249, 255);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(detination);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(forward2);
            panel1.Controls.Add(back2);
            panel1.Controls.Add(local_browsDir);
            panel1.Controls.Add(localpath);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(forward);
            panel1.Controls.Add(back);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1000, 30);
            panel1.TabIndex = 1;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(224, 242, 251);
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            button3.ForeColor = Color.FromArgb(79, 79, 79);
            button3.Location = new Point(945, 1);
            button3.Name = "button3";
            button3.Size = new Size(56, 27);
            button3.TabIndex = 49;
            button3.Text = "Browse..";
            button3.UseCompatibleTextRendering = true;
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // detination
            // 
            detination.BackColor = SystemColors.InactiveBorder;
            detination.BorderStyle = BorderStyle.FixedSingle;
            detination.HideSelection = false;
            detination.Location = new Point(607, 1);
            detination.Multiline = true;
            detination.Name = "detination";
            detination.Size = new Size(332, 27);
            detination.TabIndex = 48;
            detination.TextChanged += detination_TextChanged;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(236, 249, 255);
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            button4.ForeColor = Color.FromArgb(79, 79, 79);
            button4.Location = new Point(580, 1);
            button4.Name = "button4";
            button4.Size = new Size(24, 27);
            button4.TabIndex = 47;
            button4.Text = "⇧";
            button4.UseCompatibleTextRendering = true;
            button4.UseVisualStyleBackColor = false;
            // 
            // forward2
            // 
            forward2.BackColor = Color.FromArgb(236, 249, 255);
            forward2.FlatStyle = FlatStyle.Flat;
            forward2.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            forward2.ForeColor = Color.FromArgb(79, 79, 79);
            forward2.Location = new Point(550, 1);
            forward2.Name = "forward2";
            forward2.Size = new Size(24, 27);
            forward2.TabIndex = 46;
            forward2.Text = "⇨";
            forward2.UseCompatibleTextRendering = true;
            forward2.UseVisualStyleBackColor = false;
            forward2.Click += forward2_Click;
            // 
            // back2
            // 
            back2.BackColor = Color.FromArgb(236, 249, 255);
            back2.FlatStyle = FlatStyle.Flat;
            back2.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            back2.ForeColor = Color.FromArgb(79, 79, 79);
            back2.Location = new Point(520, 1);
            back2.Name = "back2";
            back2.Size = new Size(24, 27);
            back2.TabIndex = 45;
            back2.Text = "⇦";
            back2.UseCompatibleTextRendering = true;
            back2.UseVisualStyleBackColor = false;
            back2.Click += back2_Click;
            // 
            // local_browsDir
            // 
            local_browsDir.BackColor = Color.FromArgb(224, 242, 251);
            local_browsDir.FlatStyle = FlatStyle.Flat;
            local_browsDir.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            local_browsDir.ForeColor = Color.FromArgb(79, 79, 79);
            local_browsDir.Location = new Point(425, 1);
            local_browsDir.Name = "local_browsDir";
            local_browsDir.Size = new Size(56, 27);
            local_browsDir.TabIndex = 44;
            local_browsDir.Text = "Browse..";
            local_browsDir.UseCompatibleTextRendering = true;
            local_browsDir.UseVisualStyleBackColor = false;
            local_browsDir.Click += local_browsDir_Click_1;
            // 
            // localpath
            // 
            localpath.BackColor = SystemColors.InactiveBorder;
            localpath.BorderStyle = BorderStyle.FixedSingle;
            localpath.HideSelection = false;
            localpath.Location = new Point(85, 1);
            localpath.Multiline = true;
            localpath.Name = "localpath";
            localpath.Size = new Size(332, 27);
            localpath.TabIndex = 43;
            localpath.Click += localpath_Click;
            localpath.TextChanged += localpath_TextChanged;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(236, 249, 255);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            button2.ForeColor = Color.FromArgb(79, 79, 79);
            button2.Location = new Point(60, 1);
            button2.Name = "button2";
            button2.Size = new Size(24, 27);
            button2.TabIndex = 42;
            button2.Text = "⇧";
            button2.UseCompatibleTextRendering = true;
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // forward
            // 
            forward.BackColor = Color.FromArgb(236, 249, 255);
            forward.FlatStyle = FlatStyle.Flat;
            forward.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            forward.ForeColor = Color.FromArgb(79, 79, 79);
            forward.Location = new Point(30, 1);
            forward.Name = "forward";
            forward.Size = new Size(24, 27);
            forward.TabIndex = 41;
            forward.Text = "⇨";
            forward.UseCompatibleTextRendering = true;
            forward.UseVisualStyleBackColor = false;
            forward.Click += forward_Click;
            // 
            // back
            // 
            back.BackColor = Color.FromArgb(236, 249, 255);
            back.FlatStyle = FlatStyle.Flat;
            back.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            back.ForeColor = Color.FromArgb(79, 79, 79);
            back.Location = new Point(0, 1);
            back.Name = "back";
            back.Size = new Size(24, 27);
            back.TabIndex = 40;
            back.Text = "⇦";
            back.UseCompatibleTextRendering = true;
            back.UseVisualStyleBackColor = false;
            back.Click += back_Click;
            // 
            // Explorer
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Controls.Add(splitContainer1);
            Name = "Explorer";
            Size = new Size(1000, 620);
            Load += Explorer_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)ftpDataGrid).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        public SplitContainer splitContainer1;
        private FolderBrowserDialog folderBrowserDialog1;
        private Panel panel1;
        private Button button3;
        private Button button4;
        private Button forward2;
        private Button back2;
        private Button local_browsDir;
        private Button button2;
        private Button forward;
        private Button back;
        private TextBox textBox1;
        private ImageList imageList1;
        private ColumnHeader Descreption;
        private ListView localviewdir;
        private DataGridView ftpDataGrid;
        public TextBox detination;
        public TextBox localpath;
    }
}
