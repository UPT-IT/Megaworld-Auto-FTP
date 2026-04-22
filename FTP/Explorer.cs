using FluentFTP;
using System.Net;
using System.Text.RegularExpressions;

namespace FTP
{
    public partial class Explorer : UserControl
    {
        // private Microsoft.Web.WebView2.WinForms.WebView2 webView2;
        string sourceme = "";
        public Explorer()
        {
            InitializeComponent();
        }
        string holdSoruce = "";
        string ftpPath = "";
        private string uname = "";
        private string upass = "";
        private string userver = "";
        private string uport = "";

        private void Explorer_Load(object sender, EventArgs e)
        {

            webBrowser.Navigated -= WebBrowser_Navigated; // prevent duplicate
            webBrowser.Navigated += WebBrowser_Navigated;


            webBrowser.Navigated += WebBrowser_Navigated;
            webBrowser2.Navigated += WebBrowser_Navigated;

        }
        WebBrowser webBrowser = new WebBrowser();//left windows explorer
        WebBrowser webBrowser2 = new WebBrowser();//right windows explorer
        List<string> listfiles = new List<string>();
        public bool switcher;
        // ListBox localListBox = new ListBox { Dock = DockStyle.Fill };
        /// ListBox ftpListBox = new ListBox { Dock = DockStyle.Fill };
        public async void GetPathSource(string username, string password, string server, string protocol, string source, string destination, string local, string port, string passive, string movetotextbackup)
        {

            try
            {
                // Show loader non-blocking

                uname = username;
                upass = password;
                userver = server;
                uport = port;

                webBrowser.Dock = DockStyle.Fill;
                webBrowser2.Dock = DockStyle.Fill;
                splitContainer1.Panel1.Controls.Clear();
                splitContainer1.Panel2.Controls.Clear();

                holdSoruce = source;
                bool usePassive = passive.Equals("true", StringComparison.OrdinalIgnoreCase);
                string ftpBaseUri = $"ftp://{server}:{port}/";

                // Try connecting to FTP
                string? dumpPath = await GetFtpDumpPath(ftpBaseUri, username, password, usePassive, protocol);

                // Close loader immediately after FTP result



                string fullFtpPath = $"ftp://{username}:{password}@{server}:{port}{(dumpPath.StartsWith("/") ? dumpPath : "/" + dumpPath)}";

                if (source == "PC FOLDER")
                {
                    detination.Text = dumpPath;
                    localpath.Text = local;

                    if (Directory.Exists(local))
                        webBrowser.Navigate(new Uri(local));

                    switcher = false;
                    LoadFtpIntoGrid(server, username, password, dumpPath, port, usePassive, protocol);
                    localdir(true);
                    remotedir(false);
                    splitContainer1.Panel1.Controls.Add(webBrowser);
                    splitContainer1.Panel2.Controls.Add(ftpDataGrid);
                }
                else
                {
                    detination.Text = local;
                    localpath.Text = dumpPath;

                    if (Directory.Exists(local))
                        webBrowser2.Navigate(new Uri(local));

                    switcher = true;
                    LoadFtpIntoGrid(server, username, password, dumpPath, port, usePassive, protocol);
                    remotedir(true);
                    localdir(false);
                    splitContainer1.Panel1.Controls.Add(ftpDataGrid);
                    splitContainer1.Panel2.Controls.Add(webBrowser2);
                }
            }
            catch (Exception ex)
            {

                CustomMessageBox.Show($"❌ Connection Failed:\n{ex.Message}", "FTP Error", false);
                return;
                // Application.Exit();
            }
        }



        void localdir(bool isEnabled)
        {
            back.Enabled = isEnabled;
            forward.Enabled = isEnabled;
            button2.Enabled = isEnabled;
            localpath.Enabled = isEnabled;
            local_browsDir.Enabled = isEnabled;
        }
        void remotedir(bool isEnabled)
        {
            back2.Enabled = isEnabled;
            forward2.Enabled = isEnabled;
            button4.Enabled = isEnabled;
            detination.Enabled = isEnabled;
            button3.Enabled = isEnabled;
        }

        private void LoadFtpIntoGrid(string server, string username, string password, string ftpPath, string port, bool usePassive, string protocol)
        {
            ftpDataGrid.Rows.Clear();

            ftpDataGrid.Dock = DockStyle.Fill;
            ftpDataGrid.ReadOnly = true;
            ftpDataGrid.AllowUserToAddRows = false;
            ftpDataGrid.RowHeadersVisible = false;
            ftpDataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (ftpDataGrid.Columns.Count == 0)
            {
                ftpDataGrid.Columns.Add("Name", "Name");
                ftpDataGrid.Columns.Add("Date Modified", "Date Modified");
                ftpDataGrid.Columns.Add("Type", "Type");
                ftpDataGrid.Columns.Add("Size", "Size");
                // Center-align all columns except "Name"
                foreach (DataGridViewColumn column in ftpDataGrid.Columns)
                {
                    if (column.Name != "Name")
                    {
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }
                    else
                    {
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
                        column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
                    }
                }
            }

            using (var client = new FtpClient(server, int.Parse(port)))
            {
                client.Credentials = new NetworkCredential(username.Trim(), password.Trim());
                client.Config.EncryptionMode = protocol == "FTPS" ? FtpEncryptionMode.Explicit : FtpEncryptionMode.None;
                client.Config.DataConnectionType = usePassive ? FtpDataConnectionType.PASV : FtpDataConnectionType.PORT;
                client.Config.ValidateAnyCertificate = true;

                client.Connect();

                foreach (var item in client.GetListing(ftpPath))
                {
                    ftpDataGrid.Rows.Add(
                        item.Name,
                        item.Modified != DateTime.MinValue ? item.Modified.ToString("yyyy/MM/dd hh:mm tt") : "",
                        item.Type.ToString(),
                        item.Type == FtpObjectType.File ? FormatFileSize(item.Size) : ""
                    );
                }


                client.Disconnect();
            }
        }
        private string FormatFileSize(long sizeInBytes)
        {
            if (sizeInBytes >= 1024 * 1024)
                return $"{(sizeInBytes / 1024f / 1024f):0.##} mb";
            else if (sizeInBytes >= 1024)
                return $"{(sizeInBytes / 1024f):0.##} kb";
            else
                return $"{sizeInBytes} b";
        }






        private void WebBrowser_Navigated(object sender, WebBrowserNavigatedEventArgs e)
        {
            string url = e.Url.ToString();
            string localPath = e.Url.LocalPath;
            bool isFtp = url.StartsWith("ftp", StringComparison.OrdinalIgnoreCase);
            // textBox1.Text = localPath;
            if (sender == webBrowser)
            {
                if (Directory.Exists(localPath))
                {
                    localpath.Text = localPath;
                }
                else
                {
                    localpath.Text = url; // fallback
                }
            }
            else if (sender == webBrowser2)
            {
                // If it's a directory, treat it as local
                if (Directory.Exists(localPath))
                {
                    detination.Text = localPath;
                }
                else
                {
                    detination.Text = url; // assume FTP
                }
            }
        }

        private async Task<string?> GetFtpDumpPath(string ftpUrl, string username, string password, bool usePassive, string protocol)
        {
            string targetFolder = username;
            string dumpPath = "/";

            try
            {
                // Try getting current directory (PWD)
                try
                {
                    FtpWebRequest pwdRequest = (FtpWebRequest)WebRequest.Create(ftpUrl);
                    pwdRequest.Method = WebRequestMethods.Ftp.PrintWorkingDirectory;
                    pwdRequest.Credentials = new NetworkCredential(username, password);
                    pwdRequest.UsePassive = usePassive;
                    pwdRequest.UseBinary = true;
                    pwdRequest.KeepAlive = false;
                    pwdRequest.EnableSsl = (protocol == "FTPS");

                    using (FtpWebResponse response = (FtpWebResponse)await pwdRequest.GetResponseAsync())
                    {
                        string status = response.StatusDescription;
                        var match = Regex.Match(status, "\"(.*?)\"");
                        if (match.Success)
                        {
                            string currentDir = match.Groups[1].Value;
                            if (currentDir.EndsWith(targetFolder, StringComparison.OrdinalIgnoreCase))
                            {
                                return currentDir;
                            }
                        }
                    }
                }
                catch
                {
                    // Ignore and fallback to listing
                }

                // List directory as fallback
                FtpWebRequest listRequest = (FtpWebRequest)WebRequest.Create(ftpUrl);
                listRequest.Method = WebRequestMethods.Ftp.ListDirectoryDetails;
                listRequest.Credentials = new NetworkCredential(username, password);
                listRequest.UsePassive = usePassive;
                listRequest.UseBinary = true;
                listRequest.KeepAlive = false;
                listRequest.EnableSsl = (protocol == "FTPS");

                using (FtpWebResponse response = (FtpWebResponse)await listRequest.GetResponseAsync())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    string line;
                    while ((line = await reader.ReadLineAsync()) != null)
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;

                        string[] parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        string itemName = parts.Length >= 9 ? parts[^1] : line.Trim();

                        if (itemName.Equals(targetFolder, StringComparison.OrdinalIgnoreCase))
                        {
                            return "/" + itemName;
                        }
                    }
                }
            }
            catch (WebException ex)
            {
                string message;

                if (ex.Response is FtpWebResponse ftpResponse)
                {
                    message = $"❌ FTP connection failed:\nPlease check Internet/Hookup Connection\n{ftpResponse.StatusDescription}";
                    ftpResponse.Close();
                }
                else
                {
                    message = $"❌ FTP connection failed:\n{ex.Message}";
                }

                CustomMessageBox.Show(message, "FTP Error", false);
                return null; // Return null instead of exiting the app
            }

            return dumpPath;
        }








        private void local_browsDir_Click(object sender, EventArgs e)
        {

        }

        private void local_browsDir_Click_1(object sender, EventArgs e)
        {
            FolderBrowserDialog localsource = new FolderBrowserDialog();

            if (localsource.ShowDialog() == DialogResult.OK)
            {
                string selectedPath = localsource.SelectedPath;
                localpath.Text = selectedPath;
                localpath.Text = localsource.SelectedPath;
                if (Directory.Exists(selectedPath))
                {
                    webBrowser.Navigate(new Uri(selectedPath));
                    webBrowser.Dock = DockStyle.Fill;
                }

            }
            else
            {
                localpath.Text = string.Empty;
            }
        }

        private void back_Click(object sender, EventArgs e)
        {
            if (webBrowser.CanGoBack)
            {
                webBrowser.GoBack();
            }
            else
            {
                // MessageBox.Show("No previous page to go back to.");
                CustomMessageBox.Show($"⚠️ No previous page to go back to.", "Warning!", false);
            }

        }


        private void forward_Click(object sender, EventArgs e)
        {
            if (webBrowser.CanGoForward)
            {
                webBrowser.GoForward();
            }

        }
        private void button3_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog localsource = new FolderBrowserDialog();

            if (localsource.ShowDialog() == DialogResult.OK)
            {
                string selectedPath = localsource.SelectedPath;
                localpath.Text = selectedPath;
                localpath.Text = localsource.SelectedPath;
                if (Directory.Exists(selectedPath))
                {
                    webBrowser2.Navigate(new Uri(selectedPath));
                    webBrowser2.Dock = DockStyle.Fill;
                }

            }
            else
            {
                detination.Text = string.Empty;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }



        private void forward2_Click(object sender, EventArgs e)
        {
            if (webBrowser2.CanGoBack)
            {
                webBrowser2.GoBack();
            }
            else
            {
                CustomMessageBox.Show($"⚠️ No previous page to go back to.", "Warning!", false);
            }
        }

        private void back2_Click(object sender, EventArgs e)
        {
            if (webBrowser2.CanGoForward)
            {
                webBrowser2.GoForward();
            }
        }

        private void ftpDataGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
        }




        // public string previousText;
        private void localpath_TextChanged(object sender, EventArgs e)
        {


        }

        private void detination_TextChanged(object sender, EventArgs e)
        {
            // detinationtextChanged = true;
        }

        private void localpath_Click(object sender, EventArgs e)
        {
            // localpath.TextAlign = HorizontalAlignment.Center;

        }
    }
}
