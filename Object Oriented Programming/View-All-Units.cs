using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Object_Oriented_Programming
{
    public partial class View_All_Units : Form
    {
        public static List<Panel> AllUnits =
            new List<Panel>();

        public View_All_Units()
        {
            InitializeComponent();

            pnlAllUnits.AutoScroll = true;

            btnAddUnit.Click += btnAddUnit_Click;
            pctBackIcon.Click += pctBackIcon_Click;

            DisplayAllUnits();
        }

        // DISPLAY ALL POSTED UNITS
        public void DisplayAllUnits()
        {
            pnlAllUnits.Controls.Clear();

            if (AllUnits.Count == 0)
            {
                Label lblEmpty =
                    new Label();

                lblEmpty.Text =
                    "No units posted yet.";

                lblEmpty.Font =
                    new Font(
                        "Segoe UI",
                        12,
                        FontStyle.Regular);

                lblEmpty.ForeColor =
                    Color.Gray;

                lblEmpty.AutoSize =
                    true;

                lblEmpty.Location =
                    new Point(20, 20);

                pnlAllUnits.Controls.Add(
                    lblEmpty);

                return;
            }

            int y = 10;

            foreach (Panel unit in AllUnits)
            {
                unit.Size =
                    new Size(1038, 78);

                unit.Location =
                    new Point(0, y);

                pnlAllUnits.Controls.Add(unit);

                y += 93;
            }
        }

        // ADD UNIT
        private void btnAddUnit_Click(
            object sender,
            EventArgs e)
        {
            Add_Units addUnit =
                new Add_Units();

            addUnit.ShowDialog();

            DisplayAllUnits();
        }

        // BACK TO HOME
        private void pctBackIcon_Click(
            object sender,
            EventArgs e)
        {
            if (Application.OpenForms[
                "Form3"] is Form3 home)
            {
                home.Show();
            }

            Close();
        }
    }
}