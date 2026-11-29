using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Object_Oriented_Programming
{
    public partial class History_Page : Form
    {
        public History_Page()
        {
            InitializeComponent();
        }

        private void pctSettingsIcon_Click(object sender, EventArgs e)
        {
            Setting settingsPage =
                new Setting();

            settingsPage.Show();
            this.Hide();
        }

        private void pctBackIcon_Click(object sender, EventArgs e)
        {
            Form3 homePage =
                new Form3();

            homePage.Show();
            this.Hide();
        }
    }
}
