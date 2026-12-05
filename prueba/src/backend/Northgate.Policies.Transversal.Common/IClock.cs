namespace Northgate.Policies.Transversal.Common
{
    /// <summary>Source of the current instant. Replaced by a fixed clock in tests.</summary>
    public interface IClock
    {
        DateTime UtcNow { get; }
    }

    public sealed class SystemClock : IClock
    {
        public DateTime UtcNow => DateTime.UtcNow;
    }
}
