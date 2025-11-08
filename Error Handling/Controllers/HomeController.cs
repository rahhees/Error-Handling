using Error_Handling.Models;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace Error_Handling.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HomeController : Controller
    {
        private static List<Items> itemses = new List<Items>
        {
            new Items {Id=1,Title="Pen",Description="Blue ink"},
            new Items {Id=2,Title="Book",Description="NoteBook"}
        };
        [HttpGet]
        public IActionResult GetItems()
        {
            return Ok(itemses);
        }
        [HttpGet("{id}")]
        public  IActionResult GetItemById(int id)
        {
            var itemsResult = itemses.FirstOrDefault(k => k.Id == id);
            if (itemsResult == null)
            {
                return NotFound($"Item with {id} not found");
            }
            return Ok(itemsResult);
        }
        [HttpPut("{id}")]

        public IActionResult UpdateElement(int id, Items newItems)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var existing = itemses.FirstOrDefault(i => i.Id == id);
            if (existing == null)
            {
                return NotFound($"The Specified Item {id} not found");
            }
            try
            {
                existing.Title = newItems.Title;
                existing.Description = newItems.Description;
                return NoContent();
            }
            catch(Exception ex)
            {
                return StatusCode(500, $"Internal Server Error {ex.Message}");
            }
                
                
            }

        [HttpPost]

        public IActionResult AddElement(Items newItems)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                newItems.Id = itemses.Max(i => i.Id) + 1;
                itemses.Add(newItems);
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error {ex.Message}");
            }
        }
        [HttpDelete]

        public IActionResult DeleteElment(int id)
        {
            var delete = itemses.FirstOrDefault(i => i.Id == id);
            if (delete == null)
            {
                return NotFound($"Specified Item {id} not found");
            }
            itemses.Remove(delete);
            return NoContent();
      
        }

    }
}
