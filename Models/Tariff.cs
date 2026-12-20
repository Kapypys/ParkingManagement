using System.Text.Json.Serialization;

namespace ParkingManagement.Models;

[JsonDerivedType(typeof(StandardTariff), typeDiscriminator: "standard")]
[JsonDerivedType(typeof(PremiumTariff), typeDiscriminator: "premium")]
public abstract class Tariff
{
    public string Name { get; protected set; } = string.Empty;
    public decimal RatePerHour { get; protected set; }

    protected Tariff(string name, decimal ratePerHour)
    {
        Name = name;
        RatePerHour = ratePerHour;
    }

    public virtual decimal CalculateCost(TimeSpan duration)
    {
        if (duration <= TimeSpan.Zero) return 0m;
        int chargedHours = (int)Math.Ceiling(duration.TotalHours);
        return chargedHours * RatePerHour;
    }
}

public class StandardTariff : Tariff
{
    public StandardTariff() : base("Стандарт", 100m) { }
}

public class PremiumTariff : Tariff
{
    public PremiumTariff() : base("Премиум", 250m) { }
}
