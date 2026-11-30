using System;
using System.Drawing;
using System.Windows.Forms;

namespace Object_Oriented_Programming
{
    public partial class Add_Units : Form
    {
        public Add_Units()
        {
            InitializeComponent();

            btnPostUnit.Click += btnPostUnit_Click;
            btnCancel.Click += btnCancel_Click;
        }

        private void btnPostUnit_Click(object sender, EventArgs e)
        {
            if (txtUnitName.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Please enter the unit name.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtUnitName.Focus();
                return;
            }

            if (txtLocation.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Please enter the location.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtLocation.Focus();
                return;
            }

            decimal monthlyRent;

            if (!decimal.TryParse(
                txtMonthlyRent.Text.Trim(),
                out monthlyRent))
            {
                MessageBox.Show(
                    "Please enter a valid monthly rent.",
                    "Invalid Rent",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtMonthlyRent.Focus();
                return;
            }

            if (monthlyRent <= 0)
            {
                MessageBox.Show(
                    "Monthly rent must be greater than 0.",
                    "Invalid Rent",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtMonthlyRent.Focus();
                return;
            }

            if (cmbUnitType.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please select a unit type.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                cmbUnitType.Focus();
                return;
            }

            Panel newUnit = new Panel();

            newUnit.Size = new Size(1038, 78);
            newUnit.BackColor = Color.White;

            // UNIT NAME
            Label lblName = new Label();

            lblName.Text = txtUnitName.Text.Trim();
            lblName.Font = new Font(
                "Segoe UI",
                12,
                FontStyle.Bold);

            lblName.ForeColor = Color.DarkGreen;
            lblName.AutoSize = true;
            lblName.Location = new Point(20, 10);

            // LOCATION
            Label lblLocation = new Label();

            lblLocation.Text = txtLocation.Text.Trim();
            lblLocation.Font = new Font(
                "Segoe UI",
                9.75F);

            lblLocation.ForeColor = Color.DimGray;
            lblLocation.AutoSize = true;
            lblLocation.Location = new Point(20, 39);

            // UNIT TYPE
            Label lblType = new Label();

            lblType.Text = cmbUnitType.Text;
            lblType.Font = new Font(
                "Segoe UI",
                9.75F);

            lblType.ForeColor = Color.DimGray;
            lblType.AutoSize = true;
            lblType.Location = new Point(400, 29);

            // MONTHLY RENT
            Label lblRent = new Label();

            lblRent.Text =
                "₱" + monthlyRent.ToString("N2") + " / month";

            lblRent.Font = new Font(
                "Segoe UI",
                10,
                FontStyle.Bold);

            lblRent.ForeColor = Color.DarkGreen;
            lblRent.AutoSize = true;
            lblRent.Location = new Point(570, 29);

            // DESCRIPTION
            if (txtDescription.Text.Trim() != "")
            {
                Label lblDescription = new Label();

                lblDescription.Text =
                    txtDescription.Text.Trim();

                lblDescription.Font =
                    new Font("Segoe UI", 8.5F);

                lblDescription.ForeColor =
                    Color.Gray;

                lblDescription.AutoSize = true;

                lblDescription.Location =
                    new Point(400, 50);

                newUnit.Controls.Add(
                    lblDescription);
            }

            // RENT BUTTON
            Button btnRent = new Button();

            btnRent.Text = "Rent";
            btnRent.Size = new Size(75, 30);
            btnRent.Location = new Point(760, 23);

            btnRent.BackColor =
                Color.DarkGreen;

            btnRent.ForeColor =
                Color.White;

            btnRent.FlatStyle =
                FlatStyle.Flat;

            btnRent.FlatAppearance.BorderSize =
                0;

            btnRent.Cursor =
                Cursors.Hand;

            string propertyName =
                txtUnitName.Text.Trim();

            string location =
                txtLocation.Text.Trim();

            btnRent.Click += (s, args) =>
            {
                Computation_Page computationForm =
                    new Computation_Page(
                        propertyName,
                        location,
                        monthlyRent);

                computationForm.Show();

                if (Application.OpenForms[
                    "View_All_Units"] is View_All_Units currentView)
                {
                    currentView.Hide();
                }
            };

            // DELETE BUTTON
            Button btnDeleteUnit = new Button();

            btnDeleteUnit.Text =
                "Delete Unit";

            btnDeleteUnit.Size =
                new Size(100, 30);

            btnDeleteUnit.Location =
                new Point(850, 23);

            btnDeleteUnit.BackColor =
                Color.Firebrick;

            btnDeleteUnit.ForeColor =
                Color.White;

            btnDeleteUnit.FlatStyle =
                FlatStyle.Flat;

            btnDeleteUnit.FlatAppearance.BorderSize =
                0;

            btnDeleteUnit.Cursor =
                Cursors.Hand;

            btnDeleteUnit.Click += (s, args) =>
            {
                DialogResult result =
                    MessageBox.Show(
                        "Are you sure you want to delete this unit?",
                        "Delete Unit",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    View_All_Units.AllUnits.Remove(
                        newUnit);

                    if (Application.OpenForms[
                        "View_All_Units"] is View_All_Units currentView)
                    {
                        currentView.DisplayAllUnits();
                    }
                }
            };

            // ADD CONTROLS TO PANEL
            newUnit.Controls.Add(lblName);
            newUnit.Controls.Add(lblLocation);
            newUnit.Controls.Add(lblType);
            newUnit.Controls.Add(lblRent);

            newUnit.Controls.Add(btnRent);
            newUnit.Controls.Add(btnDeleteUnit);

            // ADD UNIT TO LIST
            View_All_Units.AllUnits.Add(newUnit);

            MessageBox.Show(
                "Unit posted successfully!",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            Close();
        }

        private void btnCancel_Click(
            object sender,
            EventArgs e)
        {
            Close();
        }
    }
}