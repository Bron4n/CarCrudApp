using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using CarCrudApp.Models;

namespace CarCrudApp.Services
{
    public class CarService
    {
        private List<Car> cars = new List<Car>();
        private int nextId = 1;
        private string filePath = "cars.json";

        public CarService()
        {
            LoadFromFile();
        }

        // CREATE
        public void AddCar(string brand, string model, int year, decimal price)
        {
            Car car = new Car
            {
                Id = nextId++,
                Brand = brand,
                Model = model,
                Year = year,
                Price = price
            };

            cars.Add(car);
            SaveToFile();
            Console.WriteLine("Автомобиль добавлен!");
        }

        // READ
        public void GetAllCars()
        {
            if (!cars.Any())
            {
                Console.WriteLine("Список автомобилей пуст.");
                return;
            }

            foreach (var car in cars)
            {
                Console.WriteLine($"ID: {car.Id}, {car.Brand} {car.Model}, {car.Year}, Цена: {car.Price}");
            }
        }

        // UPDATE
        public void UpdateCar(int id, string brand, string model, int year, decimal price)
        {
            var car = cars.FirstOrDefault(c => c.Id == id);

            if (car == null)
            {
                Console.WriteLine("Автомобиль не найден.");
                return;
            }

            car.Brand = brand;
            car.Model = model;
            car.Year = year;
            car.Price = price;

            SaveToFile();
            Console.WriteLine("Автомобиль обновлён.");
        }

        // DELETE
        public void DeleteCar(int id)
        {
            var car = cars.FirstOrDefault(c => c.Id == id);

            if (car == null)
            {
                Console.WriteLine("Автомобиль не найден.");
                return;
            }

            cars.Remove(car);
            SaveToFile();
            Console.WriteLine("Автомобиль удалён.");
        }

        private void SaveToFile()
        {
            string json = JsonConvert.SerializeObject(cars, Formatting.Indented);
            File.WriteAllText(filePath, json);
        }

        private void LoadFromFile()
        {
            if (!File.Exists(filePath))
                return;

            string json = File.ReadAllText(filePath);
            cars = JsonConvert.DeserializeObject<List<Car>>(json) ?? new List<Car>();

            if (cars.Any())
                nextId = cars.Max(c => c.Id) + 1;
        }
    }
}