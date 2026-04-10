using Microsoft.AspNetCore.Mvc;
using kingston.Models;
using System.Runtime.CompilerServices;

namespace kingston.Controllers
{
    public class ItemController : Controller
    {
        public IActionResult ItemDetail()
            
        {
            var Item = new Item
            {
                Id = 1,
                Name = "Absolute Black Honed 2cm",
                SKU = "ABH2CM"
            };
            return View(Item);
        }

        public IActionResult Edit([FromQuery] string name)
        {
            return Ok(name);
            
        }
        public IActionResult ListItems()
        {
            var items = new List<Item>
            {
                new Item { Id = 1, Name = "Absolute Black Honed 2cm", SKU = "ABH2CM" },
                new Item { Id = 2, Name = "Absolute Black Polished 2cm", SKU = "ABP2CM" },
                new Item { Id = 3, Name = "Absolute Black Honed 3cm", SKU = "ABH3CM" }
            };
            return View(items);
        }
    }
}
