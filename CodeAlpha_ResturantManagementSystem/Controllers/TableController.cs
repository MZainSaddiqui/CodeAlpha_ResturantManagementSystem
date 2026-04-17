using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using ResturantManagementSystem.Model;

namespace ResturantManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TableController : ControllerBase
    {
        private readonly DBContext _context;

        public TableController(DBContext context)
        {
            _context = context;
        }

        // ✅ GET ALL Tables
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var tables = await _context.Tables
                .AsNoTracking()
                .Select(t => new
                {
                    t.TableId,
                    t.TableNumber,
                    t.Capacity,
                    t.IsAvailable
                })
                .ToListAsync();

            return Ok(tables);
        }

        // ✅ GET BY ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var table = await _context.Tables
                .FirstOrDefaultAsync(t => t.TableId == id);

            if (table == null)
                return NotFound(new { message = $"Table with ID {id} not found" });

            return Ok(table);
        }

        // ✅ CREATE Table
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Table table)
        {
            if (table.TableNumber <= 0)
                return BadRequest(new { message = "TableNumber is required" });

            if (table.Capacity <= 0)
                return BadRequest(new { message = "Capacity must be greater than 0" });

            var exists = await _context.Tables
                .AnyAsync(t => t.TableNumber == table.TableNumber);

            if (exists)
                return BadRequest(new { message = "TableNumber already exists" });

            await _context.Tables.AddAsync(table);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = table.TableId }, table);
        }

        // ✅ UPDATE Table
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Table updated)
        {
            var table = await _context.Tables.FindAsync(id);
            if (table == null)
                return NotFound(new { message = $"Table with ID {id} not found" });

            if (updated.Capacity <= 0)
                return BadRequest(new { message = "Capacity must be greater than 0" });

            table.TableNumber = updated.TableNumber;
            table.Capacity = updated.Capacity;
            table.IsAvailable = updated.IsAvailable;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Table updated successfully",
                table.TableId,
                table.TableNumber,
                table.Capacity,
                table.IsAvailable
            });
        }

        // ✅ DELETE Table
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var table = await _context.Tables.FindAsync(id);

            if (table == null)
                return NotFound(new { message = $"Table with ID {id} not found" });

            _context.Tables.Remove(table);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Table deleted successfully" });
        }
    }
}