namespace Northgate.Policies.Domain.Entity.Enums
{
    public enum BusinessType
    {
        Office,
        RetailShop,
        Restaurant,
        Workshop
    }

    /// <summary>Derived status of a quote (requirements.md §2).</summary>
    public enum QuoteStatus
    {
        PendingReview,
        ReadyToIssue,
        Issued,
        Rejected,
        Expired
    }

    /// <summary>Status of a policy. Only Active and Cancelled are stored; Expired is derived.</summary>
    public enum PolicyStatus
    {
        Active,
        Cancelled,
        Expired
    }

    public enum ReviewDecision
    {
        Approved,
        Rejected
    }

    public enum VersionType
    {
        Issue,
        Endorsement
    }

    public enum MovementType
    {
        Issue,
        Endorsement,
        Cancellation
    }
}
