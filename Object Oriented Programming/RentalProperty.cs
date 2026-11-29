using System;
using System.Globalization;

namespace Object_Oriented_Programming
{
    public abstract class PropertyListingBase
    {
        private string _propertyName = "Unit Name";
        private string _location = "Unit Location";
        private decimal _monthlyRent;

        protected PropertyListingBase(string propertyName, string location, string rawRentText)
        {
            PropertyName = propertyName;
            Location = location;
            MonthlyRent = ParseRentText(rawRentText);
        }

        public string PropertyName
        {
            get => _propertyName;
            private set => _propertyName = string.IsNullOrWhiteSpace(value) ? "Unit Name" : value.Trim();
        }

        public string Location
        {
            get => _location;
            private set => _location = string.IsNullOrWhiteSpace(value) ? "Unit Location" : value.Trim();
        }

        public decimal MonthlyRent
        {
            get => _monthlyRent;
            private set => _monthlyRent = value < 0m ? 0m : value;
        }

        public virtual decimal ParseRentText(string rawRentText)
        {
            if (string.IsNullOrWhiteSpace(rawRentText))
                return 0m;

            string cleaned = rawRentText
                .ToLowerInvariant()
                .Replace("₱", "")
                .Replace("/month", "")
                .Replace("per month", "")
                .Replace(",", "")
                .Trim();

            bool hasK = cleaned.EndsWith("k");
            if (hasK)
            {
                cleaned = cleaned.Substring(0, cleaned.Length - 1).Trim();
            }

            if (decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal value))
            {
                return hasK ? value * 1000m : value;
            }

            return 0m;
        }

        public abstract decimal ComputeInitialPayment(int durationMonths, int occupants);

        protected static decimal ClampDecimal(decimal value, decimal min, decimal max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }

    public sealed class StandardFeaturedProperty : PropertyListingBase
    {
        public StandardFeaturedProperty(string propertyName, string location, string rawRentText)
            : base(propertyName, location, rawRentText)
        {
        }

        // Standard initial payment: 1 month rent + 1 month security deposit + 1 month advance
        public override decimal ComputeInitialPayment(int durationMonths, int occupants)
        {
            int validMonths = durationMonths < 1 ? 1 : durationMonths;
            int validOccupants = occupants < 1 ? 1 : occupants;
            decimal extraOccupantFee = validOccupants > 2 ? (validOccupants - 2) * 500m : 0m;

            return (MonthlyRent * 3m * (validMonths >= 1 ? 1m : 1m)) + extraOccupantFee;
        }
    }

    public sealed class ExtendedStayProperty : PropertyListingBase
    {
        private readonly decimal _advanceDiscountRate;

        public ExtendedStayProperty(
            string propertyName,
            string location,
            string rawRentText,
            decimal advanceDiscountRate = 0.05m)
            : base(propertyName, location, rawRentText)
        {
            _advanceDiscountRate = ClampDecimal(advanceDiscountRate, 0m, 0.50m);
        }

        // Extended stay (6+ months): 5% discount on advance rent
        public override decimal ComputeInitialPayment(int durationMonths, int occupants)
        {
            int validOccupants = occupants < 1 ? 1 : occupants;
            decimal extraOccupantFee = validOccupants > 2 ? (validOccupants - 2) * 500m : 0m;
            decimal discountedAdvance = MonthlyRent * (1m - _advanceDiscountRate);

            return MonthlyRent + MonthlyRent + discountedAdvance + extraOccupantFee;
        }
    }
}