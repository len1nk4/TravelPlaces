using System.ComponentModel.DataAnnotations;

namespace TravelPlaces11.Validation.PlaceValidations
{
    public class NotFutureDateAttribute : ValidationAttribute
    {
        private readonly int _minYear;

        public NotFutureDateAttribute(int minYear)
        {
            _minYear = minYear;
        }

        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            if (value is null)
            {
                return ValidationResult.Success;
            }

            var today = DateTime.Today;

            if (value is DateTime date && date.Year >= _minYear && date.Date <= today)
            {
                return ValidationResult.Success;
            }

            return new ValidationResult(
                $"Полето {validationContext.DisplayName} трябва да е между 01.01.{_minYear} и {today:dd.MM.yyyy}.");
        }
    }
}