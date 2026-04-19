using MySql.Data.MySqlClient;

namespace GroceryBilling
{
    public class LoginForm : Form
    {
        private Panel pnlMain = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private Label lblUser = null!;
        private Label lblPass = null!;
        private TextBox txtUsername = null!;
        private TextBox txtPassword = null!;
        private Button btnLogin = null!;
        private Label lblStatus = null!;
        private PictureBox pnlLogo = null!;

        public LoginForm()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Text = "New Ragul Store - Billing System";
            this.Size = new Size(900, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 250);

            // Left decorative panel
            var pnlLeft = new Panel
            {
                Dock = DockStyle.Left,
                Width = 400,
                BackColor = Color.FromArgb(34, 139, 87)
            };

            var lblStore = new Label
            {
                Text = "🛒",
                Font = new Font("Segoe UI Emoji", 48),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Width = 380,
                Height = 80,
                Top = 100,
                Left = 10
            };

            var lblStoreName = new Label
            {
                Text = "New Ragul\nStore",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Width = 380,
                Height = 80,
                Top = 195,
                Left = 10
            };

            var lblTagline = new Label
            {
                Text = "Your one-stop billing solution",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.FromArgb(200, 255, 220),
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = false,
                Width = 380,
                Height = 30,
                Top = 285,
                Left = 10
            };

            pnlLeft.Controls.AddRange(new Control[] { lblStore, lblStoreName, lblTagline });

            // Right login panel
            var pnlRight = new Panel
            {
                Left = 400,
                Top = 0,
                Width = 500,
                Height = 550,
                BackColor = Color.White
            };

            var lblWelcome = new Label
            {
                Text = "Welcome Back!",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(34, 139, 87),
                AutoSize = false,
                Width = 400,
                Height = 40,
                Top = 80,
                Left = 50,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var lblSignIn = new Label
            {
                Text = "Sign in to your admin account",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray,
                AutoSize = false,
                Width = 400,
                Height = 25,
                Top = 125,
                Left = 50
            };

            var lblUserLbl = new Label
            {
                Text = "USERNAME",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                AutoSize = false,
                Width = 350,
                Height = 20,
                Top = 180,
                Left = 50
            };

            txtUsername = new TextBox
            {
                Width = 350,
                Height = 40,
                Top = 202,
                Left = 50,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(248, 249, 250)
            };

            var lblPassLbl = new Label
            {
                Text = "PASSWORD",
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100),
                AutoSize = false,
                Width = 350,
                Height = 20,
                Top = 260,
                Left = 50
            };

            txtPassword = new TextBox
            {
                Width = 350,
                Height = 40,
                Top = 282,
                Left = 50,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle,
                PasswordChar = '●',
                BackColor = Color.FromArgb(248, 249, 250)
            };

            btnLogin = new Button
            {
                Text = "SIGN IN",
                Width = 350,
                Height = 45,
                Top = 350,
                Left = 50,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(34, 139, 87),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;

            lblStatus = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Red,
                AutoSize = false,
                Width = 350,
                Height = 25,
                Top = 405,
                Left = 50,
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblHint = new Label
            {
                Text = "Default: admin / admin123",
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.LightGray,
                AutoSize = false,
                Width = 350,
                Height = 20,
                Top = 440,
                Left = 50,
                TextAlign = ContentAlignment.MiddleCenter
            };

            pnlRight.Controls.AddRange(new Control[]
            {
                lblWelcome, lblSignIn, lblUserLbl, txtUsername,
                lblPassLbl, txtPassword, btnLogin, lblStatus, lblHint
            });

            this.Controls.AddRange(new Control[] { pnlLeft, pnlRight });

            btnLogin.Click += BtnLogin_Click;
            txtPassword.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) BtnLogin_Click(s, e); };
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblStatus.Text = "Please enter username and password.";
                return;
            }

            try
            {
                var dt = DatabaseHelper.ExecuteQuery(
                    "SELECT id FROM admin WHERE username=@u AND password=@p",
                    new MySqlParameter("@u", username),
                    new MySqlParameter("@p", password));

                if (dt.Rows.Count > 0)
                {
                    var dashboard = new MainDashboard();
                    dashboard.Show();
                    this.Hide();
                }
                else
                {
                    lblStatus.Text = "Invalid username or password.";
                    txtPassword.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
