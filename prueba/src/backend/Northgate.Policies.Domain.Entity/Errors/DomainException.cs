namespace Northgate.Policies.Domain.Entity.Errors
{
    /// <summary>How an error is exposed by the API (api-contract.md §5).</summary>
    public enum DomainErrorKind
    {
        /// <summary>400 — a field is invalid.</summary>
        Validation,
        /// <summary>404 — the resource does not exist.</summary>
        NotFound,
        /// <summary>409 — conflicts with the current state caused by a previous action.</summary>
        Conflict,
        /// <summary>422 — well-formed request that violates a business rule.</summary>
        BusinessRule
    }

    /// <summary>
    /// A business-rule violation or validation failure raised by the domain.
    /// Carries a stable machine-readable code from <see cref="ErrorCodes"/>.
    /// </summary>
    public sealed class DomainException : Exception
    {
        public DomainException(DomainErrorKind kind, string code, string title, string detail, string? field = null)
            : base(detail)
        {
            Kind = kind;
            Code = code;
            Title = title;
            Field = field;
        }

        public DomainErrorKind Kind { get; }

        public string Code { get; }

        public string Title { get; }

        /// <summary>Field name (camelCase) for validation errors.</summary>
        public string? Field { get; }
    }
}
