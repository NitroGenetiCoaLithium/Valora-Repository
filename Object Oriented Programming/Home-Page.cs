using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Object_Oriented_Programming
{
    public partial class Form3 : Form
    {
        // SAVE STATUS
        private readonly bool[] _isSaved = new bool[4];

        private readonly Panel[] _apartmentPanels;
        private readonly PictureBox[] _lineIcons;
        private readonly PictureBox[] _fillIcons;

        // SAVED APARTMENTS
        public static List<Panel> SavedProperties { get; } =
            new List<Panel>();

        // CURRENT HOME FORM
        public static Form3 CurrentHomeForm { get; private set; }

        public Form3()
        {
            InitializeComponent();

            CurrentHomeForm = this;

            _apartmentPanels = new[]
            {
                pnlApartment1,
                pnlApartment2,
                pnlApartment3,
                pnlApartment4
            };

            _lineIcons = new[]
            {
                pctSaveLine1,
                pctSaveLine2,
                pctSaveLine3,
                pctSaveLine4
            };

            _fillIcons = new[]
            {
                pctSaveFill1,
                pctSaveFill2,
                pctSaveFill3,
                pctSaveFill4
            };

            ApplyRoundedShapes();
            InitializeSaveIcons();
            WireRentButtons();
        }

        // CONNECT RENT BUTTONS
        private void WireRentButtons()
        {
            btnRent1.Click -= btnRent1_Click;
            btnRent1.Click += btnRent1_Click;

            btnRent2.Click -= btnRent2_Click;
            btnRent2.Click += btnRent2_Click;

            btnRent3.Click -= btnRent3_Click;
            btnRent3.Click += btnRent3_Click;

            btnRent4.Click -= btnRent4_Click;
            btnRent4.Click += btnRent4_Click;
        }

        // APPLY ROUNDED SHAPES
        private void ApplyRoundedShapes()
        {
            RoundControl(pctFurnitureHome, 20);

            foreach (Panel panel in _apartmentPanels)
            {
                RoundControl(panel, 20);
            }

            foreach (Button button in new[]
            {
                btnRent1,
                btnRent2,
                btnRent3,
                btnRent4,
                btnRentalHistory,
                btnSavedProperties
            })
            {
                RoundControl(button, 20);
            }
        }

        // INITIALIZE HEART ICONS
        private void InitializeSaveIcons()
        {
            for (int i = 0; i < _isSaved.Length; i++)
            {
                _isSaved[i] = SavedProperties.Contains(
                    _apartmentPanels[i]);

                _lineIcons[i].Visible = !_isSaved[i];
                _fillIcons[i].Visible = _isSaved[i];
            }
        }

        // ROUND CONTROL
        private void RoundControl(Control control, int radius)
        {
            if (control == null ||
                control.Width <= 0 ||
                control.Height <= 0)
            {
                return;
            }

            int diameter = Math.Min(
                radius * 2,
                Math.Min(control.Width, control.Height));

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(0, 0, diameter, diameter, 180, 90);

                path.AddArc(
                    control.Width - diameter,
                    0,
                    diameter,
                    diameter,
                    270,
                    90);

                path.AddArc(
                    control.Width - diameter,
                    control.Height - diameter,
                    diameter,
                    diameter,
                    0,
                    90);

                path.AddArc(
                    0,
                    control.Height - diameter,
                    diameter,
                    diameter,
                    90,
                    90);

                path.CloseFigure();

                if (control.Region != null)
                {
                    control.Region.Dispose();
                }

                control.Region = new Region(path);
            }
        }

        // OPEN COMPUTATION PAGE
        private void OpenComputationPage(
            string propertyName,
            string location,
            string rawRentText)
        {
            PropertyListingBase listing =
                new StandardFeaturedProperty(
                    propertyName,
                    location,
                    rawRentText);

            Computation_Page computationForm =
                new Computation_Page(
                    listing.PropertyName,
                    listing.Location,
                    listing.MonthlyRent);

            computationForm.Show();
            this.Hide();
        }

        // RENT BUTTON 1
        private void btnRent1_Click(object sender, EventArgs e)
        {
            OpenComputationPage(
                "Simple Apartment",
                "Galas St., Bignay",
                "₱8,000/month");
        }

        // RENT BUTTON 2
        private void btnRent2_Click(object sender, EventArgs e)
        {
            OpenComputationPage(
                "Cozy Apartment Unit",
                "La Mesa St. Ugong",
                "₱10k/month");
        }

        // RENT BUTTON 3
        private void btnRent3_Click(object sender, EventArgs e)
        {
            OpenComputationPage(
                "Spacious 2RB Unit",
                "Balangkas Bukid Subd",
                "₱8,500/month");
        }

        // RENT BUTTON 4
        private void btnRent4_Click(object sender, EventArgs e)
        {
            OpenComputationPage(
                "Modern Apartment",
                "Gumamela St. Marulas",
                "₱11,500/month");
        }

        // SAVE OR UNSAVE APARTMENT
        private void ToggleSaveByIndex(int index)
        {
            if (index < 0 || index >= _isSaved.Length)
            {
                return;
            }

            Panel property = _apartmentPanels[index];

            if (!_isSaved[index])
            {
                if (!SavedProperties.Contains(property))
                {
                    SavedProperties.Add(property);
                }

                _isSaved[index] = true;

                _lineIcons[index].Visible = false;
                _fillIcons[index].Visible = true;
            }
            else
            {
                SavedProperties.Remove(property);

                _isSaved[index] = false;

                _lineIcons[index].Visible = true;
                _fillIcons[index].Visible = false;
            }
        }

        // RESET HEART WHEN UNSAVED
        public void ResetSaveStatus(Panel property)
        {
            int index = Array.IndexOf(
                _apartmentPanels,
                property);

            if (index < 0)
            {
                return;
            }

            _isSaved[index] = false;

            _lineIcons[index].Visible = true;
            _fillIcons[index].Visible = false;
        }

        // HEART ICON EVENTS
        private void pctSaveLine1_Click(object sender, EventArgs e)
        {
            ToggleSaveByIndex(0);
        }

        private void pctSaveFill1_Click(object sender, EventArgs e)
        {
            ToggleSaveByIndex(0);
        }

        private void pctSaveLine2_Click(object sender, EventArgs e)
        {
            ToggleSaveByIndex(1);
        }

        private void pctSaveFill2_Click(object sender, EventArgs e)
        {
            ToggleSaveByIndex(1);
        }

        private void pctSaveLine3_Click(object sender, EventArgs e)
        {
            ToggleSaveByIndex(2);
        }

        private void pctSaveFill3_Click(object sender, EventArgs e)
        {
            ToggleSaveByIndex(2);
        }

        private void pctSaveLine4_Click(object sender, EventArgs e)
        {
            ToggleSaveByIndex(3);
        }

        private void pctSaveFill4_Click(object sender, EventArgs e)
        {
            ToggleSaveByIndex(3);
        }

        // OPEN SAVED APARTMENTS
        private void pctFavoritesIcon_Click(object sender, EventArgs e)
        {
            Saved_Appartment_page savedPage =
                new Saved_Appartment_page();

            savedPage.Show();
            this.Hide();
        }

        // SAVED PROPERTIES BUTTON
        private void btnSavedProperties_Click(object sender, EventArgs e)
        {
            Saved_Appartment_page savedPage =
                new Saved_Appartment_page();

            savedPage.Show();
            this.Hide();
        }

        // SETTINGS
        private void pctSettingsIcon_Click(object sender, EventArgs e)
        {
            Setting settingForm = new Setting();

            settingForm.Show();
            this.Hide();
        }

        // RENTAL HISTORY
        private void btnRentalHistory_Click(object sender, EventArgs e)
        {
            History_Page historyPage =
                new History_Page();

            historyPage.Show();
            this.Hide();
        }

        // LOG OUT
        private void btnLogOut_Click(object sender, EventArgs e)
        {
            DatabaseInitializer.LogoutUser();
            RecordHistoryRepository.SyncActiveStatusWithLogInfos();

            Form1 loginForm = new Form1();

            loginForm.Show();
            this.Hide();
        }
    }
}