using ParkingManagement.Services;
using ParkingManagement.Storage;
using ParkingManagement.UI;

var filePath = Path.Combine(Directory.GetCurrentDirectory(), "parking_data.json");
var storage = new JsonStorage(filePath);
var data = storage.Load();
var service = new ParkingService(data, storage);
var menu = new Menu(service);

menu.Run();
