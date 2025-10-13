using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        // Timer components
        private System.Windows.Forms.Timer countdownTimer = null!;
        private int timeLeft;
        private int totalTime;
        private MaskedTextBox mtbTimerDisplay = null!;
        private Panel timerCirclePanel = null!;

        // Calculator components
        private TextBox txtCalcDisplay = null!;
        private List<string> calculationHistory = new List<string>();
        private Panel calculatorPanel = null!;
        private ListBox historyListBox = null!;
        private TableLayoutPanel calculatorLayout = null!;
        private FlowLayoutPanel scientificButtonsPanel = null!;

        // Student Attendance components
        private TextBox txtStudentsInClass = null!;
        private TextBox txtTotalStudents = null!;
        private Panel attendanceCirclePanel = null!;
        private float attendancePercentage = 0;
        private Panel attendancePanel = null!;

        private bool isDarkMode = false;

        private Button btnStartTimer = null!;
        private Button btnStopTimer = null!;
        private Button btnRetryTimer = null!;
        private Button btnDarkTheme = null!;

        public Form1()
        {
            InitializeComponent();
            InitializeCustomComponents();
            this.DoubleBuffered = true;
        }

        private void BtnDarkTheme_Click(object sender, EventArgs e)
        {
            isDarkMode = !isDarkMode;
            ApplyTheme(this, isDarkMode);
            (sender as Button)!.Invalidate();
        }

        private void btnDarkTheme_Paint(object? sender, PaintEventArgs e)
        {
            Button btn = (sender as Button)!;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.Clear(btn.BackColor);

            int thumbSize = btn.Height - 4;
            Rectangle trackRect = new Rectangle(1, 1, btn.Width - 2, btn.Height - 2);

            // Draw Track
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(trackRect.X, trackRect.Y, trackRect.Height, trackRect.Height, 90, 180);
                path.AddArc(trackRect.Right - trackRect.Height, trackRect.Y, trackRect.Height, trackRect.Height, -90, 180);
                path.CloseFigure();
                e.Graphics.FillPath(isDarkMode ? new SolidBrush(Color.FromArgb(70, 70, 70)) : new SolidBrush(Color.LightGray), path);
            }

            // Draw Thumb and Icon
            Rectangle thumbRect = new Rectangle(isDarkMode ? btn.Width - thumbSize - 2 : 2, 2, thumbSize, thumbSize);
            e.Graphics.FillEllipse(new SolidBrush(isDarkMode ? Color.FromArgb(30, 30, 30) : Color.White), thumbRect);

            if (isDarkMode)
            {
                // Draw Sun
                using (Pen p = new Pen(Color.White, 1.5f))
                {
                    e.Graphics.DrawEllipse(p, thumbRect.X + thumbSize / 2 - 4, thumbRect.Y + thumbSize / 2 - 4, 8, 8);
                    for (int i = 0; i < 8; i++)
                    {
                        double angle = i * 45 * Math.PI / 180;
                        int x1 = (int)(thumbRect.X + thumbSize / 2 + 6 * Math.Cos(angle));
                        int y1 = (int)(thumbRect.Y + thumbSize / 2 + 6 * Math.Sin(angle));
                        int x2 = (int)(thumbRect.X + thumbSize / 2 + 9 * Math.Cos(angle));
                        int y2 = (int)(thumbRect.Y + thumbSize / 2 + 9 * Math.Sin(angle));
                        e.Graphics.DrawLine(p, x1, y1, x2, y2);
                    }
                }
            }
            else
            {
                // Draw Half Moon
                Rectangle moonRect = new Rectangle(thumbRect.X + thumbSize / 2 - 5, thumbRect.Y + thumbSize / 2 - 5, 10, 10);
                e.Graphics.FillEllipse(Brushes.Black, moonRect);
                e.Graphics.FillRectangle(new SolidBrush(Color.White), moonRect.X + moonRect.Width / 2, moonRect.Y, moonRect.Width / 2, moonRect.Height);
            }
        }


        private void ApplyTheme(Control control, bool isDark)
        {
            if (control.Name == "watermarkLabel") return;

            // Handle custom-painted buttons separately
            bool isCustomButton = control == btnDarkTheme || control == btnStartTimer || control == btnStopTimer || control == btnRetryTimer;

            if (isDark)
            {
                control.BackColor = Color.FromArgb(30, 30, 30);
                control.ForeColor = Color.White;

                if (control == mtbTimerDisplay)
                {
                    control.BackColor = Color.FromArgb(45, 45, 48);
                    (control as MaskedTextBox)!.BorderStyle = BorderStyle.None;
                }
                else if (control is TextBox || control is MaskedTextBox)
                {
                    control.BackColor = Color.FromArgb(60, 60, 60);
                    (control as TextBoxBase)!.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (control is Button)
                {
                    Button btn = (control as Button)!;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderColor = Color.FromArgb(90, 90, 90);
                    btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(120, 120, 120);
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(90, 90, 90);
                    if (isCustomButton) btn.FlatAppearance.BorderSize = 0;
                }
                else if (control is GroupBox)
                {
                    control.ForeColor = Color.White;
                }
            }
            else
            {
                control.BackColor = SystemColors.Control;
                control.ForeColor = SystemColors.ControlText;

                if (control == mtbTimerDisplay)
                {
                    control.BackColor = Color.White;
                    (control as MaskedTextBox)!.BorderStyle = BorderStyle.None;
                }
                else if (control is TextBox || control is MaskedTextBox)
                {
                    control.BackColor = SystemColors.Window;
                    (control as TextBoxBase)!.BorderStyle = BorderStyle.Fixed3D;
                }
                else if (control is Button)
                {
                    Button btn = (control as Button)!;
                    if (isCustomButton)
                    {
                        btn.FlatStyle = FlatStyle.Flat;
                        btn.FlatAppearance.BorderSize = 0;
                        btn.BackColor = SystemColors.Control; // Match parent
                    }
                    else
                    {
                        btn.FlatStyle = FlatStyle.Standard;
                    }
                }
                else if (control is GroupBox)
                {
                    control.ForeColor = SystemColors.ControlText;
                }
            }

            control.Invalidate();

            foreach (Control child in control.Controls)
            {
                ApplyTheme(child, isDark);
            }
        }

        private void InitializeCustomComponents()
        {
            this.Size = new Size(500, 550);
            this.Text = "Multi-Tool Application";

            // --- Main Layout ---
            TableLayoutPanel mainLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2 };
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 30F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            this.Controls.Add(mainLayout);

            Label watermarkLabel = new Label
            {
                Name = "watermarkLabel",
                Text = "made by GaskdaGuli",
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.Gray,
                BackColor = Color.Transparent,
                AutoSize = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            this.Controls.Add(watermarkLabel);
            watermarkLabel.Location = new Point(this.ClientSize.Width - watermarkLabel.Width - 5, 5);
            watermarkLabel.BringToFront();

            // --- Timer Panel (Main) ---
            GroupBox timerGroup = new GroupBox { Text = "Countdown Timer", Dock = DockStyle.Fill };
            mainLayout.Controls.Add(timerGroup, 0, 0);

            btnDarkTheme = new Button { Text = "", Location = new Point(6, 15), Size = new Size(50, 25) };
            btnDarkTheme.FlatStyle = FlatStyle.Flat;
            btnDarkTheme.FlatAppearance.BorderSize = 0;
            btnDarkTheme.Click += BtnDarkTheme_Click;
            btnDarkTheme.Paint += btnDarkTheme_Paint;
            timerGroup.Controls.Add(btnDarkTheme);

            // --- Expander Buttons ---
            Button btnToggleAttendance = new Button { Text = "<", Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat };
            btnToggleAttendance.FlatAppearance.BorderSize = 0;
            mainLayout.Controls.Add(btnToggleAttendance, 1, 0);

            Button btnToggleCalculator = new Button { Text = "^", Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat };
            btnToggleCalculator.FlatAppearance.BorderSize = 0;
            mainLayout.Controls.Add(btnToggleCalculator, 0, 1);

            // --- Timer Setup ---
            timerCirclePanel = new DoubleBufferedPanel { Anchor = AnchorStyles.None, Size = new Size(250, 250) };
            timerCirclePanel.Paint += TimerCirclePanel_Paint;
            timerGroup.Controls.Add(timerCirclePanel);
            timerCirclePanel.Location = new Point((timerGroup.Width - timerCirclePanel.Width) / 2, (timerGroup.Height - timerCirclePanel.Height) / 2 - 40);


            mtbTimerDisplay = new MaskedTextBox { Mask = "0:00:00", Text = "000000", Font = new Font("Arial", 24, FontStyle.Bold), Width = 180, TextAlign = HorizontalAlignment.Center, BorderStyle = BorderStyle.None, BackColor = Color.White };
            timerCirclePanel.Controls.Add(mtbTimerDisplay);
            mtbTimerDisplay.Location = new Point((timerCirclePanel.Width - mtbTimerDisplay.Width) / 2, (timerCirclePanel.Height - mtbTimerDisplay.Height) / 2);


            FlowLayoutPanel buttonPanel = new FlowLayoutPanel { FlowDirection = FlowDirection.LeftToRight, Height = 40, Width = 260, Anchor = AnchorStyles.None };
            timerGroup.Controls.Add(buttonPanel);
            
            btnStartTimer = new Button { Width = 80, Height = 40, FlatStyle = FlatStyle.Flat };
            btnStartTimer.FlatAppearance.BorderSize = 0;
            btnStartTimer.Paint += BtnStartTimer_Paint;
            btnStartTimer.Click += BtnStartTimer_Click;
            
            btnStopTimer = new Button { Width = 80, Height = 40, FlatStyle = FlatStyle.Flat };
            btnStopTimer.FlatAppearance.BorderSize = 0;
            btnStopTimer.Paint += BtnStopTimer_Paint;
            btnStopTimer.Click += BtnStopTimer_Click;

            btnRetryTimer = new Button { Width = 80, Height = 40, FlatStyle = FlatStyle.Flat };
            btnRetryTimer.FlatAppearance.BorderSize = 0;
            btnRetryTimer.Paint += BtnRetryTimer_Paint;
            btnRetryTimer.Click += BtnRetryTimer_Click;

            buttonPanel.Controls.Add(btnStartTimer);
            buttonPanel.Controls.Add(btnStopTimer);
            buttonPanel.Controls.Add(btnRetryTimer);
            
            // Center the FlowLayoutPanel
            buttonPanel.Left = (timerGroup.Width - buttonPanel.Width) / 2;
            buttonPanel.Top = timerCirclePanel.Bottom + 10;


            countdownTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            countdownTimer.Tick += CountdownTimer_Tick;

            // --- Attendance and Calculator Panels (Initially Hidden) ---
            attendancePanel = CreateAttendancePanel();
            attendancePanel.Visible = false;
            this.Controls.Add(attendancePanel);

            calculatorPanel = CreateCalculatorPanel();
            calculatorPanel.Visible = false;
            this.Controls.Add(calculatorPanel);

            // --- Toggle Logic ---
            btnToggleAttendance.Click += (s, e) =>
            {
                if (attendancePanel.Visible)
                {
                    attendancePanel.Visible = false;
                    btnToggleAttendance.Text = "<";
                    this.Size = new Size(500, this.Height);
                    if (calculatorLayout != null)
                    {
                        calculatorLayout.ColumnStyles[1].Width = 0;
                        scientificButtonsPanel.Visible = false;
                    }
                }
                else
                {
                    attendancePanel.Dock = DockStyle.Right;
                    attendancePanel.Width = 400;
                    attendancePanel.Visible = true;
                    btnToggleAttendance.Text = ">";
                    this.Size = new Size(900, this.Height);
                    if (calculatorLayout != null)
                    {
                        calculatorLayout.ColumnStyles[1].Width = 150;
                        scientificButtonsPanel.Visible = true;
                    }
                }
            };

            btnToggleCalculator.Click += (s, e) =>
            {
                if (calculatorPanel.Visible)
                {
                    calculatorPanel.Visible = false;
                    btnToggleCalculator.Text = "^";
                    this.Size = new Size(this.Width, 550);
                }
                else
                {
                    calculatorPanel.Dock = DockStyle.Bottom;
                    calculatorPanel.Height = 400;
                    calculatorPanel.Visible = true;
                    btnToggleCalculator.Text = "v";
                    this.Size = new Size(this.Width, 950);
                }
            };
        }

        private Panel CreateCalculatorPanel()
        {
            Panel panel = new Panel();
            calculatorLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            calculatorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            calculatorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 0F)); // Hidden history
            panel.Controls.Add(calculatorLayout);

            GroupBox calculatorGroup = new GroupBox { Text = "Calculator", Dock = DockStyle.Fill };
            calculatorLayout.Controls.Add(calculatorGroup, 0, 0);

            GroupBox historyGroup = new GroupBox { Text = "History", Dock = DockStyle.Fill };
            calculatorLayout.Controls.Add(historyGroup, 1, 0);

            historyListBox = new ListBox { Dock = DockStyle.Fill };
            historyGroup.Controls.Add(historyListBox);

            txtCalcDisplay = new TextBox { Location = new Point(10, 20), Width = 380, Height = 50, ReadOnly = true, TextAlign = HorizontalAlignment.Right, Font = new Font("Arial", 20) };
            calculatorGroup.Controls.Add(txtCalcDisplay);

            FlowLayoutPanel standardButtonsPanel = new FlowLayoutPanel { FlowDirection = FlowDirection.LeftToRight, Location = new Point(10, 80), Size = new Size(400, 300) };
            calculatorGroup.Controls.Add(standardButtonsPanel);

            string[] buttons = { "7", "8", "9", "/", "4", "5", "6", "*", "1", "2", "3", "-", "0", ".", "=", "+" };
            foreach (string btnText in buttons)
            {
                Button btn = new Button { Text = btnText, Size = new Size(80, 60) };
                btn.Click += CalculatorButton_Click;
                standardButtonsPanel.Controls.Add(btn);
            }
            Button btnClearCalc = new Button { Text = "C", Size = new Size(80, 60) };
            btnClearCalc.Click += (s, e) => { txtCalcDisplay.Text = ""; };
            standardButtonsPanel.Controls.Add(btnClearCalc);

            Button btnBackspace = new Button { Text = "<-", Size = new Size(80, 60) };
            btnBackspace.Click += BtnBackspace_Click;
            standardButtonsPanel.Controls.Add(btnBackspace);

            scientificButtonsPanel = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, Location = new Point(420, 80), Size = new Size(100, 300), Visible = false };
            calculatorGroup.Controls.Add(scientificButtonsPanel);

            string[] sciButtons = { "√", "sin", "cos", "tan", "log", "xʸ" };
            foreach (string btnText in sciButtons)
            {
                Button btn = new Button { Text = btnText, Size = new Size(80, 40) };
                btn.Click += ScientificButton_Click;
                scientificButtonsPanel.Controls.Add(btn);
            }

            return panel;
        }

        private Panel CreateAttendancePanel()
        {
            Panel panel = new Panel();
            GroupBox attendanceGroup = new GroupBox { Text = "Student Attendance", Dock = DockStyle.Fill };
            panel.Controls.Add(attendanceGroup);

            attendanceGroup.Controls.Add(new Label { Text = "Total Students:", Location = new Point(40, 40), AutoSize = true });
            txtTotalStudents = new TextBox { Location = new Point(160, 40), Width = 100 };
            attendanceGroup.Controls.Add(txtTotalStudents);

            attendanceGroup.Controls.Add(new Label { Text = "Students in Class:", Location = new Point(40, 70), AutoSize = true });
            txtStudentsInClass = new TextBox { Location = new Point(160, 70), Width = 100 };
            attendanceGroup.Controls.Add(txtStudentsInClass);

            Button btnCalculateAttendance = new Button { Text = "Calculate", Location = new Point(40, 100) };
            btnCalculateAttendance.Click += BtnCalculateAttendance_Click;
            attendanceGroup.Controls.Add(btnCalculateAttendance);

            Button btnClearAttendance = new Button { Text = "Clear", Location = new Point(120, 100) };
            btnClearAttendance.Click += BtnClearAttendance_Click;
            attendanceGroup.Controls.Add(btnClearAttendance);

            attendanceCirclePanel = new Panel { Location = new Point(40, 150), Size = new Size(300, 300) };
            attendanceCirclePanel.Paint += AttendanceCirclePanel_Paint;
            attendanceGroup.Controls.Add(attendanceCirclePanel);

            return panel;
        }

        // --- Timer Methods ---
        private void BtnStartTimer_Click(object? sender, EventArgs e)
        {
            if (TimeSpan.TryParse(mtbTimerDisplay.Text, out TimeSpan time))
            {
                totalTime = (int)time.TotalSeconds;
                timeLeft = totalTime;
                if (timeLeft > 0)
                {
                    countdownTimer.Start();
                    timerCirclePanel.Invalidate();
                }
            }
            else
            {
                MessageBox.Show("Invalid time format. Please use h:mm:ss.");
            }
        }

        private void BtnStopTimer_Click(object? sender, EventArgs e)
        {
            countdownTimer.Stop();
        }

        private void BtnRetryTimer_Click(object? sender, EventArgs e)
        {
            countdownTimer.Stop();
            timeLeft = totalTime;
            mtbTimerDisplay.Text = TimeSpan.FromSeconds(timeLeft).ToString(@"h\:mm\:ss");
            timerCirclePanel.Invalidate();
        }

        private void CountdownTimer_Tick(object? sender, EventArgs e)
        {
            if (timeLeft > 0)
            {
                timeLeft--;
                mtbTimerDisplay.Text = TimeSpan.FromSeconds(timeLeft).ToString(@"h\:mm\:ss");
                timerCirclePanel.Invalidate(); // Redraw the circle
            }
            else
            {
                countdownTimer.Stop();
                mtbTimerDisplay.Text = "000000";
                timerCirclePanel.Invalidate();
                MessageBox.Show("Time's up!");
            }
        }

        // --- Attendance Methods ---
        private void BtnCalculateAttendance_Click(object? sender, EventArgs e)
        {
            if (float.TryParse(txtStudentsInClass.Text, out float present) && float.TryParse(txtTotalStudents.Text, out float total) && total > 0)
            {
                attendancePercentage = (present / total) * 100;
                attendanceCirclePanel.Invalidate(); // Redraw the circle
            }
            else
            {
                MessageBox.Show("Please enter valid numbers for students.");
            }
        }

        private void BtnClearAttendance_Click(object? sender, EventArgs e)
        {
            txtStudentsInClass.Text = "";
            txtTotalStudents.Text = "";
            attendancePercentage = 0;
            attendanceCirclePanel.Invalidate();
        }

        // --- Calculator Methods ---
        private void CalculatorButton_Click(object? sender, EventArgs e)
        {
            Button btn = (Button)sender!;
            string btnText = btn.Text;

            if (btnText == "=")
            {
                try
                {
                    string expression = txtCalcDisplay.Text.Replace("xʸ", "^");
                    var result = new DataTable().Compute(expression, null);
                    string historyEntry = $"{txtCalcDisplay.Text} = {result}";
                    calculationHistory.Add(historyEntry);
                    historyListBox.Items.Add(historyEntry);
                    txtCalcDisplay.Text = result.ToString();
                }
                catch (Exception)
                {
                    MessageBox.Show("Invalid expression");
                }
            }
            else
            {
                txtCalcDisplay.Text += btnText;
            }
        }

        private void ScientificButton_Click(object? sender, EventArgs e)
        {
            Button btn = (Button)sender!;
            string op = btn.Text;

            if (!string.IsNullOrEmpty(txtCalcDisplay.Text))
            {
                try
                {
                    double currentNumber = double.Parse(txtCalcDisplay.Text);
                    double result = 0;
                    switch (op)
                    {
                        case "√": result = Math.Sqrt(currentNumber); break;
                        case "sin": result = Math.Sin(currentNumber * Math.PI / 180.0); break; // Assuming degrees
                        case "cos": result = Math.Cos(currentNumber * Math.PI / 180.0); break;
                        case "tan": result = Math.Tan(currentNumber * Math.PI / 180.0); break;
                        case "log": result = Math.Log10(currentNumber); break;
                        case "xʸ": txtCalcDisplay.Text += "^"; return;
                    }
                    txtCalcDisplay.Text = result.ToString();
                }
                catch (Exception)
                {
                    MessageBox.Show("Invalid input for scientific function.");
                }
            }
        }

        private void BtnBackspace_Click(object? sender, EventArgs e)
        {
            if (txtCalcDisplay.Text.Length > 0)
            {
                txtCalcDisplay.Text = txtCalcDisplay.Text.Substring(0, txtCalcDisplay.Text.Length - 1);
            }
        }


        // --- Custom Painting ---
        private void BtnStartTimer_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Point[] points = { new Point(30, 10), new Point(50, 20), new Point(30, 30) };
            e.Graphics.FillPolygon(isDarkMode ? Brushes.White : Brushes.Black, points);
        }

        private void BtnStopTimer_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.FillRectangle(isDarkMode ? Brushes.White : Brushes.Black, 25, 10, 20, 20);
        }

        private void BtnRetryTimer_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (Pen p = new Pen(isDarkMode ? Color.White : Color.Black, 3))
            {
                e.Graphics.DrawArc(p, 25, 10, 20, 20, 0, 270);
                Point[] arrow = { new Point(45, 20), new Point(40, 15), new Point(50, 15) };
                e.Graphics.FillPolygon(isDarkMode ? Brushes.White : Brushes.Black, arrow);
            }
        }

        private void TimerCirclePanel_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(10, 10, timerCirclePanel.Width - 20, timerCirclePanel.Height - 20);

            // Background circle
            using (SolidBrush bgBrush = new SolidBrush(isDarkMode ? Color.FromArgb(45, 45, 48) : Color.White))
            {
                e.Graphics.FillEllipse(bgBrush, rect);
            }

            // Background circle border
            using (Pen bgPen = new Pen(isDarkMode ? Color.FromArgb(60, 60, 60) : Color.LightGray, 15))
            {
                e.Graphics.DrawEllipse(bgPen, rect);
            }

            if (countdownTimer.Enabled && totalTime > 0)
            {
                // Foreground arc
                float percentage = (float)timeLeft / totalTime;
                float sweepAngle = 360 * percentage;
                Color startColor = Color.Red;
                Color endColor = Color.Green;
                Color currentColor = Color.FromArgb(
                    (int)(startColor.R + (endColor.R - startColor.R) * percentage),
                    (int)(startColor.G + (endColor.G - startColor.G) * percentage),
                    (int)(startColor.B + (endColor.B - startColor.B) * percentage)
                );

                using (Pen fgPen = new Pen(currentColor, 15))
                {
                    e.Graphics.DrawArc(fgPen, rect, -90, sweepAngle);
                }
            }
        }

        private void AttendanceCirclePanel_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(10, 10, attendanceCirclePanel.Width - 20, attendanceCirclePanel.Height - 20);

            // Background circle
            using (SolidBrush bgBrush = new SolidBrush(isDarkMode ? Color.FromArgb(60, 60, 60) : Color.LightGray))
            {
                e.Graphics.FillEllipse(bgBrush, rect);
            }

            // Percentage arc
            float sweepAngle = 360 * (attendancePercentage / 100);
            Color startColor = Color.Red;
            Color endColor = Color.Green;
            Color targetColor = Color.FromArgb(
                (int)(startColor.R + (endColor.R - startColor.R) * (attendancePercentage / 100)),
                (int)(startColor.G + (endColor.G - startColor.G) * (attendancePercentage / 100)),
                (int)(startColor.B + (endColor.B - startColor.B) * (attendancePercentage / 100))
            );

            using (SolidBrush fgBrush = new SolidBrush(targetColor))
            {
                e.Graphics.FillPie(fgBrush, rect, -90, sweepAngle);
            }

            // Percentage text
            using (Font font = new Font("Arial", 24, FontStyle.Bold))
            {
                string text = $"{attendancePercentage:F1}%";
                SizeF textSize = e.Graphics.MeasureString(text, font);
                PointF textLocation = new PointF(
                    rect.X + (rect.Width - textSize.Width) / 2,
                    rect.Y + (rect.Height - textSize.Height) / 2
                );
                e.Graphics.DrawString(text, font, Brushes.White, textLocation);
            }
        }
    }

    public class DoubleBufferedPanel : Panel
    {
        public DoubleBufferedPanel()
        {
            this.DoubleBuffered = true;
        }
    }
}