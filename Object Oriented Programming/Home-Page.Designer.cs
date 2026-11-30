using System;
using System.Drawing;
using System.Windows.Forms;

namespace Object_Oriented_Programming
{
    partial class Form3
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

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3));
            lblLandPageValora = new Label();
            pctFurnitureHome = new PictureBox();
            lblFeatureds = new Label();
            lblGreenProperties = new Label();
            cmbSortPrice = new ComboBox();
            btnAddUnit = new Button();
            flpUnitsList = new FlowLayoutPanel();
            pnl1HomePage = new Panel();
            pctLogo = new PictureBox();
            lblAccess = new Label();
            lblQuickAccess = new Label();
            panel1 = new Panel();
            btnTransactionHistory = new Button();
            pctHistoryIcon = new PictureBox();
            lblTransactionHistory = new Label();
            btnLogOut = new Button();
            ((System.ComponentModel.ISupportInitialize)pctFurnitureHome).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pctLogo).BeginInit();
            flpUnitsList.SuspendLayout();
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
            // cmbSortPrice
            // 
            cmbSortPrice.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSortPrice.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbSortPrice.FormattingEnabled = true;
            cmbSortPrice.Items.AddRange(new object[]
            {
                "Sort: Default",
                "Price: Lowest to Highest",
                "Price: Highest to Lowest"
            });
            cmbSortPrice.Location = new Point(730, 533);
            cmbSortPrice.Name = "cmbSortPrice";
            cmbSortPrice.Size = new Size(205, 25);
            cmbSortPrice.TabIndex = 31;
            // 
            // btnAddUnit
            // 
            btnAddUnit.BackColor = Color.DarkGreen;
            btnAddUnit.FlatStyle = FlatStyle.Flat;
            btnAddUnit.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddUnit.ForeColor = Color.White;
            btnAddUnit.Location = new Point(946, 532);
            btnAddUnit.Name = "btnAddUnit";
            btnAddUnit.Size = new Size(130, 27);
            btnAddUnit.TabIndex = 32;
            btnAddUnit.Text = "+ Add Unit";
            btnAddUnit.UseVisualStyleBackColor = false;
            // 
            // flpUnitsList
            // 
            flpUnitsList.AutoSize = true;
            flpUnitsList.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpUnitsList.FlowDirection = FlowDirection.TopDown;
            flpUnitsList.Location = new Point(38, 591);
            flpUnitsList.Name = "flpUnitsList";
            flpUnitsList.Size = new Size(1038, 0);
            flpUnitsList.TabIndex = 23;
            flpUnitsList.WrapContents = false;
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
            // lblAccess
            // 
            lblAccess.AutoSize = true;
            lblAccess.Font = new Font("Georgia", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAccess.ForeColor = Color.DarkGreen;
            lblAccess.Location = new Point(130, 640);
            lblAccess.Name = "lblAccess";
            lblAccess.Size = new Size(111, 38);
            lblAccess.TabIndex = 28;
            lblAccess.Text = "Access";
            // 
            // lblQuickAccess
            // 
            lblQuickAccess.AutoSize = true;
            lblQuickAccess.Font = new Font("Georgia", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblQuickAccess.Location = new Point(38, 640);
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
            panel1.Location = new Point(38, 695);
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
            // btnLogOut
            // 
            btnLogOut.BackColor = Color.DarkGreen;
            btnLogOut.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogOut.ForeColor = Color.White;
            btnLogOut.Location = new Point(38, 763);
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
            Controls.Add(panel1);
            Controls.Add(lblAccess);
            Controls.Add(lblQuickAccess);
            Controls.Add(flpUnitsList);
            Controls.Add(btnAddUnit);
            Controls.Add(cmbSortPrice);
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
            flpUnitsList.ResumeLayout(false);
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
        private ComboBox cmbSortPrice;
        private Button btnAddUnit;
        private FlowLayoutPanel flpUnitsList;
        private Panel pnl1HomePage;
        private PictureBox pctLogo;
        private Label lblAccess;
        private Label lblQuickAccess;
        private Panel panel1;
        private Button btnTransactionHistory;
        private PictureBox pctHistoryIcon;
        private Label lblTransactionHistory;
        private Button btnLogOut;
    }
}