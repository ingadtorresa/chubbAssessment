namespace Northgate.Policies.Infrastructure.Data
{
    /// <summary>Persistence-only counter used to number quotes and policies.</summary>
    public class Sequence
    {
        public string Name { get; set; } = string.Empty;

        public long Value { get; set; }
    }
}
