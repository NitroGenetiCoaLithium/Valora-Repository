using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Object_Oriented_Programming
{
    public partial class Computation_Page : Form
    {
        public Computation_Page()
        {
            InitializeComponent();
        }

        private void pnlPaymentBreakdown_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cldMoveInDate_DateChanged(object sender, DateRangeEventArgs e)
        {

        }

        private void pctBackIcon_Click(object sender, EventArgs e)
        {
            Form3 homePage =
                new Form3();

            homePage.Show();
            this.Hide();
        }

        private void pctSettingsIcon_Click(object sender, EventArgs e)
        {
            Setting settingsPage =
                new Setting();

            settingsPage.Show();
            this.Hide();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Form3 homePage =
                new Form3();

            homePage.Show();
            this.Hide();
        }

        private void btnReserve_Click(object sender, EventArgs e)
        {
            Done_Page donePage =
                new Done_Page();

            donePage.Show();
            this.Hide();
        }
    }
}
