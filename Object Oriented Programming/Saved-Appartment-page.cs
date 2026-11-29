
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Object_Oriented_Programming
{
    public partial class Saved_Appartment_page : Form
    {
        // STORE THE CONNECTION BETWEEN SAVED CARDS
        // AND THEIR ORIGINAL APARTMENT PANELS
        private Dictionary<Panel, Panel> savedCardReferences =
            new Dictionary<Panel, Panel>();

        public Saved_Appartment_page()
        {
            InitializeComponent();

            // Enable scrolling
            pnlSavedApartments.AutoScroll = true;

            DisplayFavorites();
        }

        // DISPLAY SAVED APARTMENTS
        private void DisplayFavorites()
        {
            pnlSavedApartments.Controls.Clear();

            savedCardReferences.Clear();

            int y = 10;

            if (Form3.SavedProperties.Count == 0)
            {
                Label lblEmpty = new Label();

                lblEmpty.Text = "No saved apartments yet.";
                lblEmpty.Font = new Font("Segoe UI", 12,
                    FontStyle.Regular);
                lblEmpty.AutoSize = true;
                lblEmpty.Location = new Point(20, 20);

                pnlSavedApartments.Controls.Add(lblEmpty);
                return;
            }

            foreach (Panel property in Form3.SavedProperties)
            {
                Panel savedPanel = new Panel();

                savedPanel.Size = property.Size;
                savedPanel.Location = new Point(10, y);
                savedPanel.BackColor = property.BackColor;
                savedPanel.Cursor = Cursors.Hand;

                // CONNECT SAVED CARD TO ORIGINAL APARTMENT
                savedCardReferences.Add(savedPanel, property);

                // COPY APARTMENT DETAILS
                foreach (Control original in property.Controls)
                {
                    Control copy = null;

                    // COPY LABELS
                    if (original is Label)
                    {
                        Label oldLabel = (Label)original;

                        Label newLabel = new Label();

                        newLabel.Text = oldLabel.Text;
                        newLabel.TextAlign = oldLabel.TextAlign;
                        newLabel.AutoSize = oldLabel.AutoSize;

                        copy = newLabel;
                    }

                    // COPY PICTUREBOXES INCLUDING HEART ICONS
                    else if (original is PictureBox)
                    {
                        PictureBox oldPicture = (PictureBox)original;

                        PictureBox newPicture = new PictureBox();

                        newPicture.Image = oldPicture.Image;
                        newPicture.SizeMode = oldPicture.SizeMode;
                        newPicture.Name = oldPicture.Name;
                        newPicture.Visible = oldPicture.Visible;

                        copy = newPicture;
                    }

                    // COPY RENT BUTTONS
                    else if (original is Button)
                    {
                        Button oldButton = (Button)original;

                        Button newButton = new Button();

                        newButton.Text = oldButton.Text;
                        newButton.FlatStyle = oldButton.FlatStyle;
                        newButton.FlatAppearance.BorderSize =
                            oldButton.FlatAppearance.BorderSize;

                        newButton.ForeColor = oldButton.ForeColor;
                        newButton.BackColor = oldButton.BackColor;
                        newButton.Font = oldButton.Font;
                        newButton.TextAlign = oldButton.TextAlign;

                        copy = newButton;
                    }

                    // APPLY ORIGINAL APPEARANCE
                    if (copy != null)
                    {
                        copy.Location = original.Location;
                        copy.Size = original.Size;
                        copy.Font = original.Font;
                        copy.ForeColor = original.ForeColor;
                        copy.BackColor = original.BackColor;
                        copy.Cursor = Cursors.Hand;

                        savedPanel.Controls.Add(copy);
                    }
                }

                // CLICK THE APARTMENT CARD TO UNSAVE
                savedPanel.Click += (s, e) =>
                {
                    RemoveFavorite(savedPanel);
                };

                // MAKE COPIED LABELS AND PICTURES CLICKABLE
                foreach (Control control in savedPanel.Controls)
                {
                    // Rent buttons should not remove the apartment
                    if (control is Button)
                    {
                        continue;
                    }

                    control.Click += (s, e) =>
                    {
                        RemoveFavorite(savedPanel);
                    };
                }

                pnlSavedApartments.Controls.Add(savedPanel);

                y += savedPanel.Height + 15;
            }
        }

        // REMOVE ONLY THE SELECTED SAVED APARTMENT
        private void RemoveFavorite(Panel savedPanel)
        {
            // CHECK IF THE CARD EXISTS
            if (!savedCardReferences.ContainsKey(savedPanel))
            {
                return;
            }

            // GET THE ORIGINAL APARTMENT PANEL
            Panel originalProperty =
                savedCardReferences[savedPanel];

            // REMOVE FROM SAVED LIST
            Form3.SavedProperties.Remove(originalProperty);

            // RESET HEART ICON ON HOME PAGE
            if (Form3.CurrentHomeForm != null)
            {
                Form3.CurrentHomeForm.ResetSaveStatus(
                    originalProperty);
            }

            // REMOVE ONLY THE SELECTED CARD
            pnlSavedApartments.Controls.Remove(savedPanel);

            savedPanel.Dispose();

            // REMOVE ITS REFERENCE
            savedCardReferences.Remove(savedPanel);

            // UPDATE THE POSITION OF REMAINING CARDS
            int y = 10;

            foreach (Control control in pnlSavedApartments.Controls)
            {
                if (control is Panel)
                {
                    control.Location = new Point(10, y);

                    y += control.Height + 15;
                }
            }

            // SHOW EMPTY MESSAGE IF NO SAVED APARTMENTS REMAIN
            if (Form3.SavedProperties.Count == 0)
            {
                Label lblEmpty = new Label();

                lblEmpty.Text = "No saved apartments yet.";
                lblEmpty.Font = new Font("Segoe UI", 12,
                    FontStyle.Regular);
                lblEmpty.AutoSize = true;
                lblEmpty.Location = new Point(20, 20);

                pnlSavedApartments.Controls.Add(lblEmpty);
            }
        }

        // SCROLL EVENT
        private void Saved_Appartment_page_Scroll(
            object sender, ScrollEventArgs e)
        {
        }

        // BACK TO HOME
        private void pctBackIcon_Click(object sender, EventArgs e)
        {
            if (Form3.CurrentHomeForm != null)
            {
                Form3.CurrentHomeForm.Show();
                Form3.CurrentHomeForm.BringToFront();
            }

            this.Close();
        }
    }
}
