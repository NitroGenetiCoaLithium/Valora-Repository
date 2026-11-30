using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Object_Oriented_Programming
{
    public sealed class AddUnitValidator : ListingValidatorBase
    {
        public const int MinNameLength = 3;
        public const int MaxNameLength = 80;
        public const int MinLocationLength = 3;
        public const int MaxLocationLength = 120;
        public const int MaxOwnerNameLength = 80;
        public const int MaxDescriptionLength = 200;
        public const decimal MaxMonthlyRent = 20000m;

        private static readonly Regex PlainAlphaNumericSpaceRegex = new Regex(@"^[A-Za-z0-9 ]+$", RegexOptions.Compiled);
        private static readonly Regex OwnerNameRegex = new Regex(@"^[A-Za-z ]+$", RegexOptions.Compiled);
        private static readonly Regex RentInputRegex = new Regex(@"^₱?\d+(?:\.\d{1})?$", RegexOptions.Compiled);

        public bool TryValidateNewUnit(
            string unitName,
            string location,
            string rawMonthlyRent,
            string selectedUnitType,
            string customUnitType,
            string ownerName,
            string description,
            out RentalUnitBase? validatedUnit,
            out string errorMessage,
            out string focusField)
        {
            validatedUnit = null;
            focusField = string.Empty;

            string cleanName = (unitName ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(cleanName))
            {
                errorMessage = "Unit Name is required.";
                focusField = "unitName";
                return false;
            }

            if (cleanName.Length < MinNameLength || cleanName.Length > MaxNameLength)
            {
                errorMessage = $"Unit Name must be between {MinNameLength} and {MaxNameLength} characters.";
                focusField = "unitName";
                return false;
            }

            if (!PlainAlphaNumericSpaceRegex.IsMatch(cleanName))
            {
                errorMessage = "Unit Name cannot contain negative signs or symbols (letters, numbers, and spaces only).";
                focusField = "unitName";
                return false;
            }

            string cleanLocation = (location ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(cleanLocation))
            {
                errorMessage = "Location is required.";
                focusField = "location";
                return false;
            }

            if (cleanLocation.Length < MinLocationLength || cleanLocation.Length > MaxLocationLength)
            {
                errorMessage = $"Location must be between {MinLocationLength} and {MaxLocationLength} characters.";
                focusField = "location";
                return false;
            }

            if (!PlainAlphaNumericSpaceRegex.IsMatch(cleanLocation))
            {
                errorMessage = "Location cannot contain negative signs or symbols (letters, numbers, and spaces only).";
                focusField = "location";
                return false;
            }

            string cleanRentText = (rawMonthlyRent ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(cleanRentText))
            {
                errorMessage = "Monthly Rent is required.";
                focusField = "rawMonthlyRent";
                return false;
            }

            if (cleanRentText.Contains("-") || !RentInputRegex.IsMatch(cleanRentText))
            {
                errorMessage = "Monthly Rent allows only an optional ₱ sign and up to 1 decimal place (no negative signs or symbols).";
                focusField = "rawMonthlyRent";
                return false;
            }

            string numericRent = cleanRentText.StartsWith("₱") ? cleanRentText[1..] : cleanRentText;
            if (!decimal.TryParse(numericRent, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out decimal monthlyRent))
            {
                errorMessage = "Please enter a valid numeric Monthly Rent.";
                focusField = "rawMonthlyRent";
                return false;
            }

            if (monthlyRent <= 0m)
            {
                errorMessage = "Monthly Rent must be greater than ₱0.";
                focusField = "rawMonthlyRent";
                return false;
            }

            if (monthlyRent > MaxMonthlyRent)
            {
                errorMessage = $"Monthly Rent cannot exceed ₱{MaxMonthlyRent.ToString("N0", CultureInfo.InvariantCulture)} per month.";
                focusField = "rawMonthlyRent";
                return false;
            }

            string resolvedType = ResolveUnitType(selectedUnitType, customUnitType, out string typeError);
            if (!string.IsNullOrEmpty(typeError))
            {
                errorMessage = typeError;
                focusField = string.Equals((selectedUnitType ?? string.Empty).Trim(), "Custom...", StringComparison.OrdinalIgnoreCase)
                    ? "customUnitType"
                    : "unitType";
                return false;
            }

            string cleanOwner = (ownerName ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(cleanOwner))
            {
                errorMessage = "Owner Name is required.";
                focusField = "ownerName";
                return false;
            }

            if (cleanOwner.Length < 2 || cleanOwner.Length > MaxOwnerNameLength || !OwnerNameRegex.IsMatch(cleanOwner))
            {
                errorMessage = $"Owner Name must be 2 to {MaxOwnerNameLength} letters without symbols or numbers.";
                focusField = "ownerName";
                return false;
            }

            string cleanDescription = (description ?? string.Empty).Trim();
            if (cleanDescription.Length > MaxDescriptionLength)
            {
                errorMessage = $"Description cannot exceed {MaxDescriptionLength} characters.";
                focusField = "description";
                return false;
            }

            if (!base.IsValidListing(cleanName, cleanLocation, monthlyRent, out errorMessage))
            {
                focusField = "unitName";
                return false;
            }

            validatedUnit = RentalUnitFactory.CreateUnit(
                unitId: 0,
                unitName: cleanName,
                location: cleanLocation,
                monthlyRent: monthlyRent,
                unitType: resolvedType,
                ownerName: cleanOwner,
                description: cleanDescription);

            errorMessage = string.Empty;
            return true;
        }

        public override string FormatRentDisplay(decimal monthlyRent)
        {
            return $"₱{Math.Max(0m, monthlyRent).ToString("N1", CultureInfo.InvariantCulture)}/month";
        }

        private static string ResolveUnitType(string selectedUnitType, string customUnitType, out string errorMessage)
        {
            string choice = (selectedUnitType ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(choice))
            {
                errorMessage = "Please select a Unit Type or choose Custom...";
                return string.Empty;
            }

            if (string.Equals(choice, "Custom...", StringComparison.OrdinalIgnoreCase))
            {
                string custom = (customUnitType ?? string.Empty).Trim();
                if (string.IsNullOrEmpty(custom))
                {
                    errorMessage = "Please enter your custom Unit Type.";
                    return string.Empty;
                }

                if (custom.Length < 2 || custom.Length > 40 || !PlainAlphaNumericSpaceRegex.IsMatch(custom))
                {
                    errorMessage = "Custom Unit Type must be 2 to 40 letters/numbers/spaces only.";
                    return string.Empty;
                }

                errorMessage = string.Empty;
                return custom;
            }

            errorMessage = string.Empty;
            return choice;
        }
    }
}