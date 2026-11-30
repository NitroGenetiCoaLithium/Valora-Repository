using System.Drawing;
using System.Windows.Forms;

namespace Object_Oriented_Programming
{
    partial class Add_Units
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
            lblMessageAddUnits = new Label();
            lblGreenUnits = new Label();
            lblAddNewUnit = new Label();
            panel1 = new Panel();
            lblUnitName = new Label();
            txtUnitName = new TextBox();
            lblUnitNameError = new Label();
            lblLocation = new Label();
            txtLocation = new TextBox();
            lblLocationError = new Label();
            lblMonthlyRent = new Label();
            txtMonthlyRent = new TextBox();
            lblRentError = new Label();
            lblUnitType = new Label();
            cmbUnitType = new ComboBox();
            lblUnitTypeError = new Label();
            lblCustomUnitType = new Label();
            txtCustomUnitType = new TextBox();
            lblOwnerName = new Label();
            txtOwnerName = new TextBox();
            lblOwnerError = new Label();
            lblDescription = new Label();
            txtDescription = new TextBox();
            lblDescriptionError = new Label();
            btnCancel = new Button();
            btnPostUnit = new Button();
            lblGreenInfo = new Label();
            lblUnitInfo = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblMessageAddUnits
            // 
            lblMessageAddUnits.AutoSize = true;
            lblMessageAddUnits.Font = new Font("Segoe UI", 9.75F);
            lblMessageAddUnits.Location = new Point(15, 47);
            lblMessageAddUnits.Name = "lblMessageAddUnits";
            lblMessageAddUnits.Size = new Size(316, 17);
            lblMessageAddUnits.TabIndex = 41;
            lblMessageAddUnits.Text = "Post your rental unit and make it available to renters.";
            // 
            // lblGreenUnits
            // 
            lblGreenUnits.AutoSize = true;
            lblGreenUnits.Font = new Font("Georgia", 24F);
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
            lblAddNewUnit.Font = new Font("Georgia", 24F);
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
            panel1.Controls.Add(lblDescriptionError);
            panel1.Controls.Add(txtDescription);
            panel1.Controls.Add(lblDescription);
            panel1.Controls.Add(lblOwnerError);
            panel1.Controls.Add(txtOwnerName);
            panel1.Controls.Add(lblOwnerName);
            panel1.Controls.Add(txtCustomUnitType);
            panel1.Controls.Add(lblCustomUnitType);
            panel1.Controls.Add(lblUnitTypeError);
            panel1.Controls.Add(cmbUnitType);
            panel1.Controls.Add(lblRentError);
            panel1.Controls.Add(txtMonthlyRent);
            panel1.Controls.Add(lblUnitType);
            panel1.Controls.Add(lblMonthlyRent);
            panel1.Controls.Add(lblLocationError);
            panel1.Controls.Add(txtLocation);
            panel1.Controls.Add(lblLocation);
            panel1.Controls.Add(lblUnitNameError);
            panel1.Controls.Add(lblGreenInfo);
            panel1.Controls.Add(txtUnitName);
            panel1.Controls.Add(lblUnitName);
            panel1.Controls.Add(lblUnitInfo);
            panel1.Location = new Point(8, 76);
            panel1.Name = "panel1";
            panel1.Size = new Size(406, 570);
            panel1.TabIndex = 42;
            // 
            // lblUnitInfo
            // 
            lblUnitInfo.AutoSize = true;
            lblUnitInfo.Font = new Font("Georgia", 18F);
            lblUnitInfo.Location = new Point(16, 12);
            lblUnitInfo.Name = "lblUnitInfo";
            lblUnitInfo.Size = new Size(195, 29);
            lblUnitInfo.TabIndex = 43;
            lblUnitInfo.Text = "Unit Information";
            // 
            // lblGreenInfo
            // 
            lblGreenInfo.AutoSize = true;
            lblGreenInfo.BackColor = Color.Transparent;
            lblGreenInfo.Font = new Font("Georgia", 18F);
            lblGreenInfo.ForeColor = Color.DarkGreen;
            lblGreenInfo.Location = new Point(69, 12);
            lblGreenInfo.Name = "lblGreenInfo";
            lblGreenInfo.Size = new Size(142, 29);
            lblGreenInfo.TabIndex = 44;
            lblGreenInfo.Text = "Information";
            // 
            // lblUnitName
            // 
            lblUnitName.AutoSize = true;
            lblUnitName.Font = new Font("Segoe UI", 9.75F);
            lblUnitName.Location = new Point(19, 54);
            lblUnitName.Name = "lblUnitName";
            lblUnitName.Size = new Size(70, 17);
            lblUnitName.TabIndex = 45;
            lblUnitName.Text = "Unit Name";
            // 
            // txtUnitName
            // 
            txtUnitName.Location = new Point(19, 74);
            txtUnitName.MaxLength = 80;
            txtUnitName.Name = "txtUnitName";
            txtUnitName.Size = new Size(365, 23);
            txtUnitName.TabIndex = 46;
            // 
            // lblUnitNameError
            // 
            lblUnitNameError.Font = new Font("Segoe UI", 8F);
            lblUnitNameError.ForeColor = Color.Crimson;
            lblUnitNameError.Location = new Point(19, 98);
            lblUnitNameError.Name = "lblUnitNameError";
            lblUnitNameError.Size = new Size(365, 24);
            lblUnitNameError.TabIndex = 61;
            lblUnitNameError.Visible = false;
            // 
            // lblLocation
            // 
            lblLocation.AutoSize = true;
            lblLocation.Font = new Font("Segoe UI", 9.75F);
            lblLocation.Location = new Point(19, 126);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(57, 17);
            lblLocation.TabIndex = 47;
            lblLocation.Text = "Location";
            // 
            // txtLocation
            // 
            txtLocation.Location = new Point(19, 146);
            txtLocation.MaxLength = 120;
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new Size(365, 23);
            txtLocation.TabIndex = 48;
            // 
            // lblLocationError
            // 
            lblLocationError.Font = new Font("Segoe UI", 8F);
            lblLocationError.ForeColor = Color.Crimson;
            lblLocationError.Location = new Point(19, 170);
            lblLocationError.Name = "lblLocationError";
            lblLocationError.Size = new Size(365, 24);
            lblLocationError.TabIndex = 62;
            lblLocationError.Visible = false;
            // 
            // lblMonthlyRent
            // 
            lblMonthlyRent.AutoSize = true;
            lblMonthlyRent.Font = new Font("Segoe UI", 9.75F);
            lblMonthlyRent.Location = new Point(19, 200);
            lblMonthlyRent.Name = "lblMonthlyRent";
            lblMonthlyRent.Size = new Size(155, 17);
            lblMonthlyRent.TabIndex = 49;
            lblMonthlyRent.Text = "Monthly Rent (Max ₱20k)";
            // 
            // txtMonthlyRent
            // 
            txtMonthlyRent.Location = new Point(19, 220);
            txtMonthlyRent.MaxLength = 10;
            txtMonthlyRent.Name = "txtMonthlyRent";
            txtMonthlyRent.Size = new Size(172, 23);
            txtMonthlyRent.TabIndex = 50;
            // 
            // lblRentError
            // 
            lblRentError.Font = new Font("Segoe UI", 8F);
            lblRentError.ForeColor = Color.Crimson;
            lblRentError.Location = new Point(19, 244);
            lblRentError.Name = "lblRentError";
            lblRentError.Size = new Size(175, 34);
            lblRentError.TabIndex = 63;
            lblRentError.Visible = false;
            // 
            // lblUnitType
            // 
            lblUnitType.AutoSize = true;
            lblUnitType.Font = new Font("Segoe UI", 9.75F);
            lblUnitType.Location = new Point(212, 200);
            lblUnitType.Name = "lblUnitType";
            lblUnitType.Size = new Size(62, 17);
            lblUnitType.TabIndex = 51;
            lblUnitType.Text = "Unit Type";
            // 
            // cmbUnitType
            // 
            cmbUnitType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUnitType.FormattingEnabled = true;
            cmbUnitType.Items.AddRange(new object[] { "Apartment", "Dorm Room", "Custom..." });
            cmbUnitType.Location = new Point(212, 220);
            cmbUnitType.Name = "cmbUnitType";
            cmbUnitType.Size = new Size(172, 23);
            cmbUnitType.TabIndex = 52;
            // 
            // lblUnitTypeError
            // 
            lblUnitTypeError.Font = new Font("Segoe UI", 8F);
            lblUnitTypeError.ForeColor = Color.Crimson;
            lblUnitTypeError.Location = new Point(212, 244);
            lblUnitTypeError.Name = "lblUnitTypeError";
            lblUnitTypeError.Size = new Size(175, 34);
            lblUnitTypeError.TabIndex = 64;
            lblUnitTypeError.Visible = false;
            // 
            // lblCustomUnitType
            // 
            lblCustomUnitType.AutoSize = true;
            lblCustomUnitType.Font = new Font("Segoe UI", 9.75F);
            lblCustomUnitType.Location = new Point(212, 280);
            lblCustomUnitType.Name = "lblCustomUnitType";
            lblCustomUnitType.Size = new Size(118, 17);
            lblCustomUnitType.TabIndex = 58;
            lblCustomUnitType.Text = "Custom Unit Type";
            lblCustomUnitType.Visible = false;
            // 
            // txtCustomUnitType
            // 
            txtCustomUnitType.Location = new Point(212, 300);
            txtCustomUnitType.MaxLength = 40;
            txtCustomUnitType.Name = "txtCustomUnitType";
            txtCustomUnitType.Size = new Size(172, 23);
            txtCustomUnitType.TabIndex = 59;
            txtCustomUnitType.Visible = false;
            // 
            // lblOwnerName
            // 
            lblOwnerName.AutoSize = true;
            lblOwnerName.Font = new Font("Segoe UI", 9.75F);
            lblOwnerName.Location = new Point(19, 332);
            lblOwnerName.Name = "lblOwnerName";
            lblOwnerName.Size = new Size(84, 17);
            lblOwnerName.TabIndex = 56;
            lblOwnerName.Text = "Owner Name";
            // 
            // txtOwnerName
            // 
            txtOwnerName.Location = new Point(19, 352);
            txtOwnerName.MaxLength = 80;
            txtOwnerName.Name = "txtOwnerName";
            txtOwnerName.Size = new Size(365, 23);
            txtOwnerName.TabIndex = 57;
            // 
            // lblOwnerError
            // 
            lblOwnerError.Font = new Font("Segoe UI", 8F);
            lblOwnerError.ForeColor = Color.Crimson;
            lblOwnerError.Location = new Point(19, 376);
            lblOwnerError.Name = "lblOwnerError";
            lblOwnerError.Size = new Size(365, 24);
            lblOwnerError.TabIndex = 65;
            lblOwnerError.Visible = false;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 9.75F);
            lblDescription.Location = new Point(19, 406);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(195, 17);
            lblDescription.TabIndex = 53;
            lblDescription.Text = "Description (optional, max 200)";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(19, 426);
            txtDescription.MaxLength = 200;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(365, 23);
            txtDescription.TabIndex = 54;
            // 
            // lblDescriptionError
            // 
            lblDescriptionError.Font = new Font("Segoe UI", 8F);
            lblDescriptionError.ForeColor = Color.Crimson;
            lblDescriptionError.Location = new Point(19, 450);
            lblDescriptionError.Name = "lblDescriptionError";
            lblDescriptionError.Size = new Size(365, 22);
            lblDescriptionError.TabIndex = 66;
            lblDescriptionError.Visible = false;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Segoe UI", 9.75F);
            btnCancel.ForeColor = Color.DarkGreen;
            btnCancel.Location = new Point(19, 490);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(172, 34);
            btnCancel.TabIndex = 55;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnPostUnit
            // 
            btnPostUnit.BackColor = Color.DarkGreen;
            btnPostUnit.Font = new Font("Segoe UI", 9.75F);
            btnPostUnit.ForeColor = Color.White;
            btnPostUnit.Location = new Point(212, 490);
            btnPostUnit.Name = "btnPostUnit";
            btnPostUnit.Size = new Size(172, 34);
            btnPostUnit.TabIndex = 56;
            btnPostUnit.Text = "Post Unit";
            btnPostUnit.UseVisualStyleBackColor = false;
            // 
            // Add_Units
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(424, 660);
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
        private Label lblLocationError;
        private Label lblGreenInfo;
        private TextBox txtUnitName;
        private Label lblUnitName;
        private Label lblUnitNameError;
        private Label lblUnitInfo;
        private Label lblUnitType;
        private Label lblUnitTypeError;
        private Label lblMonthlyRent;
        private Label lblRentError;
        private Label lblCustomUnitType;
        private TextBox txtCustomUnitType;
        private Label lblOwnerName;
        private TextBox txtOwnerName;
        private Label lblOwnerError;
        private Label lblDescription;
        private Label lblDescriptionError;
        private ComboBox cmbUnitType;
        private TextBox txtMonthlyRent;
        private Button btnPostUnit;
        private Button btnCancel;
        private TextBox txtDescription;
    }
}