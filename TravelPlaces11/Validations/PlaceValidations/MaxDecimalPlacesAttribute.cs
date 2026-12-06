using System.ComponentModel.DataAnnotations;

namespace TravelPlaces11.Validation.PlaceValidations
{
    public class MaxDecimalPlacesAttribute : ValidationAttribute
    {
        private readonly int _places;

        public MaxDecimalPlacesAttribute(int places)
        {
            _places = places;
        }

        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            if (value is null)
            {
                return ValidationResult.Success;
            }

            if (value is decimal number)
            {
                var rounded = Math.Round(number, _places);

                if (rounded == number)
                {
                    return ValidationResult.Success;
                }
            }

            return new ValidationResult(
                $"Полето {validationContext.DisplayName} може да има най-много {_places} цифри след десетичната точка.");
        }
    }
}