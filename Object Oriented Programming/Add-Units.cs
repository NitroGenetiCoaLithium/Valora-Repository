using System;
using System.Drawing;
using System.Windows.Forms;

namespace Object_Oriented_Programming
{
    public partial class Add_Units : Form
    {
        private static readonly Color ErrorFieldBackColor = Color.MistyRose;
        private static readonly Color NormalFieldBackColor = Color.White;

        private readonly AddUnitValidator _validator;
        private readonly UnitRepository _unitRepository;

        public RentalUnitBase? CreatedUnit { get; private set; }

        public Add_Units()
            : this(new AddUnitValidator(), new UnitRepository())
        {
        }

        public Add_Units(AddUnitValidator validator, UnitRepository unitRepository)
        {
            InitializeComponent();

            _validator = validator ?? throw new ArgumentNullException(nameof(validator));
            _unitRepository = unitRepository ?? throw new ArgumentNullException(nameof(unitRepository));

            cmbUnitType.SelectedIndexChanged += cmbUnitType_SelectedIndexChanged;
            txtUnitName.TextChanged += (s, e) => ResetField(txtUnitName, lblUnitNameError);
            txtLocation.TextChanged += (s, e) => ResetField(txtLocation, lblLocationError);
            txtMonthlyRent.TextChanged += (s, e) => ResetField(txtMonthlyRent, lblRentError);
            txtCustomUnitType.TextChanged += (s, e) => ResetField(txtCustomUnitType, lblUnitTypeError);
            txtOwnerName.TextChanged += (s, e) => ResetField(txtOwnerName, lblOwnerError);
            txtDescription.TextChanged += (s, e) => ResetField(txtDescription, lblDescriptionError);

            btnPostUnit.Click += btnPostUnit_Click;
            btnCancel.Click += btnCancel_Click;
        }

        private void cmbUnitType_SelectedIndexChanged(object? sender, EventArgs e)
        {
            ResetField(cmbUnitType, lblUnitTypeError);
            ResetField(txtCustomUnitType, lblUnitTypeError);

            bool isCustom = string.Equals(
                cmbUnitType.SelectedItem?.ToString(),
                "Custom...",
                StringComparison.OrdinalIgnoreCase);

            lblCustomUnitType.Visible = isCustom;
            txtCustomUnitType.Visible = isCustom;

            if (isCustom)
            {
                txtCustomUnitType.Focus();
            }
            else
            {
                txtCustomUnitType.Clear();
            }
        }

        private void ClearAllErrors()
        {
            ResetField(txtUnitName, lblUnitNameError);
            ResetField(txtLocation, lblLocationError);
            ResetField(txtMonthlyRent, lblRentError);
            ResetField(cmbUnitType, lblUnitTypeError);
            ResetField(txtCustomUnitType, lblUnitTypeError);
            ResetField(txtOwnerName, lblOwnerError);
            ResetField(txtDescription, lblDescriptionError);
        }

        private static void ResetField(Control input, Label errorLabel)
        {
            input.BackColor = NormalFieldBackColor;
            errorLabel.Text = string.Empty;
            errorLabel.Visible = false;
        }

        private void ApplyFieldError(string focusField, string errorMessage)
        {
            switch (focusField)
            {
                case "unitName":
                    txtUnitName.BackColor = ErrorFieldBackColor;
                    lblUnitNameError.Text = errorMessage;
                    lblUnitNameError.Visible = true;
                    txtUnitName.Focus();
                    break;

                case "location":
                    txtLocation.BackColor = ErrorFieldBackColor;
                    lblLocationError.Text = errorMessage;
                    lblLocationError.Visible = true;
                    txtLocation.Focus();
                    break;

                case "rawMonthlyRent":
                    txtMonthlyRent.BackColor = ErrorFieldBackColor;
                    lblRentError.Text = errorMessage;
                    lblRentError.Visible = true;
                    txtMonthlyRent.Focus();
                    break;

                case "unitType":
                    cmbUnitType.BackColor = ErrorFieldBackColor;
                    lblUnitTypeError.Text = errorMessage;
                    lblUnitTypeError.Visible = true;
                    cmbUnitType.Focus();
                    break;

                case "customUnitType":
                    txtCustomUnitType.BackColor = ErrorFieldBackColor;
                    lblUnitTypeError.Text = errorMessage;
                    lblUnitTypeError.Visible = true;
                    txtCustomUnitType.Focus();
                    break;

                case "ownerName":
                    txtOwnerName.BackColor = ErrorFieldBackColor;
                    lblOwnerError.Text = errorMessage;
                    lblOwnerError.Visible = true;
                    txtOwnerName.Focus();
                    break;

                case "description":
                    txtDescription.BackColor = ErrorFieldBackColor;
                    lblDescriptionError.Text = errorMessage;
                    lblDescriptionError.Visible = true;
                    txtDescription.Focus();
                    break;
            }
        }

        private void btnPostUnit_Click(object? sender, EventArgs e)
        {
            ClearAllErrors();

            if (!_validator.TryValidateNewUnit(
                txtUnitName.Text,
                txtLocation.Text,
                txtMonthlyRent.Text,
                cmbUnitType.SelectedItem?.ToString() ?? cmbUnitType.Text,
                txtCustomUnitType.Text,
                txtOwnerName.Text,
                txtDescription.Text,
                out RentalUnitBase? unit,
                out string errorMessage,
                out string focusField))
            {
                ApplyFieldError(focusField, errorMessage);
                return;
            }

            try
            {
                _unitRepository.InsertUnit(unit!);
                CreatedUnit = unit;

                MessageBox.Show(
                    "Unit posted and saved to tbl_Units successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database error: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private bool HasUnsavedInput()
        {
            return !string.IsNullOrWhiteSpace(txtUnitName.Text)
                || !string.IsNullOrWhiteSpace(txtLocation.Text)
                || !string.IsNullOrWhiteSpace(txtMonthlyRent.Text)
                || cmbUnitType.SelectedIndex != -1
                || !string.IsNullOrWhiteSpace(txtCustomUnitType.Text)
                || !string.IsNullOrWhiteSpace(txtOwnerName.Text)
                || !string.IsNullOrWhiteSpace(txtDescription.Text);
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            if (HasUnsavedInput())
            {
                DialogResult confirm = MessageBox.Show(
                    "Discard this new unit entry?",
                    "Cancel Add Unit",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                {
                    return;
                }
            }

            CreatedUnit = null;
            this.DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}