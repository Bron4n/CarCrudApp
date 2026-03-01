using System;
using CarCrudApp.Services;
using CarCrudApp.Models;

namespace CarCrudApp
{
    class Program
    {
        static void Main(string[] args)
        {
            CarService carService = new CarService();
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n===== МЕНЮ =====");
                Console.WriteLine("1. Добавить автомобиль");
                Console.WriteLine("2. Показать все автомобили");
                Console.WriteLine("3. Обновить автомобиль");
                Console.WriteLine("4. Удалить автомобиль");
                Console.WriteLine("5. Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Марка: ");
                        string brand = Console.ReadLine();

                        Console.Write("Модель: ");
                        string model = Console.ReadLine();

                        Console.Write("Год выпуска: ");
                        int year = int.Parse(Console.ReadLine());

                        Console.Write("Цена: ");
                        decimal price = decimal.Parse(Console.ReadLine());

                        carService.AddCar(brand, model, year, price);
                        break;

                    case "2":
                        carService.GetAllCars();
                        break;

                    case "3":
                        Console.Write("Введите ID автомобиля для обновления: ");
                        int updateId = int.Parse(Console.ReadLine());

                        Console.Write("Новая марка: ");
                        string newBrand = Console.ReadLine();

                        Console.Write("Новая модель: ");
                        string newModel = Console.ReadLine();

                        Console.Write("Новый год выпуска: ");
                        int newYear = int.Parse(Console.ReadLine());

                        Console.Write("Новая цена: ");
                        decimal newPrice = decimal.Parse(Console.ReadLine());

                        carService.UpdateCar(updateId, newBrand, newModel, newYear, newPrice);
                        break;

                    case "4":
                        Console.Write("Введите ID автомобиля для удаления: ");
                        int deleteId = int.Parse(Console.ReadLine());
                        carService.DeleteCar(deleteId);
                        break;

                    case "5":
                        exit = true;
                        break;

                    default:
                        Console.WriteLine("Неверный выбор.");
                        break;
                }
            }
        }
    }
}