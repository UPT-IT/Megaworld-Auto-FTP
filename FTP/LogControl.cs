namespace MEGAWORLD_FTP
{
    public partial class MaliciousFile : UserControl
    {

        private TextBox logTextBox;

        public MaliciousFile()
        {
            InitializeComponent();
            InitializeFailedLogViewer();

        }


        private void InitializeFailedLogViewer()
        {
            logTextBox = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                WordWrap = false,                  // Keep formatting like Notepad
                ReadOnly = true,
                BackColor = Color.FromArgb(236, 249, 255),
                ForeColor = Color.Black,

                Font = new Font("Consolas", 10, FontStyle.Regular) // Monospaced for logs
            };

            panel3.Controls.Clear();
            panel3.Controls.Add(logTextBox);
        }



        public void LoadSuccessLogs(string successLogFilePath)
        {
            logTextBox.Clear();

            if (!File.Exists(successLogFilePath))
            {
                logTextBox.Text = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] No Success log file found.";
                return;
            }

            logTextBox.Text = File.ReadAllText(successLogFilePath);
        }

        public void LoadFailedLogs(string failedLogFilePath)
        {
            logTextBox.Clear();

            if (!File.Exists(failedLogFilePath))
            {
                logTextBox.Text = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] No Failed log file found.";
                return;
            }

            logTextBox.Text = File.ReadAllText(failedLogFilePath);
        }
        public void LoadDeletedFiles(string failedLogFilePath)
        {
            logTextBox.Clear();

            if (!File.Exists(failedLogFilePath))
            {
                logTextBox.Text = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] Excluded Files to Send.";
                return;
            }

            logTextBox.Text = File.ReadAllText(failedLogFilePath);
        }


        private void Failed_Click(object sender, EventArgs e)
        {
            string failedLogFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bin\\logs", "Failed_log.txt");
            LoadFailedLogs(failedLogFilePath);
        }

        private void Closed_Click(object sender, EventArgs e)
        {
            // Find the parent Form and close it
            Form parentForm = this.FindForm();
            if (parentForm != null)
            {
                parentForm.Close();
            }

        }

        private void Completed_Click(object sender, EventArgs e)
        {
            string successLogFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"bin\logs", "Success_log.txt");
            LoadSuccessLogs(successLogFilePath);
        }

        private void LogControl_Load(object sender, EventArgs e)
        {
            string successLogFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"bin\logs", "Success_log.txt");
            LoadSuccessLogs(successLogFilePath);

        }

        private void Maliciousbtn_Click(object sender, EventArgs e)
        {
            string maliciuosFiles = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"bin\logs", "deletedFile_log.txt");
            LoadDeletedFiles(maliciuosFiles);
        }




    }
}
