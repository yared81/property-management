using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using PropertyManagement.Views.Helpers;
using PropertyManagement.Data;
using PropertyManagement.Services;
using PropertyManagement.Models;

namespace PropertyManagement.Views.Forms
{
    public partial class LoginForm : Form
    {
        private DatabaseContext? _dbContext;
        private AuthService? _authService;
        public User? CurrentUser { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
            InitializeDatabase();
            SetupForm();
            ApplyAdvancedStyles();
            LoadLogoIfAvailable();
        }

        private void InitializeDatabase()
        {
            try
            {
                _dbContext = new DatabaseContext();
                _authService = new AuthService(_dbContext);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database initialization failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupForm()
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = AdvancedUIHelper.Colors.Background;
            this.Padding = new Padding(0);
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.DoubleBuffer, true);
        }

        private void ApplyAdvancedStyles()
        {
            // Apply gradient background to brand panel
            panelBrand.Paint += (s, e) =>
            {
                var rect = panelBrand.ClientRectangle;
                using (var brush = new LinearGradientBrush(rect,
                    AdvancedUIHelper.Colors.SidebarDark,
                    AdvancedUIHelper.Colors.Sidebar,
                    135f))
                {
                    e.Graphics.FillRectangle(brush, rect);
                }
            };

            // Style Login button with gradient
            AdvancedUIHelper.ApplyAdvancedButtonStyle(
                btnLogin,
                AdvancedUIHelper.Colors.Primary,
                AdvancedUIHelper.Colors.PrimaryLight,
                12
            );
            AdvancedUIHelper.AnimateButtonClick(btnLogin);

            // Style textboxes with advanced design
            StyleAdvancedTextBox(txtUsername);
            StyleAdvancedTextBox(txtPassword);

            // Style labels
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.ForeColor = AdvancedUIHelper.Colors.TextPrimary;

            lblUsername.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblUsername.ForeColor = AdvancedUIHelper.Colors.TextSecondary;

            lblPassword.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblPassword.ForeColor = AdvancedUIHelper.Colors.TextSecondary;

            // Style checkboxes
            chkShowPassword.Font = new Font("Segoe UI", 10F);
            chkShowPassword.ForeColor = AdvancedUIHelper.Colors.TextSecondary;

            chkRemember.Font = new Font("Segoe UI", 10F);
            chkRemember.ForeColor = AdvancedUIHelper.Colors.TextSecondary;

            // Style close/min buttons
            StyleWindowButton(btnClose, AdvancedUIHelper.Colors.Danger);
            StyleWindowButton(btnMin, AdvancedUIHelper.Colors.TextSecondary);
        }

        private void StyleAdvancedTextBox(TextBox textBox)
        {
            textBox.BorderStyle = BorderStyle.None;
            textBox.BackColor = AdvancedUIHelper.Colors.BorderLight;
            textBox.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            textBox.ForeColor = AdvancedUIHelper.Colors.TextPrimary;
            textBox.Padding = new Padding(15, 12, 15, 12);

            // Add rounded border painting
            textBox.Paint += (s, e) =>
            {
                var txt = s as TextBox;
                if (txt != null)
                {
                    var rect = new Rectangle(0, 0, txt.Width - 1, txt.Height - 1);
                    using (var path = AdvancedUIHelper.GetRoundedRectanglePath(rect, 8))
                    using (var pen = new Pen(AdvancedUIHelper.Colors.Border, 2))
                    {
                        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                        e.Graphics.DrawPath(pen, path);
                    }
                }
            };

            textBox.Enter += (s, e) =>
            {
                textBox.BackColor = Color.White;
                textBox.Invalidate();
            };

            textBox.Leave += (s, e) =>
            {
                textBox.BackColor = AdvancedUIHelper.Colors.BorderLight;
                textBox.Invalidate();
            };
        }

        private void StyleWindowButton(Button button, Color color)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = Color.Transparent;
            button.ForeColor = AdvancedUIHelper.Colors.TextSecondary;
            button.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;

            button.MouseEnter += (s, e) =>
            {
                button.BackColor = color;
                button.ForeColor = Color.White;
            };

            button.MouseLeave += (s, e) =>
            {
                button.BackColor = Color.Transparent;
                button.ForeColor = AdvancedUIHelper.Colors.TextSecondary;
            };
        }

        private void LoadLogoIfAvailable()
        {
            try
            {
                var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "logo.png");
                if (File.Exists(path))
                {
                    picLogo.Image = Image.FromFile(path);
                }
                else
                {
                    // Draw default logo
                    Bitmap bmp = new Bitmap(200, 160);
                    using (Graphics g = Graphics.FromImage(bmp))
                    {
                        g.Clear(Color.Transparent);
                        using var brush = new SolidBrush(Color.FromArgb(103, 126, 217));
                        using var font = new Font("Segoe UI", 20, FontStyle.Bold);
                        g.DrawString("PMS", font, brush, new PointF(50, 60));
                    }
                    picLogo.Image = bmp;
                }
            }
            catch { }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = AdvancedUIHelper.GetRoundedRectanglePath(
                new Rectangle(0, 0, this.Width - 1, this.Height - 1), 12))
            {
                this.Region = new Region(path);
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter both username and password.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_authService == null)
                {
                    MessageBox.Show("Authentication service not initialized.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                btnLogin.Enabled = false;
                btnLogin.Text = "Logging in...";

                CurrentUser = _authService.Authenticate(username, password);

                if (CurrentUser != null)
                {
                    // Credentials valid, proceed to main form
                    this.Hide();
                    MainForm mainForm = new MainForm(CurrentUser, _dbContext!);
                    mainForm.FormClosed += (s, args) =>
                    {
                        this.Close();
                    };
                    mainForm.Show();
                }
                else
                {
                    MessageBox.Show("Incorrect entry. Please check your username and password and try again.",
                        "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Clear();
                    txtPassword.UseSystemPasswordChar = true;
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred during login: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "Login";
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _dbContext?.Dispose();
            base.OnFormClosed(e);
        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnMin_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        // Allow dragging the borderless window by the title panel
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;
        private void panelTitle_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
            }
        }
    }
}

