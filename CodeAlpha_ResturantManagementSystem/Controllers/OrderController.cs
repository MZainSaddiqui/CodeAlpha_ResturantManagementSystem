using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using ResturantManagementSystem.Model;
using System.Data.Common;

namespace ResturantManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly DBContext _context;

        public OrderController(DBContext context)
        {
            _context = context;
        }

        // GetAll Order
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var orders = await _context.Orders
                .AsNoTracking()
                .Include(o => o.Table)
                .Include(o => o.OrderItems)
                .Select(o => new
                {
                    o.OrderId,
                    o.CreatedAt,
                    o.TotalAmount,
                    Table = o.Table.TableNumber,
                    ItemsCount = o.OrderItems.Count
                })
                .ToListAsync();

            return Ok(orders);
        }

        // Get Order by Id
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Table)
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
                return NotFound(new { message = $"Order with ID{id} not found" });

            return Ok(order);
        }

        // Create Order
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Order order)
        {
            if (order.TableId <= 0)
                return BadRequest(new { message = "TableId is required" });

            if (order.OrderItems != null && order.OrderItems.Any())
            {
                order.TotalAmount = order.OrderItems.Sum(x => x.UnitPrice * x.Quantity);
            }

            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = order.OrderId }, order);
        }

        //Update Order
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Order updated)
        {
            var order = await _context.Orders
            .Include(order => order.OrderItems)
            .FirstOrDefaultAsync(o => o.OrderId == id);

            if (order == null)
                return NotFound(new { message = $"Order with ID{id} not found" });

            order.TableId = updated.TableId;
            order.TotalAmount = updated.TotalAmount;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Order Updated Successfully",
                order.OrderId,
                order.CreatedAt,
                order.TotalAmount,
                order.TableId
            });
        }

        // Delete Order
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.OrderId == id);

            if(order == null)
                return NotFound(new {message = $"Order with ID {id} not found" });

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Order Deleted Successfully" });
        }
    }
}
