using System.Text.Json;
using System.Text.Json.Serialization;
using ParkingManagement.Models;

namespace ParkingManagement.Storage;

public class JsonStorage
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _options;

    public JsonStorage(string filePath)
    {
        _filePath = filePath;
        _options = new JsonSerializerOptions
        {
            WriteIndented = true,
            IncludeFields = true
        };
        _options.Converters.Add(new JsonStringEnumConverter());
    }

    public ParkingData Load()
    {
        if (!File.Exists(_filePath)) return CreateDefaultData();

        try
        {
            var json = File.ReadAllText(_filePath);
            var data = JsonSerializer.Deserialize<ParkingData>(json, _options);
            return data ?? CreateDefaultData();
        }
        catch (Exception)
        {
            File.Copy(_filePath, _filePath + ".corrupted", true);
            return CreateDefaultData();
        }
    }

    public void Save(ParkingData data)
    {
        var json = JsonSerializer.Serialize(data, _options);
        File.WriteAllText(_filePath, json);
    }

    private ParkingData CreateDefaultData()
    {
        var data = new ParkingData();
        data.Spots.Add(new ParkingSpot { Id = "A-01", Zone = "A", AllowedType = VehicleType.Car, Tariff = new StandardTariff(), IsOccupied = false });
        data.Spots.Add(new ParkingSpot { Id = "A-02", Zone = "A", AllowedType = VehicleType.Car, Tariff = new StandardTariff(), IsOccupied = false });
        data.Spots.Add(new ParkingSpot { Id = "B-01", Zone = "B", AllowedType = VehicleType.Motorcycle, Tariff = new StandardTariff(), IsOccupied = false });
        data.Spots.Add(new ParkingSpot { Id = "C-01", Zone = "C", AllowedType = VehicleType.Truck, Tariff = new PremiumTariff(), IsOccupied = false });
        return data;
    }
}
