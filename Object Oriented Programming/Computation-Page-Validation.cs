using System;
using System.Windows.Forms;

namespace Object_Oriented_Programming
{
    public class RentalComputationBase
    {
        public const int MinRentalDays = 1;
        public const int MaxRentalDays = 365;
        public const int MinOccupants = 1;
        public const int MaxOccupants = 5;

        private decimal _monthlyRent;

        public decimal MonthlyRent
        {
            get => _monthlyRent;
            set => _monthlyRent = Math.Max(0m, value);
        }

        protected RentalComputationBase(decimal monthlyRent = 0m)
        {
            MonthlyRent = monthlyRent;
        }

        public int GetMaxDaysForMonth(DateTime date)
        {
            return DateTime.DaysInMonth(date.Year, date.Month);
        }

        public virtual decimal GetDailyRate(DateTime referenceDate)
        {
            int daysInMonth = GetMaxDaysForMonth(referenceDate);
            if (daysInMonth <= 0 || MonthlyRent <= 0m)
                return 0m;

            return Math.Round(MonthlyRent / daysInMonth, 2, MidpointRounding.AwayFromZero);
        }

        public int GetRentalDays(DateTime startDate, DateTime endDate)
        {
            int days = (endDate.Date - startDate.Date).Days + 1;
            return Math.Clamp(days, MinRentalDays, MaxRentalDays);
        }

        public int GetRentalMonthsCount(int rentalDays)
        {
            if (rentalDays <= 0)
                return 1;

            int months = (int)Math.Ceiling(rentalDays / 30.0);
            return Math.Clamp(months, 1, 12);
        }

        public virtual decimal CalculateStayFee(DateTime startDate, int rentalDays)
        {
            if (MonthlyRent <= 0m || rentalDays <= 0)
                return 0m;

            if (rentalDays >= MaxRentalDays)
                return Math.Round(MonthlyRent * 12m, 2, MidpointRounding.AwayFromZero);

            decimal dailyRate = GetDailyRate(startDate);
            return Math.Round(dailyRate * rentalDays, 2, MidpointRounding.AwayFromZero);
        }

        public virtual decimal CalculateMonthlyDepositTotal(int rentalDays, out int depositMonths)
        {
            depositMonths = GetRentalMonthsCount(rentalDays);
            if (MonthlyRent <= 0m)
                return 0m;

            decimal perMonthDeposit = Math.Round(MonthlyRent * 0.5m, 2, MidpointRounding.AwayFromZero);
            return Math.Round(perMonthDeposit * depositMonths, 2, MidpointRounding.AwayFromZero);
        }

        public virtual decimal CalculateFirstMonthAdvance(DateTime startDate, int rentalDays)
        {
            if (MonthlyRent <= 0m || rentalDays <= 0)
                return 0m;

            int daysInFirstMonth = GetMaxDaysForMonth(startDate);
            if (rentalDays < daysInFirstMonth)
            {
                return CalculateStayFee(startDate, rentalDays);
            }

            return Math.Round(MonthlyRent, 2, MidpointRounding.AwayFromZero);
        }

        public decimal CalculateTotalInitialPayment(DateTime startDate, int rentalDays)
        {
            decimal stayFee = CalculateStayFee(startDate, rentalDays);
            decimal depositTotal = CalculateMonthlyDepositTotal(rentalDays, out _);
            decimal advancePayment = CalculateFirstMonthAdvance(startDate, rentalDays);
            return stayFee + depositTotal + advancePayment;
        }
    }

    public sealed class Rental_Computation_Validation : RentalComputationBase
    {
        public Rental_Computation_Validation(decimal monthlyRent = 0m)
            : base(monthlyRent)
        {
        }

        public bool TryValidateDateRange(
            DateTime startDate,
            DateTime endDate,
            out DateTime correctedStartDate,
            out DateTime correctedEndDate,
            out string errorMessage)
        {
            DateTime start = startDate.Date;
            DateTime end = endDate.Date;

            if (start < DateTime.Today)
            {
                correctedStartDate = DateTime.Today;
                correctedEndDate = end < DateTime.Today ? DateTime.Today : end;
                errorMessage = "The rental start date cannot be in the past. Please select today or a future date.";
                return false;
            }

            if (end < start)
            {
                correctedStartDate = start;
                correctedEndDate = start;
                errorMessage =
                    $"The End of Rental ({end:MMMM dd, yyyy}) cannot be earlier than the Start of Rental ({start:MMMM dd, yyyy}). " +
                    "Please select an end date on or after the start date.";
                return false;
            }

            int totalDays = (end - start).Days + 1;
            if (totalDays > MaxRentalDays)
            {
                correctedStartDate = start;
                correctedEndDate = start.AddDays(MaxRentalDays - 1);
                errorMessage =
                    $"The selected rental period ({totalDays} days) exceeds the maximum limit of 1 year ({MaxRentalDays} days). " +
                    $"Please choose an End of Rental on or before {correctedEndDate:MMMM dd, yyyy}.";
                return false;
            }

            correctedStartDate = start;
            correctedEndDate = end;
            errorMessage = string.Empty;
            return true;
        }

        public bool TryValidateRentalDurationDays(
            string rawText,
            out int validDays,
            out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(rawText))
            {
                validDays = MinRentalDays;
                errorMessage = $"Rental duration cannot be empty. Please enter a number from {MinRentalDays} to {MaxRentalDays} days (1 year max).";
                return false;
            }

            if (!int.TryParse(rawText.Trim(), out int parsedDays))
            {
                validDays = MinRentalDays;
                errorMessage = $"Invalid input. Please enter whole numbers only ({MinRentalDays} to {MaxRentalDays} days).";
                return false;
            }

            if (parsedDays <= 0)
            {
                validDays = MinRentalDays;
                errorMessage = $"Rental duration cannot be 0. Please enter at least {MinRentalDays} day up to {MaxRentalDays} days (1 year maximum).";
                return false;
            }

            if (parsedDays > MaxRentalDays)
            {
                validDays = MaxRentalDays;
                errorMessage = $"Rental duration cannot exceed 1 year ({MaxRentalDays} days). Your input has been adjusted to the maximum of {MaxRentalDays} days.";
                return false;
            }

            validDays = parsedDays;
            errorMessage = string.Empty;
            return true;
        }

        public bool TryValidateOccupants(
            string rawText,
            out int occupants,
            out string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(rawText))
            {
                occupants = MinOccupants;
                errorMessage = $"Number of occupants cannot be empty. Please enter a value from {MinOccupants} to {MaxOccupants}.";
                return false;
            }

            if (!int.TryParse(rawText.Trim(), out int parsedOccupants))
            {
                occupants = MinOccupants;
                errorMessage = $"Invalid input. Please enter whole numbers only from {MinOccupants} to {MaxOccupants} for number of occupants.";
                return false;
            }

            if (parsedOccupants <= 0)
            {
                occupants = MinOccupants;
                errorMessage = $"Number of occupants cannot be 0. Please enter at least {MinOccupants} up to {MaxOccupants} occupants.";
                return false;
            }

            if (parsedOccupants > MaxOccupants)
            {
                occupants = MaxOccupants;
                errorMessage = $"Maximum allowed number of occupants is {MaxOccupants}. Please enter a value from {MinOccupants} to {MaxOccupants}.";
                return false;
            }

            occupants = parsedOccupants;
            errorMessage = string.Empty;
            return true;
        }

        public void HandleDurationKeyPress(TextBox textBox, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            if (!char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        public void HandleOccupantsKeyPress(TextBox textBox, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            if (!char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                return;
            }

            bool isReplacingAll = textBox.SelectionLength == textBox.Text.Length;
            if (e.KeyChar == '0' && (textBox.Text.Length == 0 || isReplacingAll))
            {
                e.Handled = true;
            }
        }
    }
}