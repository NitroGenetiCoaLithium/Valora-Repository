namespace Object_Oriented_Programming
{
    partial class History_Page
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(History_Page));
            pnlSavedApartments = new Panel();
            lblTransactionRecords = new Label();
            lblMessageHistory = new Label();
            pctBackIcon = new PictureBox();
            lblBacktoHome = new Label();
            pctSettingsIcon = new PictureBox();
            lblGreenHistory = new Label();
            lblRentalHistory = new Label();
            lblLandPageValora = new Label();
            pctLogo = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pctBackIcon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pctSettingsIcon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pctLogo).BeginInit();
            SuspendLayout();
            // 
            // pnlSavedApartments
            // 
            pnlSavedApartments.Location = new Point(43, 240);
            pnlSavedApartments.Name = "pnlSavedApartments";
            pnlSavedApartments.Size = new Size(1038, 440);
            pnlSavedApartments.TabIndex = 48;
            // 
            // lblTransactionRecords
            // 
            lblTransactionRecords.AutoSize = true;
            lblTransactionRecords.Font = new Font("Georgia", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTransactionRecords.Location = new Point(50, 214);
            lblTransactionRecords.Name = "lblTransactionRecords";
            lblTransactionRecords.Size = new Size(185, 23);
            lblTransactionRecords.TabIndex = 47;
            lblTransactionRecords.Text = "Transaction Records";
            // 
            // lblMessageHistory
            // 
            lblMessageHistory.AutoSize = true;
            lblMessageHistory.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMessageHistory.Location = new Point(50, 166);
            lblMessageHistory.Name = "lblMessageHistory";
            lblMessageHistory.Size = new Size(383, 17);
            lblMessageHistory.TabIndex = 46;
            lblMessageHistory.Text = "Keep track of your previous and current apartment reservations.";
            // 
            // pctBackIcon
            // 
            pctBackIcon.Image = Properties.Resources._63d9a0f0ca26a6a3da699c91132aa03d_removebg_preview;
            pctBackIcon.Location = new Point(43, 95);
            pctBackIcon.Name = "pctBackIcon";
            pctBackIcon.Size = new Size(23, 20);
            pctBackIcon.SizeMode = PictureBoxSizeMode.StretchImage;
            pctBackIcon.TabIndex = 45;
            pctBackIcon.TabStop = false;
            pctBackIcon.Click += pctBackIcon_Click;
            // 
            // lblBacktoHome
            // 
            lblBacktoHome.AutoSize = true;
            lblBacktoHome.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBacktoHome.Location = new Point(64, 95);
            lblBacktoHome.Name = "lblBacktoHome";
            lblBacktoHome.Size = new Size(103, 20);
            lblBacktoHome.TabIndex = 44;
            lblBacktoHome.Text = "Back to Home";
            // 
            // pctSettingsIcon
            // 
            pctSettingsIcon.Image = (Image)resources.GetObject("pctSettingsIcon.Image");
            pctSettingsIcon.Location = new Point(1032, 22);
            pctSettingsIcon.Name = "pctSettingsIcon";
            pctSettingsIcon.Size = new Size(40, 40);
            pctSettingsIcon.SizeMode = PictureBoxSizeMode.StretchImage;
            pctSettingsIcon.TabIndex = 43;
            pctSettingsIcon.TabStop = false;
            pctSettingsIcon.Click += pctSettingsIcon_Click;
            // 
            // lblGreenHistory
            // 
            lblGreenHistory.AutoSize = true;
            lblGreenHistory.Font = new Font("Georgia", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblGreenHistory.ForeColor = Color.DarkGreen;
            lblGreenHistory.Location = new Point(144, 128);
            lblGreenHistory.Name = "lblGreenHistory";
            lblGreenHistory.Size = new Size(123, 38);
            lblGreenHistory.TabIndex = 41;
            lblGreenHistory.Text = "History";
            // 
            // lblRentalHistory
            // 
            lblRentalHistory.AutoSize = true;
            lblRentalHistory.Font = new Font("Georgia", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRentalHistory.Location = new Point(43, 128);
            lblRentalHistory.Name = "lblRentalHistory";
            lblRentalHistory.Size = new Size(223, 38);
            lblRentalHistory.TabIndex = 40;
            lblRentalHistory.Text = "Rental History";
            // 
            // lblLandPageValora
            // 
            lblLandPageValora.AutoSize = true;
            lblLandPageValora.Font = new Font("Georgia", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLandPageValora.Location = new Point(54, 26);
            lblLandPageValora.Name = "lblLandPageValora";
            lblLandPageValora.Size = new Size(74, 25);
            lblLandPageValora.TabIndex = 39;
            lblLandPageValora.Text = "Valora";
            // 
            // pctLogo
            // 
            pctLogo.Image = (Image)resources.GetObject("pctLogo.Image");
            pctLogo.Location = new Point(13, 13);
            pctLogo.Name = "pctLogo";
            pctLogo.Size = new Size(53, 47);
            pctLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            pctLogo.TabIndex = 42;
            pctLogo.TabStop = false;
            // 
            // History_Page
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(1111, 637);
            Controls.Add(pnlSavedApartments);
            Controls.Add(lblTransactionRecords);
            Controls.Add(lblMessageHistory);
            Controls.Add(pctBackIcon);
            Controls.Add(lblBacktoHome);
            Controls.Add(pctSettingsIcon);
            Controls.Add(lblGreenHistory);
            Controls.Add(lblRentalHistory);
            Controls.Add(lblLandPageValora);
            Controls.Add(pctLogo);
            FormScreenCaptureMode = ScreenCaptureMode.HideWindow;
            Name = "History_Page";
            Text = "History_Page";
            ((System.ComponentModel.ISupportInitialize)pctBackIcon).EndInit();
            ((System.ComponentModel.ISupportInitialize)pctSettingsIcon).EndInit();
            ((System.ComponentModel.ISupportInitialize)pctLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSavedApartments;
        private Label lblTransactionRecords;
        private Label lblMessageHistory;
        private PictureBox pctBackIcon;
        private Label lblBacktoHome;
        private PictureBox pctSettingsIcon;
        private Label lblGreenHistory;
        private Label lblRentalHistory;
        private Label lblLandPageValora;
        private PictureBox pctLogo;
    }
}