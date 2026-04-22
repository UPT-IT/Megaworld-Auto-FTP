using System.Drawing.Drawing2D;

public class CustomMessageBox : Form
{
    private System.Windows.Forms.Timer timer;


    private Label messageLabel;
    private Button okButton;
    private Button cancelButton;
    public DialogResult Result { get; private set; }

    public CustomMessageBox(string message, string title, bool showCancelButton = true, int timeout = 0)
    {
        this.Text = title;
        this.Size = new Size(500, 400);
        this.Opacity = 0.90; // Set custom opacity (0.0 to 1.0)
        this.FormBorderStyle = FormBorderStyle.None;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.FromArgb(236, 249, 255);
        //this.Padding = new Padding(10);
        this.DoubleBuffered = true;

        // ✅ Only create & start the timer if timeout is greater than 0
        if (timeout > 0)
        {
            timer = new System.Windows.Forms.Timer();
            timer.Interval = timeout;
            timer.Tick += (s, e) => { this.Result = DialogResult.OK; this.Close(); };
            timer.Start();
        }

        // ✅ Message label that wraps text
        messageLabel = new Label()
        {
            Text = message,
            ForeColor = Color.FromArgb(79, 79, 79),
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            AutoSize = false,
            Size = new Size(400, 100),
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Fill,
            Padding = new Padding(0, 0, 0, 0)



        };

        // ✅ Wrap inside a scrollable panel
        Panel scrollPanel = new Panel()
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            //BackColor = Color.Transparent
        };
        scrollPanel.Controls.Add(messageLabel);


        okButton = new Button()
        {
            Text = "OK",
            Size = new Size(100, 30),
            BackColor = Color.FromArgb(99, 171, 242),
            ForeColor = Color.FromArgb(199, 199, 251),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("SegeoUI", 10, FontStyle.Bold),
        };
        okButton.FlatAppearance.BorderSize = 0;
        okButton.Click += (sender, e) => { Result = DialogResult.OK; this.Close(); };

        cancelButton = new Button()
        {
            Text = "Cancel",
            Size = new Size(100, 30),
            BackColor = Color.DarkRed,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Visible = showCancelButton,
            Font = new Font("SegeoUI", 10, FontStyle.Bold),
        };
        cancelButton.FlatAppearance.BorderSize = 0;
        cancelButton.Click += (sender, e) => { Result = DialogResult.Cancel; this.Close(); };

        FlowLayoutPanel buttonPanel = new FlowLayoutPanel()
        {
            Dock = DockStyle.Bottom,
            Height = 50,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(10)
        };
        buttonPanel.Controls.Add(okButton);
        if (showCancelButton) buttonPanel.Controls.Add(cancelButton);


        // ✅ Add this panel instead of messageLabel directly
        this.Controls.Add(scrollPanel);

        this.Controls.Add(buttonPanel);
    }


    protected override void OnPaint(PaintEventArgs e)
    {
        int radius = 20; // Change this value for more/less rounding
        GraphicsPath path = new GraphicsPath();
        path.AddArc(0, 0, radius, radius, 180, 90);
        path.AddArc(Width - radius, 0, radius, radius, 270, 90);
        path.AddArc(Width - radius, Height - radius, radius, radius, 0, 90);
        path.AddArc(0, Height - radius, radius, radius, 90, 90);
        path.CloseFigure();

        this.Region = new Region(path);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.DrawPath(new Pen(Color.Black, 2), path); // Black outline
    }

    private void InitializeComponent()
    {

    }

    public static DialogResult Show(string message, string title = "Message", bool showCancelButton = true, int timeout = 0)
    {
        using (CustomMessageBox box = new CustomMessageBox(message, title, showCancelButton, timeout))
        {
            box.ShowDialog();
            return box.Result;
        }
    }
}
