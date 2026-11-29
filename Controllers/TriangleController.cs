
using Microsoft.AspNetCore.Mvc;
using TriangleApp.Models;
using System.Collections.Generic;
using System.Linq;

namespace TriangleApp.Controllers
{
    [Route("triangle")]
    public class TriangleController : Controller
    {
        // Перевірка трикутника
        private IActionResult Validate(Triangle t)
        {
            if (t == null || !t.IsValid())
            {
                Response.StatusCode = 400;
                return View("~/Views/Shared/Error.cshtml",
                    "Invalid triangle! Check the entered sides.");
            }

            return null;
        }

        // 1. Інформація про трикутник
        [HttpGet("Info")]
        public IActionResult Info(double side1, double side2, double side3)
        {
            Triangle t = new Triangle(side1, side2, side3);

            var error = Validate(t);
            if (error != null) return error;

            return Content(t.GetInfo(), "text/plain");
        }

        // 2. Площа
        [HttpGet("Area")]
        public IActionResult Area(double side1, double side2, double side3)
        {
            Triangle t = new Triangle(side1, side2, side3);

            var error = Validate(t);
            if (error != null) return error;

            return Content(Triangle.Format(t.Area()), "text/plain");
        }

        // 3. Периметр
        [HttpGet("Perimeter")]
        public IActionResult Perimeter(double side1, double side2, double side3)
        {
            Triangle t = new Triangle(side1, side2, side3);

            var error = Validate(t);
            if (error != null) return error;

            return Content(Triangle.Format(t.Perimeter()), "text/plain");
        }

        // 4. Прямокутний трикутник
        [HttpGet("IsRightAngled")]
        public IActionResult IsRightAngled(double side1, double side2, double side3)
        {
            Triangle t = new Triangle(side1, side2, side3);

            var error = Validate(t);
            if (error != null) return error;

            return Content(t.IsRightAngled().ToString().ToLower());
        }

        // 5. Рівносторонній трикутник
        [HttpGet("IsEquilateral")]
        public IActionResult IsEquilateral(double side1, double side2, double side3)
        {
            Triangle t = new Triangle(side1, side2, side3);

            var error = Validate(t);
            if (error != null) return error;

            return Content(t.IsEquilateral().ToString().ToLower());
        }

        // 6. Рівнобедрений трикутник
        [HttpGet("IsIsosceles")]
        public IActionResult IsIsosceles(double side1, double side2, double side3)
        {
            Triangle t = new Triangle(side1, side2, side3);

            var error = Validate(t);
            if (error != null) return error;

            return Content(t.IsIsosceles().ToString().ToLower());
        }

        // 7. Перевірка рівності двох трикутників
        [HttpGet("arecongruent")]
        public IActionResult AreCongruent(Triangle tr1, Triangle tr2)
        {
            var error = Validate(tr1);
            if (error != null) return error;

            error = Validate(tr2);
            if (error != null) return error;

            return Content(tr1.IsCongruent(tr2).ToString().ToLower());
        }

        // 8. Перевірка подібності двох трикутників
        [HttpGet("aresimilar")]
        public IActionResult AreSimilar(Triangle tr1, Triangle tr2)
        {
            var error = Validate(tr1);
            if (error != null) return error;

            error = Validate(tr2);
            if (error != null) return error;

            return Content(tr1.IsSimilar(tr2).ToString().ToLower());
        }

        // 9. Трикутник з найбільшим периметром
        [HttpGet("GreatesByPerimeter")]
        public IActionResult GreatestByPerimeter([FromQuery] List<Triangle> tr)
        {
            if (tr == null || tr.Count == 0)
                return InvalidList();

            foreach (var t in tr)
            {
                var error = Validate(t);
                if (error != null) return error;
            }

            Triangle result = tr.OrderByDescending(x => x.Perimeter()).First();

            return Content(result.GetInfo(), "text/plain");
        }

        // 10. Трикутник з найбільшою площею
        [HttpGet("GreatestByArea")]
        public IActionResult GreatestByArea([FromQuery] List<Triangle> tr)
        {
            if (tr == null || tr.Count == 0)
                return InvalidList();

            foreach (var t in tr)
            {
                var error = Validate(t);
                if (error != null) return error;
            }

            Triangle result = tr.OrderByDescending(x => x.Area()).First();

            return Content(result.GetInfo(), "text/plain");
        }

        // 11. Попарно неподібні трикутники
        [HttpGet("PairwiseNonSimilar")]
        public IActionResult PairwiseNonSimilar([FromQuery] List<Triangle> tr)
        {
            if (tr == null || tr.Count == 0)
                return InvalidList();

            foreach (var t in tr)
            {
                var error = Validate(t);
                if (error != null) return error;
            }

            List<Triangle> result = new List<Triangle>();

            foreach (var t in tr)
            {
                bool similar = false;

                foreach (var selected in result)
                {
                    if (t.IsSimilar(selected))
                    {
                        similar = true;
                        break;
                    }
                }

                if (!similar)
                    result.Add(t);
            }

            string info = string.Join("\n\n",
                result.Select(t => t.GetInfo()));

            return Content(info, "text/plain");
        }

        // Помилка для порожнього списку
        private IActionResult InvalidList()
        {
            Response.StatusCode = 400;
            return View("~/Views/Shared/Error.cshtml",
                "Triangle list is empty or invalid.");
        }
    }
}