using System.Drawing;
using System.Windows.Forms;

namespace Object_Oriented_Programming
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            pctSignUp = new PictureBox();
            pnlSignUp = new Panel();
            picShowPassword2 = new PictureBox();
            picShowPassword3 = new PictureBox();
            chkTerms = new CheckBox();
            txtContactNo = new TextBox();
            lblContactNo = new Label();
            txtConfirmPassword = new TextBox();
            lblConfirmPassword = new Label();
            txtUsername = new TextBox();
            lblUsername = new Label();
            lblMessageSignUp = new Label();
            lblCreateYourAccount = new Label();
            btnLogIninSignUp = new Button();
            lblAlreadyHaveAnAccount = new Label();
            btnSignUp = new Button();
            txtSignUpPassword = new TextBox();
            lblSignUpPassword = new Label();
            txtSignUpEmailAddress = new TextBox();
            lblSignUpEmailAddress = new Label();
            lblSignUpValora = new Label();
            pctLogo = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pctSignUp).BeginInit();
            pnlSignUp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picShowPassword2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picShowPassword3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pctLogo).BeginInit();
            SuspendLayout();
            // 
            // pctSignUp
            // 
            pctSignUp.Image = Properties.Resources._5e6a7038_1ced_49a1_889f_c579b889d961_removebg_preview;
            pctSignUp.Location = new Point(55, 32);
            pctSignUp.Name = "pctSignUp";
            pctSignUp.Size = new Size(478, 643);
            pctSignUp.SizeMode = PictureBoxSizeMode.StretchImage;
            pctSignUp.TabIndex = 1;
            pctSignUp.TabStop = false;
            // 
            // pnlSignUp
            // 
            pnlSignUp.BackColor = Color.White;
            pnlSignUp.Controls.Add(picShowPassword2);
            pnlSignUp.Controls.Add(picShowPassword3);
            pnlSignUp.Controls.Add(chkTerms);
            pnlSignUp.Controls.Add(txtContactNo);
            pnlSignUp.Controls.Add(lblContactNo);
            pnlSignUp.Controls.Add(txtConfirmPassword);
            pnlSignUp.Controls.Add(lblConfirmPassword);
            pnlSignUp.Controls.Add(txtUsername);
            pnlSignUp.Controls.Add(lblUsername);
            pnlSignUp.Controls.Add(lblMessageSignUp);
            pnlSignUp.Controls.Add(lblCreateYourAccount);
            pnlSignUp.Controls.Add(btnLogIninSignUp);
            pnlSignUp.Controls.Add(lblAlreadyHaveAnAccount);
            pnlSignUp.Controls.Add(btnSignUp);
            pnlSignUp.Controls.Add(txtSignUpPassword);
            pnlSignUp.Controls.Add(lblSignUpPassword);
            pnlSignUp.Controls.Add(txtSignUpEmailAddress);
            pnlSignUp.Controls.Add(lblSignUpEmailAddress);
            pnlSignUp.Controls.Add(lblSignUpValora);
            pnlSignUp.Controls.Add(pctLogo);
            pnlSignUp.Location = new Point(662, 29);
            pnlSignUp.Name = "pnlSignUp";
            pnlSignUp.Size = new Size(341, 571);
            pnlSignUp.TabIndex = 2;
            // 
            // picShowPassword2
            // 
            picShowPassword2.BackColor = Color.Transparent;
            picShowPassword2.Image = Properties.Resources.eye_open1;
            picShowPassword2.Location = new Point(280, 401);
            picShowPassword2.Name = "picShowPassword2";
            picShowPassword2.Size = new Size(24, 20);
            picShowPassword2.SizeMode = PictureBoxSizeMode.Zoom;
            picShowPassword2.TabIndex = 25;
            picShowPassword2.TabStop = false;
            picShowPassword2.Click += picShowPassword2_Click;
            // 
            // picShowPassword3
            // 
            picShowPassword3.BackColor = Color.Transparent;
            picShowPassword3.Image = Properties.Resources.eye_open1;
            picShowPassword3.Location = new Point(280, 347);
            picShowPassword3.Name = "picShowPassword3";
            picShowPassword3.Size = new Size(24, 20);
            picShowPassword3.SizeMode = PictureBoxSizeMode.Zoom;
            picShowPassword3.TabIndex = 24;
            picShowPassword3.TabStop = false;
            picShowPassword3.Click += picShowPassword3_Click;
            // 
            // chkTerms
            // 
            chkTerms.AutoSize = true;
            chkTerms.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkTerms.Location = new Point(30, 439);
            chkTerms.Name = "chkTerms";
            chkTerms.Size = new Size(273, 17);
            chkTerms.TabIndex = 23;
            chkTerms.Text = "I agree to the Terms of Service and Privacy Policy.";
            chkTerms.UseVisualStyleBackColor = true;
            // 
            // txtContactNo
            // 
            txtContactNo.Location = new Point(30, 227);
            txtContactNo.Name = "txtContactNo";
            txtContactNo.Size = new Size(278, 23);
            txtContactNo.TabIndex = 22;
            // 
            // lblContactNo
            // 
            lblContactNo.AutoSize = true;
            lblContactNo.Location = new Point(30, 209);
            lblContactNo.Name = "lblContactNo";
            lblContactNo.Size = new Size(96, 15);
            lblContactNo.TabIndex = 21;
            lblContactNo.Text = "Contact Number";
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Location = new Point(30, 400);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.Size = new Size(278, 23);
            txtConfirmPassword.TabIndex = 20;
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Location = new Point(30, 382);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(104, 15);
            lblConfirmPassword.TabIndex = 19;
            lblConfirmPassword.Text = "Confirm Password";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(30, 167);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(278, 23);
            txtUsername.TabIndex = 18;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(30, 149);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(60, 15);
            lblUsername.TabIndex = 17;
            lblUsername.Text = "Username";
            // 
            // lblMessageSignUp
            // 
            lblMessageSignUp.AutoSize = true;
            lblMessageSignUp.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMessageSignUp.Location = new Point(43, 113);
            lblMessageSignUp.Name = "lblMessageSignUp";
            lblMessageSignUp.Size = new Size(256, 17);
            lblMessageSignUp.TabIndex = 16;
            lblMessageSignUp.Text = "Join us and find your next home with ease.";
            // 
            // lblCreateYourAccount
            // 
            lblCreateYourAccount.AutoSize = true;
            lblCreateYourAccount.Font = new Font("Georgia", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCreateYourAccount.Location = new Point(30, 79);
            lblCreateYourAccount.Name = "lblCreateYourAccount";
            lblCreateYourAccount.Size = new Size(281, 34);
            lblCreateYourAccount.TabIndex = 15;
            lblCreateYourAccount.Text = "Create Your Account";
            // 
            // btnLogIninSignUp
            // 
            btnLogIninSignUp.ForeColor = Color.DarkGreen;
            btnLogIninSignUp.Location = new Point(203, 530);
            btnLogIninSignUp.Name = "btnLogIninSignUp";
            btnLogIninSignUp.Size = new Size(75, 23);
            btnLogIninSignUp.TabIndex = 10;
            btnLogIninSignUp.Text = "Log In";
            btnLogIninSignUp.UseVisualStyleBackColor = true;
            btnLogIninSignUp.Click += btnLogIninSignUp_Click;
            // 
            // lblAlreadyHaveAnAccount
            // 
            lblAlreadyHaveAnAccount.AutoSize = true;
            lblAlreadyHaveAnAccount.Location = new Point(59, 534);
            lblAlreadyHaveAnAccount.Name = "lblAlreadyHaveAnAccount";
            lblAlreadyHaveAnAccount.Size = new Size(142, 15);
            lblAlreadyHaveAnAccount.TabIndex = 9;
            lblAlreadyHaveAnAccount.Text = "Already have an account?";
            // 
            // btnSignUp
            // 
            btnSignUp.BackColor = Color.DarkGreen;
            btnSignUp.FlatStyle = FlatStyle.Popup;
            btnSignUp.ForeColor = Color.White;
            btnSignUp.Location = new Point(30, 475);
            btnSignUp.Name = "btnSignUp";
            btnSignUp.Size = new Size(278, 33);
            btnSignUp.TabIndex = 8;
            btnSignUp.Text = "Sign Up";
            btnSignUp.UseVisualStyleBackColor = false;
            btnSignUp.Click += btnSignUp_Click;
            // 
            // txtSignUpPassword
            // 
            txtSignUpPassword.Location = new Point(30, 346);
            txtSignUpPassword.Name = "txtSignUpPassword";
            txtSignUpPassword.Size = new Size(278, 23);
            txtSignUpPassword.TabIndex = 6;
            // 
            // lblSignUpPassword
            // 
            lblSignUpPassword.AutoSize = true;
            lblSignUpPassword.Location = new Point(30, 328);
            lblSignUpPassword.Name = "lblSignUpPassword";
            lblSignUpPassword.Size = new Size(57, 15);
            lblSignUpPassword.TabIndex = 5;
            lblSignUpPassword.Text = "Password";
            // 
            // txtSignUpEmailAddress
            // 
            txtSignUpEmailAddress.Location = new Point(30, 289);
            txtSignUpEmailAddress.Name = "txtSignUpEmailAddress";
            txtSignUpEmailAddress.Size = new Size(278, 23);
            txtSignUpEmailAddress.TabIndex = 4;
            // 
            // lblSignUpEmailAddress
            // 
            lblSignUpEmailAddress.AutoSize = true;
            lblSignUpEmailAddress.Location = new Point(30, 271);
            lblSignUpEmailAddress.Name = "lblSignUpEmailAddress";
            lblSignUpEmailAddress.Size = new Size(81, 15);
            lblSignUpEmailAddress.TabIndex = 3;
            lblSignUpEmailAddress.Text = "Email Address";
            // 
            // lblSignUpValora
            // 
            lblSignUpValora.AutoSize = true;
            lblSignUpValora.Font = new Font("Georgia", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSignUpValora.Location = new Point(136, 52);
            lblSignUpValora.Name = "lblSignUpValora";
            lblSignUpValora.Size = new Size(74, 25);
            lblSignUpValora.TabIndex = 0;
            lblSignUpValora.Text = "Valora";
            // 
            // pctLogo
            // 
            pctLogo.Image = (Image)resources.GetObject("pctLogo.Image");
            pctLogo.Location = new Point(145, 12);
            pctLogo.Name = "pctLogo";
            pctLogo.Size = new Size(53, 47);
            pctLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            pctLogo.TabIndex = 23;
            pctLogo.TabStop = false;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1111, 637);
            Controls.Add(pnlSignUp);
            Controls.Add(pctSignUp);
            Name = "Form2";
            Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)pctSignUp).EndInit();
            pnlSignUp.ResumeLayout(false);
            pnlSignUp.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picShowPassword2).EndInit();
            ((System.ComponentModel.ISupportInitialize)picShowPassword3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pctLogo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pctSignUp;
        private Panel pnlSignUp;
        private Button btnLogIninSignUp;
        private Label lblAlreadyHaveAnAccount;
        private Button btnSignUp;
        private TextBox txtSignUpPassword;
        private Label lblSignUpPassword;
        private TextBox txtSignUpEmailAddress;
        private Label lblSignUpEmailAddress;
        private Label lblSignUpValora;
        private Label lblCreateYourAccount;
        private Label lblMessageSignUp;
        private CheckBox chkTerms;
        private TextBox txtContactNo;
        private Label lblContactNo;
        private TextBox txtConfirmPassword;
        private Label lblConfirmPassword;
        private TextBox txtUsername;
        private Label lblUsername;
        private PictureBox pctLogo;
        private PictureBox picShowPassword2;
        private PictureBox picShowPassword3;
    }
}