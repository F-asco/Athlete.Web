using Athlete.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Authorization;


namespace Athlete.Web.Controllers
{
    [Authorize]
    public class EquipmentController : Controller
    {
        private static List<Equipment> items = new List<Equipment>
        {
            new Equipment { Id = 1, Name = "Rower górski", Category = "Bike", Price = 50 },
            new Equipment { Id = 2, Name = "Snowboard", Category = "Snow", Price = 70 },
            new Equipment { Id = 3, Name = "Kajak jednoosobowy", Category = "Water", Price = 90 }
        };
        [AllowAnonymous]
        public IActionResult Index(string search, string sortOrder)
        {
            var result = items;

            if (!string.IsNullOrEmpty(search))
            {
                result = result
                    .Where(x => x.Name.ToLower().Contains(search.ToLower()) ||
                                x.Category.ToLower().Contains(search.ToLower()))
                    .ToList();
            }

            result = sortOrder switch
            {
                "price_asc" => result.OrderBy(x => x.Price).ToList(),
                "price_desc" => result.OrderByDescending(x => x.Price).ToList(),
                "name_asc" => result.OrderBy(x => x.Name).ToList(),
                "name_desc" => result.OrderByDescending(x => x.Name).ToList(),
                _ => result
            };

            ViewBag.CurrentSort = sortOrder;
            ViewBag.CurrentSearch = search;

            return View(result);
        }

        // CREATE
        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Equipment model)
        {
            if (!ModelState.IsValid)
                return View(model);

            model.Id = items.Max(x => x.Id) + 1;
            items.Add(model);

            return RedirectToAction("Index");
        }

        // EDIT GET
        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var item = items.FirstOrDefault(x => x.Id == id);
            if (item == null)
                return NotFound();

            return View(item);
        }

        // EDIT POST
        [HttpPost]
        public IActionResult Edit(Equipment model)
        {
            var item = items.FirstOrDefault(x => x.Id == model.Id);
            if (item == null)
                return NotFound();

            item.Name = model.Name;
            item.Category = model.Category;
            item.Price = model.Price;

            return RedirectToAction("Index");
        }

        // DELETE GET (potwierdzenie)
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var item = items.FirstOrDefault(x => x.Id == id);
            if (item == null)
                return NotFound();

            return View(item);
        }

        // DELETE POST
        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var item = items.FirstOrDefault(x => x.Id == id);
            if (item == null)
                return NotFound();

            items.Remove(item);

            return RedirectToAction("Index");
        }
    }
}
