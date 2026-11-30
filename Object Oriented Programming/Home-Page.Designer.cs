using System;
using System.Drawing;
using System.Windows.Forms;

namespace Object_Oriented_Programming
{
    partial class Form3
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3));
            lblLandPageValora = new Label();
            pctFurnitureHome = new PictureBox();
            lblFeatureds = new Label();
            lblGreenProperties = new Label();
            pnl1HomePage = new Panel();
            pctLogo = new PictureBox();
            pnlApartment1 = new Panel();
            btnRent1 = new Button();
            lbl8kPerMonth = new Label();
            lblGalasStBignay = new Label();
            lblSimpleApartment = new Label();
            pnlApartment2 = new Panel();
            btnRent2 = new Button();
            lbl10kPerMonth = new Label();
            lblLaMesaStUgong = new Label();
            lblCozyApartmentUnit = new Label();
            pnlApartment3 = new Panel();
            btnRent3 = new Button();
            lbl8500PerMonth = new Label();
            lblBalangkasBukidSubd = new Label();
            lblSpacious2RBUnit = new Label();
            pnlApartment4 = new Panel();
            btnRent4 = new Button();
            lbl11kPerMonth = new Label();
            lblGumamelaStMarulas = new Label();
            lblModernApartment = new Label();
            lblAccess = new Label();
            lblQuickAccess = new Label();
            panel1 = new Panel();
            btnTransactionHistory = new Button();
            pctHistoryIcon = new PictureBox();
            lblTransactionHistory = new Label();
            lblViewAll = new Label();
            btnLogOut = new Button();
            ((System.ComponentModel.ISupportInitialize)pctFurnitureHome).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pctLogo).BeginInit();
            pnlApartment1.SuspendLayout();
            pnlApartment2.SuspendLayout();
            pnlApartment3.SuspendLayout();
            pnlApartment4.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pctHistoryIcon).BeginInit();
            SuspendLayout();
            // 
            // lblLandPageValora
            // 
            lblLandPageValora.AutoSize = true;
            lblLandPageValora.Font = new Font("Georgia", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLandPageValora.Location = new Point(54, 31);
            lblLandPageValora.Name = "lblLandPageValora";
            lblLandPageValora.Size = new Size(74, 25);
            lblLandPageValora.TabIndex = 0;
            lblLandPageValora.Text = "Valora";
            // 
            // pctFurnitureHome
            // 
            pctFurnitureHome.Image = (Image)resources.GetObject("pctFurnitureHome.Image");
            pctFurnitureHome.Location = new Point(38, 100);
            pctFurnitureHome.Name = "pctFurnitureHome";
            pctFurnitureHome.Size = new Size(1038, 380);
            pctFurnitureHome.SizeMode = PictureBoxSizeMode.StretchImage;
            pctFurnitureHome.TabIndex = 7;
            pctFurnitureHome.TabStop = false;
            // 
            // lblFeatureds
            // 
            lblFeatureds.AutoSize = true;
            lblFeatureds.Font = new Font("Georgia", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFeatureds.Location = new Point(38, 526);
            lblFeatureds.Name = "lblFeatureds";
            lblFeatureds.Size = new Size(296, 38);
            lblFeatureds.TabIndex = 8;
            lblFeatureds.Text = "Featured Properties";
            // 
            // lblGreenProperties
            // 
            lblGreenProperties.AutoSize = true;
            lblGreenProperties.Font = new Font("Georgia", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblGreenProperties.ForeColor = Color.DarkGreen;
            lblGreenProperties.Location = new Point(173, 526);
            lblGreenProperties.Name = "lblGreenProperties";
            lblGreenProperties.Size = new Size(162, 38);
            lblGreenProperties.TabIndex = 13;
            lblGreenProperties.Text = "Properties";
            // 
            // pnl1HomePage
            // 
            pnl1HomePage.BackColor = Color.Transparent;
            pnl1HomePage.Location = new Point(-4, 1234);
            pnl1HomePage.Name = "pnl1HomePage";
            pnl1HomePage.Size = new Size(1099, 32);
            pnl1HomePage.TabIndex = 21;
            // 
            // pctLogo
            // 
            pctLogo.Image = (Image)resources.GetObject("pctLogo.Image");
            pctLogo.Location = new Point(13, 18);
            pctLogo.Name = "pctLogo";
            pctLogo.Size = new Size(53, 47);
            pctLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            pctLogo.TabIndex = 22;
            pctLogo.TabStop = false;
            // 
            // pnlApartment1
            // 
            pnlApartment1.BackColor = Color.White;
            pnlApartment1.Controls.Add(btnRent1);
            pnlApartment1.Controls.Add(lbl8kPerMonth);
            pnlApartment1.Controls.Add(lblGalasStBignay);
            pnlApartment1.Controls.Add(lblSimpleApartment);
            pnlApartment1.Location = new Point(38, 591);
            pnlApartment1.Name = "pnlApartment1";
            pnlApartment1.Size = new Size(1038, 78);
            pnlApartment1.TabIndex = 23;
            // 
            // btnRent1
            // 
            btnRent1.BackColor = Color.DarkGreen;
            btnRent1.FlatStyle = FlatStyle.Flat;
            btnRent1.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRent1.ForeColor = Color.White;
            btnRent1.Location = new Point(906, 25);
            btnRent1.Name = "btnRent1";
            btnRent1.Size = new Size(106, 31);
            btnRent1.TabIndex = 5;
            btnRent1.Text = "Rent";
            btnRent1.UseVisualStyleBackColor = false;
            btnRent1.Click += btnRent1_Click;
            // 
            // lbl8kPerMonth
            // 
            lbl8kPerMonth.AutoSize = true;
            lbl8kPerMonth.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lbl8kPerMonth.ForeColor = Color.DarkGreen;
            lbl8kPerMonth.Location = new Point(750, 29);
            lbl8kPerMonth.Name = "lbl8kPerMonth";
            lbl8kPerMonth.Size = new Size(115, 21);
            lbl8kPerMonth.TabIndex = 4;
            lbl8kPerMonth.Text = "₱8,000/month";
            // 
            // lblGalasStBignay
            // 
            lblGalasStBignay.AutoSize = true;
            lblGalasStBignay.ForeColor = Color.DarkGreen;
            lblGalasStBignay.Location = new Point(32, 44);
            lblGalasStBignay.Name = "lblGalasStBignay";
            lblGalasStBignay.Size = new Size(93, 15);
            lblGalasStBignay.TabIndex = 1;
            lblGalasStBignay.Text = "Galas St., Bignay";
            // 
            // lblSimpleApartment
            // 
            lblSimpleApartment.AutoSize = true;
            lblSimpleApartment.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold);
            lblSimpleApartment.Location = new Point(32, 19);
            lblSimpleApartment.Name = "lblSimpleApartment";
            lblSimpleApartment.Size = new Size(169, 25);
            lblSimpleApartment.TabIndex = 0;
            lblSimpleApartment.Text = "Simple Apartment";
            // 
            // pnlApartment2
            // 
            pnlApartment2.BackColor = Color.White;
            pnlApartment2.Controls.Add(btnRent2);
            pnlApartment2.Controls.Add(lbl10kPerMonth);
            pnlApartment2.Controls.Add(lblLaMesaStUgong);
            pnlApartment2.Controls.Add(lblCozyApartmentUnit);
            pnlApartment2.Location = new Point(38, 687);
            pnlApartment2.Name = "pnlApartment2";
            pnlApartment2.Size = new Size(1038, 78);
            pnlApartment2.TabIndex = 24;
            // 
            // btnRent2
            // 
            btnRent2.BackColor = Color.DarkGreen;
            btnRent2.FlatStyle = FlatStyle.Flat;
            btnRent2.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRent2.ForeColor = Color.White;
            btnRent2.Location = new Point(906, 24);
            btnRent2.Name = "btnRent2";
            btnRent2.Size = new Size(106, 31);
            btnRent2.TabIndex = 6;
            btnRent2.Text = "Rent";
            btnRent2.UseVisualStyleBackColor = false;
            btnRent2.Click += btnRent2_Click;
            // 
            // lbl10kPerMonth
            // 
            lbl10kPerMonth.AutoSize = true;
            lbl10kPerMonth.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lbl10kPerMonth.ForeColor = Color.DarkGreen;
            lbl10kPerMonth.Location = new Point(750, 28);
            lbl10kPerMonth.Name = "lbl10kPerMonth";
            lbl10kPerMonth.Size = new Size(98, 21);
            lbl10kPerMonth.TabIndex = 5;
            lbl10kPerMonth.Text = "₱10k/month";
            // 
            // lblLaMesaStUgong
            // 
            lblLaMesaStUgong.AutoSize = true;
            lblLaMesaStUgong.ForeColor = Color.DarkGreen;
            lblLaMesaStUgong.Location = new Point(32, 43);
            lblLaMesaStUgong.Name = "lblLaMesaStUgong";
            lblLaMesaStUgong.Size = new Size(105, 15);
            lblLaMesaStUgong.TabIndex = 2;
            lblLaMesaStUgong.Text = "La Mesa St. Ugong";
            // 
            // lblCozyApartmentUnit
            // 
            lblCozyApartmentUnit.AutoSize = true;
            lblCozyApartmentUnit.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold);
            lblCozyApartmentUnit.Location = new Point(32, 18);
            lblCozyApartmentUnit.Name = "lblCozyApartmentUnit";
            lblCozyApartmentUnit.Size = new Size(194, 25);
            lblCozyApartmentUnit.TabIndex = 0;
            lblCozyApartmentUnit.Text = "Cozy Apartment Unit";
            // 
            // pnlApartment3
            // 
            pnlApartment3.BackColor = Color.White;
            pnlApartment3.Controls.Add(btnRent3);
            pnlApartment3.Controls.Add(lbl8500PerMonth);
            pnlApartment3.Controls.Add(lblBalangkasBukidSubd);
            pnlApartment3.Controls.Add(lblSpacious2RBUnit);
            pnlApartment3.Location = new Point(38, 784);
            pnlApartment3.Name = "pnlApartment3";
            pnlApartment3.Size = new Size(1038, 78);
            pnlApartment3.TabIndex = 25;
            // 
            // btnRent3
            // 
            btnRent3.BackColor = Color.DarkGreen;
            btnRent3.FlatStyle = FlatStyle.Flat;
            btnRent3.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRent3.ForeColor = Color.White;
            btnRent3.Location = new Point(906, 26);
            btnRent3.Name = "btnRent3";
            btnRent3.Size = new Size(106, 31);
            btnRent3.TabIndex = 7;
            btnRent3.Text = "Rent";
            btnRent3.UseVisualStyleBackColor = false;
            btnRent3.Click += btnRent3_Click;
            // 
            // lbl8500PerMonth
            // 
            lbl8500PerMonth.AutoSize = true;
            lbl8500PerMonth.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lbl8500PerMonth.ForeColor = Color.DarkGreen;
            lbl8500PerMonth.Location = new Point(750, 30);
            lbl8500PerMonth.Name = "lbl8500PerMonth";
            lbl8500PerMonth.Size = new Size(115, 21);
            lbl8500PerMonth.TabIndex = 6;
            lbl8500PerMonth.Text = "₱8,500/month";
            // 
            // lblBalangkasBukidSubd
            // 
            lblBalangkasBukidSubd.AutoSize = true;
            lblBalangkasBukidSubd.ForeColor = Color.DarkGreen;
            lblBalangkasBukidSubd.Location = new Point(32, 44);
            lblBalangkasBukidSubd.Name = "lblBalangkasBukidSubd";
            lblBalangkasBukidSubd.Size = new Size(123, 15);
            lblBalangkasBukidSubd.TabIndex = 3;
            lblBalangkasBukidSubd.Text = "Balangkas Bukid Subd";
            // 
            // lblSpacious2RBUnit
            // 
            lblSpacious2RBUnit.AutoSize = true;
            lblSpacious2RBUnit.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold);
            lblSpacious2RBUnit.Location = new Point(32, 19);
            lblSpacious2RBUnit.Name = "lblSpacious2RBUnit";
            lblSpacious2RBUnit.Size = new Size(167, 25);
            lblSpacious2RBUnit.TabIndex = 1;
            lblSpacious2RBUnit.Text = "Spacious 2RB Unit";
            // 
            // pnlApartment4
            // 
            pnlApartment4.BackColor = Color.White;
            pnlApartment4.Controls.Add(btnRent4);
            pnlApartment4.Controls.Add(lbl11kPerMonth);
            pnlApartment4.Controls.Add(lblGumamelaStMarulas);
            pnlApartment4.Controls.Add(lblModernApartment);
            pnlApartment4.Location = new Point(38, 883);
            pnlApartment4.Name = "pnlApartment4";
            pnlApartment4.Size = new Size(1038, 78);
            pnlApartment4.TabIndex = 25;
            // 
            // btnRent4
            // 
            btnRent4.BackColor = Color.DarkGreen;
            btnRent4.FlatStyle = FlatStyle.Flat;
            btnRent4.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRent4.ForeColor = Color.White;
            btnRent4.Location = new Point(906, 24);
            btnRent4.Name = "btnRent4";
            btnRent4.Size = new Size(106, 31);
            btnRent4.TabIndex = 8;
            btnRent4.Text = "Rent";
            btnRent4.UseVisualStyleBackColor = false;
            btnRent4.Click += btnRent4_Click;
            // 
            // lbl11kPerMonth
            // 
            lbl11kPerMonth.AutoSize = true;
            lbl11kPerMonth.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lbl11kPerMonth.ForeColor = Color.DarkGreen;
            lbl11kPerMonth.Location = new Point(750, 28);
            lbl11kPerMonth.Name = "lbl11kPerMonth";
            lbl11kPerMonth.Size = new Size(118, 21);
            lbl11kPerMonth.TabIndex = 7;
            lbl11kPerMonth.Text = "₱11,500/month";
            // 
            // lblGumamelaStMarulas
            // 
            lblGumamelaStMarulas.AutoSize = true;
            lblGumamelaStMarulas.ForeColor = Color.DarkGreen;
            lblGumamelaStMarulas.Location = new Point(32, 43);
            lblGumamelaStMarulas.Name = "lblGumamelaStMarulas";
            lblGumamelaStMarulas.Size = new Size(126, 15);
            lblGumamelaStMarulas.TabIndex = 4;
            lblGumamelaStMarulas.Text = "Gumamela St. Marulas";
            // 
            // lblModernApartment
            // 
            lblModernApartment.AutoSize = true;
            lblModernApartment.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold);
            lblModernApartment.Location = new Point(32, 18);
            lblModernApartment.Name = "lblModernApartment";
            lblModernApartment.Size = new Size(179, 25);
            lblModernApartment.TabIndex = 2;
            lblModernApartment.Text = "Modern Apartment";
            // 
            // lblAccess
            // 
            lblAccess.AutoSize = true;
            lblAccess.Font = new Font("Georgia", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAccess.ForeColor = Color.DarkGreen;
            lblAccess.Location = new Point(130, 1016);
            lblAccess.Name = "lblAccess";
            lblAccess.Size = new Size(111, 38);
            lblAccess.TabIndex = 28;
            lblAccess.Text = "Access";
            // 
            // lblQuickAccess
            // 
            lblQuickAccess.AutoSize = true;
            lblQuickAccess.Font = new Font("Georgia", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblQuickAccess.Location = new Point(38, 1016);
            lblQuickAccess.Name = "lblQuickAccess";
            lblQuickAccess.Size = new Size(203, 38);
            lblQuickAccess.TabIndex = 27;
            lblQuickAccess.Text = "Quick Access";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(btnTransactionHistory);
            panel1.Controls.Add(pctHistoryIcon);
            panel1.Controls.Add(lblTransactionHistory);
            panel1.Location = new Point(38, 1071);
            panel1.Name = "panel1";
            panel1.Size = new Size(1038, 47);
            panel1.TabIndex = 27;
            // 
            // btnTransactionHistory
            // 
            btnTransactionHistory.BackColor = Color.DarkGreen;
            btnTransactionHistory.FlatStyle = FlatStyle.Flat;
            btnTransactionHistory.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnTransactionHistory.ForeColor = Color.White;
            btnTransactionHistory.Location = new Point(854, 9);
            btnTransactionHistory.Name = "btnTransactionHistory";
            btnTransactionHistory.Size = new Size(167, 31);
            btnTransactionHistory.TabIndex = 8;
            btnTransactionHistory.Text = "Transaction History";
            btnTransactionHistory.UseVisualStyleBackColor = false;
            // 
            // pctHistoryIcon
            // 
            pctHistoryIcon.Image = (Image)resources.GetObject("pctHistoryIcon.Image");
            pctHistoryIcon.Location = new Point(11, 11);
            pctHistoryIcon.Name = "pctHistoryIcon";
            pctHistoryIcon.Size = new Size(25, 24);
            pctHistoryIcon.SizeMode = PictureBoxSizeMode.StretchImage;
            pctHistoryIcon.TabIndex = 5;
            pctHistoryIcon.TabStop = false;
            // 
            // lblTransactionHistory
            // 
            lblTransactionHistory.AutoSize = true;
            lblTransactionHistory.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold);
            lblTransactionHistory.Location = new Point(42, 10);
            lblTransactionHistory.Name = "lblTransactionHistory";
            lblTransactionHistory.Size = new Size(177, 25);
            lblTransactionHistory.TabIndex = 2;
            lblTransactionHistory.Text = "Transaction History";
            // 
            // lblViewAll
            // 
            lblViewAll.AutoSize = true;
            lblViewAll.BackColor = Color.Transparent;
            lblViewAll.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblViewAll.ForeColor = Color.SeaGreen;
            lblViewAll.Location = new Point(956, 540);
            lblViewAll.Name = "lblViewAll";
            lblViewAll.Size = new Size(103, 21);
            lblViewAll.TabIndex = 29;
            lblViewAll.Text = "View All >>>";
            lblViewAll.Click += lblViewAll_Click;
            // 
            // btnLogOut
            // 
            btnLogOut.BackColor = Color.DarkGreen;
            btnLogOut.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogOut.ForeColor = Color.White;
            btnLogOut.Location = new Point(38, 1139);
            btnLogOut.Name = "btnLogOut";
            btnLogOut.Size = new Size(1038, 44);
            btnLogOut.TabIndex = 30;
            btnLogOut.Text = "Log Out";
            btnLogOut.UseVisualStyleBackColor = false;
            btnLogOut.Click += btnLogOut_Click_1;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1111, 637);
            Controls.Add(btnLogOut);
            Controls.Add(lblViewAll);
            Controls.Add(panel1);
            Controls.Add(lblAccess);
            Controls.Add(lblQuickAccess);
            Controls.Add(pnlApartment4);
            Controls.Add(pnlApartment3);
            Controls.Add(pnlApartment2);
            Controls.Add(pnlApartment1);
            Controls.Add(pnl1HomePage);
            Controls.Add(lblGreenProperties);
            Controls.Add(lblFeatureds);
            Controls.Add(pctFurnitureHome);
            Controls.Add(lblLandPageValora);
            Controls.Add(pctLogo);
            Name = "Form3";
            Text = "Form3";
            ((System.ComponentModel.ISupportInitialize)pctFurnitureHome).EndInit();
            ((System.ComponentModel.ISupportInitialize)pctLogo).EndInit();
            pnlApartment1.ResumeLayout(false);
            pnlApartment1.PerformLayout();
            pnlApartment2.ResumeLayout(false);
            pnlApartment2.PerformLayout();
            pnlApartment3.ResumeLayout(false);
            pnlApartment3.PerformLayout();
            pnlApartment4.ResumeLayout(false);
            pnlApartment4.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pctHistoryIcon).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblLandPageValora;
        private PictureBox pctFurnitureHome;
        private Label lblFeatureds;
        private Label lblGreenProperties;
        private Panel pnl1HomePage;
        private PictureBox pctLogo;
        private Panel pnlApartment1;
        private Panel pnlApartment2;
        private Panel pnlApartment3;
        private Panel pnlApartment4;
        private Label lblSimpleApartment;
        private Label lblCozyApartmentUnit;
        private Label lblSpacious2RBUnit;
        private Label lblModernApartment;
        private Label lblGalasStBignay;
        private Label lblLaMesaStUgong;
        private Label lblBalangkasBukidSubd;
        private Label lblGumamelaStMarulas;
        private Label lbl8kPerMonth;
        private Label lbl10kPerMonth;
        private Label lbl8500PerMonth;
        private Label lbl11kPerMonth;
        private Button btnRent1;
        private Button btnRent2;
        private Button btnRent3;
        private Button btnRent4;
        private Label lblAccess;
        private Label lblQuickAccess;
        private Panel panel1;
        private Button btnTransactionHistory;
        private PictureBox pctHistoryIcon;
        private Label lblTransactionHistory;
        private Label lblViewAll;
        private Button btnLogOut;
    }
}