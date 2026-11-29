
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
    public partial class Form3 : Form
    {
        // Save status for each apartment
        private bool isSaved1 = false;
        private bool isSaved2 = false;
        private bool isSaved3 = false;
        private bool isSaved4 = false;

        // List of saved apartments
        public static List<Panel> SavedProperties = new List<Panel>();

        public Form3()
        {
            InitializeComponent();

            // Rounded picture box
            RoundPictureBox(pctFurnitureHome, 20);

            // Rounded apartment panels
            RoundPanel(pnlApartment1, 20);
            RoundPanel(pnlApartment2, 20);
            RoundPanel(pnlApartment3, 20);
            RoundPanel(pnlApartment4, 20);

            // Rounded Rent buttons
            RoundButton(btnRent1, 20);
            RoundButton(btnRent2, 20);
            RoundButton(btnRent3, 20);
            RoundButton(btnRent4, 20);

            // Default save icon visibility
            pctSaveLine1.Visible = true;
            pctSaveFill1.Visible = false;

            pctSaveLine2.Visible = true;
            pctSaveFill2.Visible = false;

            pctSaveLine3.Visible = true;
            pctSaveFill3.Visible = false;

            pctSaveLine4.Visible = true;
            pctSaveFill4.Visible = false;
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

        // ROUND PICTUREBOX
        private void RoundPictureBox(PictureBox pictureBox, int radius)
        {
            GraphicsPath path = new GraphicsPath();

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(pictureBox.Width - radius, 0,
                radius, radius, 270, 90);
            path.AddArc(pictureBox.Width - radius,
                pictureBox.Height - radius,
                radius, radius, 0, 90);
            path.AddArc(0, pictureBox.Height - radius,
                radius, radius, 90, 90);

            path.CloseFigure();

            pictureBox.Region = new Region(path);
            path.Dispose();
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

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            Form1 LogInForm = new Form1();
            LogInForm.Show();

            this.Hide();
        }

        // GENERAL SAVE METHOD
        private void ToggleSave(
            Panel property,
            PictureBox lineIcon,
            PictureBox fillIcon,
            ref bool isSaved)
        {
            if (isSaved == false)
            {
                if (!SavedProperties.Contains(property))
                {
                    SavedProperties.Add(property);
                }

                isSaved = true;

                lineIcon.Visible = false;
                fillIcon.Visible = true;
            }
            else
            {
                SavedProperties.Remove(property);

                isSaved = false;

                lineIcon.Visible = true;
                fillIcon.Visible = false;
            }
        }

        // APARTMENT 1
        private void pctSaveLine1_Click(object sender, EventArgs e)
        {
            ToggleSave(pnlApartment1, pctSaveLine1,
                pctSaveFill1, ref isSaved1);
        }

        private void pctSaveFill1_Click(object sender, EventArgs e)
        {
            ToggleSave(pnlApartment1, pctSaveLine1,
                pctSaveFill1, ref isSaved1);
        }

        // APARTMENT 2
        private void pctSaveLine2_Click(object sender, EventArgs e)
        {
            ToggleSave(pnlApartment2, pctSaveLine2,
                pctSaveFill2, ref isSaved2);
        }

        private void pctSaveFill2_Click(object sender, EventArgs e)
        {
            ToggleSave(pnlApartment2, pctSaveLine2,
                pctSaveFill2, ref isSaved2);
        }

        // APARTMENT 3
        private void pctSaveLine3_Click(object sender, EventArgs e)
        {
            ToggleSave(pnlApartment3, pctSaveLine3,
                pctSaveFill3, ref isSaved3);
        }

        private void pctSaveFill3_Click(object sender, EventArgs e)
        {
            ToggleSave(pnlApartment3, pctSaveLine3,
                pctSaveFill3, ref isSaved3);
        }

        // APARTMENT 4
        private void pctSaveLine4_Click(object sender, EventArgs e)
        {
            ToggleSave(pnlApartment4, pctSaveLine4,
                pctSaveFill4, ref isSaved4);
        }

        private void pctSaveFill4_Click(object sender, EventArgs e)
        {
            ToggleSave(pnlApartment4, pctSaveLine4,
                pctSaveFill4, ref isSaved4);
        }

        private void pctSettingsIcon_Click(object sender, EventArgs e)
        {

            Setting settingForm = new Setting();

            settingForm.Show();
            this.Hide();
        }
    }
}
