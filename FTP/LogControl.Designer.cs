namespace MEGAWORLD_FTP
{
    partial class MaliciousFile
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
            Failed = new Button();
            Completed = new Button();
            panel1 = new Panel();
            Maliciousbtn = new Button();
            Closed = new Button();
            panel3 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // Failed
            // 
            Failed.BackColor = Color.FromArgb(224, 242, 251);
            Failed.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            Failed.ForeColor = Color.FromArgb(79, 79, 79);
            Failed.Location = new Point(174, 1);
            Failed.Name = "Failed";
            Failed.Size = new Size(167, 30);
            Failed.TabIndex = 3;
            Failed.Text = "Failed";
            Failed.UseVisualStyleBackColor = false;
            Failed.Click += Failed_Click;
            // 
            // Completed
            // 
            Completed.BackColor = Color.FromArgb(224, 242, 251);
            Completed.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            Completed.ForeColor = Color.FromArgb(79, 79, 79);
            Completed.Location = new Point(3, 1);
            Completed.Name = "Completed";
            Completed.Size = new Size(167, 30);
            Completed.TabIndex = 2;
            Completed.Text = "Completed";
            Completed.UseVisualStyleBackColor = false;
            Completed.Click += Completed_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(224, 242, 251);
            panel1.Controls.Add(Maliciousbtn);
            panel1.Controls.Add(Closed);
            panel1.Controls.Add(Completed);
            panel1.Controls.Add(Failed);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(803, 34);
            panel1.TabIndex = 4;
            // 
            // Maliciousbtn
            // 
            Maliciousbtn.BackColor = Color.FromArgb(224, 242, 251);
            Maliciousbtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            Maliciousbtn.ForeColor = Color.FromArgb(79, 79, 79);
            Maliciousbtn.Location = new Point(347, 1);
            Maliciousbtn.Name = "Maliciousbtn";
            Maliciousbtn.Size = new Size(167, 30);
            Maliciousbtn.TabIndex = 5;
            Maliciousbtn.Text = "Deleted Files";
            Maliciousbtn.UseVisualStyleBackColor = false;
            Maliciousbtn.Click += Maliciousbtn_Click;
            // 
            // Closed
            // 
            Closed.BackColor = Color.FromArgb(224, 242, 251);
            Closed.FlatStyle = FlatStyle.Flat;
            Closed.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            Closed.ForeColor = Color.FromArgb(79, 79, 79);
            Closed.Location = new Point(755, 3);
            Closed.Name = "Closed";
            Closed.Size = new Size(42, 28);
            Closed.TabIndex = 4;
            Closed.Text = "X";
            Closed.UseVisualStyleBackColor = false;
            Closed.Click += Closed_Click;
            // 
            // panel3
            // 
            panel3.Location = new Point(3, 37);
            panel3.Name = "panel3";
            panel3.Size = new Size(794, 460);
            panel3.TabIndex = 5;
            // 
            // MaliciousFile
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(236, 249, 255);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Name = "MaliciousFile";
            Size = new Size(800, 500);
            Load += LogControl_Load;
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        public Button Failed;
        private Button Completed;
        private Panel panel1;
        private Button Closed;
        private Panel panel2;
        private Panel panel3;
        public Button Maliciousbtn;
    }
}
