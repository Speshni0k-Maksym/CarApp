
using CarApp.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace CarApp.Controllers
{
    public class CarController : Controller
    {
        public IActionResult Index()
        {
            List<Car> cars = new List<Car>
            {
                new Car { Id = 1, Brand = "Toyota", Model = "Camry", Year = 2022, Color = "Чорний", Price = 30000, EngineType = "Бензин", IsAutomatic = true },
                new Car { Id = 2, Brand = "Tesla", Model = "Model 3", Year = 2023, Color = "Білий", Price = 45000, EngineType = "Електро", IsAutomatic = true },
                new Car { Id = 3, Brand = "BMW", Model = "X5", Year = 2021, Color = "Синій", Price = 55000, EngineType = "Дизель", IsAutomatic = true },
                new Car { Id = 4, Brand = "Ford", Model = "Focus", Year = 2020, Color = "Сірий", Price = 20000, EngineType = "Бензин", IsAutomatic = false }
            };

            return View(cars);
        }
    }
}