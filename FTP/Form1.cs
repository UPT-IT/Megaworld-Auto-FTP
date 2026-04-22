using FluentFTP;
using MEGAWORLD_FTP;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using Button = System.Windows.Forms.Button;
using Timer = System.Windows.Forms.Timer;

namespace FTP
{



    public partial class Form1 : Form
    {


        public DateTime appStartTime;
        // These stay so your existing methods don't throw errors
        private TimeSpan countdownTime;
        private System.Windows.Forms.Timer countdownTimer;

        // ADD THIS: This tracks everyone else while you are looking at one user
        private Dictionary<string, TimeSpan> userCountdowns = new Dictionary<string, TimeSpan>();


        public string selectedUsername = string.Empty; // Store the selected username
        public string selectedPassword = string.Empty; // Store the selected username
        public string selectedserver = string.Empty; // Store the selected username
        public string selectedProtocol = string.Empty; // Store the selected username
        public string selectedSource = string.Empty; // Store the selected username
        public string selectedDestination = string.Empty; // Store the selected username
        public string selectedLocal = string.Empty; // Store the selected username
        public string selectedPort = string.Empty; // Store the selected username
        public string selectedPassive = string.Empty; // Store the selected username
        public string selectedMoveDIr = string.Empty; // Store the selected username
        string selectedType = string.Empty;
        string selectedBol = string.Empty;
        public string selectedInterval = string.Empty;
        public string selectedRdir = string.Empty;
        public string selectedPOSnum = string.Empty;
        //public string selectedRdir = string.Empty;




        public static Form1 Instance { get; private set; }
        public object previousText { get; private set; }
        private string version;

        public Form1()
        {
            InitializeComponent();
            /////////////////////////////////////

            ///app versioning////////////////
            Version v = Assembly.GetExecutingAssembly().GetName().Version;

            int major = v.Major;
            int minor = v.Minor;
            int build = v.Build;
            int rev = v.Revision;

            // Carry over hundreds into Build
            int buildIncrement = rev / 100;    // how many hundreds
            int lastTwoDigits = rev % 100;     // keep revision within 0–99

            int finalBuild = build + buildIncrement;
            int finalRevision = lastTwoDigits;


            version = $"{major}.{minor}.{finalBuild}.{finalRevision:D2}";

            // Format as 1.0.0.01
            version = $"{v.Major}.{v.Minor}.{v.Build}.{(v.Revision % 100):D2}"; ;
            /////////////////////////////////////
            ///app end versioning////////////////


            panel3.MouseDown += Form_MouseDown;
            panel_marquee.MouseDown += Form_MouseDown;
            label_marquee.MouseDown += Form_MouseDown;
            label3.MouseDown += Form_MouseDown;
            // Show the time and date in your label;
            ShowDateTime.Text = appStartTime.ToString("MM-dd-yyyy HH:mm tt");

            // Calculate the delay until the next full interval (e.g., 1 hour)

            Instance = this;
        }



        int intervalValue;//for countdown



        //string version = Assembly.GetExecutingAssembly().GetName().Version.ToString(4);




        private void Form1_Load(object sender, EventArgs e)
        {
            this.label1.Paint += new PaintEventHandler(this.label1_Paint);
            this.StopBtn.Paint += new PaintEventHandler(this.StopBtn_Paint);
            this.Includedbtn.Paint += new PaintEventHandler(this.DisabledBTN_Paint);
            this.Excludedbtn.Paint += new PaintEventHandler(this.DisabledBTN_Paint);
            this.hourly.Paint += new PaintEventHandler(this.DisabledBTN_Paint);
            this.minutes.Paint += new PaintEventHandler(this.DisabledBTN_Paint);
            this.daily.Paint += new PaintEventHandler(this.DisabledBTN_Paint);

            ///MARQUEEE




            ////Paint Label
            StartBtn.FlatStyle = FlatStyle.Flat;
            StartBtn.FlatAppearance.BorderSize = 0;
            StartBtn.BackColor = Color.LightCyan; // Or any solid base color

            // Set hover color to a solid visible color
            StartBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(224, 242, 251);
            StartBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(170, 170, 230);
            //StartBtn
            StopBtn.FlatStyle = FlatStyle.Flat;
            StopBtn.FlatAppearance.BorderSize = 0;
            StopBtn.BackColor = Color.LightCyan; // Or any solid base color

            // Set hover color to a solid visible color
            StopBtn.FlatAppearance.MouseOverBackColor = Color.FromArgb(224, 242, 251);
            StopBtn.FlatAppearance.MouseDownBackColor = Color.FromArgb(170, 170, 230);
            //StopBtn
            scheduler.FlatAppearance.BorderSize = 0;

            // string rootDirectory = Path.GetPathRoot(Environment.CurrentDirectory);





            int currentYear = DateTime.Now.Year;
            int developdate = 2025;
            if (currentYear > developdate)
            {
                copyright.Text = $"Copyright © {developdate} - {currentYear} MegaworldAutoFTP";
            }
            else
            {
                copyright.Text = $"Copyright © {developdate} MFTP";
                getappBuild.Text += " " + version;
            }


            StartBlinking();



            notifyIcon.Visible = false;
            // Add the click event handler for scheduler button
            scheduler.Click += SchedulerButton_Click;
            panel2.Controls.Add(scheduler);

            //hooked
            //Excluded.ItemCheck += Excluded_ItemCheck;
            //Included.ItemCheck += Excluded_ItemCheck;
            //Exludedbtn.DoubleClick += Exludedbtn_DoubleClick;



            //call the function to load sidepanel buttons dynamically    
            create_Profile1.DataSavedSuccessfully += Create_Profile_DataSavedSuccessfully;
            create_Profile1.DeletedSuccessfully += Delete_Profile_DeletedSuccessfully;

            create_Profile1.UpdateSavedSuccessfully += Create_Profile_UpdateSavedSuccessfully;


            DateTime now = DateTime.Now;
            string fullDateTime = now.ToString("MM-dd-yyyy HH:mm tt"); // 2025-03-26 10:45:30
            ShowDateTime.Text = fullDateTime;

            //string[] files = Directory.GetFiles(selectedMoveDIr);
            //IsInternetAvailable();

            load_profile(); // if profile exist load automaticaly
            showFtpModule();
            movePrevyearfiles();
            loadPendingSales(selectedUsername);
            //ShowPendingSales();
            //MARQUEE
            if (missingDatesText != "")
            {
                Timer timer = new Timer();
                timer.Interval = 80; // speed
                timer.Tick += Timer_Tick;
                timer.Start();
            }
            else { label_marquee.Text = ""; }

            //restart countdown once done
            if (string.IsNullOrWhiteSpace(duration.Text))
                return;

            timeintervalfuntions();

            ///  sExplorer.Enabled = true;

            //disabledBtn();
            // Set the parameter value
            // showremaingintime.Text = selectedInterval.ToString();
        }
        private void RestoreGlobalExclusions(List<string> lines)
        {
            for (int i = 4; i < lines.Count; i++)
            {
                var columns = lines[i].Split(',');
                if (columns.Length > 2) // Column C is index 2
                {
                    string ext = columns[2].Trim();
                    if (!string.IsNullOrWhiteSpace(ext) && !ext.StartsWith("Excluded "))
                    {
                        // Only add it if it's currently missing from the list
                        if (!Excluded.Items.Contains(ext))
                        {
                            Excluded.Items.Add(ext, false);
                        }
                    }
                }
            }
        }

        //MARQUEE
        private void Timer_Tick(object sender, EventArgs e)
        {
            // Move label horizontally from right to left
            label_marquee.Left -= 3;

            // Reset position when it goes out of view
            if (label_marquee.Right < 0)
            {
                label_marquee.Left = this.Width;
            }
        }
        private void timeintervalfuntions()
        {
            if (string.IsNullOrEmpty(selectedUsername)) return;

            // 1. DATA LOGIC: Only create a NEW timer if the user doesn't have one
            if (!userCountdowns.ContainsKey(selectedUsername))
            {
                // Only try to create if duration is set
                if (int.TryParse(duration.Text, out int intervalValue) && intervalValue > 0)
                {
                    TimeSpan ts = TimeSpan.Zero;
                    if (hourly.Checked) ts = TimeSpan.FromHours(intervalValue);
                    else if (minutes.Checked) ts = TimeSpan.FromMinutes(intervalValue);
                    else if (daily.Checked) ts = TimeSpan.FromHours(24);

                    if (ts != TimeSpan.Zero)
                    {
                        userCountdowns[selectedUsername] = ts;
                    }
                }
            }

            // 2. UI LOGIC: Update the display immediately for the clicked user
            if (userCountdowns.ContainsKey(selectedUsername))
            {
                // Tune the UI variable 'countdownTime' to the dictionary value
                countdownTime = userCountdowns[selectedUsername];
                showremaingintime.Text = countdownTime.ToString(@"h\:mm\:ss");
            }
            else
            {
                // If no schedule is set for this user, show zero or empty
                showremaingintime.Text = "0:00:00";
            }

            // 3. TIMER ENGINE: Ensure the background engine is running (one instance only)
            if (countdownTimer == null)
            {
                countdownTimer = new System.Windows.Forms.Timer { Interval = 1000 };
                countdownTimer.Tick += CountdownTimer_Tick;
                countdownTimer.Start();
            }
        }

        private void StartCountdown(int hours, int minutes, int seconds)
        {
            // FIX 1: Stop any existing timer before starting a new one
            if (countdownTimer != null)
            {
                countdownTimer.Stop();
                countdownTimer.Dispose();
            }

            if (!string.IsNullOrEmpty(duration.Text))
            {
                countdownTime = new TimeSpan(hours, minutes, seconds);

                countdownTimer = new System.Windows.Forms.Timer();
                countdownTimer.Interval = 1000;
                countdownTimer.Tick += CountdownTimer_Tick;
                countdownTimer.Start();

                showremaingintime.Text = countdownTime.ToString(@"h\:mm\:ss");
            }
            // Set initial countdown time

        }
        private async void CountdownTimer_Tick(object sender, EventArgs e)
        {
            // Use a copy of keys to avoid "Collection was modified" errors
            var usernames = userCountdowns.Keys.ToList();

            foreach (var user in usernames)
            {
                if (userCountdowns[user].TotalSeconds > 0)
                {
                    userCountdowns[user] = userCountdowns[user].Subtract(TimeSpan.FromSeconds(1));
                }
                else
                {
                    // Time up!
                    userCountdowns.Remove(user);
                    await Runtrigger(user);

                    // Re-queue the timer for this user based on their CSV settings
                    // This happens in the background without affecting UI clicks
                    //  RefreshUserTimerFromCSV(user);
                }
            }

            // UPDATE UI: This happens every second. If you switched users, 
            // it will now automatically start showing the other user's time.
            if (!string.IsNullOrEmpty(selectedUsername))
            {
                if (userCountdowns.ContainsKey(selectedUsername))
                {
                    showremaingintime.Text = userCountdowns[selectedUsername].ToString(@"h\:mm\:ss");
                }
                else
                {
                    showremaingintime.Text = "0:00:00";
                }
            }
        }
        private async Task Runtrigger(string userToProcess = null)
        {
            // If no user is passed (Manual Click), use the UI's selected user
            // If a user is passed (Timer), use that specific user
            string targetUser = userToProcess ?? this.selectedUsername;

            if (string.IsNullOrEmpty(targetUser))
            {
                //LogResult("Error", "No user selected for trigger.");
                return;
            }

            if (selectedSource == "PC FOLDER" && selectedDestination == "FTP SERVER")
            {
                // Pass the specific targetUser down the chain
                await trigger_mallsending(targetUser);

                create_Profile1.ResetApplicationState(targetUser);
            }
            else
            {
                trigger_download(targetUser);
            }
        }

        // This goes in your Main Form (e.g., Form1.cs)
        public void RefreshAndSelectUser(string usernameToSelect)
        {
            List<Dictionary<string, string>> users = GetUserDetailsFromCsv();
            // 1. Refresh the side panel (this clears and re-adds buttons from CSV)
            AddButtonsidepanel(users);


            // 2. Loop through the new buttons to find the updated user
            foreach (Control ctrl in panel1.Controls) // Replace with your actual panel name
            {
                if (ctrl is Button btn && btn.Text.Trim() == usernameToSelect)
                {
                    // 3. This triggers the click event logic you already wrote
                    btn.PerformClick();

                    break;
                }
            }
        }


        //if profile exist load automaticaly
        void load_profile()
        {

            var validUsers = GetUserDetailsFromCsv();
            int validUserCount = validUsers.Count(u => !string.IsNullOrWhiteSpace(u["Username"]));
            bool isMaxUsers = validUserCount >= 2;


            List<Dictionary<string, string>> users = GetUserDetailsFromCsv();

            /*if (users.Count ==0 && !File.Exists(filePath))
            {
                // MessageBox.Show("No users found in CSV file!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                AddprofileModule();
                showFtpModule(); //calling the explorrer button

                sExplorer.Enabled = false;
                ftP_ViewGrid1.Visible = false;
                explorer1.Visible = false;
                create_Profile1.Visible = true;
                scheduler.Enabled = false;
                disabledBtn();
                return;
            }*/
            if (isMaxUsers)
            {
                addProfile.Enabled = false;

            }
            //extractIncluded_ext();
            sExplorer.Enabled = true;
            explorer1.Visible = false;
            ftP_ViewGrid1.Visible = true;
            // scheduler.Enabled = false;
            //addnewprofileButton();

            AddprofileModule();

            showFtpModule();//calling the explorrer button
            show_logs();
            AddButtonsidepanel(users);
            ShowPendingSales();


            //showSourceExplorer();
        }



        private void Create_Profile_DataSavedSuccessfully(object sender, EventArgs e)
        {
            List<Dictionary<string, string>> users = GetUserDetailsFromCsv();
            load_profile();
            AddButtonsidepanel(users); // Refresh sidepanel buttons dynamically

            // addProfile.Text = "Edit Profile";
            ftP_ViewGrid1.Visible = true;
        }
        private void Create_Profile_UpdateSavedSuccessfully(object sender, EventArgs e)
        {
            List<Dictionary<string, string>> users = GetUserDetailsFromCsv();
            panel1.Refresh();
            //Included.Refresh();
            //AddButtonsidepanel(users); // Refresh sidepanel buttons dynamically
            //load_profile();
            ftP_ViewGrid1.Visible = true;
        }
        private void Delete_Profile_DeletedSuccessfully(object sender, EventArgs e)
        {
            List<Dictionary<string, string>> users = GetUserDetailsFromCsv();
            load_profile();
            AddButtonsidepanel(users); // Refresh sidepanel buttons dynamically
            panel1.Refresh();
            panel2.Refresh();

            //AddButtonsidepanel(users); // Refresh sidepanel buttons dynamically
            //load_profile();
            ftP_ViewGrid1.Visible = true;
        }
        //disabled 
        public void disabledBtn()
        {
            //StartBtn.Enabled = false;
            //StopBtn.Enabled = false;
            if (create_Profile1.Create.Text == "Edit Profile")
            {
                create_Profile1.LocalSource.Enabled = false;
                create_Profile1.LocalDir.Enabled = false;
                create_Profile1.Dest.Enabled = false;
                create_Profile1.ftp_server.Enabled = false;
                create_Profile1.ftp_Username.Enabled = false;
                create_Profile1.ftp_Password.Enabled = false;
                create_Profile1.ftp_Protocol.Enabled = false;
                create_Profile1.ftp_Port.Enabled = false;
                create_Profile1.backupText.Enabled = false;
                create_Profile1.ftp_Passive.Enabled = false;
                create_Profile1.local_browsDir.Enabled = false;
                create_Profile1.ftp_BrowseDIR.Enabled = false;
                create_Profile1.ftp_TestCon.Enabled = false;
                create_Profile1.button1.Enabled = false;
                //create_Profile1.Delete_profile.Enabled = true;
                //create_Profile1.Create.Enabled = false;
                create_Profile1.pos_number.Enabled = false;
                create_Profile1.remoteFolder.Enabled = false;
                create_Profile1.reverse_trans.Enabled = false;
            }

            // ScheduleBtn.Enabled = false;
        }
        public void enabledBtn()
        {
            StartBtn.Enabled = true;
            StopBtn.Enabled = false;
            ///ScheduleBtn.Enabled = true;
        }

        Button PendingDateBtn = new Button
        {
            Text = "⚠️Pending",
            ForeColor = Color.Red,
            BackColor = Color.FromArgb(43, 43, 63),
            Width = 80,
            Height = 28,
            Location = new Point(0, 50),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold)
        };

        Button logsBtn = new Button
        {
            Text = "Show Logs",
            ForeColor = Color.FromArgb(99, 171, 242),
            BackColor = Color.FromArgb(43, 43, 63),
            Width = 80,
            Height = 28,
            Location = new Point(-90, 50), // moved X to 90 so it's beside Pending button
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold)
        };
        private void show_logs()
        {
            logsBtn.Click += (sender, e) =>
            {
                // Create a new temporary form
                using (Form modal = new Form())
                {
                    modal.Text = "Logs";
                    modal.Size = new Size(800, 500);
                    modal.FormBorderStyle = FormBorderStyle.None;
                    modal.StartPosition = FormStartPosition.CenterScreen;
                    /* modal.StartPosition = FormStartPosition.Manual; // ✅ Use Manual so we can set exact position

                     // 🧭 Get screen working area (excluding taskbar)
                     Rectangle screenArea = Screen.PrimaryScreen.WorkingArea;
                     double offset = 2.5;
                     int x = (int)(Screen.PrimaryScreen.WorkingArea.Right - modal.Width +1500);
                     int y = (int)((Screen.PrimaryScreen.WorkingArea.Height - modal.Height) / offset);
                     // 📍 Position: Right side of the screen
                     modal.Location = new Point(x, y);*/


                    MaliciousFile logControl = new MaliciousFile();
                    logControl.Dock = DockStyle.Fill;

                    modal.Controls.Add(logControl);

                    // Example logs
                    //logControl.AddLog("Success", "File1.txt uploaded successfully");
                    //logControl.AddLog("Failed", "File2.txt failed to upload (timeout)");
                    string SuccesslogFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bin", "logs", "Success_log.txt");
                    string FailedlogFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bin", "logs", "Failed_log.txt");
                    string maliciousFiles = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bin", "logs", "deletedFile_log.txt");
                    logControl.LoadSuccessLogs(SuccesslogFilePath);
                    logControl.LoadFailedLogs(FailedlogFilePath);
                    logControl.LoadDeletedFiles(maliciousFiles);

                    modal.ShowDialog(this); // block main form until closed
                }

            };
        }
        void ShowPendingSales()
        {
            // Remove button borders
            PendingDateBtn.FlatAppearance.BorderSize = 0;
            logsBtn.FlatAppearance.BorderSize = 0;

            // Center both buttons together
            int gap = 10;
            int totalWidth = logsBtn.Width + PendingDateBtn.Width + gap;

            // Align group to the right side of the panel with a 10px margin
            int startX = panel9.Width - totalWidth - 2;
            int centerY = (panel9.Height - PendingDateBtn.Height) / 2;

            // Position buttons
            logsBtn.Location = new Point(startX, centerY);
            PendingDateBtn.Location = new Point(startX + logsBtn.Width + gap, centerY);

            // Add buttons to panel (only once to avoid duplicates)
            if (!panel9.Controls.Contains(PendingDateBtn))
                panel9.Controls.Add(PendingDateBtn);
            if (!panel9.Controls.Contains(logsBtn))
                panel9.Controls.Add(logsBtn);

            // Click events


            PendingDateBtn.Click += (sender, e) =>
            {
                loadPendingSales(selectedUsername);
            };
        }


        //private bool isEditingAddProfile = false;
        public Button addProfile = new Button
        {
            Text = "Add Profile",  // Use username as button text
            ForeColor = Color.FromArgb(81, 155, 227),
            // BackColor = Color.FromArgb(231, 231, 255),
            Width = 112,
            Height = 33,
            Location = new Point(0, 1),
            FlatStyle = FlatStyle.Flat, // Removes the border
            Font = new Font("Segoe UI", 9F, FontStyle.Bold)
        };

        public bool isAuthorized;
        string pass = "IT-@ud1t";
        void AddprofileModule()
        {
            Button clickaddProfile = null;
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bin", "config.csv");
            //int validUserCount = 0;

            isAuthorized = false;

            var validUsers = GetUserDetailsFromCsv();
            int validUserCount = validUsers.Count(u => !string.IsNullOrWhiteSpace(u["Username"]));
            //bool isMaxUsersReached = validUserCount >= 2;






            addProfile.FlatAppearance.BorderSize = 0; // Removes the border
                                                      //addProfile.FlatAppearance.MouseOverBackColor = Color.FromArgb(43, 43, 63); // Set hover color
            addProfile.MouseEnter += (s, e) => addProfile.ForeColor = Color.FromArgb(81, 155, 227); // Change to blue on hover
            addProfile.MouseLeave += (s, e) => addProfile.ForeColor = Color.FromArgb(105, 108, 255);
            sideTop_panel.Controls.Add(addProfile);

            addProfile.FlatAppearance.BorderSize = 0;

            addProfile.MouseEnter += (s, e) =>
            {
                if (addProfile != clickaddProfile)
                {
                    addProfile.BackColor = Color.FromArgb(224, 242, 251); // Hover background
                    //addProfile.ForeColor = Color.FromArgb(99, 171, 242); // Hover text
                }
            };

            addProfile.MouseLeave += (s, e) =>
            {
                if (addProfile != clickaddProfile)
                {
                    addProfile.BackColor = panel1.BackColor; // Reset background
                    addProfile.ForeColor = Color.FromArgb(81, 155, 227); // Reset text
                }
            };
            addProfile.Click += (sender, e) =>
            {



                // addProfile.Text = "Add Profile";

                StartBtn.Enabled = false;
                bool isMaxUsers = validUserCount >= 2;

                if (!isMaxUsers)
                {
                    addProfile.Enabled = true;
                    scheduler.Enabled = false;
                    create_Profile1.Delete_profile.Enabled = false;
                    create_Profile1.ClearFields();
                    create_Profile1.LocalSource.Enabled = false;
                    create_Profile1.LocalDir.Enabled = false;
                    create_Profile1.Dest.Enabled = false;
                    create_Profile1.ftp_server.Enabled = false;
                    create_Profile1.ftp_Username.Enabled = false;
                    create_Profile1.ftp_Password.Enabled = false;
                    create_Profile1.ftp_Protocol.Enabled = false;
                    create_Profile1.ftp_Port.Enabled = false;
                    create_Profile1.backupText.Enabled = false;
                    create_Profile1.ftp_Passive.Enabled = false;
                    create_Profile1.local_browsDir.Enabled = false;
                    create_Profile1.ftp_BrowseDIR.Enabled = false;
                    create_Profile1.ftp_TestCon.Enabled = false;
                    create_Profile1.button1.Enabled = false;
                    //create_Profile1.Delete_profile.Enabled = true;
                    //create_Profile1.Create.Enabled = false;
                    create_Profile1.pos_number.Enabled = false;
                    create_Profile1.remoteFolder.Enabled = false;
                    create_Profile1.reverse_trans.Enabled = false;
                    create_Profile1.Create.Enabled = false;

                    ftP_ViewGrid1.Visible = false;
                    explorer1.Visible = false;
                    create_Profile1.Visible = true;
                    // Disable inputs after successful create

                    //create_Profile1.ClearFields();

                    //back:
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



                            // goto back;

                        }
                        else
                        {
                            isAuthorized = true;


                        }

                    }


                    // Password correct, enable controls
                    //mainForm.UncheckSwitchbuttonSafely();
                    //Addbtn.Visible = false;



                    DialogResult res = CustomMessageBox.Show("✅ Access Granted", "Success", false);
                    if (res == DialogResult.OK)
                    {

                        //Create.Text = "Update";

                        create_Profile1.Delete_profile.Enabled = true;
                        create_Profile1.LocalSource.Enabled = true;
                        create_Profile1.LocalDir.Enabled = true;
                        create_Profile1.Dest.Enabled = true;
                        create_Profile1.ftp_server.Enabled = true;
                        create_Profile1.ftp_Username.Enabled = true;
                        create_Profile1.ftp_Password.Enabled = true;
                        create_Profile1.ftp_Protocol.Enabled = true;
                        create_Profile1.ftp_Port.Enabled = true;
                        create_Profile1.backupText.Enabled = true;
                        create_Profile1.ftp_Passive.Enabled = true;
                        create_Profile1.local_browsDir.Enabled = true;
                        create_Profile1.ftp_BrowseDIR.Enabled = true;
                        create_Profile1.ftp_TestCon.Enabled = true;
                        create_Profile1.button1.Enabled = true;

                        create_Profile1.Create.Enabled = true;
                        create_Profile1.reverse_trans.Enabled = true;
                        create_Profile1.pos_number.Enabled = true;
                        create_Profile1.remoteFolder.Enabled = true;
                        create_Profile1.remoteFolder.Text = "/";

                        // mainForm.scheduler.Enabled = true;
                        //mainForm.StartBtn.Enabled = false;
                    }


                    //create_Profile1.Addbtn.Visible = validUserCount < 2;




                    //UncheckSwitchbuttonSafely();
                    //disabledBtn();

                    //create_Profile1.ClearFields();
                }
                else { addProfile.Enabled = false; }

                //addnewprofileButton();


                //addProfile.Text = "Edit Profile";
                //addprofileButton();
                //fetchdatafromcsv();

            };
        }


        /*public void addnewprofileButton()
        {
           
            if (File.Exists(filePath))
            {
                try
                {
                    var lines = File.ReadAllLines(filePath);

                    // Only check rows 2 and 3 (indexes 1 and 2)
                    for (int i = 1; i <= 2 && i < lines.Length; i++)
                    {
                        var line = lines[i];
                        if (string.IsNullOrWhiteSpace(line))
                            continue;

                        // Split safely
                        var cols = line.Split(',');

                        // Check all columns for non-empty username
                        bool hasUser = cols.Any(c => !string.IsNullOrWhiteSpace(c));
                        if (hasUser)
                            validUserCount++;
                    }
                }
                catch
                {
                    // Optional: handle file read errors
                }
            }

            // Update UI
            //if (validUserCount > 0) { addProfile.Text = "Edit Profile"; }
            //else{ addProfile.Text = "Add Profile"; }
            //addProfile.Text = validUserCount == 0 ? "Add Profile" : "Edit Profile";


            bool isMaxUsers = validUserCount >= 2;
            if (!isMaxUsers)
            {
                scheduler.Enabled = false;
                create_Profile1.Delete_profile.Enabled = false;
                create_Profile1.ClearFields();
                create_Profile1.LocalSource.Enabled = false;
                create_Profile1.LocalDir.Enabled = false;
                create_Profile1.Dest.Enabled = false;
                create_Profile1.ftp_server.Enabled = false;
                create_Profile1.ftp_Username.Enabled = false;
                create_Profile1.ftp_Password.Enabled = false;
                create_Profile1.ftp_Protocol.Enabled = false;
                create_Profile1.ftp_Port.Enabled = false;
                create_Profile1.backupText.Enabled = false;
                create_Profile1.ftp_Passive.Enabled = false;
                create_Profile1.local_browsDir.Enabled = false;
                create_Profile1.ftp_BrowseDIR.Enabled = false;
                create_Profile1.ftp_TestCon.Enabled = false;
                create_Profile1.button1.Enabled = false;
                //create_Profile1.Delete_profile.Enabled = true;
                //create_Profile1.Create.Enabled = false;
                create_Profile1.pos_number.Enabled = false;
                create_Profile1.remoteFolder.Enabled = false;
                create_Profile1.reverse_trans.Enabled = false;
                create_Profile1.Create.Enabled = false;

                ftP_ViewGrid1.Visible = false;
                explorer1.Visible = false;
                create_Profile1.Visible = true;
                // Disable inputs after successful create

                //create_Profile1.ClearFields();
                
                //back:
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

                       
                        
                        // goto back;

                    }
                    else
                    {
                        isAuthorized = true;
                        

                    }
                    
                }


                // Password correct, enable controls
                //mainForm.UncheckSwitchbuttonSafely();
                //Addbtn.Visible = false;



                DialogResult res = CustomMessageBox.Show("✅ Access Granted", "Success", false);
                if (res == DialogResult.OK)
                {
                   
                    //Create.Text = "Update";

                    create_Profile1.Delete_profile.Enabled = true;
                    create_Profile1.LocalSource.Enabled = true;
                    create_Profile1.LocalDir.Enabled = true;
                    create_Profile1.Dest.Enabled = true;
                    create_Profile1.ftp_server.Enabled = true;
                    create_Profile1.ftp_Username.Enabled = true;
                    create_Profile1.ftp_Password.Enabled = true;
                    create_Profile1.ftp_Protocol.Enabled = true;
                    create_Profile1.ftp_Port.Enabled = true;
                    create_Profile1.backupText.Enabled = true;
                    create_Profile1.ftp_Passive.Enabled = true;
                    create_Profile1.local_browsDir.Enabled = true;
                    create_Profile1.ftp_BrowseDIR.Enabled = true;
                    create_Profile1.ftp_TestCon.Enabled = true;
                    create_Profile1.button1.Enabled = true;

                    create_Profile1.Create.Enabled = true;
                    create_Profile1.reverse_trans.Enabled = true;
                    create_Profile1.pos_number.Enabled = true;
                    create_Profile1.remoteFolder.Enabled = true;
                    create_Profile1.remoteFolder.Text = "/";
                    
                    // mainForm.scheduler.Enabled = true;
                    //mainForm.StartBtn.Enabled = false;
                }


                //create_Profile1.Addbtn.Visible = validUserCount < 2;




                //UncheckSwitchbuttonSafely();
                //disabledBtn();

                //create_Profile1.ClearFields();
            }
            else { addProfile.Enabled = false; }

            //create_Profile1.SwitchButton.Visible = validUserCount > 0;




            //MessageBox.Show($"Max users reached: {isMaxUsers}, Users registered: {validUserCount}");
        }
*/
        public void fetchdatafromcsv()
        {
            ftP_ViewGrid1.Visible = false;
            explorer1.Visible = false;

            create_Profile1.LocalSource.Text = selectedSource;
            create_Profile1.LocalDir.Text = selectedLocal;
            create_Profile1.Dest.Text = selectedDestination;
            create_Profile1.ftp_server.Text = selectedserver;
            create_Profile1.ftp_Username.Text = selectedUsername;
            create_Profile1.ftp_Password.Text = selectedPassword;
            create_Profile1.ftp_Protocol.Text = selectedProtocol;
            create_Profile1.ftp_Port.Text = selectedPort;
            create_Profile1.backupText.Text = selectedMoveDIr;
            create_Profile1.ftp_Passive.Checked = (selectedPassive == "True");
            create_Profile1.remoteFolder.Text = selectedRdir;
            create_Profile1.pos_number.Text = selectedPOSnum;

            //call and fetch data from csv to update profile
            // create_Profile1.SwitchButton.Checked = true;


            //MessageBox.Show($"selectedPassive = {selectedPassive}");

            // Refreshes just the label
            //showremaingintime.Refresh();

            create_Profile1.Create.Text = "Edit Profile";
            create_Profile1.Visible = true;
            StartBtn.Enabled = true;
            disabledBtn();
        }

        private Button sExplorer = new Button
        {
            Text = "Explorer",  // Use username as button text
                                // addProfile.BackColor = Color.FromArgb(199, 199, 251); // Hover background
            ForeColor = Color.FromArgb(81, 155, 227),
            // BackColor = Color.FromArgb(43, 43, 63),
            Width = 112,
            Height = 33,
            Location = new Point(110, 1),
            FlatStyle = FlatStyle.Flat, // Removes the border
            Font = new Font("Segoe UI", 9F, FontStyle.Bold)
        };

        void showFtpModule()
        {
            Button clickExplorer = null;


            sExplorer.FlatAppearance.BorderSize = 0; // Removes the border
            //sExplorer.FlatAppearance.MouseOverBackColor = Color.FromArgb(43, 43, 63); // Set hover color
            sExplorer.MouseEnter += (s, e) => sExplorer.ForeColor = Color.FromArgb(81, 155, 227); // Change to blue on hover
            sExplorer.MouseLeave += (s, e) => sExplorer.ForeColor = Color.FromArgb(105, 108, 255);
            sideTop_panel.Controls.Add(sExplorer);


            sExplorer.FlatAppearance.BorderSize = 0;

            sExplorer.MouseEnter += (s, e) =>
            {
                if (sExplorer != clickExplorer)
                {
                    sExplorer.BackColor = Color.FromArgb(224, 242, 251); // Hover background
                    sExplorer.ForeColor = Color.FromArgb(81, 155, 227); // Hover text
                }
            };

            sExplorer.MouseLeave += (s, e) =>
            {
                if (sExplorer != clickExplorer)
                {
                    sExplorer.BackColor = panel1.BackColor; // Reset background
                    sExplorer.ForeColor = Color.FromArgb(81, 155, 227); // Reset text
                }
            };
            sExplorer.Click += (sender, e) =>
            {

                create_Profile1.Visible = false;
                ftP_ViewGrid1.Visible = false;
                explorer1.Visible = true;
                //enabledBtn();
                showSourceExplorer();

            };


        }
        //int yOffset = 15; // Start position for buttons
        //public List<Button> userButtons = new List<Button>();
        /* public Button userButton = new Button
         {
             // Use username as button text
             ForeColor = Color.FromArgb(43, 43, 63),
             Width = 212,
             Height = 40,
             Location = new Point(0, 15),
             FlatStyle = FlatStyle.Flat, // Removes the border
             Font = new Font("Segoe UI", 9F, FontStyle.Bold)
         };*/

        private void AddButtonsidepanel(List<Dictionary<string, string>> users)
        {
            panel1.SuspendLayout();
            panel1.Controls.Clear();
            create_Profile1.Visible = false;
            ftP_ViewGrid1.Visible = true;
            sExplorer.Enabled = false;
            scheduler.Enabled = false;


            string csvPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bin", "config.csv");


            if (File.Exists(csvPath))
            {
                //List<Dictionary<string, string>> users = GetUserDetailsFromCsv();

                if (users != null && users.Count > 0)
                {
                    Button lastClickedButton = null;
                    Button firstUserButton = null; // Track the very first button
                    int verticalOffset = 10;
                    int userCount = 0;
                    int currentUserIndex = userCount;
                    //if (users.Count >= 2) { create_Profile1.Addbtn.Visible = false; }
                    foreach (var user in users)
                    {
                        if (userCount >= 2)
                        {

                            break;
                        }
                        string username = user.ContainsKey("Username") ? user["Username"] : "";

                        // 2. CHECK IF EMPTY: If username is blank, skip this row entirely
                        if (string.IsNullOrWhiteSpace(username) || username.Equals("Unknown", StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }
                        // Extract data

                        //string username = user.ContainsKey("Username") ? user["Username"] : "Unknown";
                        string password = user.ContainsKey("Password") ? user["Password"] : "";
                        string server = user.ContainsKey("SVR") ? user["SVR"] : "";
                        string protocol = user.ContainsKey("Protocol") ? user["Protocol"] : "FTP";
                        string source = user.ContainsKey("Source") ? user["Source"] : "";
                        string destination = user.ContainsKey("Dest") ? user["Dest"] : "";
                        string local = user.ContainsKey("Local") ? user["Local"] : "";
                        string port = user.ContainsKey("Port") ? user["Port"] : "21";
                        string passive = user.ContainsKey("Passive") ? user["Passive"] : "true";
                        string movetotextbackup = user.ContainsKey("TextbackupFolder") ? user["TextbackupFolder"] : "";
                        string rdir = user.ContainsKey("RDIR") ? user["RDIR"] : "/";
                        //string posnum = user.ContainsKey("POSNumber") ? user["POSNumber"] : "0";
                        string posnum = user.ContainsKey("POSNumber") ? user["POSNumber"] : "0";
                        string sType = user.ContainsKey("Sched_Type") ? user["Sched_Type"] : "";
                        string sBol = user.ContainsKey("Sched_Bol") ? user["Sched_Bol"] : "";
                        string sInt = user.ContainsKey("Sched_Int") ? user["Sched_Int"] : "";

                        // Create Button
                        Button btn = new Button();
                        btn.Text = username;
                        btn.Size = new Size(panel1.Width - 10, 40);
                        btn.Location = new Point(5, verticalOffset);
                        btn.FlatStyle = FlatStyle.Flat;
                        btn.FlatAppearance.BorderSize = 0;
                        btn.TextAlign = ContentAlignment.MiddleCenter;
                        btn.BackColor = panel1.BackColor;
                        btn.ForeColor = Color.FromArgb(43, 43, 63);
                        btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);


                        ContextMenuStrip cms = new ContextMenuStrip();
                        cms.MinimumSize = new Size(50, 0); // Wider for better elegance
                        cms.Font = new Font("Segoe UI", 8F, FontStyle.Regular);
                        cms.BackColor = panel1.BackColor;


                        // Create Item
                        ToolStripMenuItem editItem = new ToolStripMenuItem($"Show Profile");
                        editItem.ForeColor = Color.Black; // Or whatever contrasts with your panel color

                        // EDIT CLICK
                        editItem.Click += (s, ev) =>
                        {
                            if (create_Profile1.Create.Text == "Update") { return; }
                            fetchdatafromcsv();
                            create_Profile1.Create.Enabled = true;
                            create_Profile1.Visible = true;
                            explorer1.Visible = false;
                            ftP_ViewGrid1.Visible = false;
                            create_Profile1.Delete_profile.Enabled = false;
                            // You can call your edit logic here
                        };

                        cms.Items.Add(editItem);

                        // Click Logic
                        btn.Click += (sender, e) =>
                        {
                            if (isEditingScheduler)
                            {
                                CustomMessageBox.Show("Please click Save to update any changes on the scheduler!");
                                return;
                            }
                            if (create_Profile1.Create.Text == "Update")
                            {
                                CustomMessageBox.Show($"Please click Update to save any chnages for {username} profile!");
                                return;
                            }

                            duration.Text = string.IsNullOrWhiteSpace(sInt) ? "" : sInt;



                            if (lastClickedButton != null)
                            {
                                lastClickedButton.BackColor = panel1.BackColor;
                                lastClickedButton.ForeColor = Color.FromArgb(55, 55, 77);


                            }

                            btn.BackColor = Color.FromArgb(224, 242, 251);
                            btn.ForeColor = Color.FromArgb(99, 171, 245);

                            // Attach menu to button
                            btn.ContextMenuStrip = cms;
                            lastClickedButton = btn;
                            StartBtn.Enabled = true;
                            // Excluded.Items.Clear(); // Clear the ListBox first


                            if (ftP_ViewGrid1 != null)
                            {
                                ftP_ViewGrid1.LoadProfile(username, password, server, protocol, source, destination, local, port, passive, movetotextbackup, rdir);
                            }

                            selectedUsername = username;
                            selectedPassword = password;
                            selectedserver = server;
                            selectedProtocol = protocol;
                            selectedSource = source;
                            selectedDestination = destination;
                            selectedLocal = local;
                            selectedPort = port;
                            selectedPassive = passive;
                            selectedMoveDIr = movetotextbackup;
                            selectedRdir = rdir;
                            selectedPOSnum = posnum;

                            create_Profile1.Visible = false;
                            explorer1.Visible = false;
                            ftP_ViewGrid1.Visible = true;


                            //duration.Text = sInt;
                            bool isScheduled = sBol.Equals("True", StringComparison.OrdinalIgnoreCase);

                            hourly.Checked = isScheduled && (sType == "Hourly");
                            minutes.Checked = isScheduled && (sType == "Minutes");
                            daily.Checked = isScheduled && (sType == "Daily");

                            extractIncluded_Exluded_ext(selectedUsername, selectedserver);
                            timeintervalfuntions();



                        };

                        // Store reference to the first button created
                        if (userCount == 0)
                        {
                            firstUserButton = btn;
                        }

                        panel1.Controls.Add(btn);
                        verticalOffset += 45;
                        userCount++;
                    }
                    panel1.ResumeLayout();
                    panel1.PerformLayout();

                    // 1. AUTOMATICALLY CLICK THE FIRST USER
                    if (firstUserButton != null)
                    {

                        firstUserButton.PerformClick();
                    }

                }
            }
        }
        public void showSourceExplorer()
        {

            string username = selectedUsername;
            string password = selectedPassword;
            string server = selectedserver;
            string protocol = selectedProtocol;
            string source = selectedSource;
            string destination = selectedDestination;
            string local = selectedLocal;
            string port = selectedPort;
            string passive = selectedPassive;
            string movetotextbackup = selectedMoveDIr;




            if (explorer1 != null)
            {
                explorer1.GetPathSource(username, password, server, protocol, source, destination, local, port, passive, movetotextbackup);
            }

        }


        //string rootDirectory;
        string filePath;
        public List<Dictionary<string, string>> GetUserDetailsFromCsv()
        {
            string appDirectory = AppDomain.CurrentDomain.BaseDirectory;


            //rootDirectory = appDirectory;
            filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bin", "config.csv");

            List<Dictionary<string, string>> userDetailsList = new List<Dictionary<string, string>>();

            try
            {

                if (!File.Exists(filePath)) return userDetailsList;

                var lines = File.ReadAllLines(filePath);

                if (lines.Length < 2) return userDetailsList; // Ensure there is data

                // Extract headers from the first row
                var headers = lines[0].Split(',');

                foreach (var line in lines.Skip(1)) // Skip header row
                {
                    var columns = line.Split(',');

                    if (columns.Length == headers.Length) // Ensure proper column mapping
                    {
                        Dictionary<string, string> userData = new Dictionary<string, string>();

                        for (int i = 0; i < headers.Length; i++)
                        {
                            userData[headers[i]] = columns[i]; // Assign column values to dictionary
                        }

                        userDetailsList.Add(userData);
                    }
                }
            }
            catch (IOException ex)
            {
                CustomMessageBox.Show($"File error: {ex.Message}. Check if the file is open in another program.");
            }

            return userDetailsList;
        }

        /// <summary>
        /// //////////////////////////////////////////////////////////////////
        /// </summary>
        private System.Windows.Forms.Timer blinkTimer;
        private bool isBlinking = false;
        private Color originalColor;

        private void StartBlinking()
        {
            blinkTimer = new System.Windows.Forms.Timer();

            originalColor = PendingDateBtn.BackColor;
            blinkTimer.Interval = 1000; // Blink every 500ms
            blinkTimer.Tick += (s, e) =>
            {
                PendingDateBtn.BackColor = (PendingDateBtn.BackColor == Color.Red) ? originalColor : Color.Red;
                PendingDateBtn.ForeColor = (PendingDateBtn.ForeColor == Color.FromArgb(43, 43, 63)) ? Color.Red : Color.FromArgb(43, 43, 63);
            };
            blinkTimer.Start();
            isBlinking = true;
        }
        private void StopBlinking()
        {
            if (blinkTimer != null)
            {
                blinkTimer.Stop();
                blinkTimer.Dispose();
                blinkTimer = null;
            }

            isBlinking = false;
            //PendingDateBtn.BackColor = (PendingDateBtn.BackColor == Color.Red) ? originalColor : Color.Red;
            // PendingDateBtn.ForeColor = (PendingDateBtn.ForeColor == Color.Red) ? Color.FromArgb(43, 43, 63) : Color.Red;

        }
        /// <summary>
        /// /////////////////////////////////////////////////////////////////
        /// </summary>
        /// 
        void movePrevyearfiles()
        {

            if (!Directory.Exists(selectedMoveDIr))
                return;

            string[] files = Directory.GetFiles(selectedMoveDIr);

            foreach (string file in files)
            {
                DateTime lastModified = File.GetLastWriteTime(file);
                int fileYear = lastModified.Year;

                // Only move if NOT current year
                if (fileYear != DateTime.Now.Year)
                {
                    // Create Archive\YYYY folder
                    string yearFolder = Path.Combine(selectedMoveDIr, fileYear.ToString());

                    if (!Directory.Exists(yearFolder))
                    {
                        Directory.CreateDirectory(yearFolder);
                    }

                    string fileName = Path.GetFileName(file);
                    string destinationPath = Path.Combine(yearFolder, fileName);

                    // Prevent overwrite
                    if (File.Exists(destinationPath))
                    {
                        string newFileName = Path.GetFileNameWithoutExtension(fileName)
                                             + "_" + DateTime.Now.Ticks
                                             + Path.GetExtension(fileName);

                        destinationPath = Path.Combine(yearFolder, newFileName);
                    }

                    File.Move(file, destinationPath);
                }
            }



        }
        public string missingDatesText = "";

        public void loadPendingSales(string selectedUser)
        {
            if (string.IsNullOrWhiteSpace(selectedMoveDIr))
            {
                // Log it or just return to avoid the crash
                //Console.WriteLine("No path found for this user or CSV is empty.");
                return;
            }

            // =======================================================
            // STEP 1: GET POS NUMBERS (FIXED - SUPPORTS "1;2;5;10")
            // =======================================================
            HashSet<int> posNumbers = new HashSet<int>();

            if (!string.IsNullOrWhiteSpace(selectedPOSnum))
            {
                string[] posnumSplit = selectedPOSnum.Split(';');

                foreach (string pos in posnumSplit)
                {
                    if (int.TryParse(pos.Trim(), out int parsedPos))
                    {
                        posNumbers.Add(parsedPos);
                    }
                }
            }

            if (posNumbers.Count == 0)
                posNumbers.Add(1); // fallback

            int totalPosRequired = posNumbers.Count;

            string[] files = Directory.GetFiles(selectedMoveDIr);

            // Date → POS list
            Dictionary<DateTime, HashSet<int>> datePosFound = new();

            DateTime today = DateTime.Today;
            DateTime startDate = today.AddDays(-30);
            DateTime scanUntil = today.AddDays(1);

            // =======================================================
            // STEP 2: SCAN FILES
            // =======================================================
            foreach (string file in files)
            {
                string fileName = Path.GetFileNameWithoutExtension(file);
                string ext = Path.GetExtension(file).TrimStart('.').ToUpper();

                if (fileName.Length < 7)
                    continue;

                string posStr = fileName.Substring(5, 2);

                if (!int.TryParse(posStr, out int posNumber))
                    continue;

                if (ext.Length < 3)
                    continue;

                string monthChar = ext.Substring(0, 1);
                string dayPart = ext.Substring(1, 2);

                if (!int.TryParse(dayPart, out int day))
                    continue;

                int month = monthChar switch
                {
                    "A" => 10,
                    "B" => 11,
                    "C" => 12,
                    _ => int.TryParse(monthChar, out int m) ? m : 0
                };

                if (month == 0)
                    continue;

                int year = (month > today.Month && today.Month == 1)
                    ? today.Year - 1
                    : today.Year;

                DateTime fileDate;

                try
                {
                    fileDate = new DateTime(year, month, day);
                }
                catch
                {
                    continue;
                }

                if (fileDate < startDate || fileDate >= scanUntil)
                    continue;

                if (!datePosFound.ContainsKey(fileDate))
                    datePosFound[fileDate] = new HashSet<int>();

                datePosFound[fileDate].Add(posNumber);
            }

            // =======================================================
            // STEP 3: IDENTIFY PENDING & INCOMPLETE
            // =======================================================
            var fullPendingDates = new Dictionary<string, List<string>>();
            var posMissingDates = new Dictionary<int, Dictionary<string, List<string>>>();
            bool hasAnyPending = false;

            for (DateTime date = startDate; date < today; date = date.AddDays(1))
            {
                string monthName = date.ToString("MMM");
                string day = date.Day.ToString();

                bool hasFiles = datePosFound.TryGetValue(date, out HashSet<int> foundPos);

                // 🔴 NO FILES AT ALL
                if (!hasFiles)
                {
                    hasAnyPending = true;

                    if (!fullPendingDates.ContainsKey(monthName))
                        fullPendingDates[monthName] = new List<string>();

                    fullPendingDates[monthName].Add(day);
                    continue;
                }

                List<int> missingPos = new();

                // =======================================================
                // FIXED: CHECK AGAINST POS LIST (NOT 1..N LOOP)
                // =======================================================
                foreach (int requiredPos in posNumbers)
                {
                    if (!foundPos.Contains(requiredPos))
                        missingPos.Add(requiredPos);
                }

                if (missingPos.Count == 0)
                    continue;

                hasAnyPending = true;

                // ALL POS missing → Pending
                if (missingPos.Count == posNumbers.Count)
                {
                    if (!fullPendingDates.ContainsKey(monthName))
                        fullPendingDates[monthName] = new List<string>();

                    fullPendingDates[monthName].Add(day);
                }
                // SOME POS missing → Incomplete
                else
                {
                    foreach (int pos in missingPos)
                    {
                        if (!posMissingDates.ContainsKey(pos))
                            posMissingDates[pos] = new Dictionary<string, List<string>>();

                        if (!posMissingDates[pos].ContainsKey(monthName))
                            posMissingDates[pos][monthName] = new List<string>();

                        posMissingDates[pos][monthName].Add(day);
                    }
                }

                Debug.WriteLine($"{selectedUser} | {date:MM-dd} | Found POS: {string.Join(",", foundPos)} / Required: {string.Join(",", posNumbers)}");
            }

            // =======================================================
            // STEP 4: FORMAT MESSAGE
            // =======================================================
            string missingDatesText = "";

            if (hasAnyPending)
            {
                if (fullPendingDates.Any())
                {
                    missingDatesText += "📌 Pending (All POS missing): ";
                    foreach (var month in fullPendingDates)
                        missingDatesText += $"{month.Key} {string.Join(",", month.Value)} ";
                    missingDatesText += "\n\n";
                }

                if (posMissingDates.Any())
                {
                    missingDatesText += "📌 Incomplete/Missing:\n";
                    foreach (var pos in posMissingDates.OrderBy(x => x.Key))
                    {
                        missingDatesText += $"• POS {pos.Key}: ";
                        var monthGroups = pos.Value
                            .Select(m => $"{m.Key} {string.Join(",", m.Value)}");
                        missingDatesText += string.Join(" | ", monthGroups) + "\n";
                    }
                }

                CustomMessageBox.Show(
                    $"⚠ Please send sales data for {selectedUser}!\n\n{missingDatesText}",
                    "Data Integrity Check",
                    false,
                    10000
                );

                ftP_ViewGrid1.LogResult("Warning", missingDatesText.Replace("\n", " "));
            }
            else
            {
                StopBlinking();
                PendingDateBtn.ForeColor = Color.Green;

                CustomMessageBox.Show(
                    $"✅ All data complete for POS {string.Join(",", posNumbers)} for the past 30 days.",
                    "Success",
                    false,
                    5000
                );

                ftP_ViewGrid1.LogResult("Info", "All sales data validated: 30-day history complete.");
            }
        }


        // Ensure your helper method matches the 5-parameter signature
        private DateTime? GetFullDate(int month, int day, int year, DateTime startDate, DateTime endDate)
        {
            try
            {
                DateTime extractedDate = new DateTime(year, month, day);
                if (extractedDate >= startDate && extractedDate < endDate)
                {
                    return extractedDate;
                }
            }
            catch
            {
                return null;
            }
            return null;
        }

        private void local_browsDir_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog localsource = new FolderBrowserDialog();

            if (localsource.ShowDialog() == DialogResult.OK)
            {
                // LocalDir.Text = localsource.SelectedPath;

            }
            else
            {
                //                LocalDir.Text = string.Empty;
            }
        }




        private void StartBtn_Click(object sender, EventArgs e)
        {

        }

        private void panel9_Paint(object sender, PaintEventArgs e)
        {

        }
        private async Task trigger_mallsending(string userToProcess)
        {
            /*
            if (string.IsNullOrEmpty(selectedUsername))
            {
                CustomMessageBox.Show("⚠️ Please select a profile before starting!", "Warning", false);
                return;
            }*/


            string username = selectedUsername;
            string password = selectedPassword;
            string server = selectedserver;
            string protocol = selectedProtocol;
            string source = selectedSource;
            string destination = selectedDestination;
            string local = selectedLocal;
            string port = selectedPort;
            string passive = selectedPassive;
            string movetotextbackup = selectedMoveDIr;
            string rdir = selectedRdir;

            ftP_ViewGrid1.Visible = true;

            await Task.Delay(2000);
            if (ftP_ViewGrid1 != null)
            {
                explorer1.Visible = false;


                await ftP_ViewGrid1.sendLoadedfile(username, password, server, protocol, source, destination, local, port, passive, movetotextbackup, rdir);
            }
        }

        private void trigger_download(string userToProcess)
        {
            if (string.IsNullOrEmpty(selectedUsername))
            {
                CustomMessageBox.Show("⚠️ Please select a profile before starting!", "Warning", false);
                return;
            }


            // Pass the selected username to another UserControl
            FTP_ViewGrid userControl = new FTP_ViewGrid();

            string username = selectedUsername;
            string password = selectedPassword;
            string server = selectedserver;
            string protocol = selectedProtocol;
            string source = selectedSource;
            string destination = selectedDestination;
            string local = selectedLocal;
            string port = selectedPort;
            string passive = selectedPassive;
            string movetotextbackup = selectedMoveDIr;

            string[] files = Directory.GetFiles(local, "*.*"); // Get all files
            if (files.Length == 0)
            {
                CustomMessageBox.Show("I'm Ready to download files from cloud", "Success", false);
                StopBtn.Enabled = false;
                return;
            }

            if (ftP_ViewGrid1 != null)
            {
                explorer1.Visible = false;
                ftP_ViewGrid1.Visible = true;
                ftP_ViewGrid1.downloadsales(username, password, server, protocol, source, destination, local, port, passive, movetotextbackup);
            }
            StopBtn.Enabled = true;
            StartBtn.Enabled = true;

        }
        FTP_ViewGrid newftpgrid = new FTP_ViewGrid();

        private async void StartBtn_Click_1(object sender, EventArgs e)
        {
            DialogResult result = CustomMessageBox.Show("Do you want to start the upload process manually?", "Confirm Upload");
            //DialogResult result = CustomMessageBox.Show("Do you want to start the upload process manually?", "Confirm Upload");
            // CustomMessageBox.Show($"{selectedSource}, {selectedDestination}?", "Confirm Upload");
            //Pending to fix
            if (selectedSource == "PC FOLDER")
            {
                if (result == DialogResult.Cancel)
                {
                    //MessageBox.Show("🚫 Upload process was cancelled by the user.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    StopBtn.Enabled = false;
                    return; // ❌ Stop execution if user cancels
                }

                await trigger_mallsending(this.selectedUsername);
                //trigger_download();
            }
            else
            {
                string[] files = Directory.GetFiles(selectedLocal, "*.*"); // Get all files
                if (files.Length == 0)
                {
                    StopBtn.Enabled = false;

                    CustomMessageBox.Show("No files found to download!" + explorer1.switcher.ToString(), "Success", false);
                    //trigger_download();

                    return;
                }

            }

        }

        private void StopBtn_Click(object sender, EventArgs e)
        {
            ftP_ViewGrid1.StopUploading();
            StopBtn.Enabled = false;
            StartBtn.Enabled = true;
        }

        private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
        {

        }

        public bool isEditingScheduler = false;
        public Button scheduler = new Button
        {
            Text = "Edit",
            ForeColor = Color.FromArgb(43, 43, 63),
            BackColor = Color.FromArgb(224, 242, 251),
            Width = 213,
            Height = 40,
            Location = new Point(0, 1),
            FlatStyle = FlatStyle.Flat, // Removes the border
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),

        };

        private string previousValue = string.Empty;
        private string previousType;

        public void SchedulerButton_Click(object sender, EventArgs e)
        {
            //string appDirectory = AppDomain.CurrentDomain.BaseDirectory;

            // Build the full path to "FTP_Config\config.csv"
            string appDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string directoryPath = Path.Combine(appDirectory, "bin");
            string filePath = Path.Combine(directoryPath, "config.csv");
            //C:\Program Files (x86)\Megaworld Corp\MegaworldAutoFtp\bin
            //string rootDirectory = Path.GetPathRoot(Environment.CurrentDirectory);
            // string filePath = Path.Combine(rootDirectory, "FTP_Config", "config.csv");

            if (!isEditingScheduler)
            {
                // Switching to edit mode
                scheduler.Text = "Save";
                isEditingScheduler = true;
                hourly.Enabled = true;
                minutes.Enabled = true;
                daily.Enabled = true;
                // weekly.Enabled = true;
                duration.Enabled = true;
                Excludedbtn.Enabled = true;
                Includedbtn.Enabled = true;
                Included.Enabled = true;
                Excluded.Enabled = true;
                // Show input fields, enable editing, etc.
                // MessageBox.Show("🔧 Enter scheduler settings (e.g., interval time).", "Edit Scheduler", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (!string.IsNullOrEmpty(duration.Text))
                {
                    countdownTimer.Stop();
                }
                previousValue = duration.Text;
                previousType = hourly.Checked ? "hourly" :
                       minutes.Checked ? "minutes" :
                       daily.Checked ? "daily" : null;

                // CustomMessageBox.Show(filePath);

            }
            else
            {
                // Saving the changes
                scheduler.Text = "Edit";
                isEditingScheduler = false;

                hourly.Enabled = false;
                minutes.Enabled = false;
                daily.Enabled = false;
                //weekly.Enabled = false;
                duration.Enabled = false;
                Excludedbtn.Enabled = false;
                Includedbtn.Enabled = false;
                Included.Enabled = false;
                Excluded.Enabled = false;
                // Collect and apply settings here
                // MessageBox.Show("✅ Scheduler settings saved.", "Scheduler", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // You can start the scheduler here if needed:
                // StartAutoUploadScheduler(...);
                try
                {
                    string[] type = { "Hourly", "Minutes", "Daily" };
                    string getttypebol = "";
                    string TypeValue = "";
                    if (hourly.Checked) { getttypebol = "True"; TypeValue = type[0]; }
                    else if (minutes.Checked) { getttypebol = "True"; TypeValue = type[1]; }
                    else if (daily.Checked) { getttypebol = "True"; TypeValue = type[2]; }

                    //if (weekly.Checked) { getttypebol = "True"; TypeValue = type[3]; }



                    if (File.Exists(filePath))
                    {
                        // Load all current lines from the CSV
                        var lines = File.ReadAllLines(filePath).ToList();

                        // 1. FIND THE TARGET ROW INDEX
                        int targetRowIndex = -1;
                        for (int i = 0; i < lines.Count; i++)
                        {
                            var columns = lines[i].Split(',');
                            if (columns.Length > 4 && string.Equals(columns[4].Trim(), selectedUsername.Trim(), StringComparison.OrdinalIgnoreCase))
                            {
                                targetRowIndex = i;
                                break;
                            }
                        }

                        if (targetRowIndex != -1)
                        {
                            // Identify which column to use for Exclusions (Row 7+)
                            // User 1 is Row 2 (Index 1) -> Col A (Index 0)
                            // User 2 is Row 3 (Index 2) -> Col B (Index 1)
                            int userColumnIndex = (targetRowIndex == 1) ? 0 : 1;

                            // 2. INSERT OR EDIT SCHEDULE (M, N, O)
                            var rowParts = lines[targetRowIndex].Split(',').ToList();
                            while (rowParts.Count < 15) { rowParts.Add(""); }

                            rowParts[12] = TypeValue;   // Col M
                            rowParts[13] = getttypebol; // Col N
                            rowParts[14] = duration.Text; // Col O
                            lines[targetRowIndex] = string.Join(",", rowParts);

                            // 3. ENSURE HEADERS IN ROW 1
                            var headerRow = lines[0].Split(',').ToList();
                            while (headerRow.Count < 15) headerRow.Add("");
                            headerRow[12] = "Sched_Type";
                            headerRow[13] = "Sched_Bol";
                            headerRow[14] = "Sched_Int";
                            lines[0] = string.Join(",", headerRow);

                            // 4. FIX: PRESERVE EXCLUDED EXTENSIONS PER USER (Row 7+)
                            while (lines.Count < 4) { lines.Add(""); }

                            // Set Label in Row 7 based on User Column
                            var row7 = lines[3].Split(',').ToList();
                            while (row7.Count <= userColumnIndex) { row7.Add(""); }
                            row7[userColumnIndex] = "Included " + selectedUsername;
                            lines[3] = string.Join(",", row7);

                            // Clear existing extensions for THIS user before re-adding
                            for (int i = 4; i < lines.Count; i++)
                            {
                                var r = lines[i].Split(',').ToList();
                                if (r.Count > userColumnIndex) { r[userColumnIndex] = ""; lines[i] = string.Join(",", r); }
                            }

                            // Insert current extensions
                            var uniqueExts = Included.Items.Cast<string>().Distinct(StringComparer.OrdinalIgnoreCase).ToList();
                            int extLineIndex = 4;
                            foreach (string ext in uniqueExts)
                            {
                                if (extLineIndex >= lines.Count) lines.Add("");
                                var row = lines[extLineIndex].Split(',').ToList();
                                while (row.Count <= userColumnIndex) { row.Add(""); }
                                row[userColumnIndex] = ext;
                                lines[extLineIndex] = string.Join(",", row);
                                extLineIndex++;
                            }

                            // 5. SAVE AND MANAGE ATTRIBUTES
                            File.SetAttributes(filePath, FileAttributes.Normal);
                            File.WriteAllLines(filePath, lines, Encoding.UTF8);
                            File.SetAttributes(filePath, FileAttributes.Hidden);

                            // 6. UPDATE TIMER
                            if (int.TryParse(duration.Text, out int newIntervalValue))
                            {
                                // Stop the timer first to prevent collision
                                countdownTimer.Stop();

                                // Calculate new TimeSpan based on the selected unit
                                TimeSpan newTimeSpan = hourly.Checked ? TimeSpan.FromHours(newIntervalValue) :
                                                       minutes.Checked ? TimeSpan.FromMinutes(newIntervalValue) :
                                                       TimeSpan.FromDays(newIntervalValue);

                                // Update the dictionary for persistence during session
                                if (userCountdowns.ContainsKey(selectedUsername))
                                    userCountdowns[selectedUsername] = newTimeSpan;
                                else
                                    userCountdowns.Add(selectedUsername, newTimeSpan);

                                // Apply to current session variables
                                countdownTime = newTimeSpan;

                                // UI Update: Format and display the new remaining time
                                showremaingintime.Text = countdownTime.ToString(@"h\:mm\:ss");

                                // Restart the timer with the NEW interval
                                countdownTimer.Start();
                            }

                            // --- FIXED ADD BUTTON VISIBILITY LOGIC ---
                            // Instead of counting lines.Count, we count rows with actual usernames in Column 5
                            /* int registeredUserCount = 0;
                             for (int i = 1; i <= 2 && i < lines.Count; i++)
                             {
                                 var cols = lines[i].Split(',');

                                 // Ensure the row has enough columns and Index 4 (Username) is not empty
                                 if (cols.Length > 4 && !string.IsNullOrWhiteSpace(cols[4]))
                                 {
                                     registeredUserCount++;
                                 }
                             }

                             //create_Profile1.SwitchButton.Checked = false;

                             // Only hide the Add button if we actually found 2 registered users
                             if (registeredUserCount >= 2)
                             {
                                 create_Profile1.Addbtn.Visible = false;
                                 create_Profile1.SwitchButton.Visible = true;
                             }
                             else
                             {
                                 create_Profile1.Addbtn.Visible = true;
                                 create_Profile1.SwitchButton.Visible = true;
                             }*/
                            // --- END OF FIX ---

                            ValidateDurationInput();
                            // create_Profile1.SaveFtpConfigToCsv();
                        }
                    }
                    else
                    {
                        CustomMessageBox.Show("⚠️ CSV file does not exist.", "Error", false);
                    }

                }
                catch (FormatException)
                {
                    CustomMessageBox.Show("⚠️ Please enter a valid number for duration.", "Invalid Input", false);
                }
                catch (Exception ex)
                {
                    CustomMessageBox.Show("An error occurred: " + ex.Message, "Error", false);
                }




            }
        }
        private void ValidateDurationInput()
        {
            if (hourly.Checked)
                ValidateDuration("hourly", 1, 24);
            else if (minutes.Checked)
                ValidateDuration("minutes", 1, 60);
            else if (daily.Checked)
                ValidateDuration("daily", 1, 1);
            // else if (weekly.Checked)
            // ValidateDuration("weekly", 1, 4);
        }

        private void ValidateDuration(string type, int min, int max)
        {
            if (!int.TryParse(duration.Text, out int value))
            {
                //MessageBox.Show("❌ Invalid input. Please enter a valid number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                DialogResult result = CustomMessageBox.Show("❌ Invalid input.Please enter a valid number.", "Error", true);
                if (result == DialogResult.Cancel)
                {

                    isEditingScheduler = true;
                }
                return;
            }

            if (value < min || value > max)
            {
                //MessageBox.Show($"⚠️ Please enter a number between {min} and {max} for {type}.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult result = CustomMessageBox.Show($"⚠️ Please enter a number between {min} and {max} for {type}.", "Warning", true);
                if (result == DialogResult.Cancel)
                {

                    isEditingScheduler = true;
                }
                return;
            }


            string currentValue = duration.Text;
            string currentype = hourly.Checked ? "hourly" :
                 minutes.Checked ? "minutes" :
                 daily.Checked ? "daily" : null;

            if (currentValue != previousValue || previousType != currentype)
            {
                timeintervalfuntions();
            }
            else
            {
                countdownTimer.Start();


            }
            // ✅ Valid input — proceed here
            // e.g., Save the value or start scheduler logic
        }
        private void duration_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }


        }

        private void hourly_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void monthly_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void duration_TextChanged(object sender, EventArgs e)
        {
            duration.Focus();
            duration.ReadOnly = false;

            duration.SelectionStart = duration.Text.Length;
            //ValidateDurationInput();
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            /* if (WindowState == FormWindowState.Minimized)
             {
                 ShowIcon = false;
                 notifyIcon.Visible = true;
                 notifyIcon.ShowBalloonTip(1000);
             }*/
        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            /*  // Cancel closing and hide instead
              e.Cancel = true;
              this.Hide();
              notifyIcon.ShowBalloonTip(1000, "MEGAWORLD FTP", "App is running in the background.", ToolTipIcon.Info);
            */
        }



        private void notifyIcon_DoubleClick(object sender, EventArgs e)
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
            this.ShowInTaskbar = true;
            this.Activate();
            notifyIcon.Visible = false;
        }



        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            notifyIcon.Visible = false;
            Application.Exit();
        }



        private void Closed_Click(object sender, EventArgs e)
        {

            if (this.Visible)
            {
                this.Hide();
                this.ShowInTaskbar = false;

                notifyIcon.Visible = true;
                notifyIcon.ShowBalloonTip(1000, "MEGAWORLD FTP", "App is running in the background.", ToolTipIcon.Info);
            }
        }

        private void minimized_Click(object sender, EventArgs e)
        {// Only minimize if currently visible

            this.WindowState = FormWindowState.Minimized;  // Minimize the window

        }

        private void ShowDateTime_Click(object sender, EventArgs e)
        {

        }

        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        /// <summary>
        /// ///////////////////////////////////////////////////////////////
        // Constants
        //funtion to allow move the form
        /// </summary>
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HTCAPTION = 0x2;
        private void Form_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }
        }

        private void panel3_MouseClick(object sender, MouseEventArgs e)
        {
            this.MouseDown += Form_MouseDown;

        }

        private void explorer1_Load(object sender, EventArgs e)
        {

        }

        private void notifyIcon_MouseDoubleClick(object sender, MouseEventArgs e)
        {

        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Paint(object sender, PaintEventArgs e)
        {

            Color borderColor = Color.FromArgb(255, 105, 108, 255); // Fully opaque bluish purple

            ControlPaint.DrawBorder(e.Graphics, label1.ClientRectangle,
                borderColor, 1, ButtonBorderStyle.Dotted,   // Left
                borderColor, 1, ButtonBorderStyle.Dotted,   // Top
                borderColor, 1, ButtonBorderStyle.Dotted,   // Right
                borderColor, 1, ButtonBorderStyle.Dotted);  // Bottom


        }

        private void StartBtn_Paint(object sender, PaintEventArgs e)
        {

        }

        private void StopBtn_Paint(object sender, PaintEventArgs e)
        {
            if (!StopBtn.Enabled)
            {
                e.Graphics.Clear(Color.LightCyan); // Button background
                TextRenderer.DrawText(e.Graphics, StopBtn.Text,
                    StopBtn.Font, StopBtn.ClientRectangle, Color.DarkGray,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }



        private void DisabledBTN_Paint(object sender, PaintEventArgs e)
        {
            if (!Includedbtn.Enabled && !Excludedbtn.Enabled && !hourly.Enabled && !minutes.Enabled && !daily.Enabled)
            {
                // Check if sender is a Button or RadioButton
                Button btn = sender as Button;
                RadioButton rdo = sender as RadioButton;
                e.Graphics.Clear(Color.LightCyan); // Button background
                if (btn != null)
                {
                    TextRenderer.DrawText(
                        e.Graphics,
                        btn.Text,
                        btn.Font,
                        btn.ClientRectangle,
                        Color.DarkGray, // Custom disabled text color
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
                else if (rdo != null)
                {
                    TextRenderer.DrawText(
                        e.Graphics,
                        rdo.Text,
                        rdo.Font,
                        rdo.ClientRectangle,
                        Color.DarkGray, // Custom disabled text color
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            }

        }

        private void panel_marquee_MouseClick(object sender, MouseEventArgs e)
        {
            this.MouseDown += Form_MouseDown;
        }

        private void label3_MouseClick(object sender, MouseEventArgs e)
        {
            this.MouseDown += Form_MouseDown;
        }

        private void label_marquee_MouseClick(object sender, MouseEventArgs e)
        {
            this.MouseDown += Form_MouseDown;

        }



        private void SaveExtensionToCsv(string username, string extension, bool isIncluded)
        {
            string appDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string filePath = Path.Combine(appDirectory, "bin", "config.csv");

            if (!File.Exists(filePath))
                return;

            var lines = File.ReadAllLines(filePath).ToList();

            // Determine user column (A or B)
            int userColumnIndex = -1;

            for (int i = 1; i <= 2 && i < lines.Count; i++)
            {
                var cols = lines[i].Split(',');
                if (cols.Length > 4 &&
                    string.Equals(cols[4].Trim(), username.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    userColumnIndex = (i == 1) ? 0 : 1; // User1=A, User2=B
                    break;
                }
            }

            if (userColumnIndex == -1)
                return;

            // Remove extension from both columns first (safety)
            for (int i = 4; i < lines.Count; i++)
            {
                var cols = lines[i].Split(',').ToList();

                while (cols.Count <= 1)
                    cols.Add("");

                if (string.Equals(cols[userColumnIndex], extension, StringComparison.OrdinalIgnoreCase))
                    cols[userColumnIndex] = "";

                lines[i] = string.Join(",", cols);
            }

            // If adding to Included, write to first empty row
            if (isIncluded)
            {
                bool written = false;

                for (int i = 4; i < lines.Count; i++)
                {
                    var cols = lines[i].Split(',').ToList();

                    while (cols.Count <= userColumnIndex)
                        cols.Add("");

                    if (string.IsNullOrWhiteSpace(cols[userColumnIndex]))
                    {
                        cols[userColumnIndex] = extension;
                        lines[i] = string.Join(",", cols);
                        written = true;
                        break;
                    }
                }

                // If no empty row, append new
                if (!written)
                {
                    var newRow = new string[Math.Max(userColumnIndex + 1, 2)];
                    newRow[userColumnIndex] = extension;
                    lines.Add(string.Join(",", newRow));
                }
            }

            File.SetAttributes(filePath, FileAttributes.Normal);
            File.WriteAllLines(filePath, lines, Encoding.UTF8);
            File.SetAttributes(filePath, FileAttributes.Hidden);
            //File.WriteAllLines(filePath, lines);
        }


        private void extractIncluded_Exluded_ext(string userclicked, string serverclicked)
        {
            List<string> masterExtensions = new List<string>
            {
                ".txt",".exe", ".msi", ".bat", ".cmd", ".ps1", ".vbs", ".js", ".sh", ".com", ".wsf", ".scr",
                ".pdf", ".xls", ".gif", ".doc", ".csv", ".docx", ".zip", ".rar", ".7z", ".tar", ".gz",
                ".html", ".htm", ".xml", ".php", ".css", ".py", ".c", ".cpp", ".cs", ".java", ".sql",
                ".svg", ".bmp", ".jpg", ".jpeg", ".png", ".mp3", ".wav", ".aac", ".flac", ".ogg",
                ".mp4", ".awi", ".avi", ".mov", ".wmv", ".mkv", ".application"
            };

            string appDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string filePath = Path.Combine(appDirectory, "bin", "config.csv");

            HashSet<string> userWhitelist = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            try
            {


                if (File.Exists(filePath))
                {
                    var lines = File.ReadAllLines(filePath).ToList();

                    // Find which column corresponds to the clicked user
                    int userColumnIndex = -1;
                    for (int i = 1; i <= 2 && i < lines.Count; i++)
                    {
                        var cols = lines[i].Split(',');
                        if (cols.Length > 4 &&
                            (string.Equals(cols[3].Trim(), serverclicked.Trim(), StringComparison.OrdinalIgnoreCase) &&
                             string.Equals(cols[4].Trim(), userclicked.Trim(), StringComparison.OrdinalIgnoreCase)))
                        {
                            userColumnIndex = (i == 1) ? 0 : 1; // User 1 = Col A, User 2 = Col B
                            break;
                        }
                    }

                    // Extract whitelisted extensions for this user
                    if (userColumnIndex != -1)
                    {
                        for (int i = 4; i < lines.Count; i++)
                        {
                            var cols = lines[i].Split(',');
                            if (cols.Length > userColumnIndex)
                            {
                                string ext = cols[userColumnIndex].Trim();
                                if (!string.IsNullOrWhiteSpace(ext))
                                    userWhitelist.Add(ext);
                            }
                        }
                    }
                }

                // Now refresh Excluded CheckedListBox
                Excluded.Items.Clear();
                Included.Items.Clear();
                foreach (var ext in masterExtensions)
                {
                    // Only add extensions not in this user's whitelist
                    if (!userWhitelist.Contains(ext))
                        Excluded.Items.Add(ext, false);
                }

                // Optional: you can also refresh Included list
                //
                foreach (var ext in userWhitelist)
                {
                    Included.Items.Add(ext, false);
                }
            }
            catch (IOException ex)
            {
                CustomMessageBox.Show($"File error: {ex.Message}. Check if the file is open in another program.");
            }
            //
        }
        private void Excludedbtn_Click(object sender, EventArgs e)
        {
            foreach (string ext in Included.CheckedItems.OfType<string>().ToList())
            {
                SaveExtensionToCsv(selectedUsername, ext, isIncluded: false);
            }
            extractIncluded_Exluded_ext(selectedUsername, selectedserver);
        }

        private void Includedbtn_Click(object sender, EventArgs e)
        {
            foreach (string ext in Excluded.CheckedItems.OfType<string>().ToList())
            {
                SaveExtensionToCsv(selectedUsername, ext, isIncluded: true);
            }

            extractIncluded_Exluded_ext(selectedUsername, selectedserver);


        }

        private void getappBuild_Click(object sender, EventArgs e)
        {

        }

        ///Exludedbtn.DoubleClick += Exludedbtn_DoubleClick;

        /////////////////////////////////////////////////////////////////////


    }
}