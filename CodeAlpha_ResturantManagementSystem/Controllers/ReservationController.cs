using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using ResturantManagementSystem.Model;

namespace ResturantManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservationController : ControllerBase
    {
        private readonly DBContext _context;

        public ReservationController(DBContext context)
        {
            _context = context;
        }

        // ✅ GET ALL Reservations
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var reservations = await _context.Reservations
                .Include(r => r.Table)
                .AsNoTracking()
                .Select(r => new
                {
                    r.ReservationId,
                    r.CustomerName,
                    r.Phone,
                    r.ReservationTime,
                    r.NumberOfPeople,
                    TableNumber = r.Table.TableNumber
                })
                .ToListAsync();

            return Ok(reservations);
        }

        // ✅ GET BY ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var reservation = await _context.Reservations
                .Include(r => r.Table)
                .FirstOrDefaultAsync(r => r.ReservationId == id);

            if (reservation == null)
                return NotFound(new { message = $"Reservation with Id {id} not found" });

            return Ok(reservation);
        }

        // ✅ CREATE Reservation
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Reservation res)
        {
            if (string.IsNullOrWhiteSpace(res.CustomerName))
                return BadRequest(new { message = "CustomerName is required" });

            if (res.NumberOfPeople <= 0)
                return BadRequest(new { message = "NumberOfPeople must be greater than 0" });

            // Check table exists
            var table = await _context.RestaurantTables
                .FirstOrDefaultAsync(t => t.TableId == res.TableId);

            if (table == null)
                return BadRequest(new { message = "Invalid TableId" });

            await _context.Reservations.AddAsync(res);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = res.ReservationId }, res);
        }

        // ✅ UPDATE Reservation
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Reservation updated)
        {
            var res = await _context.Reservations.FindAsync(id);
            if (res == null)
                return NotFound(new { message = $"Reservation with Id {id} not found" });

            res.CustomerName = updated.CustomerName;
            res.Phone = updated.Phone;
            res.ReservationTime = updated.ReservationTime;
            res.NumberOfPeople = updated.NumberOfPeople;
            res.TableId = updated.TableId;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Reservation updated successfully",
                res.ReservationId,
                res.CustomerName
            });
        }

        // ✅ DELETE Reservation
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var res = await _context.Reservations.FindAsync(id);

            if (res == null)
                return NotFound(new { message = $"Reservation with Id {id} not found" });

            _context.Reservations.Remove(res);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Reservation deleted successfully" });
        }
    }
}