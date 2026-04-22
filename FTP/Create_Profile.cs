using Org.BouncyCastle.Asn1.Cms;
using System.Net;
using System.Text;



namespace FTP
{
    public partial class Create_Profile : UserControl
    {
        public Create_Profile()
        {
            InitializeComponent();
            //UncheckSwitchSafely();
            //  Form mainform = new Form();
            //mainform.GetUserDetailsFromCsv();
        }


        public bool TryTestFtpConnection(
    string ftpServer, string username, string password,
    string port, string protocol, bool usePassive,
    out string detectedPath, out string errorMessage)
        {
            detectedPath = "";
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(ftpServer))
            {
                errorMessage = "⚠️ Please enter an FTP server address.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(username))
            {
                errorMessage = "⚠️ Please enter Username.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                errorMessage = "⚠️ Please enter Password.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(port) || !int.TryParse(port, out int portNumber))
            {
                errorMessage = "⚠️ Please enter a valid Port Number.";
                return false;
            }

            if (protocol != "FTP" && protocol != "FTPS" && protocol != "SFTP")
            {
                errorMessage = "⚠️ Please select FTP or FTPS or SFTP.";
                return false;
            }

            try
            {
                if (protocol == "FTP" || protocol == "FTPS")
                {
                    if (protocol == "FTPS")
                    {
                        ServicePointManager.ServerCertificateValidationCallback = (s, cert, chain, sslPolicyErrors) => true;
                    }

                    // Standardize URL formatting
                    string ftpUrl = $"ftp://{ftpServer.TrimEnd('/')}:{port}/";
                    var request = (FtpWebRequest)WebRequest.Create(ftpUrl);

                    // Use PrintWorkingDirectory to get the user's assigned path
                    request.Method = WebRequestMethods.Ftp.PrintWorkingDirectory;
                    request.Credentials = new NetworkCredential(username, password);
                    request.UsePassive = usePassive;
                    request.EnableSsl = (protocol == "FTPS");

                    using var response = (FtpWebResponse)request.GetResponse();

                    // The StatusDescription for PWD usually contains the path in quotes
                    // Example: "257 "/home/user" is current directory."
                    string desc = response.StatusDescription;
                    int firstQuote = desc.IndexOf('"');
                    int lastQuote = desc.LastIndexOf('"');

                    if (firstQuote != -1 && lastQuote > firstQuote)
                    {
                        detectedPath = desc.Substring(firstQuote + 1, lastQuote - firstQuote - 1);
                    }
                    else
                    {
                        //detectedPath = "/"; // Fallback to root
                    }
                }
                else if (protocol == "SFTP")
                {
                    // SFTP usually defaults to port 22 even if 21 is provided in UI
                    int sftpPort = (portNumber == 21) ? 22 : portNumber;
                    using var sftp = new Renci.SshNet.SftpClient(ftpServer, sftpPort, username, password);
                    sftp.Connect();

                    // SftpClient provides the WorkingDirectory property directly
                    detectedPath = sftp.WorkingDirectory;

                    sftp.Disconnect();
                }

                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"❌ Connection failed: {ex.Message}";
                return false;
            }
            finally
            {
                ServicePointManager.ServerCertificateValidationCallback = null;
            }
        }


        public void SaveFtpConfigToCsv()
        {
            string SourceFTP = LocalSource.Text;
            string DestFTP = Dest.Text;
            string LocalDIR = LocalDir.Text;
            string ftpSVR = ftp_server.Text;
            string ftpUsername = ftp_Username.Text;
            string ftpPassword = ftp_Password.Text;
            string ftpProtocol = ftp_Protocol.Text;
            string ftpPort = ftp_Port.Text;
            bool ftpPassive = ftp_Passive.Checked;
            string textbackup = backupText.Text;
            string rfolder = remoteFolder.Text;
            string pnumber = pos_number.Text.Trim();

            if (string.IsNullOrEmpty(SourceFTP) || SourceFTP == "SELECT")
            {
                DialogResult result = CustomMessageBox.Show("⚠️ Please Select Saurce.", "Input Required");

                if (result == DialogResult.OK)
                {
                    //MessageBox.Show("🚫 Upload process was cancelled by the user.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return; // ❌ Stop execution if user cancels
                }

            }
            else if (string.IsNullOrEmpty(DestFTP) || DestFTP == "SELECT")
            {
                CustomMessageBox.Show("⚠️ Please Select Destination.", "Input Required", false);
                return;
            }
            else if (string.IsNullOrEmpty(LocalDIR))
            {
                CustomMessageBox.Show("⚠️ Please Select source folder.", "Input Required", false);
                return;
            }
            else if (string.IsNullOrEmpty(ftpSVR))
            {
                CustomMessageBox.Show("⚠️ Please enter an FTP server address.", "Input Required", false);
                return;
            }
            else if (string.IsNullOrEmpty(ftpUsername))
            {
                CustomMessageBox.Show("⚠️ Please enter Username.", "Input Required", false);
                return;
            }
            else if (string.IsNullOrEmpty(ftpPassword))
            {
                CustomMessageBox.Show("⚠️ Please enter Password.", "Input Required", false);
                return;
            }

            else if (string.IsNullOrEmpty(ftpProtocol))
            {
                CustomMessageBox.Show("⚠️ Please select FTP or FTPS.", "Input Required", false);
                return;
            }
            else if (string.IsNullOrWhiteSpace(ftpPort))
            {
                CustomMessageBox.Show("⚠️ Please enter valid Port Number.", "Input Required", false);
                return;
            }
            else if (string.IsNullOrWhiteSpace(textbackup))
            {
                CustomMessageBox.Show("⚠️ Please Select Folder to move backup folder.", "Input Required", false);
                return;
            }
            else if (SourceFTP == DestFTP || DestFTP == SourceFTP)
            {
                CustomMessageBox.Show($"⚠️ Please ensure Source: {SourceFTP} & Destination: {DestFTP} are not the same!", "Input Required", false);
                return;
            }
            else if (string.IsNullOrEmpty(pnumber))
            {
                CustomMessageBox.Show("⚠️ Please enter the number of deployed POS units to generate textfiles.", "Input Required", false);
                return;
            }
            else
            {


                // Get the root directory dynamically
                // string rootDirectory = Path.GetPathRoot(Environment.CurrentDirectory);
                //string directoryPath = Path.Combine(rootDirectory, "FTP_Config");
                //string filePath = Path.Combine(directoryPath, "config.csv");
                // Get the folder where the .exe is running


                // Build the full path to "FTP_Config\config.csv"
                //string rootDirectory = Path.GetPathRoot(Environment.CurrentDirectory);

                string appDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string directoryPath = Path.Combine(appDirectory, "bin");
                string filePath = Path.Combine(directoryPath, "config.csv");

                // Ensure the directory exists
                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }
                /*List<string> lines = File.Exists(filePath)
                ? File.ReadAllLines(filePath).ToList()
                 : new List<string>();
                var csvLines = new List<string>();*/

                //var lines = File.ReadAllLines(filePath).ToList();
                Form1 mainForm = Application.OpenForms["Form1"] as Form1;

                if (Create.Text == "Create")
                {

                    string sched_type = "None";
                    string sched_bol = "False";
                    string sched_int = "";



                    try
                    {
                        List<string> lines = File.Exists(filePath)
                ? File.ReadAllLines(filePath).ToList()
                 : new List<string>();
                        var csvLines = new List<string>();
                        // 1. Connection Test
                        /* string detectedPath, connectionError;
                         bool connectionSuccessful = TryTestFtpConnection(
                             ftpSVR, ftpUsername, ftpPassword,
                             ftpPort, ftpProtocol, ftpPassive,
                             out detectedPath, out connectionError);

                         if (!connectionSuccessful)
                         {
                             CustomMessageBox.Show($"❌ Connection Failed: {connectionError}", "Error", false);
                             return;
                         }*/

                        // 2. Load existing data or Create Headers
                        if (File.Exists(filePath))
                        {
                            // Remove Hidden attribute to allow processing
                            File.SetAttributes(filePath, FileAttributes.Normal);

                            // Read all lines including exclusions (we do NOT use .Take(3) here 
                            // because we need to preserve the whole file)
                            csvLines = File.ReadAllLines(filePath).ToList();
                        }
                        else
                        {


                            // If file doesn't exist, create directory and initial header
                            Directory.CreateDirectory(Path.Combine(appDirectory, "bin"));
                            csvLines.Add("Source,Dest,Local,SVR,Username,Password,Protocol,Port,Passive,TextbackupFolder,RDIR,POSNumber,Sched_Type,Sched_Bol,Sched_Int");
                        }

                        // 3. Duplicate Check (Looking at Row 2 and 3 specifically)
                        for (int i = 1; i <= 2 && i < csvLines.Count; i++)
                        {
                            var columns = csvLines[i].Split(',');
                            if (columns.Length > 4 && columns[3] == ftpSVR && columns[4] == ftpUsername)
                            {
                                CustomMessageBox.Show("⚠️ This FTP User already exists in a profile!", "Duplicate User", false);
                                File.SetAttributes(filePath, FileAttributes.Hidden);
                                return;
                            }
                        }
                        //string csvValue = $"\"{pnumber}\"";
                        // 4. Prepare new Entry string
                        string newEntry = $"{SourceFTP},{DestFTP},{LocalDIR},{ftpSVR},{ftpUsername},{ftpPassword},{ftpProtocol},{ftpPort},{ftpPassive},{textbackup},{rfolder},{pnumber},{sched_type},{sched_bol},{sched_int}";

                        // 5. THE SLOT FIX: Ensure the list has at least index 1 and 2
                        while (csvLines.Count < 3) { csvLines.Add(",,,,,,,,,,,,,,"); }

                        bool inserted = false;
                        // Check Row 2 (Index 1) then Row 3 (Index 2) for an empty slot
                        for (int i = 1; i <= 2; i++)
                        {
                            var cols = csvLines[i].Split(',');
                            // If the row is empty or the username column (Index 4) is missing/blank
                            if (cols.Length <= 4 || string.IsNullOrWhiteSpace(cols[4]))
                            {
                                csvLines[i] = newEntry;
                                inserted = true;
                                break;
                            }
                        }

                        if (!inserted)
                        {
                            CustomMessageBox.Show("⚠️ Maximum of 2 users reached! Please delete a profile first.", "Storage Full", false);
                            File.SetAttributes(filePath, FileAttributes.Hidden);
                            return;
                        }
                        //MessageBox.Show(filePath);
                        // 6. Write all lines back (preserving rows 4-7 and exclusion rows 8+)
                        File.WriteAllLines(filePath, csvLines, Encoding.UTF8);

                        // 7. Re-apply Hidden attribute
                        File.SetAttributes(filePath, FileAttributes.Hidden);


                        // 8. Update UI Feedback
                        DialogResult result = CustomMessageBox.Show($"✅ Data saved successfully!", "Success", false);
                        if (result == DialogResult.OK)
                        {
                            // Disable inputs after successful create
                            LocalSource.Enabled = false; LocalDir.Enabled = false; Dest.Enabled = false;
                            ftp_server.Enabled = false; ftp_Username.Enabled = false; ftp_Password.Enabled = false;
                            ftp_Protocol.Enabled = false; ftp_Port.Enabled = false; backupText.Enabled = false;
                            ftp_Passive.Enabled = false; local_browsDir.Enabled = false; ftp_BrowseDIR.Enabled = false;
                            ftp_TestCon.Enabled = false; button1.Enabled = false;
                            reverse_trans.Enabled = false; pos_number.Enabled = false;
                            remoteFolder.Enabled = false; mainForm.Enabled = true;

                            var validUsers = mainForm.GetUserDetailsFromCsv();
                            int validUserCount = validUsers.Count(u => !string.IsNullOrWhiteSpace(u["Username"]));
                            bool isMaxUsers = validUserCount >= 2;
                            if (isMaxUsers) { mainForm.addProfile.Enabled = false; }
                            else { mainForm.addProfile.Enabled = true; }
                            // --- RE-CALCULATE BUTTON VISIBILITY BASED ON SLOTS ---



                            DataSavedSuccessfully?.Invoke(this, EventArgs.Empty);
                        }
                    }
                    catch (Exception ex)
                    {
                        CustomMessageBox.Show($"❌ Error saving data: {ex.Message}", "System Error", false);
                    }
                    return;
                }
                if (Create.Text == "Update")
                {
                    string detectedPath, connectionError;
                    bool connectionSuccessful = TryTestFtpConnection(
                        ftpSVR, ftpUsername, ftpPassword,
                        ftpPort, ftpProtocol, ftpPassive,
                        out detectedPath, out connectionError);
                    try
                    {

                        if (mainForm.isEditingScheduler)
                        {
                            CustomMessageBox.Show("Please click Save to update any changes on the scheduler!");
                            return;
                        }

                        if (!File.Exists(filePath))
                        {
                            CustomMessageBox.Show("❌ Configuration file not found.", "Error", false);
                            return;
                        }

                        // Always reload fresh CSV
                        var liness = File.ReadAllLines(filePath, Encoding.UTF8).ToList();

                        int rowIndexToUpdate = -1;

                        // ---------------------------------------------------
                        // 1️⃣ FIND CORRECT ROW USING USERNAME + FTP HOST
                        // ---------------------------------------------------
                        for (int i = 1; i < liness.Count; i++)
                        {
                            var cols = liness[i].Split(',');

                            if (cols.Length > 4)
                            {
                                string existingHost = cols[3].Trim();   // ftpSVR
                                string existingUser = cols[4].Trim();   // ftpUsername

                                if (string.Equals(existingUser, Form1.Instance.selectedUsername?.Trim(), StringComparison.OrdinalIgnoreCase) &&
                                    string.Equals(existingHost, Form1.Instance.selectedserver?.Trim(), StringComparison.OrdinalIgnoreCase))
                                {
                                    rowIndexToUpdate = i;
                                    break;
                                }
                            }
                        }

                        if (rowIndexToUpdate == -1)
                        {
                            CustomMessageBox.Show("❌ Could not find the selected profile to update.", "Error", false);
                            return;
                        }

                        // ---------------------------------------------------
                        // 2️⃣ DUPLICATE VALIDATION (BLOCK SAME USER + SAME HOST)
                        // ---------------------------------------------------
                        for (int i = 1; i < liness.Count; i++)
                        {
                            if (i == rowIndexToUpdate)
                                continue; // Skip current row

                            var cols = liness[i].Split(',');

                            if (cols.Length > 4)
                            {
                                string existingHost = cols[3].Trim();
                                string existingUser = cols[4].Trim();

                                if (string.Equals(existingHost, ftpSVR.Trim(), StringComparison.OrdinalIgnoreCase) &&
                                    string.Equals(existingUser, ftpUsername.Trim(), StringComparison.OrdinalIgnoreCase))
                                {
                                    CustomMessageBox.Show(
                                        $"⚠️ Duplicate FTP configuration detected!\n\nHost: {ftpSVR}\nUsername: {ftpUsername}\n\nPlease use a different combination.",
                                        "Duplicate Configuration",
                                        false);

                                    return;
                                }
                            }
                        }

                        // ---------------------------------------------------
                        // 3️⃣ PREPARE UPDATED VALUES (A–L Columns)
                        // ---------------------------------------------------
                        var newValues = new List<string>
                    {
                        SourceFTP,
                        DestFTP,
                        LocalDIR,
                        ftpSVR,
                        ftpUsername,
                        ftpPassword,
                        ftpProtocol,
                        ftpPort,
                        ftpPassive.ToString(),
                        textbackup,
                        rfolder,
                        pnumber
                    };

                        var targetRow = liness[rowIndexToUpdate].Split(',').ToList();

                        while (targetRow.Count < 12)
                            targetRow.Add("");

                        for (int i = 0; i < 12; i++)
                            targetRow[i] = newValues[i];

                        liness[rowIndexToUpdate] = string.Join(",", targetRow);

                        // ---------------------------------------------------
                        // 4️⃣ REMOVE READONLY & HIDDEN BEFORE WRITING
                        // ---------------------------------------------------
                        var attributes = File.GetAttributes(filePath);

                        if ((attributes & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
                            attributes &= ~FileAttributes.ReadOnly;

                        if ((attributes & FileAttributes.Hidden) == FileAttributes.Hidden)
                            attributes &= ~FileAttributes.Hidden;

                        File.SetAttributes(filePath, attributes);

                        // ---------------------------------------------------
                        // 5️⃣ WRITE FILE
                        // ---------------------------------------------------
                        File.WriteAllLines(filePath, liness, Encoding.UTF8);

                        // Reapply hidden attribute
                        File.SetAttributes(filePath,
                            File.GetAttributes(filePath) | FileAttributes.Hidden);

                        // ---------------------------------------------------
                        // 6️⃣ SUCCESS
                        // ---------------------------------------------------
                        DialogResult result = CustomMessageBox.Show("✅ Update Successfully!", "Success", false);

                        if (result == DialogResult.OK)
                        {
                            UpdateSavedSuccessfully?.Invoke(this, EventArgs.Empty);

                            // Update selected host reference (important!)
                            Form1.Instance.selectedserver = ftpSVR;
                            Form1.Instance.selectedUsername = ftpUsername;
                            mainForm.StartBtn.Enabled = true;
                            ResetApplicationState(ftpUsername);
                        }

                        return;
                    }
                    catch (IOException ex)
                    {
                        CustomMessageBox.Show($"File error: {ex.Message}. Check if the file is open in another program.");
                    }

                }
                if (Create.Text == "Edit Profile")
                {
                    switchbutton();

                }


            }

        }

        public void ResetApplicationState(string updatedUsername)
        {
            // Close all open forms except the main one
            // Clear controls or reinitialize state
            //this is create_profile.cs
            Controls.Clear();

            InitializeComponent(); // Re-run your form constructor logic
            Form1.Instance.RefreshAndSelectUser(updatedUsername);
        }


        private void local_browsDir_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog localsource = new FolderBrowserDialog();

            if (localsource.ShowDialog() == DialogResult.OK)
            {
                LocalDir.Text = localsource.SelectedPath;

            }
            else
            {
                LocalDir.Text = string.Empty;
            }
        }


        private void ftp_TestCon_Click(object sender, EventArgs e)
        {
            string ftpServer = ftp_server.Text.Trim();
            string username = ftp_Username.Text.Trim();
            string password = ftp_Password.Text.Trim();
            string port = ftp_Port.Text.Trim();
            string protocol = ftp_Protocol.Text;
            bool usePassive = ftp_Passive.Checked;

            if (TryTestFtpConnection(ftpServer, username, password, port, protocol, usePassive, out string path, out string error))
            {
                //remoteFolder.Text = path;
                CustomMessageBox.Show($"✅ Connection successful!\nPlease Double Check the Remote folder: {remoteFolder.Text}", "Success", false);
            }
            else
            {
                CustomMessageBox.Show(error, "Connection Error", false);
            }

        }


        public event EventHandler DataSavedSuccessfully;
        public event EventHandler UpdateSavedSuccessfully;
        public event EventHandler DeletedSuccessfully;

        private void Create_Click(object sender, EventArgs e)
        {

            SaveFtpConfigToCsv();


            // create a Trigger event after successful save and pass this event in the Main form

        }

        private void ftp_BrowseDIR_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog localsource = new FolderBrowserDialog();

            if (localsource.ShowDialog() == DialogResult.OK)
            {
                backupText.Text = localsource.SelectedPath;

            }
            else
            {
                backupText.Text = string.Empty;
            }
        }

        private void ftp_Protocol_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ftp_Protocol.Text == "FTP")
            {
                ftp_Passive.Enabled = true;
                ftp_Port.Text = "21";
            }
            if (ftp_Protocol.Text == "FTPS")
            {
                ftp_Port.Text = "21";
                ftp_Passive.Checked = true;
                ftp_Passive.Enabled = false;

            }
            if (ftp_Protocol.Text == "SFTP")
            {
                ftp_Passive.Enabled = true;
                ftp_Port.Text = "22";
            }
        }

        string localHandler = "";
        string destHandler = "";
        private void reverse_trans_Click(object sender, EventArgs e)
        {

            if (LocalSource.SelectedItem != null && Dest.SelectedItem != null)
            {
                // Temporarily store the selected values
                var temp = LocalSource.SelectedItem;

                // Swap the selections
                LocalSource.SelectedItem = Dest.SelectedItem;
                Dest.SelectedItem = temp;
            }
            else
            {
                CustomMessageBox.Show("Please select an item in both dropdowns before switching.", "Warning", false);
            }
        }

        private void ftp_server_TextChanged(object sender, EventArgs e)
        {
            ftp_server.Focus();
            ftp_server.ReadOnly = false;

        }

        private void ftp_Username_TextChanged(object sender, EventArgs e)
        {
            ftp_Username.Focus();
            ftp_Username.ReadOnly = false;
        }

        private void ftp_Password_TextChanged(object sender, EventArgs e)
        {
            ftp_Password.Focus();
            ftp_Password.ReadOnly = false;
        }

        private void ftp_Port_TextChanged(object sender, EventArgs e)
        {
            ftp_Port.Focus();
            ftp_Port.ReadOnly = false;
        }

        private void CreateProfile_panel_Paint(object sender, PaintEventArgs e)
        {

        }

        string rootDirectory;
        string filePath;
        bool checkedChangeInProgress = false;
        string pass = "IT-@ud1t";


        public void switchbutton()
        {
            Form1 mainForm = Application.OpenForms["Form1"] as Form1;

            if (Create.Text == "Edit Profile") // from unchecked -> checked
            {
                bool isAuthorized = false;
            back:
                while (!isAuthorized)
                {

                    var (result, userInput) = Messagebox_inputbox.Show(
                        "Enter Administrator Password!",
                        "Input Required",
                        showCancelButton: false,
                        timeout: 0
                    );
                    // if (result == DialogResult.Cancel) return;

                    if (userInput != pass)
                    {
                        isAuthorized = false;
                        DialogResult r = CustomMessageBox.Show("⚠️ Incorrect administrator password.\n Pleaase click OK try again!", "Successful", true);
                        if (r != DialogResult.OK)
                        {
                            return;
                        }
                        goto back;


                    }
                    else
                    {
                        isAuthorized = true;

                    }
                }


                // Password correct, enable controls
                //mainForm.UncheckSwitchbuttonSafely();
                //Addbtn.Visible = false;



                DialogResult res = CustomMessageBox.Show("✅ Access Granted", "Info", false);
                if (res == DialogResult.OK)
                {
                    Create.Text = "Update";
                    Delete_profile.Enabled = true;
                    LocalSource.Enabled = true;
                    LocalDir.Enabled = true;
                    Dest.Enabled = true;
                    ftp_server.Enabled = true;
                    ftp_Username.Enabled = true;
                    ftp_Password.Enabled = true;
                    ftp_Protocol.Enabled = true;
                    ftp_Port.Enabled = true;
                    backupText.Enabled = true;
                    ftp_Passive.Enabled = true;
                    local_browsDir.Enabled = true;
                    ftp_BrowseDIR.Enabled = true;
                    ftp_TestCon.Enabled = true;
                    button1.Enabled = true;

                    Create.Enabled = true;
                    reverse_trans.Enabled = true;
                    pos_number.Enabled = true;
                    remoteFolder.Enabled = true;
                    mainForm.scheduler.Enabled = true;
                    mainForm.StartBtn.Enabled = false;
                }

                //SwitchButton.Enabled = false;
            }

            else
            {
                if (Create.Enabled == true)
                {
                    CustomMessageBox.Show("Please click Create/Update to apply changes.", "Info", false);
                }
                else
                {
                    LocalSource.Enabled = false;
                    LocalDir.Enabled = false;
                    Dest.Enabled = false;
                    ftp_server.Enabled = false;
                    ftp_Username.Enabled = false;
                    ftp_Password.Enabled = false;
                    ftp_Protocol.Enabled = false;
                    ftp_Port.Enabled = false;
                    backupText.Enabled = false;
                    ftp_Passive.Enabled = false;
                    local_browsDir.Enabled = false;
                    ftp_BrowseDIR.Enabled = false;
                    ftp_TestCon.Enabled = false;
                    button1.Enabled = false;
                    Create.Enabled = false;
                    pos_number.Enabled = false;
                    reverse_trans.Enabled = false;
                    // Addbtn.Visible = false;
                    remoteFolder.Enabled = false;



                    mainForm.scheduler.Enabled = false;
                    SaveFtpConfigToCsv();
                }


            }
        }
        public void SwitchButton_CheckedChanged(object sender, EventArgs e)
        {



        }
        public void ClearFields()
        {
            Form1 mainForm = Application.OpenForms["Form1"] as Form1;
            ftp_Passive.Checked = true;

            // 5. Enable all controls for fresh input
            LocalSource.Enabled = true;
            Dest.Enabled = true;
            LocalDir.Enabled = true;
            local_browsDir.Enabled = true;
            ftp_BrowseDIR.Enabled = true;
            backupText.Enabled = true;
            pos_number.Enabled = true;
            ftp_server.Enabled = true;
            ftp_Username.Enabled = true;
            ftp_Password.Enabled = true;
            ftp_Protocol.Enabled = true;
            ftp_Port.Enabled = true;
            ftp_TestCon.Enabled = true;
            ftp_Passive.Enabled = true;
            remoteFolder.Enabled = true;
            reverse_trans.Enabled = true;
            // 1. Reset Visibility and Button Text

            Create.Enabled = true;
            Create.Text = "Create"; // Ensure button says Create, not Update

            // 2. Clear All Text Inputs
            LocalDir.Text = "";
            backupText.Text = "";
            pos_number.Text = "";
            ftp_server.Text = "";
            ftp_Username.Text = "";
            ftp_Password.Text = "";
            ftp_Port.Text = "21"; // Set default port
            remoteFolder.Text = ""; // Set default root


            // 3. Reset Dropdowns/ComboBoxes (if they are ComboBoxes)
            LocalSource.SelectedIndex = -1;
            Dest.SelectedIndex = -1;
            ftp_Protocol.SelectedIndex = 0; // Usually defaults to FTP

            // 4. Reset Checkboxes

        }

        private void Addbtn_Click(object sender, EventArgs e)
        {



        }

        private void Delete_profile_Click(object sender, EventArgs e)
        {
            // string FPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bin", "config.csv");
            Form1 mainForm2 = Application.OpenForms["Form1"] as Form1;
            try
            {
                string binPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bin");
                string fPath = Path.Combine(binPath, "config.csv");
                string tempPath = Path.Combine(binPath, "config_temp.csv");

                if (!File.Exists(fPath))
                {
                    CustomMessageBox.Show("Config file not found.", "", false);
                    return;
                }

                string selectedUser = ftp_Username.Text.Trim();
                string selectedftphost = ftp_server.Text.Trim();
                if (string.IsNullOrEmpty(selectedUser))
                {
                    CustomMessageBox.Show("Please select a user to delete.", "", false);
                    return;
                }

                // Capture original attributes and temporarily strip ReadOnly/Hidden
                var originalAttributes = File.GetAttributes(fPath);
                File.SetAttributes(fPath, FileAttributes.Normal);

                bool userDeleted = false;

                // Use Streaming to read/write (much better for your 8GB RAM)
                using (var reader = new StreamReader(fPath))
                using (var writer = new StreamWriter(tempPath, false, Encoding.UTF8))
                {
                    string header = reader.ReadLine();
                    if (header != null) writer.WriteLine(header);

                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;

                        var columns = line.Split(',');

                        // Check if column E (Index 4) matches selectedUser
                        if (columns.Length > 4 && columns[3].Trim().Trim('"').Equals(selectedftphost, StringComparison.OrdinalIgnoreCase) &&
                            columns[4].Trim().Trim('"').Equals(selectedUser, StringComparison.OrdinalIgnoreCase))
                        {
                            userDeleted = true;
                            continue; // Skip writing this line (Deletes entire row)
                        }

                        writer.WriteLine(line);
                    }
                }

                if (userDeleted)
                {
                    DialogResult r = CustomMessageBox.Show(
                        $"Please confirm clearing ftp user: '{selectedUser} {selectedftphost}'");

                    if (r == DialogResult.OK)
                    {
                        // Load file ONCE
                        string[] lines = File.ReadAllLines(fPath, Encoding.UTF8);

                        if (lines == null || lines.Length == 0)
                        {
                            MessageBox.Show("File empty or failed to load.");
                            return;
                        }

                        int rowIndexToClear = -1;
                        int columnToClear;

                        // Find matching user
                        for (int i = 1; i < lines.Length; i++)
                        {
                            var cols = lines[i].Split(',');

                            if (cols.Length > 4)
                            {
                                string existingHost = cols[3].Trim();
                                string existingUser = cols[4].Trim();

                                if (string.Equals(existingUser, selectedUser?.Trim(), StringComparison.OrdinalIgnoreCase) &&
                                    string.Equals(existingHost, selectedftphost?.Trim(), StringComparison.OrdinalIgnoreCase))
                                {
                                    rowIndexToClear = i;


                                    break;
                                }
                            }
                        }

                        if (rowIndexToClear != -1)
                        {
                            columnToClear = rowIndexToClear - 1;
                            // MessageBox.Show($"Row: {rowIndexToClear}, Column: {columnToClear}");

                            // Clear starting from Excel row 4 (index 3)
                            // Row 2 (index 1) → Column 0
                            // Row 3 (index 2) → Column 1

                            // ============================
                            // PART 1: Clear the selected USER ROW
                            // ============================

                            var userRowCols = lines[rowIndexToClear].Split(',').ToList();

                            for (int c = 0; c < userRowCols.Count; c++)
                                userRowCols[c] = "";

                            lines[rowIndexToClear] = string.Join(",", userRowCols);

                            // ============================
                            // PART 2: Clear the COLUMN from Row 4 downward
                            // ============================

                            for (int i = 3; i < lines.Length; i++)
                            {
                                var cols = lines[i].Split(',').ToList();

                                while (cols.Count <= columnToClear)
                                    cols.Add("");

                                cols[columnToClear] = "";

                                lines[i] = string.Join(",", cols);
                            }

                            // Save file safely
                            File.SetAttributes(fPath, FileAttributes.Normal);

                            File.WriteAllLines(fPath, lines, Encoding.UTF8);

                            File.SetAttributes(fPath,
                                File.GetAttributes(fPath) | FileAttributes.Hidden);

                            CustomMessageBox.Show(
                                $"Selected user '{selectedUser} {selectedftphost}' successfully cleared!",
                                "Success",
                                false);
                            Create.Text = "Create";

                            mainForm2.addProfile.Enabled = true;
                            DeletedSuccessfully?.Invoke(this, EventArgs.Empty);
                        }
                        else
                        {
                            CustomMessageBox.Show($"Selected user was not found: {selectedUser}");
                        }
                    }

                    return;
                }
                else
                {
                    File.Delete(tempPath); // Clean up temp file
                    CustomMessageBox.Show($"Selected user was not found: {selectedUser}");
                }

                // Restore original attributes (Hidden/System/ReadOnly)
                File.SetAttributes(fPath, originalAttributes);
            }
            catch (IOException ex)
            {
                CustomMessageBox.Show($"File error: {ex.Message}. Check if the file is open in another program.");
            }
            catch (Exception ex)
            {
                CustomMessageBox.Show($"An unexpected error occurred: {ex.Message}");
            }

        }

        private void label9_MouseHover(object sender, EventArgs e)
        {
            remoteFolder.Show();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Help.ShowPopup(label14,
         "This setting determines the POS and textfile number generated by the pos system and will be transmitted at the end of each day.\nOtherwise, it will be tagged as Pending/Incomplete sales data.\r\n\r\nExample:\r\n• Entering 1 should generate textfile for POS 1, and the output textfile  should be POS 1 .\r\n• Entering 3 should generate textfile for POS 3, and the output textfile should be POS 3.\r\n\nPlease ensure to use a semicolon (;) as the separator for multiple POS numbers.\r\nExample usage: (1;3;10)",
         label14.PointToScreen(new Point(0, label14.Height)));
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Help.ShowPopup(label15,
         "Specifies the remote folder on the FTP server where textfiles will be uploaded.\r\n\r\n• For Enabled Simple Directory Mode, use /.\r\n• For Disabled Simple Directory Mode, use /TenantRemoteFolder.",
         label15.PointToScreen(new Point(0, label15.Height)));

        }

        private void CreateProfile_panel_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void pos_number_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow control keys (Backspace, Delete, etc.)
            if (char.IsControl(e.KeyChar))
                return;

            // Allow only digits and semicolon
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != ';')
            {
                e.Handled = true;
                //    CustomMessageBox.Show(
                //    "⚠ Only numbers (0-9) and ';' are allowed.",
                //    "Input Warning",
                //    false,
                //    2000
                //);
                pictureBox2_Click(pictureBox2, EventArgs.Empty);
            }
        }

        private void pos_number_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

