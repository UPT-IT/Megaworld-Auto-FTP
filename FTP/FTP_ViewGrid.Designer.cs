namespace FTP
{
    partial class FTP_ViewGrid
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
            GridPanel = new Panel();
            nodatafound = new Label();
            GridPanel.SuspendLayout();
            SuspendLayout();
            // 
            // GridPanel
            // 
            GridPanel.BackColor = Color.MintCream;
            GridPanel.Controls.Add(nodatafound);
            GridPanel.Dock = DockStyle.Fill;
            GridPanel.Location = new Point(0, 0);
            GridPanel.Name = "GridPanel";
            GridPanel.Size = new Size(1000, 620);
            GridPanel.TabIndex = 0;
            // 
            // nodatafound
            // 
            nodatafound.AutoSize = true;
            nodatafound.Font = new Font("Segoe UI", 15F, FontStyle.Regular, GraphicsUnit.Point);
            nodatafound.ForeColor = SystemColors.ControlDark;
            nodatafound.Location = new Point(113, 225);
            nodatafound.Name = "nodatafound";
            nodatafound.Size = new Size(350, 28);
            nodatafound.TabIndex = 0;
            nodatafound.Text = "No files found to upload in local folder";
            nodatafound.Visible = false;
            // 
            // FTP_ViewGrid
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(169, 172, 196);
            Controls.Add(GridPanel);
            Name = "FTP_ViewGrid";
            Size = new Size(1000, 620);
            Load += FTP_ViewGrid_Load;
            GridPanel.ResumeLayout(false);
            GridPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel GridPanel;
        private Label nodatafound;
    }
}
