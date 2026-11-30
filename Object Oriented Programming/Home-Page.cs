using System;
using System.Windows.Forms;

namespace Object_Oriented_Programming
{
    public partial class Form3 : Form
    {
        private readonly HomePageSessionRepository _sessionRepository;
        private readonly FeaturedListingValidator _listingValidator;

        public Form3()
        {
            InitializeComponent();
            _sessionRepository = new HomePageSessionRepository();
            _listingValidator = new FeaturedListingValidator();
        }

        private void OpenComputationForListing(Label nameLabel, Label locationLabel, Label rentLabel)
        {
            decimal monthlyRent = _listingValidator.ParseRentAmount(rentLabel.Text);

            Computation_Page computationForm = new Computation_Page(
                nameLabel.Text,
                locationLabel.Text,
                monthlyRent);

            computationForm.Show();
            this.Hide();
        }

        private void btnRent1_Click(object? sender, EventArgs e)
        {
            OpenComputationForListing(lblSimpleApartment, lblGalasStBignay, lbl8kPerMonth);
        }

        private void btnRent2_Click(object? sender, EventArgs e)
        {
            OpenComputationForListing(lblCozyApartmentUnit, lblLaMesaStUgong, lbl10kPerMonth);
        }

        private void btnRent3_Click(object? sender, EventArgs e)
        {
            OpenComputationForListing(lblSpacious2RBUnit, lblBalangkasBukidSubd, lbl8500PerMonth);
        }

        private void btnRent4_Click(object? sender, EventArgs e)
        {
            OpenComputationForListing(lblModernApartment, lblGumamelaStMarulas, lbl11kPerMonth);
        }

        private void lblViewAll_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(
                "All featured Valora properties are listed below.",
                "Featured Properties",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnLogOut_Click_1(object? sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Log Out",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _sessionRepository.SignOutAndSyncRecords();

                Form1 loginForm = new Form1();
                loginForm.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to complete log out: " + ex.Message,
                    "Log Out Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}