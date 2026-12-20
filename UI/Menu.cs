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
            catch (Exception exception) when (exception is IOException or InvalidOperationException)
            {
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
                    var activeRecords = _service.GetActiveRecords();
                    if (activeRecords.Count == 0)
                    {
                        WriteColor("На парковке нет автомобилей.", ConsoleColor.Yellow);
                    }
                    else
                    {
                        WriteColor("Автомобили на парковке:", ConsoleColor.Cyan);
                        Console.WriteLine("№ | Номер | Тип | Место | Время въезда");
                        Console.WriteLine(new string('-', 60));
                        for (int i = 0; i < activeRecords.Count; i++)
                        {
                            var r = activeRecords[i];
                            Console.WriteLine($"{i + 1}. {r.LicensePlate,-10} | {r.GetVehicleTypeName(),-10} | {r.SpotId,-5} | {r.EntryTime:HH:mm dd.MM.yyyy}");
                        }

                        Console.Write("\nВведите номер автомобиля для выезда (или 0 для отмены): ");
                        if (int.TryParse(Console.ReadLine(), out int selectedIndex) &&
                            selectedIndex > 0 && selectedIndex <= activeRecords.Count)
                        {
                            var selectedRecord = activeRecords[selectedIndex - 1];
                            if (_service.ExitVehicle(selectedRecord.LicensePlate, out string msgOut))
                                WriteColor(msgOut, ConsoleColor.Green);
                            else
                                WriteColor(msgOut, ConsoleColor.Red);
                        }
                        else
                        {
                            WriteColor("Операция отменена.", ConsoleColor.Yellow);
                        }
                    }
                    break;

                case "3":
                    var allSpots = _service.GetAllSpots();
                    WriteColor("Все парковочные места:", ConsoleColor.Cyan);
                    Console.WriteLine("Место | Зона | Тип транспорта | Тариф | Статус");
                    Console.WriteLine(new string('-', 70));
                    foreach (var spot in allSpots)
                    {
                        var status = spot.IsOccupied ? "ЗАНЯТО" : "СВОБОДНО";
                        var statusColor = spot.IsOccupied ? ConsoleColor.Red : ConsoleColor.Green;
                        Console.Write($"- {spot.Id,-5} | {spot.Zone,-4} | {spot.GetVehicleTypeName(),-12} | {spot.Tariff.Name,-10} ({spot.Tariff.RatePerHour}rub/h) | ");
                        Console.ForegroundColor = statusColor;
                        Console.WriteLine(status);
                        Console.ResetColor();
                    }

                    var freeSpots = allSpots.Count(s => !s.IsOccupied);
                    Console.WriteLine($"\nВсего мест: {allSpots.Count}, Свободно: {freeSpots}, Занято: {allSpots.Count - freeSpots}");
                    break;

                case "4":
                    var searchPlate = ReadLicensePlate("Введите номер для поиска (часть или полностью): ");
                    var records = _service.SearchRecords(searchPlate);
                    if (records.Count == 0)
                    {
                        WriteColor("Записи не найдены.", ConsoleColor.Yellow);
                    }
                    else
                    {
                        WriteColor($"Найдено записей: {records.Count}", ConsoleColor.Cyan);
                        Console.WriteLine("№ | Номер | Тип | Место | Въезд | Выезд | Длительность | Стоимость | Статус");
                        Console.WriteLine(new string('-', 100));
                        for (int i = 0; i < records.Count; i++)
                        {
                            var r = records[i];
                            var exitTime = r.ExitTime?.ToString("HH:mm dd.MM") ?? "-";
                            Console.WriteLine($"{i + 1}. {r.LicensePlate,-10} | {r.GetVehicleTypeName(),-10} | {r.SpotId,-5} | {r.EntryTime:HH:mm dd.MM} | {exitTime} | {r.GetDuration()} | {r.TotalCost:C} | {r.GetStatus()}");
                        }
                    }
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
                    break;
                }
            }
        }
    }
}
