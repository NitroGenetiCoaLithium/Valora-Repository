namespace Object_Oriented_Programming
{
    partial class Saved_Appartment_page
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Saved_Appartment_page));
            pctSettingsIcon = new PictureBox();
            lblGreenProperties = new Label();
            lblSavedProperties = new Label();
            lblLandPageValora = new Label();
            pctLogo = new PictureBox();
            lblBacktoHome = new Label();
            pctBackIcon = new PictureBox();
            lblMessageSavedProperties = new Label();
            lblYourSavedApartments = new Label();
            pnlSavedApartments = new Panel();
            ((System.ComponentModel.ISupportInitialize)pctSettingsIcon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pctLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pctBackIcon).BeginInit();
            SuspendLayout();
            // 
            // pctSettingsIcon
            // 
            pctSettingsIcon.Image = (Image)resources.GetObject("pctSettingsIcon.Image");
            pctSettingsIcon.Location = new Point(1033, 27);
            pctSettingsIcon.Name = "pctSettingsIcon";
            pctSettingsIcon.Size = new Size(40, 40);
            pctSettingsIcon.SizeMode = PictureBoxSizeMode.StretchImage;
            pctSettingsIcon.TabIndex = 33;
            pctSettingsIcon.TabStop = false;
            // 
            // lblGreenProperties
            // 
            lblGreenProperties.AutoSize = true;
            lblGreenProperties.Font = new Font("Georgia", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblGreenProperties.ForeColor = Color.DarkGreen;
            lblGreenProperties.Location = new Point(134, 133);
            lblGreenProperties.Name = "lblGreenProperties";
            lblGreenProperties.Size = new Size(162, 38);
            lblGreenProperties.TabIndex = 29;
            lblGreenProperties.Text = "Properties";
            // 
            // lblSavedProperties
            // 
            lblSavedProperties.AutoSize = true;
            lblSavedProperties.Font = new Font("Georgia", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSavedProperties.Location = new Point(44, 133);
            lblSavedProperties.Name = "lblSavedProperties";
            lblSavedProperties.Size = new Size(253, 38);
            lblSavedProperties.TabIndex = 28;
            lblSavedProperties.Text = "Saved Properties";
            // 
            // lblLandPageValora
            // 
            lblLandPageValora.AutoSize = true;
            lblLandPageValora.Font = new Font("Georgia", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLandPageValora.Location = new Point(55, 31);
            lblLandPageValora.Name = "lblLandPageValora";
            lblLandPageValora.Size = new Size(74, 25);
            lblLandPageValora.TabIndex = 27;
            lblLandPageValora.Text = "Valora";
            // 
            // pctLogo
            // 
            pctLogo.Image = (Image)resources.GetObject("pctLogo.Image");
            pctLogo.Location = new Point(14, 18);
            pctLogo.Name = "pctLogo";
            pctLogo.Size = new Size(53, 47);
            pctLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            pctLogo.TabIndex = 32;
            pctLogo.TabStop = false;
            // 
            // lblBacktoHome
            // 
            lblBacktoHome.AutoSize = true;
            lblBacktoHome.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBacktoHome.Location = new Point(65, 100);
            lblBacktoHome.Name = "lblBacktoHome";
            lblBacktoHome.Size = new Size(103, 20);
            lblBacktoHome.TabIndex = 34;
            lblBacktoHome.Text = "Back to Home";
            // 
            // pctBackIcon
            // 
            pctBackIcon.Image = Properties.Resources._63d9a0f0ca26a6a3da699c91132aa03d_removebg_preview;
            pctBackIcon.Location = new Point(44, 100);
            pctBackIcon.Name = "pctBackIcon";
            pctBackIcon.Size = new Size(23, 20);
            pctBackIcon.SizeMode = PictureBoxSizeMode.StretchImage;
            pctBackIcon.TabIndex = 35;
            pctBackIcon.TabStop = false;
            pctBackIcon.Click += pctBackIcon_Click;
            // 
            // lblMessageSavedProperties
            // 
            lblMessageSavedProperties.AutoSize = true;
            lblMessageSavedProperties.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMessageSavedProperties.Location = new Point(51, 171);
            lblMessageSavedProperties.Name = "lblMessageSavedProperties";
            lblMessageSavedProperties.Size = new Size(250, 17);
            lblMessageSavedProperties.TabIndex = 36;
            lblMessageSavedProperties.Text = "Your favorite apartments, all in one place.";
            // 
            // lblYourSavedApartments
            // 
            lblYourSavedApartments.AutoSize = true;
            lblYourSavedApartments.Font = new Font("Georgia", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblYourSavedApartments.Location = new Point(51, 219);
            lblYourSavedApartments.Name = "lblYourSavedApartments";
            lblYourSavedApartments.Size = new Size(212, 23);
            lblYourSavedApartments.TabIndex = 37;
            lblYourSavedApartments.Text = "Your Saved Apartments";
            // 
            // pnlSavedApartments
            // 
            pnlSavedApartments.Location = new Point(44, 245);
            pnlSavedApartments.Name = "pnlSavedApartments";
            pnlSavedApartments.Size = new Size(1038, 440);
            pnlSavedApartments.TabIndex = 38;
            // 
            // Saved_Appartment_page
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(1111, 637);
            Controls.Add(pnlSavedApartments);
            Controls.Add(lblYourSavedApartments);
            Controls.Add(lblMessageSavedProperties);
            Controls.Add(pctBackIcon);
            Controls.Add(lblBacktoHome);
            Controls.Add(pctSettingsIcon);
            Controls.Add(lblGreenProperties);
            Controls.Add(lblSavedProperties);
            Controls.Add(lblLandPageValora);
            Controls.Add(pctLogo);
            Name = "Saved_Appartment_page";
            Text = "Saved_Appartment_page";
            Scroll += Saved_Appartment_page_Scroll;
            ((System.ComponentModel.ISupportInitialize)pctSettingsIcon).EndInit();
            ((System.ComponentModel.ISupportInitialize)pctLogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)pctBackIcon).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pctSettingsIcon;
        private Label lblGreenProperties;
        private Label lblSavedProperties;
        private Label lblLandPageValora;
        private PictureBox pctLogo;
        private Label lblBacktoHome;
        private PictureBox pctBackIcon;
        private Label lblMessageSavedProperties;
        private Label lblYourSavedApartments;
        private Panel pnlSavedApartments;
    }
}