using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Object_Oriented_Programming
{
    public partial class Form3 : Form
    {
        private readonly bool[] _isSaved = new bool[4];

        private readonly Panel[] _apartmentPanels;

        private readonly FeaturedListingValidator _listingValidator;

        private readonly HomePageSessionRepository _sessionRepository;

        // STORE SAVED APARTMENTS
        public static List<Panel> SavedProperties { get; } =
            new List<Panel>();

        // STORE CURRENT HOME PAGE
        public static Form3? CurrentHomeForm { get; private set; }

        public Form3()
        {
            InitializeComponent();

            CurrentHomeForm = this;

            _listingValidator =
                new FeaturedListingValidator(
                    minimumRent: 1000m);

            _sessionRepository =
                new HomePageSessionRepository();

            _apartmentPanels = new[]
            {
                pnlApartment1,
                pnlApartment2,
                pnlApartment3,
                pnlApartment4
            };

            ApplyRoundedShapes();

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

        // APPLY ROUNDED CORNERS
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
                btnTransactionHistory
            })
            {
                RoundControl(button, 20);
            }
        }

        // ROUND A CONTROL
        private void RoundControl(
            Control control,
            int radius)
        {
            if (control == null ||
                control.Width <= 0 ||
                control.Height <= 0)
            {
                return;
            }

            int diameter =
                Math.Min(
                    radius * 2,
                    Math.Min(
                        control.Width,
                        control.Height));

            using GraphicsPath path =
                new GraphicsPath();

            path.AddArc(
                0,
                0,
                diameter,
                diameter,
                180,
                90);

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

            control.Region?.Dispose();

            control.Region =
                new Region(path);
        }

        // OPEN COMPUTATION PAGE
        private void OpenComputationPage(
            string propertyName,
            string location,
            string rawRentText)
        {
            decimal monthlyRent =
                _listingValidator.ParseRentAmount(
                    rawRentText);

            if (!_listingValidator.IsValidListing(
                propertyName,
                location,
                monthlyRent,
                out string errorMessage))
            {
                MessageBox.Show(
                    errorMessage,
                    "Listing Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            Computation_Page computationForm =
                new Computation_Page(
                    propertyName.Trim(),
                    location.Trim(),
                    monthlyRent);

            computationForm.Show();

            this.Hide();
        }

        // RENT BUTTON 1
        private void btnRent1_Click(
            object? sender,
            EventArgs e)
        {
            OpenComputationPage(
                "Simple Apartment",
                "Galas St., Bignay",
                "₱8,000/month");
        }

        // RENT BUTTON 2
        private void btnRent2_Click(
            object? sender,
            EventArgs e)
        {
            OpenComputationPage(
                "Cozy Apartment Unit",
                "La Mesa St. Ugong",
                "₱10k/month");
        }

        // RENT BUTTON 3
        private void btnRent3_Click(
            object? sender,
            EventArgs e)
        {
            OpenComputationPage(
                "Spacious 2RB Unit",
                "Balangkas Bukid Subd",
                "₱8,500/month");
        }

        // RENT BUTTON 4
        private void btnRent4_Click(
            object? sender,
            EventArgs e)
        {
            OpenComputationPage(
                "Modern Apartment",
                "Gumamela St. Marulas",
                "₱11,500/month");
        }

        // TRANSACTION HISTORY
        private void btnTransactionHistory_Click(
            object? sender,
            EventArgs e)
        {
        }

        // LOG OUT
        private void btnLogOut_Click(
            object? sender,
            EventArgs e)
        {
            _sessionRepository.SignOutAndSyncRecords();

            Form1 loginForm =
                new Form1();

            loginForm.Show();

            this.Hide();
        }

        // VIEW ALL UNITS
        private void lblViewAll_Click(object sender,EventArgs e)
        {
            View_All_Units viewAll =new View_All_Units();

            viewAll.Show();
            this.Hide();
        }

        private void btnLogOut_Click_1(object sender, EventArgs e)
        {
            Form1 loginForm = new Form1();

            loginForm.Show();
            this.Hide();
        }
    }
}