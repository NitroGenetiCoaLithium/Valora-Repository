using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Object_Oriented_Programming
{
    public enum PriceSortOption
    {
        Default = 0,
        LowestToHighest = 1,
        HighestToLowest = 2
    }

    public static class UserSessionContext
    {
        private static string _currentUsername = string.Empty;

        public static string CurrentUsername
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_currentUsername))
                {
                    return _currentUsername;
                }

                try
                {
                    var repo = new UnitRepository();
                    string? activeUser = repo.GetActiveUsernameFromLogin();
                    if (!string.IsNullOrWhiteSpace(activeUser))
                    {
                        _currentUsername = activeUser.Trim();
                        return _currentUsername;
                    }
                }
                catch
                {
                    // Fallback to guest if database is unreachable.
                }

                return "guest";
            }
        }

        public static void SetActiveUser(string? username)
        {
            string cleaned = (username ?? string.Empty).Trim();
            _currentUsername = string.IsNullOrEmpty(cleaned) ? "guest" : cleaned;
        }

        public static void SignOut()
        {
            _currentUsername = "guest";
        }
    }

    public abstract class RentalUnitBase
    {
        private int _unitId;
        private string _unitName = string.Empty;
        private string _location = string.Empty;
        private decimal _monthlyRent;
        private string _ownerName = string.Empty;
        private string _description = string.Empty;

        protected RentalUnitBase(
            int unitId,
            string unitName,
            string location,
            decimal monthlyRent,
            string unitType,
            string ownerName,
            string description = "")
        {
            _unitId = Math.Max(0, unitId);
            UnitType = string.IsNullOrWhiteSpace(unitType) ? "Apartment" : unitType.Trim();
            UnitName = unitName;
            Location = location;
            MonthlyRent = monthlyRent;
            OwnerName = ownerName;
            Description = description;
        }

        public int UnitId
        {
            get => _unitId;
            internal set => _unitId = Math.Max(0, value);
        }

        public string UnitName
        {
            get => _unitName;
            set => _unitName = (value ?? string.Empty).Trim();
        }

        public string Location
        {
            get => _location;
            set => _location = (value ?? string.Empty).Trim();
        }

        public decimal MonthlyRent
        {
            get => _monthlyRent;
            set => _monthlyRent = Math.Max(0m, Math.Round(value, 1, MidpointRounding.AwayFromZero));
        }

        public string UnitType { get; }

        public string OwnerName
        {
            get => _ownerName;
            set => _ownerName = (value ?? string.Empty).Trim();
        }

        public string Description
        {
            get => _description;
            set => _description = (value ?? string.Empty).Trim();
        }

        public bool HasDescription => !string.IsNullOrWhiteSpace(_description);

        public virtual string GetPriceBadgeText()
        {
            string formatted = _monthlyRent % 1m == 0m
                ? _monthlyRent.ToString("N0", CultureInfo.InvariantCulture)
                : _monthlyRent.ToString("N1", CultureInfo.InvariantCulture);

            return $"₱{formatted}/month";
        }

        public virtual string GetCategorySummary() => $"{UnitType} • {_location}";

        public virtual string GetOwnerDisplayText() =>
            string.IsNullOrWhiteSpace(_ownerName) ? "Owner: Unspecified" : $"Owner: {_ownerName}";

        public virtual string GetDescriptionDisplayText() => _description;
    }

    public sealed class ApartmentUnit : RentalUnitBase
    {
        public ApartmentUnit(
            int unitId,
            string unitName,
            string location,
            decimal monthlyRent,
            string ownerName,
            string description = "")
            : base(unitId, unitName, location, monthlyRent, "Apartment", ownerName, description)
        {
        }

        public override string GetCategorySummary() => $"Apartment Unit • {Location}";

        public override string GetOwnerDisplayText() =>
            string.IsNullOrWhiteSpace(OwnerName) ? "Apartment Owner: Unspecified" : $"Owner: {OwnerName}";

        public override string GetDescriptionDisplayText() =>
            HasDescription ? $"Details: {Description}" : string.Empty;
    }

    public sealed class DormRoomUnit : RentalUnitBase
    {
        public DormRoomUnit(
            int unitId,
            string unitName,
            string location,
            decimal monthlyRent,
            string ownerName,
            string description = "")
            : base(unitId, unitName, location, monthlyRent, "Dorm Room", ownerName, description)
        {
        }

        public override string GetCategorySummary() => $"Dormitory Room • {Location}";

        public override string GetOwnerDisplayText() =>
            string.IsNullOrWhiteSpace(OwnerName) ? "Dorm Owner: Unspecified" : $"Owner: {OwnerName}";

        public override string GetDescriptionDisplayText() =>
            HasDescription ? $"Room Notes: {Description}" : string.Empty;
    }

    public sealed class CustomRentalUnit : RentalUnitBase
    {
        public CustomRentalUnit(
            int unitId,
            string unitName,
            string location,
            decimal monthlyRent,
            string unitType,
            string ownerName,
            string description = "")
            : base(unitId, unitName, location, monthlyRent, unitType, ownerName, description)
        {
        }

        public override string GetCategorySummary() => $"{UnitType} • {Location}";

        public override string GetDescriptionDisplayText() =>
            HasDescription ? $"Notes: {Description}" : string.Empty;
    }

    public static class RentalUnitFactory
    {
        public static RentalUnitBase CreateUnit(
            int unitId,
            string unitName,
            string location,
            decimal monthlyRent,
            string unitType,
            string ownerName,
            string description = "")
        {
            string normalizedType = (unitType ?? string.Empty).Trim();

            if (string.Equals(normalizedType, "Dorm Room", StringComparison.OrdinalIgnoreCase))
            {
                return new DormRoomUnit(unitId, unitName, location, monthlyRent, ownerName, description);
            }

            if (string.Equals(normalizedType, "Apartment", StringComparison.OrdinalIgnoreCase))
            {
                return new ApartmentUnit(unitId, unitName, location, monthlyRent, ownerName, description);
            }

            return new CustomRentalUnit(unitId, unitName, location, monthlyRent, normalizedType, ownerName, description);
        }
    }

    public sealed class RentalPriceSorter
    {
        public IReadOnlyList<RentalUnitBase> Sort(IEnumerable<RentalUnitBase> units, PriceSortOption sortOption)
        {
            if (units == null)
            {
                return Array.Empty<RentalUnitBase>();
            }

            return sortOption switch
            {
                PriceSortOption.LowestToHighest => units
                    .OrderBy(u => u.MonthlyRent)
                    .ThenBy(u => u.UnitName, StringComparer.OrdinalIgnoreCase)
                    .ToList(),

                PriceSortOption.HighestToLowest => units
                    .OrderByDescending(u => u.MonthlyRent)
                    .ThenBy(u => u.UnitName, StringComparer.OrdinalIgnoreCase)
                    .ToList(),

                _ => units.ToList()
            };
        }
    }

    public sealed class RentalTransactionRecord
    {
        public int TransactionId { get; init; }
        public string Username { get; init; } = string.Empty;
        public string UnitName { get; init; } = string.Empty;
        public string Location { get; init; } = string.Empty;
        public decimal MonthlyRent { get; init; }
        public decimal TotalAmount { get; init; }
        public string Status { get; init; } = "Reserved";
        public DateTime ReservedAt { get; init; } = DateTime.Now;
    }
}