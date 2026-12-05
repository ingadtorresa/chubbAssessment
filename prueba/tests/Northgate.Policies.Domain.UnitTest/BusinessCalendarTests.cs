using Northgate.Policies.Domain.Entity.Rules;
using static Northgate.Policies.Domain.UnitTest.TestData;

namespace Northgate.Policies.Domain.UnitTest;

/// <summary>requirements.md BR-D, cases D-1 … D-4.</summary>
[TestClass]
public sealed class BusinessCalendarTests
{
    [TestMethod]
    public void D1_TodayInMadrid_IsAlreadyTheNextDay()
    {
        Assert.AreEqual(Date(2026, 12, 6), BusinessCalendar.Today(Utc(2026, 12, 6, 0, 30), "Europe/Madrid"));
    }

    [TestMethod]
    public void D2_TodayInBogota_IsStillThePreviousDay()
    {
        Assert.AreEqual(Date(2026, 12, 5), BusinessCalendar.Today(Utc(2026, 12, 6, 0, 30), "America/Bogota"));
    }

    [TestMethod]
    public void D3_ExpiryInstant_Madrid()
    {
        Assert.AreEqual(Utc(2027, 12, 14, 23), BusinessCalendar.StartOfDayUtc(Date(2027, 12, 15), "Europe/Madrid"));
    }

    [TestMethod]
    public void D4_ExpiryInstant_Bogota()
    {
        Assert.AreEqual(Utc(2027, 12, 15, 5), BusinessCalendar.StartOfDayUtc(Date(2027, 12, 15), "America/Bogota"));
    }

    [TestMethod]
    [DataRow("Europe/Lisbon")]
    [DataRow("America/Mexico_City")]
    [DataRow("America/New_York")]
    [DataRow("America/Chicago")]
    [DataRow("America/Los_Angeles")]
    [DataRow("America/Toronto")]
    [DataRow("America/Vancouver")]
    public void EveryCatalogTimeZone_IsKnownToThePlatform(string timeZone)
    {
        Assert.IsNotNull(BusinessCalendar.Find(timeZone));
    }
}
