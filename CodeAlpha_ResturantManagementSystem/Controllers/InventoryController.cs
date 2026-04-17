using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using ResturantManagementSystem.Model;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ResturantManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryController : ControllerBase
    {
        private readonly DBContext _context;

        public InventoryController(DBContext context)
        {
            _context = context;
        }

        //Get all Inventory Items
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var inventory = await _context.Inventories
                .AsNoTracking()
                .Select(i => new
                {
                    i.InventoryId,
                    i.IngredientName,
                    i.Quantity,
                    i.Unit,
                    i.ReorderLevel,
                    Status = i.Quantity <= i.ReorderLevel ? "Low Stock" : "Available"
                })
                .ToListAsync();
            return Ok(inventory);
        }

        // Get Inventory Item by Id
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _context.Inventories
            .FirstOrDefaultAsync(i => i.InventoryId == id);

            if (item == null)
                return NotFound(new { message = $"InventoryItem Id{id} not found" });
            return Ok(item);
        }

        // Create Inventory Item
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Inventory item)
        {
            if (string.IsNullOrWhiteSpace(item.IngredientName))
                return BadRequest(new { message = "IngredientName is Required" });

            if (item.Quantity < 0)
                return BadRequest(new { message = "Quantity cannot be negative" });

            await _context.Inventories.AddAsync(item);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = item.InventoryId }, item);

        }

        // Update Inventory Item
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id ,[FromBody] Inventory updated)
        {
            var item = await _context.Inventories.FindAsync(id);

            if (item == null)
                return NotFound(new { message = $"Inventory item with Id{id} not found" });

            item.IngredientName = updated.IngredientName;
            item.Quantity = updated.Quantity;
            item.Unit = updated.Unit;
            item.ReorderLevel = updated.ReorderLevel;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Inventory Item Updated Successfully",
                item.InventoryId,
                item.IngredientName,
                item.Quantity,
                item.Unit,
                item.ReorderLevel
            });
        }

        // Delete Inventory Item
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete (int id)
        {
            var item = await _context.Inventories.FindAsync(id);

            if (item == null)
                return NotFound(new { message = $"Inventory with Id{id} not found" });

            _context.Inventories.Remove(item);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Inventory Item Deleted Successfully" });

        }

    }
}
