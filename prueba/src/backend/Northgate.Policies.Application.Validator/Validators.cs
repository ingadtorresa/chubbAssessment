using FluentValidation;
using Northgate.Policies.Application.DTO;

namespace Northgate.Policies.Application.Validator
{
    /// <summary>
    /// Shape of the requests at the API boundary: required fields, lengths and static ranges. They return every
    /// field error in one response. Rules that need "today", the catalog or the current state live in the domain.
    /// </summary>
    internal static class Rules
    {
        public const decimal MinInsuredValue = 10_000.00m;
        public const decimal MaxInsuredValue = 2_000_000.00m;
        public const string InsuredValueMessage = "Insured value must be between 10,000.00 and 2,000,000.00.";

        public static IRuleBuilderOptions<T, decimal?> InsuredValue<T>(this IRuleBuilder<T, decimal?> rule) =>
            rule.NotNull().WithMessage("Insured value is required.")
                .InclusiveBetween(MinInsuredValue, MaxInsuredValue).WithMessage(InsuredValueMessage)
                .PrecisionScale(9, 2, ignoreTrailingZeros: true).WithMessage("Insured value must have at most two decimals.");

        public static IRuleBuilderOptions<T, string?> RequiredText<T>(this IRuleBuilder<T, string?> rule, string label, int max) =>
            rule.Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage($"{label} is required.")
                .Must(v => v is null || v.Trim().Length <= max).WithMessage($"{label} must be at most {max} characters.");
    }

    public sealed class CreateQuoteRequestValidator : AbstractValidator<CreateQuoteRequest>
    {
        public CreateQuoteRequestValidator()
        {
            RuleFor(x => x.BusinessName)
                .Must(v => v is not null && v.Trim().Length is >= 2 and <= 200)
                .WithMessage("Business name must be between 2 and 200 characters.");
            RuleFor(x => x.BusinessType).RequiredText("Business type", 20);
            RuleFor(x => x.InsuredValue).InsuredValue();
            RuleFor(x => x.StartDate).NotNull().WithMessage("Start date is required.");
            RuleFor(x => x.Jurisdiction).RequiredText("Jurisdiction", 10);
        }
    }

    public sealed class ReviewQuoteRequestValidator : AbstractValidator<ReviewQuoteRequest>
    {
        public ReviewQuoteRequestValidator()
        {
            RuleFor(x => x.Comment).RequiredText("Comment", 500);
        }
    }

    public sealed class EndorsePolicyRequestValidator : AbstractValidator<EndorsePolicyRequest>
    {
        public EndorsePolicyRequestValidator()
        {
            RuleFor(x => x.NewInsuredValue).InsuredValue();
            RuleFor(x => x.EffectiveDate).NotNull().WithMessage("Effective date is required.");
            RuleFor(x => x.Reason).RequiredText("Reason", 500);
        }
    }

    public sealed class CancelPolicyRequestValidator : AbstractValidator<CancelPolicyRequest>
    {
        public CancelPolicyRequestValidator()
        {
            RuleFor(x => x.EffectiveDate).NotNull().WithMessage("Effective date is required.");
            RuleFor(x => x.Reason).RequiredText("Reason", 500);
        }
    }

    public sealed class ChangeReviewRuleRequestValidator : AbstractValidator<ChangeReviewRuleRequest>
    {
        private const string ThresholdMessage = "Threshold must be between 10,000.00 and 2,000,000.00.";

        public ChangeReviewRuleRequestValidator()
        {
            RuleFor(x => x.MaxInsuredValueWithoutReview).NotNull().WithMessage("Threshold is required.")
                .InclusiveBetween(Rules.MinInsuredValue, Rules.MaxInsuredValue).WithMessage(ThresholdMessage);
            RuleFor(x => x.HighRiskMaxInsuredValueWithoutReview).NotNull().WithMessage("Threshold is required.")
                .InclusiveBetween(Rules.MinInsuredValue, Rules.MaxInsuredValue).WithMessage(ThresholdMessage);
            RuleFor(x => x.HighRiskBusinessTypes).NotNull().WithMessage("High-risk business types are required (may be empty).");
            RuleFor(x => x.Reason).RequiredText("Reason", 500);
        }
    }
}
