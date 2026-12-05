namespace Northgate.Policies.Infrastructure.Interface
{
    public static class Sequences
    {
        public const string Quote = "Quote";
        public const string Policy = "Policy";
    }

    /// <summary>Atomic consecutive numbers for quotes and policies (spec point 12). Gaps are possible if a save fails.</summary>
    public interface ISequenceRepository
    {
        Task<long> NextValueAsync(string sequenceName);
    }
}
