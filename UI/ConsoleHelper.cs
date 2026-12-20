using System.Text.RegularExpressions;
using ParkingManagement.Models;

namespace ParkingManagement.UI;

public static class ConsoleHelper
{
    public static void WriteColor(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }

    public static string ReadRequired(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine()?.Trim();
            if (!string.IsNullOrWhiteSpace(input)) return input;
            WriteColor("Ошибка: ввод не может быть пустым.", ConsoleColor.Red);
        }
    }

    public static string ReadLicensePlate(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine()?.Trim().ToUpper();
            if (!string.IsNullOrEmpty(input) && Regex.IsMatch(input, @"^[A-Z0-9\-]{4,10}$"))
                return input;
            WriteColor("Ошибка: неверный формат номера. Используйте 4-10 букв и цифр (например, A123BC).", ConsoleColor.Red);
        }
    }

    public static VehicleType ReadVehicleType(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            Console.WriteLine("1. Легковой автомобиль (Car)");
            Console.WriteLine("2. Мотоцикл (Motorcycle)");
            Console.WriteLine("3. Грузовик (Truck)");
            Console.Write("Выберите тип (1-3): ");

            if (int.TryParse(Console.ReadLine(), out int choice))
            {
                return choice switch
                {
                    1 => VehicleType.Car,
                    2 => VehicleType.Motorcycle,
                    3 => VehicleType.Truck,
                    _ => ReadInvalidVehicleType()
                };
            }

            ReadInvalidVehicleType();
        }
    }

    private static VehicleType ReadInvalidVehicleType()
    {
        WriteColor("Ошибка: введите число от 1 до 3.", ConsoleColor.Red);
        return ReadVehicleType("Тип транспортного средства:");
    }
}
