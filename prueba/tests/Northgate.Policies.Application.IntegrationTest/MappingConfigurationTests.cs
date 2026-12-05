using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using Northgate.Policies.Application.Main.Commons;

namespace Northgate.Policies.Application.IntegrationTest;

[TestClass]
public sealed class MappingConfigurationTests
{
    /// <summary>Every DTO member is mapped or explicitly ignored, so no field silently stays empty.</summary>
    [TestMethod]
    public void MappingsProfile_IsValid()
    {
        var configuration = new MapperConfiguration(cfg => cfg.AddProfile<MappingsProfile>(), NullLoggerFactory.Instance);

        configuration.AssertConfigurationIsValid();
    }
}
