namespace Northgate.Policies.Domain.Entity.Entities
{
    /// <summary>A jurisdiction of the configured catalog (A2). One time zone per jurisdiction.</summary>
    public sealed record Jurisdiction(string Code, string Name, string TimeZone);
}
