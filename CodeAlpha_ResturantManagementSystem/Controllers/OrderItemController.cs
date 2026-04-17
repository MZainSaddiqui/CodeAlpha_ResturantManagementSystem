using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using ResturantManagementSystem.Model;

namespace ResturantManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderItemController : ControllerBase
    {
        private readonly DBContext _context;

        public OrderItemController(DBContext context)
        {
            _context = context;
        }

        // GetAll OrderItems
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _context.OrderItems
                .AsNoTracking()
                .Include(x => x.Order)
                .Include(x => x.MenuItem)
                .Select(x => new
                {
                    x.OrderItemId,
                    x.OrderId,
                    x.MenuItemId,
                    MenuItemName = x.MenuItem.Name,
                    x.Quantity,
                    x.UnitPrice
                })
                .ToListAsync();

            return Ok(items);
        }

        // Get OrderItem by Id
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _context.OrderItems
                .Include(o => o.Order)
                .Include(o => o.MenuItem)
                .FirstOrDefaultAsync(o => o.OrderItemId == id);

            if (item == null)

                return NotFound(new { message = $"OrderItem with ID{id} not found" });
            return Ok(item);
        }
        // Create OrderItem
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] OrderItem item)
        {
            if (item.OrderId <= 0)
                return BadRequest(new { message = "OrderId is required" });

            var orderExists = await _context.Orders.AnyAsync(o => o.OrderId == item.OrderId);
            if (!orderExists)
                return BadRequest(new { message = "Order Not Found" });

            var menuitem = await _context.MenuItems
                .FirstOrDefaultAsync(m => m.MenuItemId == item.MenuItemId);

            if (menuitem == null)
                return BadRequest(new { message = "MenuItem Not Found" });

            item.UnitPrice = menuitem.Price;

            await _context.OrderItems.AddAsync(item);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = item.OrderItemId }, item);
        }

        // ✅ UPDATE OrderItem
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] OrderItem updated)
        {
            var item = await _context.OrderItems.FindAsync(id);
            if (item == null)
                return NotFound(new { message = $"OrderItem with Id {id} not found" });

            if (updated.Quantity <= 0)
                return BadRequest(new { message = "Quantity must be greater than 0" });

            item.Quantity = updated.Quantity;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "OrderItem updated successfully",
                item.OrderItemId,
                item.Quantity,
                item.UnitPrice
            });
        }

        // ✅ DELETE OrderItem
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.OrderItems.FindAsync(id);
            if (item == null)
                return NotFound(new { message = $"OrderItem with Id {id} not found" });

            _context.OrderItems.Remove(item);
            await _context.SaveChangesAsync();

            return Ok(new { message = "OrderItem deleted successfully" });
        }
    }
}
