using System;
using System.Drawing;
using System.Windows.Forms;

namespace Object_Oriented_Programming
{
    public sealed class FieldValidationOutcome
    {
        public FieldValidationOutcome(bool isValid, string statusMessage, string boxIndicator, Color indicatorColor)
        {
            IsValid = isValid;
            StatusMessage = statusMessage;
            BoxIndicator = boxIndicator;
            IndicatorColor = indicatorColor;
        }

        public bool IsValid { get; }
        public string StatusMessage { get; }
        public string BoxIndicator { get; }
        public Color IndicatorColor { get; }
    }

    public abstract class SignUpFieldValidatorBase
    {
        private readonly SignUpDatabaseRepository _repository;

        protected SignUpFieldValidatorBase(SignUpDatabaseRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        protected SignUpDatabaseRepository Repository => _repository;

        public virtual FieldValidationOutcome Evaluate(string value, string? companionValue = null)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return new FieldValidationOutcome(false, string.Empty, string.Empty, Color.Transparent);
            }

            return new FieldValidationOutcome(true, string.Empty, "✓", Color.Green);
        }

        protected FieldValidationOutcome CreateInvalidOutcome(string message, string indicator = "✕")
        {
            return new FieldValidationOutcome(false, message, indicator, Color.Red);
        }

        protected FieldValidationOutcome CreateValidOutcome()
        {
            return new FieldValidationOutcome(true, string.Empty, "✓", Color.Green);
        }
    }

    public sealed class UsernameFieldValidator : SignUpFieldValidatorBase
    {
        private readonly int _maxLength;

        public UsernameFieldValidator(SignUpDatabaseRepository repository, int maxLength = 15)
            : base(repository)
        {
            _maxLength = Math.Max(1, maxLength);
        }

        public int MaxLength => _maxLength;

        public override FieldValidationOutcome Evaluate(string value, string? companionValue = null)
        {
            string trimmed = (value ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(trimmed))
            {
                return new FieldValidationOutcome(false, string.Empty, string.Empty, Color.Transparent);
            }

            if (trimmed.Length > _maxLength)
            {
                return CreateInvalidOutcome($"Username must be {_maxLength} characters or less");
            }

            try
            {
                if (Repository.IsFieldTaken("user_name", trimmed))
                {
                    return CreateInvalidOutcome("The username is taken");
                }

                return CreateValidOutcome();
            }
            catch (Exception ex)
            {
                return CreateInvalidOutcome("DB Error: " + ex.Message, "!");
            }
        }
    }

    public sealed class ContactNumberFieldValidator : SignUpFieldValidatorBase
    {
        private const int RequiredLength = 11;

        public ContactNumberFieldValidator(SignUpDatabaseRepository repository)
            : base(repository)
        {
        }

        public override FieldValidationOutcome Evaluate(string value, string? companionValue = null)
        {
            string contactNo = (value ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(contactNo))
            {
                return new FieldValidationOutcome(false, string.Empty, string.Empty, Color.Transparent);
            }

            foreach (char c in contactNo)
            {
                if (!char.IsDigit(c))
                {
                    return CreateInvalidOutcome("Contact number cannot contain letters or symbols");
                }
            }

            if (contactNo.Length >= 1 && contactNo[0] != '0')
            {
                return CreateInvalidOutcome("Contact number must start with 09");
            }

            if (contactNo.Length >= 2 && contactNo[1] != '9')
            {
                return CreateInvalidOutcome("Contact number must start with 09");
            }

            if (contactNo.Length > RequiredLength)
            {
                return CreateInvalidOutcome("The contact number must be exactly 11 characters");
            }

            if (contactNo.Length < RequiredLength)
            {
                return CreateInvalidOutcome($"Contact number must be 11 digits ({contactNo.Length}/{RequiredLength})");
            }

            try
            {
                if (Repository.IsFieldTaken("contact_no", contactNo))
                {
                    return CreateInvalidOutcome("The number is already taken");
                }

                return CreateValidOutcome();
            }
            catch (Exception ex)
            {
                return CreateInvalidOutcome("DB Error: " + ex.Message, "!");
            }
        }
    }

    public sealed class EmailFieldValidator : SignUpFieldValidatorBase
    {
        private readonly string _requiredDomainSuffix;

        public EmailFieldValidator(SignUpDatabaseRepository repository, string requiredDomainSuffix = "@gmail.com")
            : base(repository)
        {
            _requiredDomainSuffix = string.IsNullOrWhiteSpace(requiredDomainSuffix)
                ? "@gmail.com"
                : requiredDomainSuffix.Trim();
        }

        public string RequiredDomainSuffix => _requiredDomainSuffix;

        public override FieldValidationOutcome Evaluate(string value, string? companionValue = null)
        {
            string email = (value ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(email))
            {
                return new FieldValidationOutcome(false, string.Empty, string.Empty, Color.Transparent);
            }

            if (!email.EndsWith(_requiredDomainSuffix, StringComparison.OrdinalIgnoreCase) ||
                email.Equals(_requiredDomainSuffix, StringComparison.OrdinalIgnoreCase))
            {
                return CreateInvalidOutcome($"Email address must end with {_requiredDomainSuffix}");
            }

            try
            {
                if (Repository.IsFieldTaken("email_address", email))
                {
                    return CreateInvalidOutcome("The email is already taken");
                }

                return CreateValidOutcome();
            }
            catch (Exception ex)
            {
                return CreateInvalidOutcome("DB Error: " + ex.Message, "!");
            }
        }
    }

    public sealed class PasswordFieldValidator : SignUpFieldValidatorBase
    {
        private readonly int _maxLength;

        public PasswordFieldValidator(SignUpDatabaseRepository repository, int maxLength = 15)
            : base(repository)
        {
            _maxLength = Math.Max(1, maxLength);
        }

        public int MaxLength => _maxLength;

        public override FieldValidationOutcome Evaluate(string value, string? companionValue = null)
        {
            string password = value ?? string.Empty;
            if (string.IsNullOrEmpty(password))
            {
                return new FieldValidationOutcome(false, string.Empty, string.Empty, Color.Transparent);
            }

            if (password.Length > _maxLength)
            {
                return CreateInvalidOutcome($"Password must be {_maxLength} characters or less");
            }

            return CreateValidOutcome();
        }

        public FieldValidationOutcome EvaluateMatch(string password, string confirmPassword)
        {
            string pwd = password ?? string.Empty;
            string confirm = confirmPassword ?? string.Empty;

            if (string.IsNullOrEmpty(confirm))
            {
                return new FieldValidationOutcome(false, string.Empty, string.Empty, Color.Transparent);
            }

            if (pwd == confirm)
            {
                return CreateValidOutcome();
            }

            return CreateInvalidOutcome("Passwords do not match");
        }
    }

    public partial class Form2
    {
        private void ApplyFieldFeedback(
            TextBox inputBox,
            Label? statusLabel,
            Label? indicatorLabel,
            FieldValidationOutcome outcome,
            ref bool stateFlag)
        {
            stateFlag = outcome.IsValid;

            if (string.IsNullOrEmpty(outcome.StatusMessage) && string.IsNullOrEmpty(outcome.BoxIndicator))
            {
                inputBox.BackColor = SystemColors.Window;
            }
            else
            {
                inputBox.BackColor = outcome.IsValid ? Color.Honeydew : Color.MistyRose;
            }

            if (statusLabel != null)
            {
                statusLabel.ForeColor = outcome.IsValid ? Color.Green : Color.Red;
                statusLabel.Text = outcome.StatusMessage;
            }

            if (indicatorLabel != null)
            {
                indicatorLabel.ForeColor = outcome.IndicatorColor;
                indicatorLabel.Text = outcome.BoxIndicator;
            }
        }

        private void ValidateFormState()
        {
            bool areFieldsNotEmpty =
                !string.IsNullOrWhiteSpace(txtUsername.Text) &&
                !string.IsNullOrWhiteSpace(txtContactNo.Text) &&
                !string.IsNullOrWhiteSpace(txtSignUpEmailAddress.Text) &&
                !string.IsNullOrWhiteSpace(txtSignUpPassword.Text) &&
                !string.IsNullOrWhiteSpace(txtConfirmPassword.Text);

            bool isCheckedTerms = chkTerms != null && chkTerms.Checked;

            btnSignUp.Enabled =
                areFieldsNotEmpty &&
                _isUsernameAvailable &&
                _isContactValid &&
                _isEmailValid &&
                _isPasswordValid &&
                _isPasswordMatch &&
                isCheckedTerms;
        }

        private void txtSignUpPassword_TextChanged(object? sender, EventArgs e)
        {
            FieldValidationOutcome outcome = _passwordValidator.Evaluate(txtSignUpPassword.Text);
            ApplyFieldFeedback(
                txtSignUpPassword,
                lblPasswordStatus,
                lblPasswordBoxIndicator,
                outcome,
                ref _isPasswordValid);
        }

        private void ValidatePasswordMatch()
        {
            FieldValidationOutcome outcome = _passwordValidator.EvaluateMatch(
                txtSignUpPassword.Text,
                txtConfirmPassword.Text);

            ApplyFieldFeedback(
                txtConfirmPassword,
                lblConfirmPasswordStatus,
                lblConfirmPasswordBoxIndicator,
                outcome,
                ref _isPasswordMatch);
        }

        private void txtContactNo_TextChanged(object? sender, EventArgs e)
        {
            string contactNo = txtContactNo.Text;
            if (contactNo.Contains(" "))
            {
                contactNo = contactNo.Replace(" ", string.Empty);
                txtContactNo.Text = contactNo;
                txtContactNo.SelectionStart = contactNo.Length;
            }

            FieldValidationOutcome outcome = _contactValidator.Evaluate(contactNo);
            ApplyFieldFeedback(
                txtContactNo,
                lblContactStatus,
                lblContactBoxIndicator,
                outcome,
                ref _isContactValid);
        }

        private void txtSignUpEmailAddress_TextChanged(object? sender, EventArgs e)
        {
            string email = txtSignUpEmailAddress.Text;
            if (email.Contains(" "))
            {
                email = email.Replace(" ", string.Empty);
                txtSignUpEmailAddress.Text = email;
                txtSignUpEmailAddress.SelectionStart = email.Length;
            }

            FieldValidationOutcome outcome = _emailValidator.Evaluate(email);
            ApplyFieldFeedback(
                txtSignUpEmailAddress,
                lblEmailStatus,
                lblEmailBoxIndicator,
                outcome,
                ref _isEmailValid);
        }

        private void txtUsername_TextChanged(object? sender, EventArgs e)
        {
            string username = txtUsername.Text;
            if (username.Contains(" "))
            {
                username = username.Replace(" ", string.Empty);
                txtUsername.Text = username;
                txtUsername.SelectionStart = username.Length;
            }

            FieldValidationOutcome outcome = _usernameValidator.Evaluate(username);
            ApplyFieldFeedback(
                txtUsername,
                lblUsernameStatus,
                lblBoxIndicator,
                outcome,
                ref _isUsernameAvailable);
        }
    }
}