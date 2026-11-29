using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Object_Oriented_Programming
{
    public partial class Form1 : Form
    {
        private readonly BaseValidator _validator;
        private bool _isPasswordVisible;

        public Form1()
        {
            InitializeComponent();

            _validator = new LoginPageValidation(DatabaseInitializer.AppDbConnectionString, maxAttempts: 10);

            RoundPanel(pnlLogIn, 20);
            RoundButton(btnLogIn, 10);

            txtLogInPassword.PasswordChar = '•';

            if (picShowHidePassword != null)
            {
                picShowHidePassword.Image = Properties.Resources.eye_hidden1;
            }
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

        private void btnSignUpInLogIn_Click(object? sender, EventArgs e)
        {
            Form2 signUpForm = new Form2();
            signUpForm.Show();
            this.Hide();
        }

        private void picShowHidePassword_Click(object? sender, EventArgs e)
        {
            _isPasswordVisible = !_isPasswordVisible;

            if (_isPasswordVisible)
            {
                txtLogInPassword.PasswordChar = '\0';
                picShowHidePassword.Image = Properties.Resources.eye_open1;
            }
            else
            {
                txtLogInPassword.PasswordChar = '•';
                picShowHidePassword.Image = Properties.Resources.eye_hidden1;
            }
        }

        private void btnLogIn_Click(object? sender, EventArgs e)
        {
            if (_validator is LoginPageValidation loginValidator)
            {
                if (!btnLogIn.Enabled || loginValidator.IsLockedOut)
                {
                    btnLogIn.Enabled = false;
                    MessageBox.Show(
                        "Access Denied. Maximum attempts reached. Please restart the application.",
                        "Locked Out",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                string username = txtEmailAddress.Text.Trim();
                string password = txtLogInPassword.Text.Trim();

                LoginValidationResult result = loginValidator.Authenticate(username, password);

                if (result.IsSuccess)
                {
                    DatabaseInitializer.SetActiveUserByLogin(username);
                    new RecordHistoryRepository().SyncActiveStatusWithLogInfos();

                    Form3 landingPageForm = new Form3();
                    landingPageForm.Show();
                    this.Hide();
                    return;
                }

                if (result.IsLockedOut)
                {
                    btnLogIn.Enabled = false;
                    btnLogIn.BackColor = Color.Red;
                    btnLogIn.ForeColor = Color.White;
                }

                MessageBoxIcon icon = result.Title == "Validation Error"
                    ? MessageBoxIcon.Warning
                    : MessageBoxIcon.Error;

                MessageBox.Show(result.Message, result.Title, MessageBoxButtons.OK, icon);
            }
        }
    }
}