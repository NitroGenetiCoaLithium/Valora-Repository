using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Object_Oriented_Programming
{
    public abstract class ListingValidatorBase
    {
        public virtual bool IsValidListing(string propertyName, string location, decimal monthlyRent, out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(propertyName))
            {
                errorMessage = "Property name is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(location))
            {
                errorMessage = "Location is required.";
                return false;
            }

            if (monthlyRent <= 0m)
            {
                errorMessage = "Monthly rent must be greater than zero.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        public virtual string FormatRentDisplay(decimal monthlyRent)
        {
            return $"₱{Math.Max(0m, monthlyRent).ToString("N2", CultureInfo.InvariantCulture)}/month";
        }
    }

    public sealed class FeaturedListingValidator : ListingValidatorBase
    {
        private readonly decimal _minimumRent;

        public FeaturedListingValidator(decimal minimumRent = 1000m)
        {
            _minimumRent = Math.Max(0m, minimumRent);
        }

        public decimal MinimumRent => _minimumRent;

        public override bool IsValidListing(string propertyName, string location, decimal monthlyRent, out string errorMessage)
        {
            if (!base.IsValidListing(propertyName, location, monthlyRent, out errorMessage))
            {
                return false;
            }

            if (monthlyRent < _minimumRent)
            {
                errorMessage = $"Monthly rent must be at least ₱{_minimumRent.ToString("N2", CultureInfo.InvariantCulture)}.";
                return false;
            }

            return true;
        }

        public override string FormatRentDisplay(decimal monthlyRent)
        {
            decimal safeRent = Math.Max(0m, monthlyRent);
            if (safeRent >= 1000m && safeRent % 1000m == 0m)
            {
                return $"₱{(safeRent / 1000m).ToString("0.##", CultureInfo.InvariantCulture)}k/month";
            }

            return base.FormatRentDisplay(safeRent);
        }

        public decimal ParseRentAmount(string rawRentText)
        {
            if (string.IsNullOrWhiteSpace(rawRentText))
            {
                return 0m;
            }

            string normalized = rawRentText.Trim().ToLowerInvariant();
            Match kMatch = Regex.Match(normalized, @"(\d+(?:\.\d+)?)\s*k");
            if (kMatch.Success && decimal.TryParse(kMatch.Groups[1].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal kValue))
            {
                return Math.Round(kValue * 1000m, 2, MidpointRounding.AwayFromZero);
            }

            string numericOnly = Regex.Replace(normalized, @"[^0-9.]", string.Empty);
            if (decimal.TryParse(numericOnly, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal amount))
            {
                return Math.Round(amount, 2, MidpointRounding.AwayFromZero);
            }

            return 0m;
        }
    }
}