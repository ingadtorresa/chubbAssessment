using Northgate.Policies.Transversal.Common;

namespace Northgate.Policies.Application.IntegrationTest;

/// <summary>Controllable clock: tests move "now" instead of depending on the real date.</summary>
public sealed class FakeClock : IClock
{
    public FakeClock(DateTime utcNow) => UtcNow = utcNow;

    public DateTime UtcNow { get; set; }
}
