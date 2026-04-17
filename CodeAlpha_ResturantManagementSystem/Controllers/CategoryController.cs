using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using ResturantManagementSystem.Model;

namespace ResturantManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly DBContext _context;
        public CategoryController(DBContext context)
        {
            _context = context;
        }

        //Get All Category
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _context.Categories
                .AsNoTracking()
                .Select(c => new
                {
                    c.CategoryId,
                    c.CategoryName,
                    c.Description,
                    MenuItemsCount = c.MenuItem.Count
                })
                .ToListAsync();
            return Ok(categories);
        }

        // Get by Id
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await _context.Categories
                .Include(c => c.MenuItem)
                .FirstOrDefaultAsync(c => c.CategoryId == id);

            if (category == null)
                return NotFound(new {message = $"Category with Id {id} not found"});

            return Ok(category);    
        }

        //Create Category
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Category cat)
        {
            if (string.IsNullOrWhiteSpace(cat.CategoryName))
                return BadRequest(new { message = $"CategoryName is Required" });

            await _context.Categories.AddAsync(cat);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = cat.CategoryId }, cat);
        }

        //Update Category
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Category updated)
        {
            var cat = await _context.Categories.FindAsync(id);
            if (cat == null)
                return NotFound(new { message = $"Category with Id {id} not found" });
            cat.CategoryName = updated.CategoryName;
            cat.Description = updated.Description;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Catgeory Updated Successfully",
                cat.CategoryId,
                cat.CategoryName,
                cat.Description
            });
        }

        //Delete Category
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var cat = await _context.Categories
                .Include(c => c.MenuItem)
                .FirstOrDefaultAsync(c => c.CategoryId == id);

            if (cat == null)
                return NotFound(new { message = $"Category with ID {id} not found" });

            if (cat.MenuItem.Any())
                return BadRequest(new { message = "Cannot delete category because it has menu items" });

            _context.Categories.Remove(cat);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Category deleted successfully" });
        }
    }
}
