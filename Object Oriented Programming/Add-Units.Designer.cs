namespace Object_Oriented_Programming
{
    partial class Add_Units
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
            lblMessageAddUnits = new Label();
            lblGreenUnits = new Label();
            lblAddNewUnit = new Label();
            panel1 = new Panel();
            lblUnitType = new Label();
            lblMonthlyRent = new Label();
            txtLocation = new TextBox();
            lblLocation = new Label();
            lblGreenInfo = new Label();
            txtUnitName = new TextBox();
            lblUnitName = new Label();
            lblUnitInfo = new Label();
            txtMonthlyRent = new TextBox();
            cmbUnitType = new ComboBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            btnCancel = new Button();
            btnPostUnit = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblMessageAddUnits
            // 
            lblMessageAddUnits.AutoSize = true;
            lblMessageAddUnits.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMessageAddUnits.Location = new Point(15, 47);
            lblMessageAddUnits.Name = "lblMessageAddUnits";
            lblMessageAddUnits.Size = new Size(316, 17);
            lblMessageAddUnits.TabIndex = 41;
            lblMessageAddUnits.Text = "Post your rental unit and make it available to renters.";
            // 
            // lblGreenUnits
            // 
            lblGreenUnits.AutoSize = true;
            lblGreenUnits.Font = new Font("Georgia", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblGreenUnits.ForeColor = Color.DarkGreen;
            lblGreenUnits.Location = new Point(147, 9);
            lblGreenUnits.Name = "lblGreenUnits";
            lblGreenUnits.Size = new Size(94, 38);
            lblGreenUnits.TabIndex = 38;
            lblGreenUnits.Text = "Units";
            // 
            // lblAddNewUnit
            // 
            lblAddNewUnit.AutoSize = true;
            lblAddNewUnit.Font = new Font("Georgia", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAddNewUnit.Location = new Point(8, 9);
            lblAddNewUnit.Name = "lblAddNewUnit";
            lblAddNewUnit.Size = new Size(217, 38);
            lblAddNewUnit.TabIndex = 37;
            lblAddNewUnit.Text = "Add New Unit";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(btnPostUnit);
            panel1.Controls.Add(btnCancel);
            panel1.Controls.Add(txtDescription);
            panel1.Controls.Add(lblDescription);
            panel1.Controls.Add(cmbUnitType);
            panel1.Controls.Add(txtMonthlyRent);
            panel1.Controls.Add(lblUnitType);
            panel1.Controls.Add(lblMonthlyRent);
            panel1.Controls.Add(txtLocation);
            panel1.Controls.Add(lblLocation);
            panel1.Controls.Add(lblGreenInfo);
            panel1.Controls.Add(txtUnitName);
            panel1.Controls.Add(lblUnitName);
            panel1.Controls.Add(lblUnitInfo);
            panel1.Location = new Point(8, 82);
            panel1.Name = "panel1";
            panel1.Size = new Size(391, 391);
            panel1.TabIndex = 42;
            // 
            // lblUnitType
            // 
            lblUnitType.AutoSize = true;
            lblUnitType.Font = new Font("Segoe UI", 9.75F);
            lblUnitType.Location = new Point(199, 191);
            lblUnitType.Name = "lblUnitType";
            lblUnitType.Size = new Size(62, 17);
            lblUnitType.TabIndex = 49;
            lblUnitType.Text = "Unit Type";
            // 
            // lblMonthlyRent
            // 
            lblMonthlyRent.AutoSize = true;
            lblMonthlyRent.Font = new Font("Segoe UI", 9.75F);
            lblMonthlyRent.Location = new Point(19, 191);
            lblMonthlyRent.Name = "lblMonthlyRent";
            lblMonthlyRent.Size = new Size(85, 17);
            lblMonthlyRent.TabIndex = 48;
            lblMonthlyRent.Text = "Monthly Rent";
            // 
            // txtLocation
            // 
            txtLocation.Location = new Point(19, 141);
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new Size(345, 23);
            txtLocation.TabIndex = 47;
            // 
            // lblLocation
            // 
            lblLocation.AutoSize = true;
            lblLocation.Font = new Font("Segoe UI", 9.75F);
            lblLocation.Location = new Point(19, 121);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(57, 17);
            lblLocation.TabIndex = 46;
            lblLocation.Text = "Location";
            // 
            // lblGreenInfo
            // 
            lblGreenInfo.AutoSize = true;
            lblGreenInfo.BackColor = Color.Transparent;
            lblGreenInfo.Font = new Font("Georgia", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblGreenInfo.ForeColor = Color.DarkGreen;
            lblGreenInfo.Location = new Point(69, 18);
            lblGreenInfo.Name = "lblGreenInfo";
            lblGreenInfo.Size = new Size(142, 29);
            lblGreenInfo.TabIndex = 43;
            lblGreenInfo.Text = "Information";
            // 
            // txtUnitName
            // 
            txtUnitName.Location = new Point(19, 81);
            txtUnitName.Name = "txtUnitName";
            txtUnitName.Size = new Size(345, 23);
            txtUnitName.TabIndex = 45;
            // 
            // lblUnitName
            // 
            lblUnitName.AutoSize = true;
            lblUnitName.Font = new Font("Segoe UI", 9.75F);
            lblUnitName.Location = new Point(16, 61);
            lblUnitName.Name = "lblUnitName";
            lblUnitName.Size = new Size(70, 17);
            lblUnitName.TabIndex = 44;
            lblUnitName.Text = "Unit Name";
            // 
            // lblUnitInfo
            // 
            lblUnitInfo.AutoSize = true;
            lblUnitInfo.Font = new Font("Georgia", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUnitInfo.Location = new Point(16, 18);
            lblUnitInfo.Name = "lblUnitInfo";
            lblUnitInfo.Size = new Size(195, 29);
            lblUnitInfo.TabIndex = 43;
            lblUnitInfo.Text = "Unit Information";
            // 
            // txtMonthlyRent
            // 
            txtMonthlyRent.Location = new Point(19, 214);
            txtMonthlyRent.Name = "txtMonthlyRent";
            txtMonthlyRent.Size = new Size(165, 23);
            txtMonthlyRent.TabIndex = 50;
            // 
            // cmbUnitType
            // 
            cmbUnitType.FormattingEnabled = true;
            cmbUnitType.Items.AddRange(new object[] { "Apartment", "Dorm Room" });
            cmbUnitType.Location = new Point(199, 214);
            cmbUnitType.Name = "cmbUnitType";
            cmbUnitType.Size = new Size(165, 23);
            cmbUnitType.TabIndex = 51;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 9.75F);
            lblDescription.Location = new Point(19, 267);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(134, 17);
            lblDescription.TabIndex = 52;
            lblDescription.Text = "Description (optional)";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(19, 289);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(345, 23);
            txtDescription.TabIndex = 53;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Segoe UI", 9.75F);
            btnCancel.ForeColor = Color.DarkGreen;
            btnCancel.Location = new Point(19, 339);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(165, 31);
            btnCancel.TabIndex = 54;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnPostUnit
            // 
            btnPostUnit.BackColor = Color.DarkGreen;
            btnPostUnit.Font = new Font("Segoe UI", 9.75F);
            btnPostUnit.ForeColor = Color.White;
            btnPostUnit.Location = new Point(199, 339);
            btnPostUnit.Name = "btnPostUnit";
            btnPostUnit.Size = new Size(165, 31);
            btnPostUnit.TabIndex = 55;
            btnPostUnit.Text = "Post Unit";
            btnPostUnit.UseVisualStyleBackColor = false;
            // 
            // Add_Units
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(410, 484);
            Controls.Add(panel1);
            Controls.Add(lblMessageAddUnits);
            Controls.Add(lblGreenUnits);
            Controls.Add(lblAddNewUnit);
            Name = "Add_Units";
            Text = "Add_Units";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMessageAddUnits;
        private Label lblGreenUnits;
        private Label lblAddNewUnit;
        private Panel panel1;
        private TextBox txtLocation;
        private Label lblLocation;
        private Label lblGreenInfo;
        private TextBox txtUnitName;
        private Label lblUnitName;
        private Label lblUnitInfo;
        private Label lblUnitType;
        private Label lblMonthlyRent;
        private Label lblDescription;
        private ComboBox cmbUnitType;
        private TextBox txtMonthlyRent;
        private Button btnPostUnit;
        private Button btnCancel;
        private TextBox txtDescription;
    }
}