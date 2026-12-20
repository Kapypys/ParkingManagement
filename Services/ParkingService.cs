using ParkingManagement.Models;
using ParkingManagement.Storage;

namespace ParkingManagement.Services;

public class ParkingService : IParkingService
{
    private readonly ParkingData _data;
    private readonly JsonStorage _storage;

    public ParkingService(ParkingData data, JsonStorage storage)
    {
        _data = data;
        _storage = storage;
    }

    public bool EnterVehicle(string licensePlate, VehicleType type, out string message)
    {
        if (_data.Records.Any(r => r.LicensePlate == licensePlate && !r.IsCompleted))
        {
            message = "Этот автомобиль уже находится на парковке.";
            return false;
        }

        var spot = _data.Spots.FirstOrDefault(s => s.AllowedType == type && !s.IsOccupied);
        if (spot == null)
        {
            message = "Нет свободных мест для данного типа транспорта.";
            return false;
        }

        spot.IsOccupied = true;
        var record = new ParkingRecord
        {
            LicensePlate = licensePlate,
            SpotId = spot.Id,
            VehicleType = type,
            EntryTime = DateTime.Now
        };
        _data.Records.Add(record);
        _storage.Save(_data);
        message = $"Автомобиль {licensePlate} успешно размещён на месте {spot.Id}.";
        return true;
    }

    public bool ExitVehicle(string licensePlate, out string message)
    {
        var record = _data.Records.FirstOrDefault(r => r.LicensePlate == licensePlate && !r.IsCompleted);
        if (record == null)
        {
            message = "Автомобиль с таким номером не найден на парковке.";
            return false;
        }

        record.ExitTime = DateTime.Now;
        var duration = record.ExitTime.Value - record.EntryTime;
        var spot = _data.Spots.First(s => s.Id == record.SpotId);
        record.TotalCost = spot.Tariff.CalculateCost(duration);

        spot.IsOccupied = false;
        _storage.Save(_data);
        message = $"Автомобиль {licensePlate} покинул парковку. Время: {record.GetDuration()}, Стоимость: {record.TotalCost:C}";
        return true;
    }

    public List<ParkingSpot> GetAvailableSpots(VehicleType type)
    {
        return _data.Spots.Where(s => s.AllowedType == type && !s.IsOccupied).ToList();
    }

    public List<ParkingSpot> GetAllSpots()
    {
        return _data.Spots.ToList();
    }

    public List<ParkingRecord> GetActiveRecords()
    {
        return _data.Records.Where(r => !r.IsCompleted).ToList();
    }

    public List<ParkingRecord> SearchRecords(string licensePlate)
    {
        return _data.Records
            .Where(r => r.LicensePlate.Contains(licensePlate, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(r => r.EntryTime)
            .ToList();
    }

    public string GenerateReport()
    {
        var totalRevenue = _data.Records.Where(r => r.IsCompleted).Sum(r => r.TotalCost);
        var activeCount = _data.Records.Count(r => !r.IsCompleted);
        var totalSpots = _data.Spots.Count;
        var occupiedSpots = _data.Spots.Count(s => s.IsOccupied);

        return $"""
                === ОТЧЁТ О ЗАГРУЗКЕ ПАРКОВКИ ===
                Всего мест: {totalSpots}
                Занято мест: {occupiedSpots} ({(occupiedSpots * 100.0 / totalSpots):F1}%)
                Активных заездов: {activeCount}
                Общая выручка: {totalRevenue:C}
                =================================
                """;
    }

    public void ExportReportToCsv(string filePath)
    {
        var lines = new List<string> { "ID;Номер;Тип;Место;Въезд;Выезд;Длительность;Стоимость;Статус" };
        foreach (var r in _data.Records)
        {
            lines.Add($"{r.Id};{r.LicensePlate};{r.GetVehicleTypeName()};{r.SpotId};{r.EntryTime:yyyy-MM-dd HH:mm};{r.ExitTime?.ToString("yyyy-MM-dd HH:mm") ?? "-"};{r.GetDuration()};{r.TotalCost};{r.GetStatus()}");
        }
        File.WriteAllLines(filePath, lines, System.Text.Encoding.UTF8);
    }
}
