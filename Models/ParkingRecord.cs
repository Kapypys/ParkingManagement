namespace ParkingManagement.Models;

public class ParkingRecord
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string LicensePlate { get; set; } = string.Empty;
    public string SpotId { get; set; } = string.Empty;
    public VehicleType VehicleType { get; set; }
    public DateTime EntryTime { get; set; }
    public DateTime? ExitTime { get; set; }
    public decimal TotalCost { get; set; }

    public bool IsCompleted => ExitTime.HasValue;

    public string GetStatus() => IsCompleted ? "Завершён" : "Активен";

    public string GetDuration()
    {
        var endTime = ExitTime ?? DateTime.Now;
        return (endTime - EntryTime).ToString(@"hh\:mm\:ss");
    }

    public string GetVehicleTypeName()
    {
        return VehicleType switch
        {
            VehicleType.Motorcycle => "Мотоцикл",
            VehicleType.Car => "Легковой",
            VehicleType.Truck => "Грузовик",
            _ => "Неизвестно"
        };
    }
}
