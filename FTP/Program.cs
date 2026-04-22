using FTP;

internal static class Program
{
    private static Mutex mutex = null;
    private static EventWaitHandle waitHandle = null;

    [STAThread]
    static void Main()
    {
        const string appName = "MEGAWORLD_FTP_SINGLE_INSTANCE";
        bool createdNew;

        mutex = new Mutex(true, appName, out createdNew);

        // Setup EventWaitHandle for inter-process signaling
        bool isFirstInstance;
        waitHandle = new EventWaitHandle(false, EventResetMode.AutoReset, "MEGAWORLD_FTP_WAKE_SIGNAL", out isFirstInstance);

        if (!createdNew)
        {
            // This is the second instance – show prompt here
            DialogResult result = CustomMessageBox.Show($"⚠ Application is already running!", "");
            if (result == DialogResult.OK)
            {
                waitHandle.Set(); // Signal first instance to show itself
            }
            return;
        }

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        Form1 mainForm = new Form1();

        // First instance listens for signal to "wake up"
        ThreadPool.QueueUserWorkItem((_) =>
        {
            while (true)
            {
                waitHandle.WaitOne();
                mainForm.Invoke(() =>
                {
                    if (mainForm.WindowState == FormWindowState.Minimized)
                        mainForm.WindowState = FormWindowState.Normal;

                    mainForm.Show();
                    mainForm.ShowInTaskbar = true;
                    mainForm.Activate();
                });
            }
        });

        Application.Run(mainForm);
    }
}
