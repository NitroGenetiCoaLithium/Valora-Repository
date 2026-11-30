using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Object_Oriented_Programming
{
    public partial class Computation_Page : Form
    {
        private readonly int _unitId;
        private readonly string _propertyName;
        private readonly string _location;
        private readonly decimal _monthlyRent;
        private readonly Rental_Computation_Validation _validator;
        private readonly RecordHistoryRepository _historyRepository;

        private bool _isSyncing = false;
        private bool _isSyncingOccupants = false;

        public Computation_Page()
            : this(0, "Unit Name", "Unit Location", 8000m)
        {
        }

        public Computation_Page(string propertyName, string location, decimal monthlyRent)
            : this(0, propertyName, location, monthlyRent)
        {
        }

        public Computation_Page(int unitId, string propertyName, string location, decimal monthlyRent)
        {
            InitializeComponent();

            pctLogo.BringToFront();
            lblLandPageValora.BringToFront();
            lblLandPageValora.Location = new Point(
                Math.Max(lblLandPageValora.Location.X, pctLogo.Right + 6),
                lblLandPageValora.Location.Y);

            _unitId = unitId;

            _propertyName = string.IsNullOrWhiteSpace(propertyName)
                ? "Unit Name"
                : propertyName.Trim();

            _location = string.IsNullOrWhiteSpace(location)
                ? "Unit Location"
                : location.Trim();

            _monthlyRent = Math.Max(0m, monthlyRent);
            _validator = new Rental_Computation_Validation(_monthlyRent);
            _historyRepository = new RecordHistoryRepository();

            SetupRentalDateAndRateControls();
            DisplayPropertyDetails();
            SetupEvents();

            DateTime startDate = DateTime.Today;
            int initialDays = 7;

            _isSyncing = true;
            try
            {
                dtpStartDate.MinDate = DateTime.Today;
                dtpEndDate.MinDate = DateTime.Today;
                dtpStartDate.Value = startDate;
                dtpEndDate.Value = startDate.AddDays(initialDays - 1);
                txtRentalDuration.Text = initialDays.ToString(CultureInfo.InvariantCulture);
            }
            finally
            {
                _isSyncing = false;
            }

            SetOccupantsText(1);
            Recalculate();
        }

        private void SetupRentalDateAndRateControls()
        {
            lblRentalDuration.Text = "DURATION (DAYS)";
            lblRentalDuration.Location = new Point(268, 52);
            txtRentalDuration.Location = new Point(268, 70);
            txtRentalDuration.Size = new Size(168, 24);
            txtRentalDuration.MaxLength = 3;

            lblNoOfOccupants.Location = new Point(268, 106);
            txtNoOfOccupants.Location = new Point(268, 124);
            txtNoOfOccupants.Size = new Size(168, 24);
            txtNoOfOccupants.MaxLength = 1;
        }

        private void DisplayPropertyDetails()
        {
            lblUnitName.Text = _propertyName;
            lblUnitLocation.Text = _location;
            lblUnitMonthlyRent.Text = FormatPeso(_monthlyRent) + "/month";
        }

        private void SetupEvents()
        {
            dtpStartDate.ValueChanged -= StartOrEndDate_Changed;
            dtpEndDate.ValueChanged -= StartOrEndDate_Changed;
            dtpStartDate.CloseUp -= StartOrEndDate_Changed;
            dtpEndDate.CloseUp -= StartOrEndDate_Changed;
            dtpStartDate.Leave -= StartOrEndDate_Changed;
            dtpEndDate.Leave -= StartOrEndDate_Changed;

            dtpStartDate.ValueChanged += StartOrEndDate_Changed;
            dtpEndDate.ValueChanged += StartOrEndDate_Changed;
            dtpStartDate.CloseUp += StartOrEndDate_Changed;
            dtpEndDate.CloseUp += StartOrEndDate_Changed;
            dtpStartDate.Leave += StartOrEndDate_Changed;
            dtpEndDate.Leave += StartOrEndDate_Changed;

            txtRentalDuration.KeyPress -= TxtRentalDuration_KeyPress;
            txtRentalDuration.TextChanged -= TxtRentalDuration_TextChanged;
            txtRentalDuration.Leave -= TxtRentalDuration_Leave;
            txtRentalDuration.KeyPress += TxtRentalDuration_KeyPress;
            txtRentalDuration.TextChanged += TxtRentalDuration_TextChanged;
            txtRentalDuration.Leave += TxtRentalDuration_Leave;

            txtNoOfOccupants.KeyPress -= TxtNoOfOccupants_KeyPress;
            txtNoOfOccupants.TextChanged -= TxtNoOfOccupants_TextChanged;
            txtNoOfOccupants.Leave -= TxtNoOfOccupants_Leave;
            txtNoOfOccupants.KeyPress += TxtNoOfOccupants_KeyPress;
            txtNoOfOccupants.TextChanged += TxtNoOfOccupants_TextChanged;
            txtNoOfOccupants.Leave += TxtNoOfOccupants_Leave;

            pctBackIcon.Cursor = Cursors.Hand;
            pctSettingsIcon.Cursor = Cursors.Hand;
        }

        private void TxtNoOfOccupants_KeyPress(object? sender, KeyPressEventArgs e)
        {
            _validator.HandleOccupantsKeyPress(txtNoOfOccupants, e);
        }

        private void TxtNoOfOccupants_TextChanged(object? sender, EventArgs e)
        {
            if (_isSyncingOccupants) return;

            string raw = txtNoOfOccupants.Text.Trim();
            if (string.IsNullOrEmpty(raw) || !int.TryParse(raw, out int typedOccupants))
            {
                Recalculate();
                return;
            }

            if (typedOccupants <= 0 || typedOccupants > RentalComputationBase.MaxOccupants)
            {
                _validator.TryValidateOccupants(raw, out int validOccupants, out string errorMessage);

                MessageBox.Show(
                    errorMessage,
                    typedOccupants <= 0 ? "Invalid Occupants (Minimum 1)" : "Exceeds Maximum Occupants (5)",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                SetOccupantsText(validOccupants);
            }

            Recalculate();
        }

        private void TxtNoOfOccupants_Leave(object? sender, EventArgs e)
        {
            if (!_validator.TryValidateOccupants(txtNoOfOccupants.Text, out int validOccupants, out string errorMessage))
            {
                MessageBox.Show(
                    errorMessage,
                    "Invalid Number of Occupants",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                SetOccupantsText(validOccupants);
                Recalculate();
            }
        }

        private void SetOccupantsText(int value)
        {
            _isSyncingOccupants = true;
            try
            {
                txtNoOfOccupants.Text = value.ToString(CultureInfo.InvariantCulture);
                txtNoOfOccupants.SelectionStart = txtNoOfOccupants.Text.Length;
            }
            finally
            {
                _isSyncingOccupants = false;
            }
        }

        private void StartOrEndDate_Changed(object? sender, EventArgs e)
        {
            if (_isSyncing) return;

            DateTime start = dtpStartDate.Value.Date;
            DateTime end = dtpEndDate.Value.Date;

            if (!_validator.TryValidateDateRange(
                    start,
                    end,
                    out DateTime correctedStart,
                    out DateTime correctedEnd,
                    out string errorMessage))
            {
                MessageBox.Show(
                    errorMessage,
                    "Invalid Rental Date Range",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                _isSyncing = true;
                try
                {
                    dtpStartDate.Value = correctedStart;
                    dtpEndDate.Value = correctedEnd;
                    start = correctedStart;
                    end = correctedEnd;
                }
                finally
                {
                    _isSyncing = false;
                }
            }

            int days = _validator.GetRentalDays(start, end);
            _isSyncing = true;
            try
            {
                txtRentalDuration.Text = days.ToString(CultureInfo.InvariantCulture);
                txtRentalDuration.SelectionStart = txtRentalDuration.Text.Length;
            }
            finally
            {
                _isSyncing = false;
            }

            Recalculate();
        }

        private void TxtRentalDuration_KeyPress(object? sender, KeyPressEventArgs e)
        {
            _validator.HandleDurationKeyPress(txtRentalDuration, e);
        }

        private void TxtRentalDuration_TextChanged(object? sender, EventArgs e)
        {
            if (_isSyncing) return;

            string raw = txtRentalDuration.Text.Trim();
            if (string.IsNullOrEmpty(raw) || !int.TryParse(raw, out int typedDays))
            {
                Recalculate();
                return;
            }

            DateTime start = dtpStartDate.Value.Date;

            if (typedDays <= 0 || typedDays > RentalComputationBase.MaxRentalDays)
            {
                _validator.TryValidateRentalDurationDays(raw, out int validDays, out string errorMessage);

                MessageBox.Show(
                    errorMessage,
                    typedDays <= 0 ? "Zero Not Allowed" : "Exceeds 1 Year Limit (365 Days)",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                ApplyDaysToEndDate(start, validDays);
                Recalculate();
                return;
            }

            ApplyDaysToEndDate(start, typedDays);
            Recalculate();
        }

        private void TxtRentalDuration_Leave(object? sender, EventArgs e)
        {
            DateTime start = dtpStartDate.Value.Date;

            if (string.IsNullOrWhiteSpace(txtRentalDuration.Text))
            {
                int currentDays = _validator.GetRentalDays(start, dtpEndDate.Value.Date);
                ApplyDaysToEndDate(start, currentDays);
                Recalculate();
                return;
            }

            if (!_validator.TryValidateRentalDurationDays(
                    txtRentalDuration.Text,
                    out int validDays,
                    out string errorMessage))
            {
                MessageBox.Show(
                    errorMessage,
                    "Invalid Rental Duration",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                ApplyDaysToEndDate(start, validDays);
                Recalculate();
            }
        }

        private void ApplyDaysToEndDate(DateTime startDate, int days)
        {
            int safeDays = Math.Clamp(
                days,
                RentalComputationBase.MinRentalDays,
                RentalComputationBase.MaxRentalDays);

            DateTime newEndDate = startDate.Date.AddDays(safeDays - 1);
            if (newEndDate < dtpEndDate.MinDate)
            {
                newEndDate = dtpEndDate.MinDate;
            }

            _isSyncing = true;
            try
            {
                dtpEndDate.Value = newEndDate;
                txtRentalDuration.Text = safeDays.ToString(CultureInfo.InvariantCulture);
                txtRentalDuration.SelectionStart = txtRentalDuration.Text.Length;
            }
            finally
            {
                _isSyncing = false;
            }
        }

        private void Recalculate()
        {
            DateTime startDate = dtpStartDate.Value.Date;
            DateTime endDate = dtpEndDate.Value.Date;

            int days = _validator.GetRentalDays(startDate, endDate);
            decimal dailyRate = _validator.GetDailyRate(startDate);

            decimal stayFee = _validator.CalculateStayFee(startDate, days);
            decimal securityDepositTotal = _validator.CalculateMonthlyDepositTotal(days, out _);
            decimal advancePayment = _validator.CalculateFirstMonthAdvance(startDate, days);
            decimal totalInitial = _validator.CalculateTotalInitialPayment(startDate, days);

            lblDailyRateValue.Text = $"{FormatPeso(dailyRate)}/day";
            lblStaySummaryInfo.Text =
                $"Total stay: {days} {(days == 1 ? "day" : "days")} (Max: 1 year / 365 days)";

            string dayWord = days == 1 ? "day" : "days";

            lblMonthlyRentBreakdown.Text = $"Rental Fee ({days} {dayWord} × {FormatPeso(dailyRate)}/day)";
            SetRightAlignedPrice(lblMonthRentPrice, FormatPeso(stayFee));

            lblSecurityDeposit.Text = "Security Deposit (50% of Monthly Rate) (Every Month)";
            SetRightAlignedPrice(lblSecurityDepositPrice, FormatPeso(securityDepositTotal));

            lblAdvancePay.Text = "Advance Payment (First Month Only)";
            SetRightAlignedPrice(lblAdvancePayPrice, FormatPeso(advancePayment));

            SetRightAlignedPrice(lblTotalPrice, FormatPeso(totalInitial));
        }

        private void SetRightAlignedPrice(Label priceLabel, string formattedValue)
        {
            priceLabel.Text = formattedValue;
            priceLabel.PerformLayout();
            int rightMargin = 22;
            int targetX = pnlPaymentBreakdown.ClientSize.Width - rightMargin - priceLabel.Width;
            priceLabel.Location = new Point(Math.Max(22, targetX), priceLabel.Location.Y);
        }

        private void btnReserve_Click(object? sender, EventArgs e)
        {
            ShowReservationSummary();
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            ReturnToHome();
        }

        private void pctBackIcon_Click(object? sender, EventArgs e)
        {
            ReturnToHome();
        }

        private void ShowReservationSummary()
        {
            DateTime startDate = dtpStartDate.Value.Date;
            DateTime endDate = dtpEndDate.Value.Date;

            if (!_validator.TryValidateDateRange(
                    startDate,
                    endDate,
                    out DateTime correctedStart,
                    out DateTime correctedEnd,
                    out string dateError))
            {
                MessageBox.Show(dateError, "Invalid Rental Date Range", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _isSyncing = true;
                try
                {
                    dtpStartDate.Value = correctedStart;
                    dtpEndDate.Value = correctedEnd;
                }
                finally
                {
                    _isSyncing = false;
                }
                ApplyDaysToEndDate(correctedStart, _validator.GetRentalDays(correctedStart, correctedEnd));
                Recalculate();
                return;
            }

            if (!_validator.TryValidateRentalDurationDays(
                    txtRentalDuration.Text,
                    out int validDays,
                    out string durationError))
            {
                MessageBox.Show(durationError, "Invalid Rental Duration", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ApplyDaysToEndDate(startDate, validDays);
                Recalculate();
                txtRentalDuration.Focus();
                return;
            }

            if (!_validator.TryValidateOccupants(txtNoOfOccupants.Text, out int occupants, out string occupantError))
            {
                MessageBox.Show(occupantError, "Invalid Number of Occupants", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                SetOccupantsText(occupants);
                Recalculate();
                txtNoOfOccupants.Focus();
                return;
            }

            decimal dailyRate = _validator.GetDailyRate(startDate);
            decimal stayFee = _validator.CalculateStayFee(startDate, validDays);
            decimal securityDepositTotal = _validator.CalculateMonthlyDepositTotal(validDays, out _);
            decimal advancePayment = _validator.CalculateFirstMonthAdvance(startDate, validDays);
            decimal totalInitial = _validator.CalculateTotalInitialPayment(startDate, validDays);

            string summary =
                "PROPERTY RESERVATION SUMMARY\n\n" +
                $"Property: {_propertyName}\n" +
                $"Location: {_location}\n" +
                $"Monthly Rent: {FormatPeso(_monthlyRent)}\n" +
                $"Daily Rate: {FormatPeso(dailyRate)}/day\n" +
                $"Start of Rental: {startDate:MMMM dd, yyyy}\n" +
                $"End of Rental: {endDate:MMMM dd, yyyy}\n" +
                $"Duration: {validDays} {(validDays == 1 ? "day" : "days")}\n" +
                $"Occupants: {occupants}\n\n" +
                $"Rental Fee: {FormatPeso(stayFee)}\n" +
                $"Security Deposit (50% of Monthly Rate) (Every Month): {FormatPeso(securityDepositTotal)}\n" +
                $"Advance Payment (First Month Only): {FormatPeso(advancePayment)}\n" +
                $"Estimated Initial Payment: {FormatPeso(totalInitial)}\n\n" +
                "Would you like to continue with this reservation?";

            DialogResult result = MessageBox.Show(
                summary,
                "Confirm Reservation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                var entry = new RecordHistoryEntry
                {
                    PropertyName = _propertyName,
                    Location = _location,
                    RentalDays = validDays,
                    Occupants = occupants,
                    TotalPrice = totalInitial
                };

                if (!_historyRepository.TrySaveRecord(entry, out string saveMessage))
                {
                    MessageBox.Show(
                        saveMessage,
                        "Unable to Save Record",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                TransactionHistoryService.RecordReservation(
                    _propertyName,
                    _location,
                    _monthlyRent,
                    totalInitial,
                    unitId: _unitId);

                MessageBox.Show(
                    "Your reservation details have been confirmed for review and added to Transaction History.\n\n" +
                    "Please coordinate with the property owner for the next steps.",
                    "Reservation Details Confirmed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ReturnToHome();
            }
        }

        private void ReturnToHome()
        {
            Form? home = Application.OpenForms["Form3"]
                ?? Application.OpenForms["Home_Page"]
                ?? Application.OpenForms["HomePage"];

            if (home != null && !home.IsDisposed)
            {
                home.Show();
                home.WindowState = FormWindowState.Normal;
                home.Activate();
                Close();
            }
            else
            {
                Form3 createdHome = new Form3();
                createdHome.Show();
                Close();
            }
        }

        private static string FormatPeso(decimal amount)
        {
            return "₱" + amount.ToString("N2", CultureInfo.InvariantCulture);
        }
    }
}