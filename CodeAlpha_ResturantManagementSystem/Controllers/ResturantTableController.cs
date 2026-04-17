using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using ResturantManagementSystem.Model;

namespace ResturantManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RestaurantTableController : ControllerBase
    {
        private readonly DBContext _context;

        public RestaurantTableController(DBContext context)
        {
            _context = context;
        }

        // ✅ GET ALL Tables
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var tables = await _context.RestaurantTables
                .AsNoTracking()
                .Include(t => t.Orders)
                .Include(t => t.Reservations)
                .Select(t => new
                {
                    t.RestaurantTableId,
                    t.TableNumber,
                    t.Capacity,
                    OrdersCount = t.Orders.Count,
                    ReservationsCount = t.Reservations.Count
                })
                .ToListAsync();

            return Ok(tables);
        }

        // ✅ GET BY ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var table = await _context.RestaurantTables
                .Include(t => t.Orders)
                .Include(t => t.Reservations)
                .FirstOrDefaultAsync(t => t.RestaurantTableId == id);

            if (table == null)
                return NotFound(new { message = $"Table with Id {id} not found" });

            return Ok(table);
        }

        // ✅ CREATE Table
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RestaurantTable table)
        {
            if (string.IsNullOrWhiteSpace(table.TableNumber))
                return BadRequest(new { message = "TableNumber is required" });

            if (table.Capacity <= 0)
                return BadRequest(new { message = "Capacity must be greater than 0" });

            // Check duplicate table number
            var exists = await _context.RestaurantTables
                .AnyAsync(t => t.TableNumber == table.TableNumber);

            if (exists)
                return BadRequest(new { message = "TableNumber already exists" });

            await _context.RestaurantTables.AddAsync(table);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = table.RestaurantTableId }, table);
        }

        // ✅ UPDATE Table
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] RestaurantTable updated)
        {
            var table = await _context.RestaurantTables.FindAsync(id);

            if (table == null)
                return NotFound(new { message = $"Table with Id {id} not found" });

            if (updated.Capacity <= 0)
                return BadRequest(new { message = "Capacity must be greater than 0" });

            table.TableNumber = updated.TableNumber;
            table.Capacity = updated.Capacity;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Table updated successfully",
                table.RestaurantTableId,
                table.TableNumber,
                table.Capacity
            });
        }

        // ✅ DELETE Table
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var table = await _context.RestaurantTables
                .Include(t => t.Orders)
                .Include(t => t.Reservations)
                .FirstOrDefaultAsync(t => t.RestaurantTableId == id);

            if (table == null)
                return NotFound(new { message = $"Table with Id {id} not found" });

            if (table.Orders.Any() || table.Reservations.Any())
                return BadRequest(new { message = "Cannot delete table because it has orders or reservations" });

            _context.RestaurantTables.Remove(table);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Table deleted successfully" });
        }
    }
}