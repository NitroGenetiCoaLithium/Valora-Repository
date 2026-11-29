namespace Object_Oriented_Programming
{
    partial class Setting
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Setting));
            pctSearchIcon = new PictureBox();
            txtSearchBar = new TextBox();
            lblLandPageValora = new Label();
            pctLogo = new PictureBox();
            pctHomeIcon = new PictureBox();
            lblSettings = new Label();
            lblSettingsMessage = new Label();
            pnlAccountSetting = new Panel();
            txtEmailAddress = new TextBox();
            lblEmailAddress = new Label();
            txtName = new TextBox();
            lblName = new Label();
            btnEditProfile = new Button();
            lblAccountSettings = new Label();
            pnlSecurityHelpAndAbout = new Panel();
            lbl100 = new Label();
            lblAppVersion = new Label();
            rdoLightMode = new RadioButton();
            rdoDarkMode = new RadioButton();
            lblMessageAppearance = new Label();
            lblLines = new Label();
            lblAppearance = new Label();
            lblAbout = new Label();
            btnLogOut = new Button();
            ((System.ComponentModel.ISupportInitialize)pctSearchIcon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pctLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pctHomeIcon).BeginInit();
            pnlAccountSetting.SuspendLayout();
            pnlSecurityHelpAndAbout.SuspendLayout();
            SuspendLayout();
            // 
            // pctSearchIcon
            // 
            pctSearchIcon.BackColor = Color.Transparent;
            pctSearchIcon.Image = Properties.Resources.pngtree_illustration_of_a_simple_magnifying_glass_icon_research_tool_magnifying_vector_png_image_12700281;
            pctSearchIcon.Location = new Point(892, 37);
            pctSearchIcon.Name = "pctSearchIcon";
            pctSearchIcon.Size = new Size(24, 23);
            pctSearchIcon.SizeMode = PictureBoxSizeMode.StretchImage;
            pctSearchIcon.TabIndex = 25;
            pctSearchIcon.TabStop = false;
            // 
            // txtSearchBar
            // 
            txtSearchBar.Location = new Point(918, 37);
            txtSearchBar.Name = "txtSearchBar";
            txtSearchBar.Size = new Size(108, 23);
            txtSearchBar.TabIndex = 24;
            // 
            // lblLandPageValora
            // 
            lblLandPageValora.AutoSize = true;
            lblLandPageValora.Font = new Font("Georgia", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLandPageValora.Location = new Point(54, 31);
            lblLandPageValora.Name = "lblLandPageValora";
            lblLandPageValora.Size = new Size(74, 25);
            lblLandPageValora.TabIndex = 23;
            lblLandPageValora.Text = "Valora";
            // 
            // pctLogo
            // 
            pctLogo.BackColor = Color.Transparent;
            pctLogo.Image = (Image)resources.GetObject("pctLogo.Image");
            pctLogo.Location = new Point(13, 18);
            pctLogo.Name = "pctLogo";
            pctLogo.Size = new Size(53, 47);
            pctLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            pctLogo.TabIndex = 26;
            pctLogo.TabStop = false;
            // 
            // pctHomeIcon
            // 
            pctHomeIcon.BackColor = Color.Transparent;
            pctHomeIcon.Image = (Image)resources.GetObject("pctHomeIcon.Image");
            pctHomeIcon.Location = new Point(1032, 27);
            pctHomeIcon.Name = "pctHomeIcon";
            pctHomeIcon.Size = new Size(46, 40);
            pctHomeIcon.SizeMode = PictureBoxSizeMode.StretchImage;
            pctHomeIcon.TabIndex = 27;
            pctHomeIcon.TabStop = false;
            pctHomeIcon.Click += pctHomeIcon_Click;
            // 
            // lblSettings
            // 
            lblSettings.AutoSize = true;
            lblSettings.Font = new Font("Georgia", 30F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSettings.ForeColor = Color.DarkGreen;
            lblSettings.Location = new Point(54, 95);
            lblSettings.Name = "lblSettings";
            lblSettings.Size = new Size(162, 46);
            lblSettings.TabIndex = 28;
            lblSettings.Text = "Settings";
            // 
            // lblSettingsMessage
            // 
            lblSettingsMessage.AutoSize = true;
            lblSettingsMessage.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSettingsMessage.Location = new Point(54, 141);
            lblSettingsMessage.Name = "lblSettingsMessage";
            lblSettingsMessage.Size = new Size(237, 17);
            lblSettingsMessage.TabIndex = 29;
            lblSettingsMessage.Text = "Manage your account and preferences.";
            // 
            // pnlAccountSetting
            // 
            pnlAccountSetting.BackColor = Color.White;
            pnlAccountSetting.Controls.Add(txtEmailAddress);
            pnlAccountSetting.Controls.Add(lblEmailAddress);
            pnlAccountSetting.Controls.Add(txtName);
            pnlAccountSetting.Controls.Add(lblName);
            pnlAccountSetting.Controls.Add(btnEditProfile);
            pnlAccountSetting.Controls.Add(lblAccountSettings);
            pnlAccountSetting.Location = new Point(54, 173);
            pnlAccountSetting.Name = "pnlAccountSetting";
            pnlAccountSetting.Size = new Size(488, 241);
            pnlAccountSetting.TabIndex = 30;
            // 
            // txtEmailAddress
            // 
            txtEmailAddress.Location = new Point(39, 131);
            txtEmailAddress.Name = "txtEmailAddress";
            txtEmailAddress.Size = new Size(417, 23);
            txtEmailAddress.TabIndex = 5;
            // 
            // lblEmailAddress
            // 
            lblEmailAddress.AutoSize = true;
            lblEmailAddress.Location = new Point(39, 113);
            lblEmailAddress.Name = "lblEmailAddress";
            lblEmailAddress.Size = new Size(81, 15);
            lblEmailAddress.TabIndex = 4;
            lblEmailAddress.Text = "Email Address";
            // 
            // txtName
            // 
            txtName.Location = new Point(35, 74);
            txtName.Name = "txtName";
            txtName.Size = new Size(417, 23);
            txtName.TabIndex = 3;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblName.Location = new Point(35, 54);
            lblName.Name = "lblName";
            lblName.Size = new Size(43, 17);
            lblName.TabIndex = 2;
            lblName.Text = "Name";
            // 
            // btnEditProfile
            // 
            btnEditProfile.BackColor = Color.DarkGreen;
            btnEditProfile.FlatStyle = FlatStyle.Flat;
            btnEditProfile.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditProfile.ForeColor = Color.White;
            btnEditProfile.Location = new Point(35, 182);
            btnEditProfile.Name = "btnEditProfile";
            btnEditProfile.Size = new Size(417, 33);
            btnEditProfile.TabIndex = 1;
            btnEditProfile.Text = "Edit Profile";
            btnEditProfile.UseVisualStyleBackColor = false;
            btnEditProfile.Click += btnEditProfile_Click;
            // 
            // lblAccountSettings
            // 
            lblAccountSettings.AutoSize = true;
            lblAccountSettings.Font = new Font("Georgia", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAccountSettings.Location = new Point(19, 18);
            lblAccountSettings.Name = "lblAccountSettings";
            lblAccountSettings.Size = new Size(167, 25);
            lblAccountSettings.TabIndex = 0;
            lblAccountSettings.Text = "Account Settings";
            // 
            // pnlSecurityHelpAndAbout
            // 
            pnlSecurityHelpAndAbout.BackColor = Color.White;
            pnlSecurityHelpAndAbout.Controls.Add(lbl100);
            pnlSecurityHelpAndAbout.Controls.Add(lblAppVersion);
            pnlSecurityHelpAndAbout.Controls.Add(rdoLightMode);
            pnlSecurityHelpAndAbout.Controls.Add(rdoDarkMode);
            pnlSecurityHelpAndAbout.Controls.Add(lblMessageAppearance);
            pnlSecurityHelpAndAbout.Controls.Add(lblLines);
            pnlSecurityHelpAndAbout.Controls.Add(lblAppearance);
            pnlSecurityHelpAndAbout.Controls.Add(lblAbout);
            pnlSecurityHelpAndAbout.Location = new Point(566, 173);
            pnlSecurityHelpAndAbout.Name = "pnlSecurityHelpAndAbout";
            pnlSecurityHelpAndAbout.Size = new Size(488, 241);
            pnlSecurityHelpAndAbout.TabIndex = 31;
            // 
            // lbl100
            // 
            lbl100.AutoSize = true;
            lbl100.ForeColor = SystemColors.ControlDarkDark;
            lbl100.Location = new Point(422, 200);
            lbl100.Name = "lbl100";
            lbl100.Size = new Size(31, 15);
            lbl100.TabIndex = 40;
            lbl100.Text = "1.0.0";
            // 
            // lblAppVersion
            // 
            lblAppVersion.AutoSize = true;
            lblAppVersion.ForeColor = SystemColors.ControlDarkDark;
            lblAppVersion.Location = new Point(18, 200);
            lblAppVersion.Name = "lblAppVersion";
            lblAppVersion.Size = new Size(70, 15);
            lblAppVersion.TabIndex = 39;
            lblAppVersion.Text = "App Version";
            // 
            // rdoLightMode
            // 
            rdoLightMode.AutoSize = true;
            rdoLightMode.Location = new Point(18, 113);
            rdoLightMode.Name = "rdoLightMode";
            rdoLightMode.Size = new Size(86, 19);
            rdoLightMode.TabIndex = 38;
            rdoLightMode.TabStop = true;
            rdoLightMode.Text = "Light Mode";
            rdoLightMode.UseVisualStyleBackColor = true;
            // 
            // rdoDarkMode
            // 
            rdoDarkMode.AutoSize = true;
            rdoDarkMode.Location = new Point(18, 88);
            rdoDarkMode.Name = "rdoDarkMode";
            rdoDarkMode.Size = new Size(83, 19);
            rdoDarkMode.TabIndex = 37;
            rdoDarkMode.TabStop = true;
            rdoDarkMode.Text = "Dark Mode";
            rdoDarkMode.UseVisualStyleBackColor = true;
            // 
            // lblMessageAppearance
            // 
            lblMessageAppearance.AutoSize = true;
            lblMessageAppearance.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMessageAppearance.Location = new Point(18, 54);
            lblMessageAppearance.Name = "lblMessageAppearance";
            lblMessageAppearance.Size = new Size(223, 17);
            lblMessageAppearance.TabIndex = 33;
            lblMessageAppearance.Text = "Do you prefer a dark or light theme?";
            // 
            // lblLines
            // 
            lblLines.AutoSize = true;
            lblLines.Location = new Point(0, 135);
            lblLines.Name = "lblLines";
            lblLines.Size = new Size(492, 15);
            lblLines.TabIndex = 36;
            lblLines.Text = "_________________________________________________________________________________________________";
            // 
            // lblAppearance
            // 
            lblAppearance.AutoSize = true;
            lblAppearance.Font = new Font("Georgia", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAppearance.Location = new Point(18, 18);
            lblAppearance.Name = "lblAppearance";
            lblAppearance.Size = new Size(123, 25);
            lblAppearance.TabIndex = 1;
            lblAppearance.Text = "Appearance";
            // 
            // lblAbout
            // 
            lblAbout.AutoSize = true;
            lblAbout.Font = new Font("Georgia", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAbout.Location = new Point(18, 161);
            lblAbout.Name = "lblAbout";
            lblAbout.Size = new Size(68, 25);
            lblAbout.TabIndex = 0;
            lblAbout.Text = "About";
            // 
            // btnLogOut
            // 
            btnLogOut.BackColor = Color.DarkGreen;
            btnLogOut.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogOut.ForeColor = Color.White;
            btnLogOut.Location = new Point(54, 461);
            btnLogOut.Name = "btnLogOut";
            btnLogOut.Size = new Size(1000, 51);
            btnLogOut.TabIndex = 32;
            btnLogOut.Text = "Log Out";
            btnLogOut.UseVisualStyleBackColor = false;
            // 
            // Setting
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1111, 637);
            Controls.Add(btnLogOut);
            Controls.Add(pnlSecurityHelpAndAbout);
            Controls.Add(pnlAccountSetting);
            Controls.Add(lblSettingsMessage);
            Controls.Add(lblSettings);
            Controls.Add(pctHomeIcon);
            Controls.Add(pctSearchIcon);
            Controls.Add(txtSearchBar);
            Controls.Add(lblLandPageValora);
            Controls.Add(pctLogo);
            Name = "Setting";
            Text = "Setting";
            ((System.ComponentModel.ISupportInitialize)pctSearchIcon).EndInit();
            ((System.ComponentModel.ISupportInitialize)pctLogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)pctHomeIcon).EndInit();
            pnlAccountSetting.ResumeLayout(false);
            pnlAccountSetting.PerformLayout();
            pnlSecurityHelpAndAbout.ResumeLayout(false);
            pnlSecurityHelpAndAbout.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pctSearchIcon;
        private TextBox txtSearchBar;
        private Label lblLandPageValora;
        private PictureBox pctLogo;
        private PictureBox pctHomeIcon;
        private Label lblSettings;
        private Label lblSettingsMessage;
        private Panel pnlAccountSetting;
        private Panel pnlSecurityHelpAndAbout;
        private Button btnLogOut;
        private Label lblAccountSettings;
        private Label lblAbout;
        private Label lblAppearance;
        private Label lblLines;
        private RadioButton rdoLightMode;
        private RadioButton rdoDarkMode;
        private Label lblMessageAppearance;
        private Button btnEditProfile;
        private TextBox txtEmailAddress;
        private Label lblEmailAddress;
        private TextBox txtName;
        private Label lblName;
        private Label lbl100;
        private Label lblAppVersion;
    }
}