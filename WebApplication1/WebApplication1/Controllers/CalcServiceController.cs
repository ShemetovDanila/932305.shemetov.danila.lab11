using Backend1.Models;
using Backend1.Services;
using Microsoft.AspNetCore.Mvc;

namespace Backend1.Controllers
{
    public class CalcServiceController : Controller
    {
        private readonly ICalcService _calcService;

        public CalcServiceController(ICalcService calcService)
        {
            _calcService = calcService;
        }

        public IActionResult PassUsingModel()
        {
            var (a, b) = _calcService.GenerateNumbers();
            var model = new CalculatorModel
            {
                First = a,
                Second = b,
                AddResult = _calcService.Add(a, b),
                SubResult = _calcService.Subtract(a, b),
                MultResult = _calcService.Multiply(a, b),
                DivResult = _calcService.Divide(a, b)
            };

            return View(model);
        }

        public IActionResult PassUsingViewData()
        {
            var (a, b) = _calcService.GenerateNumbers();

            ViewData["First"] = a;
            ViewData["Second"] = b;
            ViewData["AddResult"] = _calcService.Add(a, b);
            ViewData["SubResult"] = _calcService.Subtract(a, b);
            ViewData["MultResult"] = _calcService.Multiply(a, b);
            ViewData["DivResult"] = _calcService.Divide(a, b);

            return View();
        }

        public IActionResult PassUsingViewBag()
        {
            var (a, b) = _calcService.GenerateNumbers();

            ViewBag.First = a;
            ViewBag.Second = b;
            ViewBag.AddResult = _calcService.Add(a, b);
            ViewBag.SubResult = _calcService.Subtract(a, b);
            ViewBag.MultResult = _calcService.Multiply(a, b);
            ViewBag.DivResult = _calcService.Divide(a, b);

            return View();
        }

        public IActionResult AccessServiceDirectly()
        {
            return View();
        }
    }
}