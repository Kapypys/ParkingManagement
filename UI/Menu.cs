using ParkingManagement.Services;
using static ParkingManagement.UI.ConsoleHelper;

namespace ParkingManagement.UI;

public class Menu
{
    private readonly IParkingService _service;

    public Menu(IParkingService service)
    {
        _service = service;
    }

    public void Run()
    {
        bool exit = false;
        while (!exit)
        {
            try
            {
                Console.Clear();
            }
            catch (IOException)
            {
                // Allow the menu to run in terminals that do not provide a clearable console.
            }
            WriteColor("=== СИСТЕМА УПРАВЛЕНИЯ ПАРКОВКОЙ ===", ConsoleColor.Cyan);
            Console.WriteLine("1. Регистрация въезда автомобиля");
            Console.WriteLine("2. Регистрация выезда автомобиля");
            Console.WriteLine("3. Проверка наличия свободных мест");
            Console.WriteLine("4. Поиск информации по номеру");
            Console.WriteLine("5. Отчёт о загрузке и выручке (с экспортом)");
            Console.WriteLine("6. Выход");
            Console.Write("Выберите действие (1-6): ");

            var choice = Console.ReadLine()?.Trim();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    var plateIn = ReadLicensePlate("Введите государственный номер автомобиля: ");
                    var typeIn = ReadVehicleType("Тип транспортного средства:");
                    if (_service.EnterVehicle(plateIn, typeIn, out string msgIn))
                        WriteColor(msgIn, ConsoleColor.Green);
                    else
                        WriteColor(msgIn, ConsoleColor.Red);
                    break;
                case "2":
                    var plateOut = ReadLicensePlate("Введите государственный номер автомобиля для выезда: ");
                    if (_service.ExitVehicle(plateOut, out string msgOut))
                        WriteColor(msgOut, ConsoleColor.Green);
                    else
                        WriteColor(msgOut, ConsoleColor.Red);
                    break;
                case "3":
                    var typeSearch = ReadVehicleType("Тип транспортного средства для поиска мест:");
                    var spots = _service.GetAvailableSpots(typeSearch);
                    if (spots.Count == 0)
                        WriteColor("Свободных мест для данного типа транспорта нет.", ConsoleColor.Yellow);
                    else
                        foreach (var spot in spots)
                            Console.WriteLine($"- {spot.GetDescription()}");
                    break;
                case "4":
                    var searchPlate = ReadLicensePlate("Введите номер для поиска (часть или полностью): ");
                    var records = _service.SearchRecords(searchPlate);
                    if (records.Count == 0)
                        WriteColor("Записи не найдены.", ConsoleColor.Yellow);
                    else
                        foreach (var r in records)
                            Console.WriteLine($"[{r.GetStatus()}] Номер: {r.LicensePlate,-10} | Место: {r.SpotId,-5} | Въезд: {r.EntryTime:HH:mm dd.MM} | Длит: {r.GetDuration()} | Стоимость: {r.TotalCost:C}");
                    break;
                case "5":
                    WriteColor(_service.GenerateReport(), ConsoleColor.Magenta);
                    Console.Write("Экспортировать отчёт в CSV? (y/n): ");
                    if (Console.ReadLine()?.Trim().ToLower() == "y")
                    {
                        var path = Path.Combine(Directory.GetCurrentDirectory(), "parking_report.csv");
                        _service.ExportReportToCsv(path);
                        WriteColor($"Отчёт успешно сохранён: {path}", ConsoleColor.Green);
                    }
                    break;
                case "6":
                    exit = true;
                    WriteColor("Завершение работы. До свидания!", ConsoleColor.Cyan);
                    break;
                default:
                    WriteColor("Ошибка: неверный выбор. Попробуйте снова.", ConsoleColor.Red);
                    break;
            }

            if (!exit)
            {
                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                try
                {
                    Console.ReadKey();
                }
                catch (Exception exception) when (exception is IOException or InvalidOperationException)
                {
                    // Non-interactive terminal hosts may not expose a readable console key stream.
                    break;
                }
            }
        }
    }
}
