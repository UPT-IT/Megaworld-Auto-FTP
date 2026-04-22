using System.Drawing.Drawing2D;
public partial class Messagebox_inputbox : Form
{
    private System.Windows.Forms.Timer timer;
    private Label messageLabel;
    private Button okButton;
    private Button cancelButton;
    private TextBox inputTextBox;

    public DialogResult Result { get; private set; }
    public string InputText => inputTextBox.Text;

    public Messagebox_inputbox(string message, string title, bool showCancelButton = true, int timeout = 0)
    {
        Text = title;
        Size = new Size(400, 250);
        Opacity = 0.90;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(236, 249, 255);
        //Padding = new Padding(10);
        DoubleBuffered = true;

        if (timeout > 0)
        {
            timer = new System.Windows.Forms.Timer();
            timer.Interval = timeout;
            timer.Tick += (s, e) => { Result = DialogResult.OK; Close(); };
            timer.Start();
        }

        messageLabel = new Label()
        {
            /* Text = message,
             ForeColor = Color.FromArgb(79, 79, 79),
             Font = new Font("Segeo UI", 12, FontStyle.Bold),
             AutoSize = false,
             TextAlign = ContentAlignment.MiddleCenter,
             Dock = DockStyle.Top,
             Height = 60,
             Padding = new Padding(10)*/
            Text = message,
            ForeColor = Color.FromArgb(79, 79, 79),
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            AutoSize = false,
            Size = new Size(400, 100),
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Top,
            Padding = new Padding(0, 40, 0, 0)
        };

        inputTextBox = new TextBox()
        {
            Font = new Font("SegoeUI", 15),
            BackColor = Color.FromArgb(165, 193, 206),
            Height = 30,
            HideSelection = false,
            PasswordChar = '*',
            TextAlign = HorizontalAlignment.Center,
            Width = 200,// or any width you want
            //Multiline = ,
            BorderStyle = BorderStyle.None
        };
        inputTextBox.Top = 100;
        inputTextBox.Left = (this.ClientSize.Width - inputTextBox.Width) / 2;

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
        okButton.Click += (sender, e) =>
        {
            inputTextBox.Focus(); // force textbox to commit any pending edits
            this.ActiveControl = null; // force focus loss from textbox to trigger update
            Result = DialogResult.OK;
            this.Close();
        }; this.AcceptButton = okButton;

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
        cancelButton.Click += (sender, e) => { Result = DialogResult.Cancel; Close(); };

        var buttonPanel = new FlowLayoutPanel()
        {
            Dock = DockStyle.Bottom,
            Height = 50,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(10)
        };
        buttonPanel.Controls.Add(okButton);
        if (showCancelButton) buttonPanel.Controls.Add(cancelButton);

        Controls.Add(buttonPanel);
        Controls.Add(inputTextBox);
        Controls.Add(messageLabel);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        int radius = 20;
        GraphicsPath path = new GraphicsPath();
        path.AddArc(0, 0, radius, radius, 180, 90);
        path.AddArc(Width - radius, 0, radius, radius, 270, 90);
        path.AddArc(Width - radius, Height - radius, radius, radius, 0, 90);
        path.AddArc(0, Height - radius, radius, radius, 90, 90);
        path.CloseFigure();

        Region = new Region(path);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        //e.Graphics.DrawPath(new Pen(Color.Black, 0), path);
    }

    private void InitializeComponent()
    {

    }

    public static (DialogResult, string) Show(string message, string title = "Message", bool showCancelButton = true, int timeout = 0)
    {
        using (var box = new Messagebox_inputbox(message, title, showCancelButton, timeout))
        {
            var result = box.ShowDialog();
            return (result, box.InputText); // always returns textbox value
        }
    }
}
