using System.Net;
using System.Windows.Forms;

namespace FTP
{
    public partial class FTP_ViewGrid : UserControl
    {
        public FTP_ViewGrid()
        {
            InitializeComponent();
        }
        string SuccesslogFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bin", "logs", "Success_log.txt");
        string FailedlogFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bin", "logs", "Failed_log.txt");
        string maliciousFiles = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bin", "logs", "deletedFile_log.txt");
        // Build the full path to "FTP_Config\config.csv"

        public void LogResult(string status, string message)
        {
            try
            {
                string logDir = Path.GetDirectoryName(SuccesslogFilePath)!;
                if (!Directory.Exists(logDir))
                {
                    Directory.CreateDirectory(logDir);
                }

                string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}|{status}|{message}";

                string targetFile =
                (status.Equals("Success", StringComparison.OrdinalIgnoreCase) ||
                 status.Equals("Info", StringComparison.OrdinalIgnoreCase))
                    ? SuccesslogFilePath // ✅ for Success and Info
                    : status.Equals("Suspicious", StringComparison.OrdinalIgnoreCase)
                            ? maliciousFiles   // ✅ for Suspicious
                            : FailedlogFilePath; // ✅ for others



                File.AppendAllText(targetFile, logEntry + Environment.NewLine);
            }
            catch
            {
                // swallow errors for now, or log to Event Viewer
            }
        }


        private void FTP_ViewGrid_Load(object sender, EventArgs e)
        {
            GetOrCreateDataGridView();
        }

        private CancellationTokenSource cts = new CancellationTokenSource();

        //string textbackupPathHolder = "";

        public void LoadProfile(string username, string password, string server, string protocol, string source, string destination, string local, string port, string passive, string movetotextbackup, string rdir)
        {
            DataGridView dgv = GetOrCreateDataGridView();


            /*files = Directory.GetFiles(local, "*.*");

            if (files.Length == 0)
            {
                nodatafound.Text = $"No files found to upload in local folder [{local}].";
                nodatafound.Visible = true;
                dgv.Visible = false;
                mainForm.disabledBtn();
                return;
            }

            nodatafound.Visible = false;
            nodatafound.Text = string.Empty;
            dgv.Visible = true;

            foreach (string file in files)
            {
                FileInfo fileInfo = new FileInfo(file);
                bool alreadyExists = dgv.Rows.Cast<DataGridViewRow>()
                    .Any(r => r.Cells["Name"].Value?.ToString() == fileInfo.Name);

                if (alreadyExists) continue;

                string ftpPath = $"/{username}/{fileInfo.Name}";
                dgv.Rows.Add(fileInfo.Name, "Waiting...", local, ftpPath, "/");
                textbackupPathHolder = movetotextbackup;
            }*/

            // mainForm.enabledBtn();
        }

        private Task uploadTask;
        private bool isUploading => uploadTask != null && !uploadTask.IsCompleted;

        public async Task sendLoadedfile(string username, string password, string server, string protocol, string source, string destination, string local, string port, string passive, string movetotextbackup, string rdir)
        {
            Form1 mainForm = this.FindForm() as Form1;


            if (string.IsNullOrWhiteSpace(local) || !Directory.Exists(local))
            {
                CustomMessageBox.Show("Invalid or missing local folder path.", "Error", false);
                return;
            }

            DataGridView dgv = GetOrCreateDataGridView();

            /* var excludedExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
             {
                 ".exe", ".bat", ".cmd", ".msi", ".ps1", ".vbs", ".js", ".sh", ".com", ".wsf", ".scr"
             };

             files = Directory.GetFiles(local, "*.*", SearchOption.TopDirectoryOnly)
                              .Where(f => !excludedExtensions.Contains(Path.GetExtension(f)))
                              .ToArray();*/
            string[] files = Directory.GetFiles(local);
            if (files.Length == 0)
            {
                nodatafound.Text = $"No files found to upload in local folder [{local}].";
                nodatafound.Visible = true;
                dgv.Visible = false;
                //mainform1?.Invoke(new Action(() => mainform1.StopBtn.Enabled = false));
                if (mainForm != null)
                {
                    if (mainForm.InvokeRequired)
                        mainForm.Invoke(() => mainForm.StopBtn.Enabled = false);
                    else
                        mainForm.StopBtn.Enabled = false;
                }
                return;
            }
            // mainform1?.Invoke(new Action(() => mainform1.StopBtn.Enabled = true));

            nodatafound.Text = string.Empty;
            nodatafound.Visible = false;
            dgv.Visible = true;

            if (mainForm != null)
            {
                if (mainForm.InvokeRequired)
                    mainForm.Invoke(() => mainForm.StopBtn.Enabled = true);
                else
                    mainForm.StopBtn.Enabled = true;
            }

            dgv.Rows.Clear();

            if (isUploading)
            {
                CustomMessageBox.Show("Upload already in progress.", "Notice", false, 3000);
                return;
            }



            /*cts = new CancellationTokenSource();


            uploadTask = Task.Run(() =>
                UploadFiles(local, username, password, server, protocol, passive, movetotextbackup, dgv, mainForm, cts.Token)
            );*/
            // ... (Your existing check for isUploading stays here) ...

            cts = new CancellationTokenSource();

            // We use 'async' inside Task.Run to allow for non-blocking delays (Task.Delay)
            uploadTask = Task.Run(async () =>
            {
                int maxRetries = 3;
                int delaySeconds = 5;

                for (int attempt = 1; attempt <= maxRetries; attempt++)
                {
                    try
                    {
                        // Call your upload method
                        // NOTE: If UploadFiles is async, add 'await' before it.
                        UploadFiles(local, username, password, server, protocol, passive, movetotextbackup, rdir, dgv, mainForm, cts.Token);

                        // If line above finishes without error, we break the loop (Success!)
                        break;
                    }
                    catch (Exception ex)
                    {
                        // 1. If user clicked 'Stop', do not retry
                        if (cts.Token.IsCancellationRequested) break;

                        // 2. If attempts remain, wait and retry
                        if (attempt < maxRetries)
                        {
                            // Update UI via Invoke to show we are retrying (Optional)
                            if (mainForm != null && !mainForm.IsDisposed)
                            {
                                mainForm.Invoke(new Action(() =>
                                {
                                    // Update a label or status bar here if you have one
                                    // Example: statusLabel.Text = $"Connection lost. Retrying... ({attempt}/{maxRetries})";
                                }));
                            }

                            // Wait 5 seconds before trying again
                            await Task.Delay(TimeSpan.FromSeconds(delaySeconds));
                        }
                        else
                        {
                            // 3. Max retries reached. Throw exception to trigger final failure handling.
                            // Ensure your UploadFiles method throws exceptions up to here!
                            if (mainForm != null && !mainForm.IsDisposed)
                            {
                                mainForm.Invoke(new Action(() =>
                                {
                                    CustomMessageBox.Show($"Upload failed after {maxRetries} attempts.\nError: {ex.Message}", "Failed", false);
                                    mainForm.StopBtn.Enabled = false; // Reset UI
                                }));
                            }
                        }
                    }
                }
            }, cts.Token);
        }

        private async Task UploadFiles(
    string localPath,
    string username,
    string password,
    string server,
    string protocol,
    string passive,
    string movetotextbackup,
    string rdir,
    DataGridView dgv,
    Form1 mainForm,
    CancellationToken token)
        {
            HashSet<string> uploadedFiles = new HashSet<string>();

            //Form1? mainForm = Application.OpenForms.Cast<Form>()
            //.OfType<Form1>()
            //.FirstOrDefault();
            if (mainForm == null)
            {
                CustomMessageBox.Show("⚠️ Main form not found.", "Error", false);
                return;
            }

            var includedExtensions = new HashSet<string>(
                mainForm.Included.Items.Cast<string>(),
                StringComparer.OrdinalIgnoreCase
            );
            string extensionsToShow = string.Join(", ", mainForm.Included.Items.Cast<string>());

            // Display them in the Message Box
            //MessageBox.Show("Currently Included Extensions:\n" + extensionsToShow+ " user " + username, "Included List");

            try
            {
                while (!token.IsCancellationRequested)
                {
                    string[] allFiles;

                    try
                    {
                        allFiles = Directory.GetFiles(localPath);

                    }
                    catch (Exception ex)
                    {
                        CustomMessageBox.Show($"❌ Error accessing local folder:\n{ex.Message}", "Folder Error", false);
                        break;
                    }

                    // 1. Convert the UI Included list to a HashSet for fast filtering

                    // --- START FILTRATION LOGIC ---

                    var checkedExtensions = string.Join(", ",
                    mainForm.Included.Items
                    .Cast<string>()
                    .ToArray());
                    if (checkedExtensions == "") {
                       DialogResult r= CustomMessageBox.Show("Please Add or Include file extensions to be sent.","Wardning", false);
                        if (r == DialogResult.OK) { return; }
                        
                    }
                   
                    // Only allow month/day logic if ".txt" is checked
                    bool allowMonthDayExtensions = checkedExtensions.Contains(".txt");

                    var filesToUpload = allFiles
                        .Where(f =>
                        {
                            string ext = Path.GetExtension(f);
                            if (string.IsNullOrEmpty(ext)) return false;

                            string cleanExt = ext.Substring(1).ToUpper(); // remove dot, uppercase

                            // Month/day logic
                            if (allowMonthDayExtensions)
                            {
                                // Single-character month extensions 1-9, A-C
                                if (cleanExt.Length == 1 && "123456789ABC".Contains(cleanExt))
                                    return true;

                                // Month + day extensions (e.g., 101, A01)
                                if (cleanExt.Length == 3)
                                {
                                    char monthChar = cleanExt[0];
                                    string dayPart = cleanExt.Substring(1);

                                    if ("123456789ABC".Contains(monthChar) && int.TryParse(dayPart, out int dayNum))
                                    {
                                        if (dayNum >= 1 && dayNum <= 31)
                                            return true;
                                    }
                                }
                            }

                            // Explicitly checked extensions
                            return checkedExtensions.Contains(ext.ToLower()); // keep lowercase comparison
                        })
                        .ToList();

                    // Files to delete = everything else
                    var filesToDelete = allFiles.Except(filesToUpload).ToList();

                    // New files to upload (ignore already uploaded)
                    var newFiles = filesToUpload
                        .Where(f => !uploadedFiles.Contains(Path.GetFileName(f)))
                        .ToList();




                    if (newFiles.Count == 0 && filesToDelete.Count == 0)
                    {
                        await Task.Delay(2000, token);
                        continue;
                    }

                    foreach (string file in newFiles)
                    {
                        //MessageBox.Show($"System Extension: '{Path.GetExtension(file)}'");
                        if (token.IsCancellationRequested) break;

                        string fileName;
                        try
                        {
                            FileInfo fileInfo = new FileInfo(file);
                            fileName = fileInfo.Name;
                            //MessageBox.Show(fileName);
                        }
                        catch (Exception ex)
                        {
                            CustomMessageBox.Show($"⚠️ Failed to read file info:\n{file}\n{ex.Message}", "File Error", false);
                            continue;
                        }

                        dgv.Invoke(() =>
                        {
                            bool alreadyExists = dgv.Rows.Cast<DataGridViewRow>()
                                .Any(r => r.Cells["Name"].Value?.ToString() == fileName);

                            if (!alreadyExists)
                            {
                                //string ftpPath = $"/{username}/{fileName}";
                                //dgv.Rows.Add(fileName, "Waiting...", localPath, ftpPath, "/");
                                string cleanDir = rdir.Replace("\\", "/").TrimEnd('/');
                                if (!cleanDir.StartsWith("/")) cleanDir = "/" + cleanDir;
                                if (cleanDir == "/") cleanDir = ""; // Use empty for root to avoid double //

                                // 2. Construct separate Remote Path and FTP URL
                                string remotePath = $"{cleanDir}/{fileName}".Replace("//", "/");
                                dgv.Rows.Add(fileName, "Waiting...", localPath, remotePath, "/");
                                //success = false;
                            }
                        });

                        bool success;
                        try
                        {
                            success = await UploadSingleFile(file, username, password, server, protocol, passive, movetotextbackup, rdir, dgv, token);

                        }
                        catch (Exception ex)
                        {
                            CustomMessageBox.Show($"❌ Upload failed for:\n{file}\n{ex.Message}", "Upload Error", false);

                            success = false;
                        }

                        if (success)
                            uploadedFiles.Add(fileName);


                    }

                    if (errorMessages.Any())
                    {
                        if (mainForm.InvokeRequired)
                        {
                            mainForm.Invoke(() => mainForm.StopBtn.Enabled = false);
                        }
                        //CustomMessageBox.Show($"❌ Detailed Error:\n{ex.ToString()}", "Upload Error", false);
                        string message = "Error uploading the following files:\n" + string.Join("\n", errorMessages);

                        DialogResult result = CustomMessageBox.Show(
                            message,
                            "Upload Errors",
                            false
                        );

                        if (result == DialogResult.OK)  // ✅ added parentheses and fixed syntax
                        {
                            mainForm.Invoke(() => mainForm.loadPendingSales(username));
                        }

                        errorMessages.Clear(); // ✅ clear after processing

                    }



                    // Post-upload: handle excluded files if they exist
                    if (filesToDelete.Count > 0)
                    {
                        string excludedList = string.Join("\n • ", filesToDelete.Select(Path.GetFileName));

                        CustomMessageBox.Show(
                            $"🚫 The following file(s) were excluded and will be deleted:\n• {excludedList}",
                            "Excluded Files Detected",
                            false, 5000
                        );
                        //LogResult("Suspicious", $" Action | Deleted: \n • {excludedList}");

                        foreach (var excludedFile in filesToDelete)
                        {
                            try
                            {
                                File.Delete(excludedFile);
                                //CustomMessageBox.Show($"⚠️ Filtered File file {excludedFile} Successfully Removed!", "File Cleaned", false);
                                LogResult("Suspicious", $"Action|Deleted: \n • {excludedList}");
                            }
                            catch (Exception ex)
                            {
                                CustomMessageBox.Show($"⚠️ Failed to delete excluded file:\n{excludedFile}\n{ex.Message}", "Deletion Error", false);
                            }
                        }
                    }

                    dgv.Invoke(() =>
                    {
                        var rows = dgv.Rows.Cast<DataGridViewRow>();

                        bool allCompleted = rows.All(r => r.Cells["Status"].Value?.ToString() == "Completed");
                        bool allFailed = rows.All(r => r.Cells["Status"].Value?.ToString() == "Failed");

                        if (allCompleted)
                        {
                            // Disable Stop button and refresh pending sales
                            mainForm.Invoke((Action)(() =>
                            {
                                mainForm.StopBtn.Enabled = false;

                                // This method should now handle its own logging inside Form1
                                mainForm.loadPendingSales(username);

                                // If you prefer to log from here instead of inside loadPendingSales:
                                if (string.IsNullOrWhiteSpace(mainForm.missingDatesText))

                                    LogResult("Info", "Upload cycle complete: No pending sales found.");
                                else
                                    LogResult("Warning", "Upload cycle complete: Gaps still exist in sales history.");
                            }));



                        }
                        else if (allFailed)
                        {
                            // ❌ Log once if all uploads failed
                            if (!string.IsNullOrWhiteSpace(mainForm.missingDatesText))
                                LogResult("Warning", $"Pending or missing sales file(s): {mainForm.missingDatesText}");
                        }
                    });


                    //cts.Cancel();
                    //await Task.Delay(1000, token);
                    break;
                }
            }

            catch (OperationCanceledException)
            {
                // Graceful cancellation — no message needed
            }
            catch (Exception ex)
            {
                //CustomMessageBox.Show($"❌ Unexpected error in upload loop:\n{ex.Message}", "Unhandled Exception", false);
                //break;
            }
        }

        private List<string> errorMessages = new List<string>();

        private async Task<bool> UploadSingleFile(string fullPath, string username, string password, string server, string protocol, string passive, string textbackupPathHolder, string rdir, DataGridView dgv, CancellationToken token)
        {
            // 1. Setup local variables
            string fileName = Path.GetFileName(fullPath);
            Form1 mainForm = this.FindForm() as Form1;
            //string remoteFolder = mainForm?.txtDestination.Text ?? ""; // Get /UMWAMI11 from UI

            DataGridViewRow? row = (DataGridViewRow?)dgv.Invoke(new Func<DataGridViewRow?>(() =>
                dgv.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => r.Cells["Name"].Value?.ToString() == fileName)
            ));

            if (row == null)
            {
                dgv.Invoke((MethodInvoker)delegate
                {
                    int index = dgv.Rows.Add(fileName, "Retrying...", server, "...", "...");
                    row = dgv.Rows[index];
                });
            }

            int port = protocol == "SFTP" ? 22 : 21;
            string destinationFolder = textbackupPathHolder;
            string destinationPath = Path.Combine(destinationFolder, fileName);
            //MessageBox.Show(rdir);

            string cleanDir = rdir.Replace("\\", "/").TrimEnd('/');
            if (!cleanDir.StartsWith("/")) cleanDir = "/" + cleanDir;
            if (cleanDir == "/") cleanDir = ""; // Use empty for root to avoid double //

            // 2. Construct separate Remote Path and FTP URL
            string remotePath = $"{cleanDir}/{fileName}".Replace("//", "/");
            string ftpUrl = $"ftp://{server.TrimEnd('/')}/{remotePath.TrimStart('/')}";

            bool uploadSuccess = false;

            try
            {
                byte[] fileContents = await File.ReadAllBytesAsync(fullPath, token);
                //MessageBox.Show(ftpUrl);
                if (protocol == "FTP" || protocol == "FTPS")
                {
                    FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpUrl);
                    request.Method = WebRequestMethods.Ftp.UploadFile;
                    request.Credentials = new NetworkCredential(username, password);
                    request.UsePassive = passive.ToLower() == "true";
                    request.UseBinary = true;
                    request.KeepAlive = false;
                    // ... (your existing request settings) ...

                    using (Stream requestStream = await request.GetRequestStreamAsync())
                    {
                        await requestStream.WriteAsync(fileContents, 0, fileContents.Length, token);
                    }

                    using (FtpWebResponse response = (FtpWebResponse)await request.GetResponseAsync())
                    {
                        // IMPORTANT: You must set this to true here!
                        uploadSuccess = true;
                    }
                }
                else if (protocol == "SFTP")
                {
                    using (var sftp = new Renci.SshNet.SftpClient(server, port, username, password))
                    {
                        sftp.Connect();
                        using (var ms = new MemoryStream(fileContents))
                        {
                            // SFTP takes the PATH, not the URL
                            sftp.UploadFile(ms, remotePath);
                        }
                        sftp.Disconnect();
                        uploadSuccess = true;
                    }
                }


                if (!uploadSuccess) throw new Exception("Could not upload to root or virtual directory.");

                // --- Post-Upload: Move to Local Backup ---
                if (!Directory.Exists(destinationFolder)) Directory.CreateDirectory(destinationFolder);
                if (File.Exists(destinationPath)) File.Delete(destinationPath);
                File.Move(fullPath, destinationPath);

                if (row != null)
                {
                    dgv.Invoke((MethodInvoker)delegate
                    {
                        row.Cells["Status"].Value = "Completed";
                        if (dgv.Columns.Contains("Move"))
                            row.Cells["Move"].Value = "Moved to Backup";

                        // Force the grid to repaint the row
                        dgv.InvalidateRow(row.Index);
                    });
                }

                LogResult("Success", $"Uploaded {fileName} to {server}");
                return true;
            }
            catch (Exception ex)
            {
                if (row != null)
                {
                    dgv.Invoke((MethodInvoker)delegate
                    {
                        row.Cells["Status"].Value = "Failed";
                        dgv.InvalidateRow(row.Index);
                    });
                }
                errorMessages.Add(fileName);
                LogResult("Failed", $"Error for {fileName}: {ex.Message}");
                return false;
            }
        }





        private DataGridView CreateDataGridView()
        {
            DataGridView dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.FromArgb(245, 255, 250),
                CellBorderStyle = DataGridViewCellBorderStyle.None,
                BorderStyle = BorderStyle.None,
            };

            dgv.AdvancedColumnHeadersBorderStyle.All = DataGridViewAdvancedCellBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.LightGray;

            dgv.Columns.Add("Name", "Name");
            dgv.Columns.Add("Status", "Status");
            dgv.Columns.Add("Source", "Local Source");
            dgv.Columns.Add("Destination", "Remote Destination");
            dgv.Columns.Add("Move", "Action Rule");

            dgv.CellFormatting += Dgv_CellFormatting;
            return dgv;
        }

        private void Dgv_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            DataGridView dgv = sender as DataGridView;

            if (dgv.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
            {
                string status = e.Value.ToString();

                if (status == "Completed")
                {
                    e.CellStyle.ForeColor = Color.Green;
                    e.CellStyle.Font = new Font(dgv.Font, FontStyle.Bold);
                }
                else if (status == "Failed")
                {
                    e.CellStyle.ForeColor = Color.Red;
                    e.CellStyle.Font = new Font(dgv.Font, FontStyle.Bold);
                }
                else if (status == "Waiting...")
                {
                    e.CellStyle.ForeColor = Color.Orange;
                }
            }
        }

        public void StopUploading()
        {
            if (cts != null)
            {
                cts.Cancel();
                DialogResult result = CustomMessageBox.Show("Canceled successfully!", "Success", false);
            }
        }

        private DataGridView GetOrCreateDataGridView()
        {
            foreach (Control ctrl in GridPanel.Controls)
            {
                if (ctrl is DataGridView dgv)
                    return dgv;
            }

            DataGridView newDgv = CreateDataGridView();
            GridPanel.Controls.Add(newDgv);
            return newDgv;
        }

        internal void downloadsales(string username, string password, string server, string protocol, string source, string destination, string local, string port, string passive, string movetotextbackup)
        {
            throw new NotImplementedException();
        }
    }
}
