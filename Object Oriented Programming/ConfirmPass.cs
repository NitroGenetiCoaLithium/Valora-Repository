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
    public partial class ConfirmPass : Form
    {
        public ConfirmPass()
        {
            InitializeComponent();

            RoundButton(btnCancel, 20);
            RoundButton(btnSave, 20);
            RoundPanel(pnlSignUp, 20);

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

        private void pnlSignUp_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblGreenAccInformation_Click(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Edit_Profile_Page editedPage =
                new Edit_Profile_Page();

            editedPage.Show();
            this.Hide();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Edit_Profile_Page editedPage =
                new Edit_Profile_Page();

            editedPage.Show();
            this.Hide();
        }
    }
}
