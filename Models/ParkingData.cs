namespace ParkingManagement.Models;

public class ParkingData
{
    public List<ParkingSpot> Spots { get; set; } = new();
    public List<ParkingRecord> Records { get; set; } = new();
}
