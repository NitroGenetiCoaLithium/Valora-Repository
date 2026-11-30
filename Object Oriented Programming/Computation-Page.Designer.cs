using System.Globalization;

namespace Object_Oriented_Programming
{
    partial class Computation_Page
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Computation_Page));
            lblMessageRentalComputation = new Label();
            pctBackIcon = new PictureBox();
            lblBacktoHome = new Label();
            pctSettingsIcon = new PictureBox();
            lblGreenComputation = new Label();
            lblRentalComputation = new Label();
            lblLandPageValora = new Label();
            pctLogo = new PictureBox();
            pnlApartmentDetails = new Panel();
            lblUnitMonthlyRent = new Label();
            lblMonthlyRent = new Label();
            lblUnitLocation = new Label();
            lblLocation = new Label();
            lblUnitName = new Label();
            lblPropertyName = new Label();
            lblApartmentDetails = new Label();
            lblLines = new Label();
            pnlRentalInfo = new Panel();
            lblStartDate = new Label();
            dtpStartDate = new DateTimePicker();
            lblEndDate = new Label();
            dtpEndDate = new DateTimePicker();
            lblDailyRateHeading = new Label();
            lblDailyRateValue = new Label();
            lblStaySummaryInfo = new Label();
            txtRentalDuration = new TextBox();
            txtNoOfOccupants = new TextBox();
            lblNoOfOccupants = new Label();
            lblRentalDuration = new Label();
            lblRentalInformation = new Label();
            pnlPaymentBreakdown = new Panel();
            btnCancel = new Button();
            btnReserve = new Button();
            lblTotalPrice = new Label();
            lblMessageEntimatedInitialPay = new Label();
            lblEstimatedInitialPayment = new Label();
            lblAdvancePayPrice = new Label();
            lblSecurityDepositPrice = new Label();
            lblMonthRentPrice = new Label();
            lblAdvancePay = new Label();
            lblSecurityDeposit = new Label();
            lblMonthlyRentBreakdown = new Label();
            lblPaymentBreakdown = new Label();
            lblLinePaymentBreakdown = new Label();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)pctBackIcon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pctSettingsIcon).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pctLogo).BeginInit();
            pnlApartmentDetails.SuspendLayout();
            pnlRentalInfo.SuspendLayout();
            pnlPaymentBreakdown.SuspendLayout();
            SuspendLayout();
            // 
            // lblMessageRentalComputation
            // 
            lblMessageRentalComputation.AutoSize = true;
            lblMessageRentalComputation.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMessageRentalComputation.Location = new Point(55, 174);
            lblMessageRentalComputation.Name = "lblMessageRentalComputation";
            lblMessageRentalComputation.Size = new Size(385, 17);
            lblMessageRentalComputation.TabIndex = 44;
            lblMessageRentalComputation.Text = "Review your rental details and calculate your estimated payment.";
            // 
            // pctBackIcon
            // 
            pctBackIcon.Image = Properties.Resources._63d9a0f0ca26a6a3da699c91132aa03d_removebg_preview;
            pctBackIcon.Location = new Point(48, 103);
            pctBackIcon.Name = "pctBackIcon";
            pctBackIcon.Size = new Size(23, 20);
            pctBackIcon.SizeMode = PictureBoxSizeMode.StretchImage;
            pctBackIcon.TabIndex = 43;
            pctBackIcon.TabStop = false;
            pctBackIcon.Click += pctBackIcon_Click;
            // 
            // lblBacktoHome
            // 
            lblBacktoHome.AutoSize = true;
            lblBacktoHome.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBacktoHome.Location = new Point(69, 103);
            lblBacktoHome.Name = "lblBacktoHome";
            lblBacktoHome.Size = new Size(103, 20);
            lblBacktoHome.TabIndex = 42;
            lblBacktoHome.Text = "Back to Home";
            // 
            // pctSettingsIcon
            // 
            pctSettingsIcon.Location = new Point(1020, 21);
            pctSettingsIcon.Name = "pctSettingsIcon";
            pctSettingsIcon.Size = new Size(24, 24);
            pctSettingsIcon.SizeMode = PictureBoxSizeMode.StretchImage;
            pctSettingsIcon.TabIndex = 49;
            pctSettingsIcon.TabStop = false;
            pctSettingsIcon.Visible = false;
            // 
            // lblGreenComputation
            // 
            lblGreenComputation.AutoSize = true;
            lblGreenComputation.Font = new Font("Georgia", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblGreenComputation.ForeColor = Color.DarkGreen;
            lblGreenComputation.Location = new Point(151, 136);
            lblGreenComputation.Name = "lblGreenComputation";
            lblGreenComputation.Size = new Size(203, 38);
            lblGreenComputation.TabIndex = 39;
            lblGreenComputation.Text = "Computation";
            // 
            // lblRentalComputation
            // 
            lblRentalComputation.AutoSize = true;
            lblRentalComputation.Font = new Font("Georgia", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRentalComputation.Location = new Point(48, 136);
            lblRentalComputation.Name = "lblRentalComputation";
            lblRentalComputation.Size = new Size(303, 38);
            lblRentalComputation.TabIndex = 38;
            lblRentalComputation.Text = "Rental Computation";
            // 
            // lblLandPageValora
            // 
            lblLandPageValora.AutoSize = true;
            lblLandPageValora.BackColor = Color.Transparent;
            lblLandPageValora.Font = new Font("Georgia", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLandPageValora.Location = new Point(77, 34);
            lblLandPageValora.Name = "lblLandPageValora";
            lblLandPageValora.Size = new Size(74, 25);
            lblLandPageValora.TabIndex = 37;
            lblLandPageValora.Text = "Valora";
            // 
            // pctLogo
            // 
            pctLogo.BackColor = Color.Transparent;
            pctLogo.Image = (Image)resources.GetObject("pctLogo.Image");
            pctLogo.Location = new Point(18, 21);
            pctLogo.Name = "pctLogo";
            pctLogo.Size = new Size(53, 47);
            pctLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            pctLogo.TabIndex = 40;
            pctLogo.TabStop = false;
            // 
            // pnlApartmentDetails
            // 
            pnlApartmentDetails.BackColor = Color.White;
            pnlApartmentDetails.Controls.Add(lblUnitMonthlyRent);
            pnlApartmentDetails.Controls.Add(lblMonthlyRent);
            pnlApartmentDetails.Controls.Add(lblUnitLocation);
            pnlApartmentDetails.Controls.Add(lblLocation);
            pnlApartmentDetails.Controls.Add(lblUnitName);
            pnlApartmentDetails.Controls.Add(lblPropertyName);
            pnlApartmentDetails.Controls.Add(lblApartmentDetails);
            pnlApartmentDetails.Controls.Add(lblLines);
            pnlApartmentDetails.ForeColor = Color.DarkGreen;
            pnlApartmentDetails.Location = new Point(84, 205);
            pnlApartmentDetails.Name = "pnlApartmentDetails";
            pnlApartmentDetails.Size = new Size(459, 265);
            pnlApartmentDetails.TabIndex = 45;
            // 
            // lblUnitMonthlyRent
            // 
            lblUnitMonthlyRent.AutoSize = true;
            lblUnitMonthlyRent.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUnitMonthlyRent.ForeColor = SystemColors.ControlText;
            lblUnitMonthlyRent.Location = new Point(18, 208);
            lblUnitMonthlyRent.Name = "lblUnitMonthlyRent";
            lblUnitMonthlyRent.Size = new Size(170, 25);
            lblUnitMonthlyRent.TabIndex = 7;
            lblUnitMonthlyRent.Text = "Unit Monthly Rent";
            // 
            // lblMonthlyRent
            // 
            lblMonthlyRent.AutoSize = true;
            lblMonthlyRent.ForeColor = Color.DarkGreen;
            lblMonthlyRent.Location = new Point(18, 191);
            lblMonthlyRent.Name = "lblMonthlyRent";
            lblMonthlyRent.Size = new Size(96, 15);
            lblMonthlyRent.TabIndex = 6;
            lblMonthlyRent.Text = "MONTHLY RENT";
            // 
            // lblUnitLocation
            // 
            lblUnitLocation.AutoSize = true;
            lblUnitLocation.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            lblUnitLocation.ForeColor = SystemColors.ControlText;
            lblUnitLocation.Location = new Point(18, 143);
            lblUnitLocation.Name = "lblUnitLocation";
            lblUnitLocation.Size = new Size(100, 20);
            lblUnitLocation.TabIndex = 4;
            lblUnitLocation.Text = "Unit Location";
            // 
            // lblLocation
            // 
            lblLocation.AutoSize = true;
            lblLocation.ForeColor = Color.DarkGreen;
            lblLocation.Location = new Point(18, 126);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(65, 15);
            lblLocation.TabIndex = 3;
            lblLocation.Text = "LOCATION";
            // 
            // lblUnitName
            // 
            lblUnitName.AutoSize = true;
            lblUnitName.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            lblUnitName.ForeColor = SystemColors.ControlText;
            lblUnitName.Location = new Point(18, 85);
            lblUnitName.Name = "lblUnitName";
            lblUnitName.Size = new Size(83, 20);
            lblUnitName.TabIndex = 2;
            lblUnitName.Text = "Unit Name";
            // 
            // lblPropertyName
            // 
            lblPropertyName.AutoSize = true;
            lblPropertyName.ForeColor = Color.DarkGreen;
            lblPropertyName.Location = new Point(18, 68);
            lblPropertyName.Name = "lblPropertyName";
            lblPropertyName.Size = new Size(100, 15);
            lblPropertyName.TabIndex = 1;
            lblPropertyName.Text = "PROPERTY NAME";
            // 
            // lblApartmentDetails
            // 
            lblApartmentDetails.AutoSize = true;
            lblApartmentDetails.Font = new Font("Georgia", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblApartmentDetails.ForeColor = SystemColors.ControlText;
            lblApartmentDetails.Location = new Point(18, 17);
            lblApartmentDetails.Name = "lblApartmentDetails";
            lblApartmentDetails.Size = new Size(167, 23);
            lblApartmentDetails.TabIndex = 0;
            lblApartmentDetails.Text = "Apartment Details";
            // 
            // lblLines
            // 
            lblLines.AutoSize = true;
            lblLines.Location = new Point(-1, 160);
            lblLines.Name = "lblLines";
            lblLines.Size = new Size(462, 15);
            lblLines.TabIndex = 5;
            lblLines.Text = "___________________________________________________________________________________________";
            // 
            // pnlRentalInfo
            // 
            pnlRentalInfo.BackColor = Color.White;
            pnlRentalInfo.Controls.Add(lblStartDate);
            pnlRentalInfo.Controls.Add(dtpStartDate);
            pnlRentalInfo.Controls.Add(lblEndDate);
            pnlRentalInfo.Controls.Add(dtpEndDate);
            pnlRentalInfo.Controls.Add(lblDailyRateHeading);
            pnlRentalInfo.Controls.Add(lblDailyRateValue);
            pnlRentalInfo.Controls.Add(lblStaySummaryInfo);
            pnlRentalInfo.Controls.Add(txtRentalDuration);
            pnlRentalInfo.Controls.Add(txtNoOfOccupants);
            pnlRentalInfo.Controls.Add(lblNoOfOccupants);
            pnlRentalInfo.Controls.Add(lblRentalDuration);
            pnlRentalInfo.Controls.Add(lblRentalInformation);
            pnlRentalInfo.Location = new Point(561, 205);
            pnlRentalInfo.Name = "pnlRentalInfo";
            pnlRentalInfo.Size = new Size(459, 265);
            pnlRentalInfo.TabIndex = 46;
            // 
            // lblStartDate
            // 
            lblStartDate.AutoSize = true;
            lblStartDate.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStartDate.ForeColor = Color.DarkGreen;
            lblStartDate.Location = new Point(20, 52);
            lblStartDate.Name = "lblStartDate";
            lblStartDate.Size = new Size(106, 13);
            lblStartDate.TabIndex = 13;
            lblStartDate.Text = "START OF RENTAL";
            // 
            // dtpStartDate
            // 
            dtpStartDate.CustomFormat = "MMMM dd, yyyy";
            dtpStartDate.DropDownAlign = LeftRightAlignment.Left;
            dtpStartDate.Format = DateTimePickerFormat.Custom;
            dtpStartDate.Location = new Point(20, 70);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(215, 24);
            dtpStartDate.TabIndex = 14;
            // 
            // lblEndDate
            // 
            lblEndDate.AutoSize = true;
            lblEndDate.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEndDate.ForeColor = Color.DarkGreen;
            lblEndDate.Location = new Point(20, 106);
            lblEndDate.Name = "lblEndDate";
            lblEndDate.Size = new Size(99, 13);
            lblEndDate.TabIndex = 15;
            lblEndDate.Text = "END OF RENTAL";
            // 
            // dtpEndDate
            // 
            dtpEndDate.CustomFormat = "MMMM dd, yyyy";
            dtpEndDate.DropDownAlign = LeftRightAlignment.Left;
            dtpEndDate.Format = DateTimePickerFormat.Custom;
            dtpEndDate.Location = new Point(20, 124);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(215, 24);
            dtpEndDate.TabIndex = 16;
            // 
            // lblDailyRateHeading
            // 
            lblDailyRateHeading.AutoSize = true;
            lblDailyRateHeading.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDailyRateHeading.ForeColor = Color.DarkGreen;
            lblDailyRateHeading.Location = new Point(20, 162);
            lblDailyRateHeading.Name = "lblDailyRateHeading";
            lblDailyRateHeading.Size = new Size(71, 13);
            lblDailyRateHeading.TabIndex = 17;
            lblDailyRateHeading.Text = "DAILY RATE";
            // 
            // lblDailyRateValue
            // 
            lblDailyRateValue.AutoSize = true;
            lblDailyRateValue.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDailyRateValue.ForeColor = Color.Black;
            lblDailyRateValue.Location = new Point(20, 180);
            lblDailyRateValue.Name = "lblDailyRateValue";
            lblDailyRateValue.Size = new Size(80, 20);
            lblDailyRateValue.TabIndex = 18;
            lblDailyRateValue.Text = "₱0.00/day";
            // 
            // lblStaySummaryInfo
            // 
            lblStaySummaryInfo.AutoSize = true;
            lblStaySummaryInfo.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStaySummaryInfo.ForeColor = Color.DimGray;
            lblStaySummaryInfo.Location = new Point(20, 208);
            lblStaySummaryInfo.Name = "lblStaySummaryInfo";
            lblStaySummaryInfo.Size = new Size(243, 15);
            lblStaySummaryInfo.TabIndex = 19;
            lblStaySummaryInfo.Text = "Total stay: 7 days (Max: 1 year / 365 days)";
            // 
            // txtRentalDuration
            // 
            txtRentalDuration.Location = new Point(268, 70);
            txtRentalDuration.MaxLength = 3;
            txtRentalDuration.Name = "txtRentalDuration";
            txtRentalDuration.Size = new Size(168, 24);
            txtRentalDuration.TabIndex = 11;
            // 
            // txtNoOfOccupants
            // 
            txtNoOfOccupants.Location = new Point(268, 124);
            txtNoOfOccupants.MaxLength = 1;
            txtNoOfOccupants.Name = "txtNoOfOccupants";
            txtNoOfOccupants.Size = new Size(168, 24);
            txtNoOfOccupants.TabIndex = 10;
            // 
            // lblNoOfOccupants
            // 
            lblNoOfOccupants.AutoSize = true;
            lblNoOfOccupants.ForeColor = Color.DarkGreen;
            lblNoOfOccupants.Location = new Point(268, 106);
            lblNoOfOccupants.Name = "lblNoOfOccupants";
            lblNoOfOccupants.Size = new Size(145, 15);
            lblNoOfOccupants.TabIndex = 9;
            lblNoOfOccupants.Text = "NUMBER OF OCCUPANTS";
            // 
            // lblRentalDuration
            // 
            lblRentalDuration.AutoSize = true;
            lblRentalDuration.ForeColor = Color.DarkGreen;
            lblRentalDuration.Location = new Point(268, 52);
            lblRentalDuration.Name = "lblRentalDuration";
            lblRentalDuration.Size = new Size(105, 15);
            lblRentalDuration.TabIndex = 8;
            lblRentalDuration.Text = "DURATION (DAYS)";
            // 
            // lblRentalInformation
            // 
            lblRentalInformation.AutoSize = true;
            lblRentalInformation.Font = new Font("Georgia", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRentalInformation.ForeColor = SystemColors.ControlText;
            lblRentalInformation.Location = new Point(20, 17);
            lblRentalInformation.Name = "lblRentalInformation";
            lblRentalInformation.Size = new Size(173, 23);
            lblRentalInformation.TabIndex = 8;
            lblRentalInformation.Text = "Rental Information";
            // 
            // pnlPaymentBreakdown
            // 
            pnlPaymentBreakdown.BackColor = Color.White;
            pnlPaymentBreakdown.Controls.Add(btnCancel);
            pnlPaymentBreakdown.Controls.Add(btnReserve);
            pnlPaymentBreakdown.Controls.Add(lblTotalPrice);
            pnlPaymentBreakdown.Controls.Add(lblMessageEntimatedInitialPay);
            pnlPaymentBreakdown.Controls.Add(lblEstimatedInitialPayment);
            pnlPaymentBreakdown.Controls.Add(lblAdvancePayPrice);
            pnlPaymentBreakdown.Controls.Add(lblSecurityDepositPrice);
            pnlPaymentBreakdown.Controls.Add(lblMonthRentPrice);
            pnlPaymentBreakdown.Controls.Add(lblAdvancePay);
            pnlPaymentBreakdown.Controls.Add(lblSecurityDeposit);
            pnlPaymentBreakdown.Controls.Add(lblMonthlyRentBreakdown);
            pnlPaymentBreakdown.Controls.Add(lblPaymentBreakdown);
            pnlPaymentBreakdown.Controls.Add(lblLinePaymentBreakdown);
            pnlPaymentBreakdown.Location = new Point(84, 490);
            pnlPaymentBreakdown.Name = "pnlPaymentBreakdown";
            pnlPaymentBreakdown.Size = new Size(936, 307);
            pnlPaymentBreakdown.TabIndex = 47;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.DarkGreen;
            btnCancel.Location = new Point(18, 259);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(443, 36);
            btnCancel.TabIndex = 19;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnReserve
            // 
            btnReserve.BackColor = Color.DarkGreen;
            btnReserve.FlatStyle = FlatStyle.Flat;
            btnReserve.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReserve.ForeColor = Color.White;
            btnReserve.Location = new Point(468, 259);
            btnReserve.Name = "btnReserve";
            btnReserve.Size = new Size(443, 36);
            btnReserve.TabIndex = 18;
            btnReserve.Text = "Reserve";
            btnReserve.UseVisualStyleBackColor = false;
            btnReserve.Click += btnReserve_Click;
            // 
            // lblTotalPrice
            // 
            lblTotalPrice.AutoSize = true;
            lblTotalPrice.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalPrice.Location = new Point(799, 193);
            lblTotalPrice.Name = "lblTotalPrice";
            lblTotalPrice.Size = new Size(112, 30);
            lblTotalPrice.TabIndex = 17;
            lblTotalPrice.Text = "Total Price";
            // 
            // lblMessageEntimatedInitialPay
            // 
            lblMessageEntimatedInitialPay.AutoSize = true;
            lblMessageEntimatedInitialPay.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMessageEntimatedInitialPay.Location = new Point(22, 214);
            lblMessageEntimatedInitialPay.Name = "lblMessageEntimatedInitialPay";
            lblMessageEntimatedInitialPay.Size = new Size(438, 17);
            lblMessageEntimatedInitialPay.TabIndex = 16;
            lblMessageEntimatedInitialPay.Text = "Illustrative computation only. Actual terms depend on the property owner.";
            // 
            // lblEstimatedInitialPayment
            // 
            lblEstimatedInitialPayment.AutoSize = true;
            lblEstimatedInitialPayment.Font = new Font("Georgia", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEstimatedInitialPayment.ForeColor = SystemColors.ControlText;
            lblEstimatedInitialPayment.Location = new Point(18, 191);
            lblEstimatedInitialPayment.Name = "lblEstimatedInitialPayment";
            lblEstimatedInitialPayment.Size = new Size(234, 23);
            lblEstimatedInitialPayment.TabIndex = 15;
            lblEstimatedInitialPayment.Text = "Estimated Initial Payment";
            // 
            // lblAdvancePayPrice
            // 
            lblAdvancePayPrice.AutoSize = true;
            lblAdvancePayPrice.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lblAdvancePayPrice.Location = new Point(868, 144);
            lblAdvancePayPrice.Name = "lblAdvancePayPrice";
            lblAdvancePayPrice.Size = new Size(43, 17);
            lblAdvancePayPrice.TabIndex = 14;
            lblAdvancePayPrice.Text = "label3";
            // 
            // lblSecurityDepositPrice
            // 
            lblSecurityDepositPrice.AutoSize = true;
            lblSecurityDepositPrice.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lblSecurityDepositPrice.Location = new Point(868, 105);
            lblSecurityDepositPrice.Name = "lblSecurityDepositPrice";
            lblSecurityDepositPrice.Size = new Size(43, 17);
            lblSecurityDepositPrice.TabIndex = 13;
            lblSecurityDepositPrice.Text = "label2";
            // 
            // lblMonthRentPrice
            // 
            lblMonthRentPrice.AutoSize = true;
            lblMonthRentPrice.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            lblMonthRentPrice.Location = new Point(868, 67);
            lblMonthRentPrice.Name = "lblMonthRentPrice";
            lblMonthRentPrice.Size = new Size(41, 17);
            lblMonthRentPrice.TabIndex = 12;
            lblMonthRentPrice.Text = "label1";
            // 
            // lblAdvancePay
            // 
            lblAdvancePay.AutoSize = true;
            lblAdvancePay.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAdvancePay.Location = new Point(22, 144);
            lblAdvancePay.Name = "lblAdvancePay";
            lblAdvancePay.Size = new Size(170, 17);
            lblAdvancePay.TabIndex = 11;
            lblAdvancePay.Text = "Advance Payment (1 month)";
            // 
            // lblSecurityDeposit
            // 
            lblSecurityDeposit.AutoSize = true;
            lblSecurityDeposit.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSecurityDeposit.Location = new Point(22, 105);
            lblSecurityDeposit.Name = "lblSecurityDeposit";
            lblSecurityDeposit.Size = new Size(162, 17);
            lblSecurityDeposit.TabIndex = 10;
            lblSecurityDeposit.Text = "Security Deposit (1 month)";
            // 
            // lblMonthlyRentBreakdown
            // 
            lblMonthlyRentBreakdown.AutoSize = true;
            lblMonthlyRentBreakdown.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMonthlyRentBreakdown.Location = new Point(22, 67);
            lblMonthlyRentBreakdown.Name = "lblMonthlyRentBreakdown";
            lblMonthlyRentBreakdown.Size = new Size(85, 17);
            lblMonthlyRentBreakdown.TabIndex = 9;
            lblMonthlyRentBreakdown.Text = "Monthly Rent";
            // 
            // lblPaymentBreakdown
            // 
            lblPaymentBreakdown.AutoSize = true;
            lblPaymentBreakdown.Font = new Font("Georgia", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPaymentBreakdown.ForeColor = SystemColors.ControlText;
            lblPaymentBreakdown.Location = new Point(18, 18);
            lblPaymentBreakdown.Name = "lblPaymentBreakdown";
            lblPaymentBreakdown.Size = new Size(185, 23);
            lblPaymentBreakdown.TabIndex = 8;
            lblPaymentBreakdown.Text = "Payment Breakdown";
            // 
            // lblLinePaymentBreakdown
            // 
            lblLinePaymentBreakdown.AutoSize = true;
            lblLinePaymentBreakdown.Location = new Point(-3, 159);
            lblLinePaymentBreakdown.Name = "lblLinePaymentBreakdown";
            lblLinePaymentBreakdown.Size = new Size(942, 15);
            lblLinePaymentBreakdown.TabIndex = 8;
            lblLinePaymentBreakdown.Text = "___________________________________________________________________________________________________________________________________________________________________________________________";
            // 
            // panel1
            // 
            panel1.Location = new Point(0, 799);
            panel1.Name = "panel1";
            panel1.Size = new Size(1096, 39);
            panel1.TabIndex = 48;
            // 
            // Computation_Page
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(1111, 637);
            Controls.Add(panel1);
            Controls.Add(pnlPaymentBreakdown);
            Controls.Add(pnlRentalInfo);
            Controls.Add(pnlApartmentDetails);
            Controls.Add(lblMessageRentalComputation);
            Controls.Add(pctBackIcon);
            Controls.Add(lblBacktoHome);
            Controls.Add(pctSettingsIcon);
            Controls.Add(lblGreenComputation);
            Controls.Add(lblRentalComputation);
            Controls.Add(lblLandPageValora);
            Controls.Add(pctLogo);
            Name = "Computation_Page";
            Text = "Computation_Page";
            ((System.ComponentModel.ISupportInitialize)pctBackIcon).EndInit();
            ((System.ComponentModel.ISupportInitialize)pctSettingsIcon).EndInit();
            ((System.ComponentModel.ISupportInitialize)pctLogo).EndInit();
            pnlApartmentDetails.ResumeLayout(false);
            pnlApartmentDetails.PerformLayout();
            pnlRentalInfo.ResumeLayout(false);
            pnlRentalInfo.PerformLayout();
            pnlPaymentBreakdown.ResumeLayout(false);
            pnlPaymentBreakdown.PerformLayout();
            pctLogo.BringToFront();
            lblLandPageValora.BringToFront();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMessageRentalComputation;
        private PictureBox pctBackIcon;
        private Label lblBacktoHome;
        private PictureBox pctSettingsIcon;
        private Label lblGreenComputation;
        private Label lblRentalComputation;
        private Label lblLandPageValora;
        private PictureBox pctLogo;
        private Panel pnlApartmentDetails;
        private Panel pnlRentalInfo;
        private Panel pnlPaymentBreakdown;
        private Label lblPropertyName;
        private Label lblApartmentDetails;
        private Label lblUnitMonthlyRent;
        private Label lblMonthlyRent;
        private Label lblUnitLocation;
        private Label lblLocation;
        private Label lblUnitName;
        private Label lblLines;
        private Label lblNoOfOccupants;
        private Label lblRentalDuration;
        private Label lblRentalInformation;
        private Label lblStartDate;
        private DateTimePicker dtpStartDate;
        private Label lblEndDate;
        private DateTimePicker dtpEndDate;
        private Label lblDailyRateHeading;
        private Label lblDailyRateValue;
        private Label lblStaySummaryInfo;
        private TextBox txtNoOfOccupants;
        private TextBox txtRentalDuration;
        private Label lblMonthlyRentBreakdown;
        private Label lblPaymentBreakdown;
        private Label lblAdvancePay;
        private Label lblSecurityDeposit;
        private Label lblEstimatedInitialPayment;
        private Label lblAdvancePayPrice;
        private Label lblSecurityDepositPrice;
        private Label lblMonthRentPrice;
        private Label lblLinePaymentBreakdown;
        private Button btnReserve;
        private Label lblTotalPrice;
        private Label lblMessageEntimatedInitialPay;
        private Panel panel1;
        private Button btnCancel;
    }
}