namespace Object_Oriented_Programming
{
    partial class View_All_Units
    {
        private System.ComponentModel.IContainer components = null;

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
            System.ComponentModel.ComponentResourceManager resources =
                new System.ComponentModel.ComponentResourceManager(
                    typeof(View_All_Units));

            lblGreenUnits = new Label();
            lblViewAllUnits = new Label();
            lblLandPageValora = new Label();
            pctLogo = new PictureBox();
            lblBacktoHome = new Label();
            pctBackIcon = new PictureBox();
            lblMessageViewAll = new Label();
            pnlAllUnits = new Panel();
            btnAddUnit = new Button();

            ((System.ComponentModel.ISupportInitialize)pctLogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pctBackIcon).BeginInit();

            SuspendLayout();

            // 
            // lblGreenUnits
            // 
            lblGreenUnits.AutoSize = true;
            lblGreenUnits.Font = new Font(
                "Georgia",
                24F,
                FontStyle.Regular,
                GraphicsUnit.Point,
                0);

            lblGreenUnits.ForeColor = Color.DarkGreen;

            lblGreenUnits.Location =
                new Point(170, 133);

            lblGreenUnits.Name =
                "lblGreenUnits";

            lblGreenUnits.Size =
                new Size(94, 38);

            lblGreenUnits.TabIndex = 29;

            lblGreenUnits.Text =
                "Units";

            // 
            // lblViewAllUnits
            // 
            lblViewAllUnits.AutoSize = true;

            lblViewAllUnits.Font = new Font(
                "Georgia",
                24F,
                FontStyle.Regular,
                GraphicsUnit.Point,
                0);

            lblViewAllUnits.Location =
                new Point(44, 133);

            lblViewAllUnits.Name =
                "lblViewAllUnits";

            lblViewAllUnits.Size =
                new Size(218, 38);

            lblViewAllUnits.TabIndex = 28;

            lblViewAllUnits.Text =
                "View All Units";

            // 
            // lblLandPageValora
            // 
            lblLandPageValora.AutoSize = true;

            lblLandPageValora.Font = new Font(
                "Georgia",
                15.75F,
                FontStyle.Regular,
                GraphicsUnit.Point,
                0);

            lblLandPageValora.Location =
                new Point(55, 31);

            lblLandPageValora.Name =
                "lblLandPageValora";

            lblLandPageValora.Size =
                new Size(74, 25);

            lblLandPageValora.TabIndex = 27;

            lblLandPageValora.Text =
                "Valora";

            // 
            // pctLogo
            // 
            pctLogo.Image =
                (Image)resources.GetObject("pctLogo.Image");

            pctLogo.Location =
                new Point(14, 18);

            pctLogo.Name =
                "pctLogo";

            pctLogo.Size =
                new Size(53, 47);

            pctLogo.SizeMode =
                PictureBoxSizeMode.StretchImage;

            pctLogo.TabIndex = 32;

            pctLogo.TabStop = false;

            // 
            // lblBacktoHome
            // 
            lblBacktoHome.AutoSize = true;

            lblBacktoHome.Font = new Font(
                "Segoe UI",
                11.25F,
                FontStyle.Regular,
                GraphicsUnit.Point,
                0);

            lblBacktoHome.Location =
                new Point(65, 100);

            lblBacktoHome.Name =
                "lblBacktoHome";

            lblBacktoHome.Size =
                new Size(103, 20);

            lblBacktoHome.TabIndex = 34;

            lblBacktoHome.Text =
                "Back to Home";

            // 
            // pctBackIcon
            // 
            pctBackIcon.Image =
                Properties.Resources._63d9a0f0ca26a6a3da699c91132aa03d_removebg_preview;

            pctBackIcon.Location =
                new Point(44, 100);

            pctBackIcon.Name =
                "pctBackIcon";

            pctBackIcon.Size =
                new Size(23, 20);

            pctBackIcon.SizeMode =
                PictureBoxSizeMode.StretchImage;

            pctBackIcon.TabIndex = 35;

            pctBackIcon.TabStop = false;

            // 
            // lblMessageViewAll
            // 
            lblMessageViewAll.AutoSize = true;

            lblMessageViewAll.Font = new Font(
                "Segoe UI",
                9.75F,
                FontStyle.Regular,
                GraphicsUnit.Point,
                0);

            lblMessageViewAll.Location =
                new Point(51, 171);

            lblMessageViewAll.Name =
                "lblMessageViewAll";

            lblMessageViewAll.Size =
                new Size(209, 17);

            lblMessageViewAll.TabIndex = 36;

            lblMessageViewAll.Text =
                "Browse and add all available units.";

            // 
            // pnlAllUnits
            // 
            pnlAllUnits.AutoScroll = true;

            pnlAllUnits.Location =
                new Point(44, 214);

            pnlAllUnits.Name =
                "pnlAllUnits";

            pnlAllUnits.Size =
                new Size(1038, 440);

            pnlAllUnits.TabIndex = 38;

            // 
            // btnAddUnit
            // 
            btnAddUnit.BackColor =
                Color.DarkGreen;

            btnAddUnit.Font = new Font(
                "Segoe UI",
                9.75F,
                FontStyle.Regular,
                GraphicsUnit.Point,
                0);

            btnAddUnit.ForeColor =
                Color.White;

            btnAddUnit.Location =
                new Point(929, 154);

            btnAddUnit.Name =
                "btnAddUnit";

            btnAddUnit.Size =
                new Size(144, 34);

            btnAddUnit.TabIndex = 39;

            btnAddUnit.Text =
                "+ Add Unit";

            btnAddUnit.UseVisualStyleBackColor =
                false;

            // 
            // View_All_Units
            // 
            AutoScaleDimensions =
                new SizeF(7F, 15F);

            AutoScaleMode =
                AutoScaleMode.Font;

            AutoScroll = true;

            ClientSize =
                new Size(1111, 637);

            Controls.Add(btnAddUnit);
            Controls.Add(pnlAllUnits);
            Controls.Add(lblMessageViewAll);
            Controls.Add(pctBackIcon);
            Controls.Add(lblBacktoHome);
            Controls.Add(lblGreenUnits);
            Controls.Add(lblViewAllUnits);
            Controls.Add(lblLandPageValora);
            Controls.Add(pctLogo);

            Name =
                "View_All_Units";

            Text =
                "View-All-Units";

            ((System.ComponentModel.ISupportInitialize)pctLogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)pctBackIcon).EndInit();

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblGreenUnits;
        private Label lblViewAllUnits;
        private Label lblLandPageValora;
        private PictureBox pctLogo;
        private Label lblBacktoHome;
        private PictureBox pctBackIcon;
        private Label lblMessageViewAll;
        private Panel pnlAllUnits;
        private Button btnAddUnit;
    }
}