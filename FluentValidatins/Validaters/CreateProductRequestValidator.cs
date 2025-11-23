using FluentValidatins.Models;
using FluentValidation;

namespace FluentValidatins.Validaters
{
    // Validator class for validating CreateProductRequest using FluentValidation
    public class CreateProductRequestValidator : AbstractValidator<CreateProductRequest>
    {
        // Constructor – all validation rules are defined inside it
        public CreateProductRequestValidator()
        {
            // =======================
            // Name Validation
            // =======================

            // Rule: Name must not be empty
            RuleFor(p => p.Name)
                .NotEmpty() // ensures name is required
                .WithMessage("Product name is required.")

                // Rule: Name length must be between 3 and 255 characters
                .Length(3, 255).WithMessage("Product name must be between 3 and 255 characters.");

            // =======================
            // Description Validation
            // =======================

            // Rule: Description can be empty BUT must not exceed 1000 chars
            RuleFor(p => p.Description)
                .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters.");

            // =======================
            // SKU Validation
            // =======================

            RuleFor(p => p.SKU)
                .NotEmpty().WithMessage("SKU is required.") // required field
                                                            // Must match PRD-12345 format
                .Matches(@"^PRD-\d{5}$").WithMessage("SKU Must Be Like 'PRD-12345'");

            // =======================
            // Price Validation
            // =======================

            RuleFor(p => p.Price)
                .GreaterThan(0).WithMessage("Price must be greater than zero."); // cannot be 0 or negative

            // =======================
            // Stock Quantity Validation
            // =======================

            RuleFor(p => p.StockQuantity)
                .GreaterThanOrEqualTo(0).WithMessage("Stock quantity cannot be negative.");

            // =======================
            // Launch Date Validation
            // =======================

            RuleFor(p => p.LaunchDate)
                // Custom function: date must be today or in the future
                .Must(BeInTodayOrFuture)
                .WithMessage("Launch date must be today or in the future.");

            // =======================
            // Category Validation
            // =======================

            RuleFor(p => p.Category)
                .IsInEnum().WithMessage("Invalid category."); // must match a value in enum

            // =======================
            // ImageUrl Validation
            // =======================

            RuleFor(p => p.ImageUrl)
                // Only validate URL if ImageUrl is NOT null or whitespace
                .Must(BeValidUrl).When(x => !string.IsNullOrWhiteSpace(x.ImageUrl))
                .WithMessage("ImageUrl must be a valid URL.");

            // =======================
            // Weight Validation
            // =======================

            RuleFor(p => p.Weight)
                // Range: 0.01 → 1000
                .InclusiveBetween(0.01m, 1000m)
                .WithMessage("Weight must be between 0.01 and 1000 kg.");

            // =======================
            // Warranty Validation
            // =======================

            RuleFor(p => p.WarrantPeriodMonths)
                // Must be only one of these values (custom)
                .Must(MustBe_0_12_24_36)
                .WithMessage("Warrant Period Months Must Be 0, 12, 24, 36");

            // =======================
            // Return Policy Validation (Conditional Rule)
            // =======================

            // Apply rules ONLY if IsReturnable == true
            When(p => p.IsReturnable, () =>
            {
                RuleFor(p => p.ReturnPolicyDescription)
                    .NotEmpty()
                    .WithMessage("Return Policy Description is required when the product is returnable");
            });

            // =======================
            // Tags Validation
            // =======================

            RuleFor(p => p.Tags)
                // List must contain max 5 items
                .Must(t => t.Count <= 5)
                .WithMessage("A Maximum of 5 tags is allowed");
        }

        // ========== Custom Helper Functions ==========

        // Checks if the warranty is one of the allowed values
        private bool MustBe_0_12_24_36(int arg)
            => arg == 0 || arg == 12 || arg == 24 || arg == 36;

        // Validates if a string is a valid URL format
        private bool BeValidUrl(string arg)
            => Uri.TryCreate(arg, UriKind.Absolute, out _);

        // Checks if launch date is today or future
        private bool BeInTodayOrFuture(DateTime time)
            => time.Date >= DateTime.Today;
    }

}
