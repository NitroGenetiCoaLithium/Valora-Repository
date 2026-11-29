using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;

namespace Object_Oriented_Programming
{
    public partial class Edit_Profile_Page : Form
    {
        public Edit_Profile_Page()
        {
            InitializeComponent();
            RoundButton(btnCancel, 20);
            RoundButton(btnSave, 20);
            RoundPanel(pnlEditProfile, 20);
        }

        // ROUND BUTTON
        private void RoundButton(Button button, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(button.Width - radius, 0,
                radius, radius, 270, 90);
            path.AddArc(button.Width - radius,
                button.Height - radius,
                radius, radius, 0, 90);
            path.AddArc(0, button.Height - radius,
                radius, radius, 90, 90);

            path.CloseFigure();

            button.Region = new Region(path);
            path.Dispose();
        }

        // ROUND PANEL
        private void RoundPanel(Panel panel, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(panel.Width - radius, 0,
                radius, radius, 270, 90);
            path.AddArc(panel.Width - radius,
                panel.Height - radius,
                radius, radius, 0, 90);
            path.AddArc(0, panel.Height - radius,
                radius, radius, 90, 90);

            path.CloseFigure();

            panel.Region = new Region(path);
            path.Dispose();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Setting settingsPage =
                new Setting();

            settingsPage.Show();
            this.Hide();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Setting settingsPage =
                new Setting();

            settingsPage.Show();
            this.Hide();
        }

        private void btnChangePass_Click(object sender, EventArgs e)
        {
            ConfirmPass confirmPassPage =
                new ConfirmPass();

            confirmPassPage.Show();
            this.Hide();
        }
    }
}
