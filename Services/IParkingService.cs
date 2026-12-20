using ParkingManagement.Models;

namespace ParkingManagement.Services;

public interface IParkingService
{
    bool EnterVehicle(string licensePlate, VehicleType type, out string message);
    bool ExitVehicle(string licensePlate, out string message);
    List<ParkingSpot> GetAvailableSpots(VehicleType type);
    List<ParkingSpot> GetAllSpots();
    List<ParkingRecord> GetActiveRecords();
    List<ParkingRecord> SearchRecords(string licensePlate);
    string GenerateReport();
    void ExportReportToCsv(string filePath);
}
