using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Object_Oriented_Programming
{
    public partial class Form2 : Form
    {
        private readonly SignUpDatabaseRepository _repository;
        private readonly UsernameFieldValidator _usernameValidator;
        private readonly ContactNumberFieldValidator _contactValidator;
        private readonly EmailFieldValidator _emailValidator;
        private readonly PasswordFieldValidator _passwordValidator;

        private bool _isUsernameAvailable;
        private bool _isContactValid;
        private bool _isEmailValid;
        private bool _isPasswordValid;
        private bool _isPasswordMatch;
        private bool _isPasswordVisible;
        private bool _isConfirmPasswordVisible;

        private Label lblUsernameStatus = null!;
        private Label lblBoxIndicator = null!;
        private Label lblContactStatus = null!;
        private Label lblContactBoxIndicator = null!;
        private Label lblEmailStatus = null!;
        private Label lblEmailBoxIndicator = null!;
        private Label lblPasswordStatus = null!;
        private Label lblPasswordBoxIndicator = null!;
        private Label lblConfirmPasswordStatus = null!;
        private Label lblConfirmPasswordBoxIndicator = null!;
        private Button btnTogglePassword = null!;

        public Form2()
        {
            InitializeComponent();

            _repository = new SignUpDatabaseRepository();
            _usernameValidator = new UsernameFieldValidator(_repository, maxLength: 15);
            _contactValidator = new ContactNumberFieldValidator(_repository);
            _emailValidator = new EmailFieldValidator(_repository, requiredDomainSuffix: "@gmail.com");
            _passwordValidator = new PasswordFieldValidator(_repository, maxLength: 15);

            RoundPanel(pnlSignUp, 20);
            RoundButton(btnSignUp, 10);

            txtSignUpPassword.PasswordChar = '•';
            txtConfirmPassword.PasswordChar = '•';
            btnSignUp.Enabled = false;

            txtUsername.TextChanged += (s, e) => { txtUsername_TextChanged(s, e); ValidateFormState(); };
            txtUsername.Resize += txtUsername_Resize;

            txtContactNo.TextChanged += (s, e) => { txtContactNo_TextChanged(s, e); ValidateFormState(); };
            txtContactNo.Resize += txtContactNo_Resize;

            txtSignUpEmailAddress.TextChanged += (s, e) => { txtSignUpEmailAddress_TextChanged(s, e); ValidateFormState(); };
            txtSignUpEmailAddress.Resize += txtSignUpEmailAddress_Resize;

            txtSignUpPassword.TextChanged += (s, e) => { txtSignUpPassword_TextChanged(s, e); ValidatePasswordMatch(); ValidateFormState(); };
            txtSignUpPassword.Resize += txtSignUpPassword_Resize;

            txtConfirmPassword.TextChanged += (s, e) => { ValidatePasswordMatch(); ValidateFormState(); };

            if (chkTerms != null)
            {
                chkTerms.CheckedChanged += (s, e) => ValidateFormState();
            }

            SetupStatusComponents();
        }

        private void SetupStatusComponents()
        {
            lblUsernameStatus = new Label
            {
                AutoSize = true,
                Location = new Point(txtUsername.Left, txtUsername.Bottom + 2),
                Font = new Font("Segoe UI", 9, FontStyle.Regular)
            };
            if (txtUsername.Parent != null)
            {
                txtUsername.Parent.Controls.Add(lblUsernameStatus);
                lblUsernameStatus.BringToFront();
            }

            lblBoxIndicator = new Label
            {
                AutoSize = false,
                Size = new Size(20, txtUsername.Height - 4),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = Color.Transparent,
                Cursor = Cursors.Default
            };
            txtUsername.Controls.Add(lblBoxIndicator);
            PositionBoxIndicator();

            lblContactStatus = new Label
            {
                AutoSize = true,
                Location = new Point(txtContactNo.Left, txtContactNo.Bottom + 2),
                Font = new Font("Segoe UI", 9, FontStyle.Regular)
            };
            if (txtContactNo.Parent != null)
            {
                txtContactNo.Parent.Controls.Add(lblContactStatus);
                lblContactStatus.BringToFront();
            }

            lblContactBoxIndicator = new Label
            {
                AutoSize = false,
                Size = new Size(20, txtContactNo.Height - 4),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = Color.Transparent,
                Cursor = Cursors.Default
            };
            txtContactNo.Controls.Add(lblContactBoxIndicator);
            PositionContactBoxIndicator();

            lblEmailStatus = new Label
            {
                AutoSize = true,
                Location = new Point(txtSignUpEmailAddress.Left, txtSignUpEmailAddress.Bottom + 2),
                Font = new Font("Segoe UI", 9, FontStyle.Regular)
            };
            if (txtSignUpEmailAddress.Parent != null)
            {
                txtSignUpEmailAddress.Parent.Controls.Add(lblEmailStatus);
                lblEmailStatus.BringToFront();
            }

            lblEmailBoxIndicator = new Label
            {
                AutoSize = false,
                Size = new Size(20, txtSignUpEmailAddress.Height - 4),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = Color.Transparent,
                Cursor = Cursors.Default
            };
            txtSignUpEmailAddress.Controls.Add(lblEmailBoxIndicator);
            PositionEmailBoxIndicator();

            lblPasswordStatus = new Label
            {
                AutoSize = true,
                Location = new Point(txtSignUpPassword.Left, txtSignUpPassword.Bottom + 2),
                Font = new Font("Segoe UI", 9, FontStyle.Regular)
            };
            if (txtSignUpPassword.Parent != null)
            {
                txtSignUpPassword.Parent.Controls.Add(lblPasswordStatus);
                lblPasswordStatus.BringToFront();
            }

            lblPasswordBoxIndicator = new Label
            {
                AutoSize = false,
                Size = new Size(20, txtSignUpPassword.Height - 4),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = Color.Transparent,
                Cursor = Cursors.Default
            };
            txtSignUpPassword.Controls.Add(lblPasswordBoxIndicator);

            lblConfirmPasswordStatus = new Label
            {
                AutoSize = true,
                Location = new Point(txtConfirmPassword.Left, txtConfirmPassword.Bottom + 2),
                Font = new Font("Segoe UI", 9, FontStyle.Regular)
            };
            if (txtConfirmPassword.Parent != null)
            {
                txtConfirmPassword.Parent.Controls.Add(lblConfirmPasswordStatus);
                lblConfirmPasswordStatus.BringToFront();
            }

            lblConfirmPasswordBoxIndicator = new Label
            {
                AutoSize = false,
                Size = new Size(20, txtConfirmPassword.Height - 4),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = Color.Transparent,
                Cursor = Cursors.Default
            };
            txtConfirmPassword.Controls.Add(lblConfirmPasswordBoxIndicator);
            PositionConfirmPasswordBoxIndicator();

            btnTogglePassword = new Button
            {
                AutoSize = false,
                Size = new Size(25, txtSignUpPassword.Height - 4),
                Text = "👁",
                TextAlign = ContentAlignment.MiddleCenter,
                FlatStyle = FlatStyle.Flat,
                UseVisualStyleBackColor = true,
                Cursor = Cursors.Hand
            };
            btnTogglePassword.FlatAppearance.BorderSize = 0;
            btnTogglePassword.Click += btnTogglePassword_Click;
            txtSignUpPassword.Controls.Add(btnTogglePassword);
            PositionPasswordToggle();
            PositionPasswordBoxIndicator();
        }

        private void PositionBoxIndicator()
        {
            if (lblBoxIndicator != null && txtUsername != null)
            {
                lblBoxIndicator.Location = new Point(txtUsername.Width - lblBoxIndicator.Width - 3, 2);
                lblBoxIndicator.Height = Math.Max(1, txtUsername.Height - 4);
            }
        }

        private void PositionContactBoxIndicator()
        {
            if (lblContactBoxIndicator != null && txtContactNo != null)
            {
                lblContactBoxIndicator.Location = new Point(txtContactNo.Width - lblContactBoxIndicator.Width - 3, 2);
                lblContactBoxIndicator.Height = Math.Max(1, txtContactNo.Height - 4);
            }
        }

        private void PositionEmailBoxIndicator()
        {
            if (lblEmailBoxIndicator != null && txtSignUpEmailAddress != null)
            {
                lblEmailBoxIndicator.Location = new Point(txtSignUpEmailAddress.Width - lblEmailBoxIndicator.Width - 3, 2);
                lblEmailBoxIndicator.Height = Math.Max(1, txtSignUpEmailAddress.Height - 4);
            }
        }

        private void PositionPasswordBoxIndicator()
        {
            if (lblPasswordBoxIndicator != null && txtSignUpPassword != null && btnTogglePassword != null)
            {
                lblPasswordBoxIndicator.Location = new Point(txtSignUpPassword.Width - lblPasswordBoxIndicator.Width - btnTogglePassword.Width - 5, 2);
                lblPasswordBoxIndicator.Height = Math.Max(1, txtSignUpPassword.Height - 4);
            }
        }

        private void PositionConfirmPasswordBoxIndicator()
        {
            if (lblConfirmPasswordBoxIndicator != null && txtConfirmPassword != null)
            {
                lblConfirmPasswordBoxIndicator.Location = new Point(txtConfirmPassword.Width - lblConfirmPasswordBoxIndicator.Width - 3, 2);
                lblConfirmPasswordBoxIndicator.Height = Math.Max(1, txtConfirmPassword.Height - 4);
            }
        }

        private void PositionPasswordToggle()
        {
            if (btnTogglePassword != null && txtSignUpPassword != null)
            {
                btnTogglePassword.Location = new Point(txtSignUpPassword.Width - btnTogglePassword.Width - 3, 2);
                btnTogglePassword.Height = Math.Max(1, txtSignUpPassword.Height - 4);
            }
        }

        private void txtUsername_Resize(object? sender, EventArgs e) => PositionBoxIndicator();
        private void txtContactNo_Resize(object? sender, EventArgs e) => PositionContactBoxIndicator();
        private void txtSignUpEmailAddress_Resize(object? sender, EventArgs e) => PositionEmailBoxIndicator();
        private void txtSignUpPassword_Resize(object? sender, EventArgs e)
        {
            PositionPasswordToggle();
            PositionPasswordBoxIndicator();
        }

        private void RoundPanel(Panel panel, int radius)
        {
            using GraphicsPath path = new GraphicsPath();
            int diameter = Math.Max(2, radius * 2);

            path.AddArc(0, 0, diameter, diameter, 180, 90);
            path.AddArc(panel.Width - diameter, 0, diameter, diameter, 270, 90);
            path.AddArc(panel.Width - diameter, panel.Height - diameter, diameter, diameter, 0, 90);
            path.AddArc(0, panel.Height - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            panel.Region?.Dispose();
            panel.Region = new Region(path);
        }

        private void RoundButton(Button button, int radius)
        {
            using GraphicsPath path = new GraphicsPath();
            int diameter = Math.Min(Math.Max(2, radius * 2), Math.Max(2, button.Height));

            path.AddArc(0, 0, diameter, diameter, 180, 90);
            path.AddArc(button.Width - diameter, 0, diameter, diameter, 270, 90);
            path.AddArc(button.Width - diameter, button.Height - diameter, diameter, diameter, 0, 90);
            path.AddArc(0, button.Height - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            button.Region?.Dispose();
            button.Region = new Region(path);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
        }

        private void btnLogIninSignUp_Click(object? sender, EventArgs e)
        {
            Form1 logInForm = new Form1();
            logInForm.Show();
            this.Hide();
        }

        private void lblAlreadyHaveAnAccount_Click(object? sender, EventArgs e) { }

        private void btnTogglePassword_Click(object? sender, EventArgs e)
        {
            _isPasswordVisible = !_isPasswordVisible;

            if (_isPasswordVisible)
            {
                txtSignUpPassword.PasswordChar = '\0';
                btnTogglePassword.Text = "🔒";
            }
            else
            {
                txtSignUpPassword.PasswordChar = '•';
                btnTogglePassword.Text = "👁";
            }

            txtSignUpPassword.SelectionStart = txtSignUpPassword.Text.Length;
        }

        private void ShowWelcomeDialog(string username)
        {
            using Form welcomeDialog = new Form
            {
                Text = "Welcome to Valora",
                Size = new Size(360, 175),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Label lblWelcome = new Label
            {
                Text = $"Welcome to Valora, {username}!",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 75
            };

            Button btnExplore = new Button
            {
                Text = "Explore Valora",
                Size = new Size(140, 35),
                Location = new Point((welcomeDialog.ClientSize.Width - 140) / 2, 85),
                DialogResult = DialogResult.OK,
                BackColor = Color.DarkGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            welcomeDialog.Controls.Add(lblWelcome);
            welcomeDialog.Controls.Add(btnExplore);
            welcomeDialog.AcceptButton = btnExplore;
            welcomeDialog.ShowDialog(this);
        }

        private void btnSignUp_Click(object? sender, EventArgs e)
        {
            if (!btnSignUp.Enabled)
            {
                return;
            }

            string username = txtUsername.Text.Trim();
            string password = txtSignUpPassword.Text.Trim();
            string contactNo = txtContactNo.Text.Trim();
            string email = txtSignUpEmailAddress.Text.Trim();

            DialogResult confirmResult = MessageBox.Show(
                "Are you sure you want to create this account?",
                "Confirm Account Creation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmResult != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _repository.RegisterActiveUser(username, password, contactNo, email);
                ShowWelcomeDialog(username);

                Form3 landingPageForm = new Form3();
                landingPageForm.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void picShowPassword3_Click(object? sender, EventArgs e)
        {
            _isPasswordVisible = !_isPasswordVisible;

            if (_isPasswordVisible)
            {
                txtSignUpPassword.PasswordChar = '\0';
                picShowPassword3.Image = Properties.Resources.eye_open1;
            }
            else
            {
                txtSignUpPassword.PasswordChar = '•';
                picShowPassword3.Image = Properties.Resources.eye_hidden1;
            }
        }

        private void picShowPassword2_Click(object? sender, EventArgs e)
        {
            _isConfirmPasswordVisible = !_isConfirmPasswordVisible;

            if (_isConfirmPasswordVisible)
            {
                txtConfirmPassword.PasswordChar = '\0';
                picShowPassword2.Image = Properties.Resources.eye_open1;
            }
            else
            {
                txtConfirmPassword.PasswordChar = '•';
                picShowPassword2.Image = Properties.Resources.eye_hidden1;
            }
        }
    }
}