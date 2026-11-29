using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Object_Oriented_Programming
{
    public partial class Done_Page : Form
    {
        public Done_Page()
        {
            InitializeComponent();
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            History_Page historyPage =
                new History_Page();

            historyPage.Show();
            this.Hide();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            Form3 homePage =
                new Form3();

            homePage.Show();
            this.Hide();
        }
    }
}
