
using System;
using System.Globalization;
using System.Windows.Forms;

namespace Object_Oriented_Programming
{
    public partial class Computation_Page : Form
    {
        private readonly string _propertyName;
        private readonly string _location;
        private readonly decimal _monthlyRent;

        public Computation_Page() : this("Unit Name", "Unit Location", 8000m)
        {
        }
        private void pctBackIcon_Click(object sender, EventArgs e)
        {
            ReturnToHome();
        }
        public Computation_Page(string propertyName, string location, decimal monthlyRent)
        {
            InitializeComponent();

            _propertyName = string.IsNullOrWhiteSpace(propertyName)
                ? "Unit Name"
                : propertyName.Trim();

            _location = string.IsNullOrWhiteSpace(location)
                ? "Unit Location"
                : location.Trim();

            _monthlyRent = monthlyRent < 0m ? 0m : monthlyRent;

            DisplayPropertyDetails();
            WireEvents();
            Recalculate();
        }

        // =========================
        // CALENDAR EVENT
        // =========================
        private void cldMoveInDate_DateChanged(object sender, DateRangeEventArgs e)
        {
            Recalculate();
        }

        // =========================
        // COMPUTATION STRATEGY
        // =========================
        private PropertyListingBase CreateComputationStrategy(int durationMonths)
        {
            string rentText = _monthlyRent.ToString(CultureInfo.InvariantCulture);

            return durationMonths >= 6
                ? new ExtendedStayProperty(_propertyName, _location, rentText)
                : new StandardFeaturedProperty(_propertyName, _location, rentText);
        }

        // =========================
        // DISPLAY PROPERTY DETAILS
        // =========================
        private void DisplayPropertyDetails()
        {
            SetControlText("lblPropertyNameValue", _propertyName);
            SetControlText("lblLocationValue", _location);
            SetControlText("lblUnitMonthlyRentValue", FormatPeso(_monthlyRent) + "/month");
        }

        // =========================
        // CONNECT EVENTS
        // =========================
        private void WireEvents()
        {
            TextBox txtDuration =
                FindControl<TextBox>("txtRentalDuration");

            TextBox txtOccupants =
                FindControl<TextBox>("txtNumberOfOccupants");

            MonthCalendar calMoveIn =
                FindControl<MonthCalendar>("mcMoveInDate");

            Button btnReserveAction =
                FindControl<Button>("btnReserve");

            // BACK ICON: pctBackIcon
            Control backControl =
                FindControlRecursive(this, "pctBackIcon");

            if (backControl != null)
            {
                backControl.Click -= BackControl_Click;
                backControl.Click += BackControl_Click;
                backControl.Cursor = Cursors.Hand;
            }

            // RENTAL DURATION
            if (txtDuration != null)
            {
                txtDuration.TextChanged -= RentalInput_Changed;
                txtDuration.TextChanged += RentalInput_Changed;
            }

            // NUMBER OF OCCUPANTS
            if (txtOccupants != null)
            {
                txtOccupants.TextChanged -= RentalInput_Changed;
                txtOccupants.TextChanged += RentalInput_Changed;
            }

            // MOVE-IN DATE
            if (calMoveIn != null)
            {
                calMoveIn.DateChanged -= MoveInDate_Changed;
                calMoveIn.DateChanged += MoveInDate_Changed;
            }

            // RESERVE BUTTON
            if (btnReserveAction != null)
            {
                btnReserveAction.Click -= ReserveButton_Click;
                btnReserveAction.Click += ReserveButton_Click;
            }
        }

        // =========================
        // INPUT EVENT HANDLERS
        // =========================
        private void RentalInput_Changed(object sender, EventArgs e)
        {
            Recalculate();
        }

        private void MoveInDate_Changed(object sender, DateRangeEventArgs e)
        {
            Recalculate();
        }

        private void ReserveButton_Click(object sender, EventArgs e)
        {
            ShowReservationSummary();
        }

        // =========================
        // BACK TO HOME
        // =========================
        private void BackControl_Click(object sender, EventArgs e)
        {
            ReturnToHome();
        }

        private void btnBackToHome_Click(object sender, EventArgs e)
        {
            ReturnToHome();
        }

        private void ReturnToHome()
        {
            Form home = Application.OpenForms["Home_Page"];

            if (home == null)
                home = Application.OpenForms["HomePage"];

            if (home == null)
                home = Application.OpenForms["Form3"];

            if (home != null && !home.IsDisposed)
            {
                home.Show();
                home.WindowState = FormWindowState.Normal;
                home.Activate();

                this.Hide();
            }
            else
            {
                MessageBox.Show(
                    "Home Page is not currently open. Check the Home Page form name.",
                    "Navigation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        // =========================
        // RECALCULATE PAYMENT
        // =========================
        private void Recalculate()
        {
            TextBox txtDuration =
                FindControl<TextBox>("txtRentalDuration");

            TextBox txtOccupants =
                FindControl<TextBox>("txtNumberOfOccupants");

            int durationMonths = ParsePositiveInt(
                txtDuration != null ? txtDuration.Text : "1", 1);

            int occupants = ParsePositiveInt(
                txtOccupants != null ? txtOccupants.Text : "1", 1);

            PropertyListingBase strategy =
                CreateComputationStrategy(durationMonths);

            decimal totalInitial =
                strategy.ComputeInitialPayment(durationMonths, occupants);

            decimal monthlyRentAmount = _monthlyRent;
            decimal securityDepositAmount = _monthlyRent;

            decimal advancePaymentAmount =
                totalInitial - monthlyRentAmount - securityDepositAmount;

            if (advancePaymentAmount < 0m)
                advancePaymentAmount = 0m;

            SetControlText("label1", FormatPeso(monthlyRentAmount));
            SetControlText("label2", FormatPeso(securityDepositAmount));
            SetControlText("label3", FormatPeso(advancePaymentAmount));
            SetControlText("lblTotalPrice", FormatPeso(totalInitial));
        }

        // =========================
        // RESERVATION SUMMARY
        // =========================
        private void ShowReservationSummary()
        {
            TextBox txtDuration =
                FindControl<TextBox>("txtRentalDuration");

            TextBox txtOccupants =
                FindControl<TextBox>("txtNumberOfOccupants");

            MonthCalendar calMoveIn =
                FindControl<MonthCalendar>("mcMoveInDate");

            int durationMonths = ParsePositiveInt(
                txtDuration != null ? txtDuration.Text : "1", 1);

            int occupants = ParsePositiveInt(
                txtOccupants != null ? txtOccupants.Text : "1", 1);

            DateTime moveInDate =
                calMoveIn != null
                    ? calMoveIn.SelectionStart
                    : DateTime.Today;

            PropertyListingBase strategy =
                CreateComputationStrategy(durationMonths);

            decimal totalInitial =
                strategy.ComputeInitialPayment(durationMonths, occupants);

            MessageBox.Show(
                $"Property: {_propertyName}\n" +
                $"Location: {_location}\n" +
                $"Monthly Rent: {FormatPeso(_monthlyRent)}\n" +
                $"Rental Duration: {durationMonths} month(s)\n" +
                $"Number of Occupants: {occupants}\n" +
                $"Move-In Date: {moveInDate:MMM dd, yyyy}\n" +
                $"Estimated Initial Payment: {FormatPeso(totalInitial)}",

                "Reservation Summary",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // =========================
        // CONTROL HELPER METHODS
        // =========================
        private void SetControlText(string controlName, string value)
        {
            Control found =
                FindControlRecursive(this, controlName);

            if (found != null)
                found.Text = value;
        }

        private T FindControl<T>(string controlName) where T : Control
        {
            return FindControlRecursive(this, controlName) as T;
        }

        private static Control FindControlRecursive(Control parent, string name)
        {
            if (parent == null)
                return null;

            foreach (Control child in parent.Controls)
            {
                if (string.Equals(child.Name, name, StringComparison.Ordinal))
                    return child;

                Control nested =
                    FindControlRecursive(child, name);

                if (nested != null)
                    return nested;
            }

            return null;
        }

        // =========================
        // VALIDATION
        // =========================
        private static int ParsePositiveInt(string text, int fallback)
        {
            if (int.TryParse(
                text != null ? text.Trim() : string.Empty,
                out int value) && value > 0)
            {
                return value;
            }

            return fallback;
        }

        // =========================
        // PESO FORMATTING
        // =========================
        private static string FormatPeso(decimal amount)
        {
            return "₱" + amount.ToString("N2", CultureInfo.InvariantCulture);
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
