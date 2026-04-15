using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RainfallPredictionApp.Data;
using RainfallPredictionApp.Models;
using RainfallPredictionApp.Services;
using System.Diagnostics;

namespace RainfallPredictionApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly PredictionService _predictionService;
        private readonly AppDbContext _context;

        public HomeController(PredictionService predictionService, AppDbContext context)
        {
            _predictionService = predictionService;
            _context = context;
        }

        public IActionResult Index()
        {
            var history = _context.RainfallPredictions
                .OrderByDescending(r => r.CreatedAt)
                .Take(10)
                .ToList();

            ViewBag.History = history;
            return View();
        }

        [HttpPost]
        public IActionResult Predict(ModelInput input)
        {
            if (!ModelState.IsValid)
                return View("Index");

            var result = _predictionService.Predict(input);

            _context.RainfallPredictions.Add(new RainfallPrediction
            {
                Temperature = input.Temperature,
                Humidity = input.Humidity,
                WindSpeed = input.WindSpeed,
                Pressure = input.Pressure,
                PredictedRainfall = result
            });

            _context.SaveChanges();

            ViewBag.Result = Math.Round(result, 2);
            ViewBag.Temperature = input.Temperature;
            ViewBag.Humidity = input.Humidity;
            ViewBag.WindSpeed = input.WindSpeed;
            ViewBag.Pressure = input.Pressure;

            var history = _context.RainfallPredictions
                .OrderByDescending(r => r.CreatedAt)
                .Take(10)
                .ToList();

            ViewBag.History = history;

            return View("Index");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
