using Northgate.Policies.Domain.Entity.Errors;

namespace Northgate.Policies.Services.WebApi.Modules.Agent
{
    /// <summary>
    /// Identity without authentication (assumption A7): the agent's name travels in the X-Agent-Name header and is
    /// recorded as "who" on every change (NFR1). With real authentication it would come from the token.
    /// </summary>
    public static class AgentName
    {
        public const string Header = "X-Agent-Name";
        public const int MaxLength = 100;

        public static string Require(string? headerValue)
        {
            var name = headerValue?.Trim();
            if (string.IsNullOrEmpty(name) || name.Length > MaxLength)
            {
                throw DomainErrors.AgentNameRequired();
            }

            return name;
        }
    }
}
