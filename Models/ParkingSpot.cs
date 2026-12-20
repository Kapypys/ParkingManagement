namespace ParkingManagement.Models;

public class ParkingSpot
{
    public string Id { get; set; } = string.Empty;
    public string Zone { get; set; } = string.Empty;
    public VehicleType AllowedType { get; set; }
    public Tariff Tariff { get; set; } = new StandardTariff();
    public bool IsOccupied { get; set; }

    public string GetDescription() => $"{Id} ({Zone}) | {AllowedType} | {Tariff.Name} ({Tariff.RatePerHour}rub/h)";
}
