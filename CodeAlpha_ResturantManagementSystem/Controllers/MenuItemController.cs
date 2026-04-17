using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using ResturantManagementSystem.Model;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Reflection.Metadata.Ecma335;

namespace ResturantManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuItemController : ControllerBase
    {
        private readonly DBContext _context;
        public MenuItemController(DBContext context)
        {
            _context = context;
        }

        // Get All MenuItems
        [HttpGet]
        public async Task<IActionResult> GelAll()
        {
            var items = await _context.MenuItems
                .Include(m => m.Category)
                .AsNoTracking()
                .Select(m => new
                {
                    m.MenuItemId,
                    m.Name,
                    m.Description,
                    m.Price,
                    m.IsAvailable,
                    Category = m.Category.CategoryName
                })
                .ToListAsync();
            return Ok(items);
        }

        // Get MenuItem by Id
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _context.MenuItems
                .Include(m => m.Category)
                .FirstOrDefaultAsync(m => m.MenuItemId == id);

            if (item == null)
                return NotFound(new { message = $"MenuItem with Category ID {id} NOt Found" });

            return Ok(item);
        }

        // Create MenuItem
        [HttpPost]
        public async Task<IActionResult> Create([FromBody]MenuItem item)
        {
            if (string.IsNullOrWhiteSpace(item.Name))
                return BadRequest(new { message = "MenuItem is required" });

            if (item.Price <= 0)
                return BadRequest(new { message = "Price must be greate than 0" });

            var CategoryExists = await _context.Categories
                .AnyAsync(c => c.CategoryId == item.CategoryId);

            if (!CategoryExists)
                return BadRequest(new { message = "Invalid categoryId" });

            await _context.MenuItems.AddAsync(item);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = item.MenuItemId }, item);
        }

        // Update MenuItem
        [HttpPut("{id:int}")]
        public async Task <IActionResult> Update(int id ,[FromBody] MenuItem updated)
        {
            var item = await _context.MenuItems.FindAsync(id);
            if (item == null)
                return NotFound(new { message = $"MenuItem with Id {id} not found" });

            item.Name = updated.Name;
            item.Description = updated.Description;
            item.Price = updated.Price;
            item.CategoryId = updated.CategoryId;
            item.IsAvailable = updated.IsAvailable;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "MenuItem Updated Successfully",
                item.MenuItemId,
                item.Name,
                item.Price
            });
        }

        // Delete MenuItem
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete (int id)
        {
            var item = await _context.MenuItems.FindAsync();

            if (item == null)
                return NotFound(new { message = $"MenuItem eith Id {id} not found" });

            _context.MenuItems.Remove(item);
            await _context.SaveChangesAsync();

            return Ok(new { message = "MenuItem Deleted Successfully" });
        }
    }
}
