
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class CustomersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public CustomersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // GET: api/customers
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var customers = await _context.Customers
                .AsNoTracking()
                .ToListAsync();

            return Ok(customers);
        }

        // GET: api/customers/paged?pageNumber=1&pageSize=5
        [HttpGet("paged")]
        public async Task<IActionResult> GetPagedCustomers(
            [FromQuery] string? keyword,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 5)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1 || pageSize > 50) pageSize = 5;

            var query = _context.Customers.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string search = keyword.Trim();
                query = query.Where(c =>
                    c.CustomerName.Contains(search) ||
                    c.PhoneNumber.Contains(search));
            }

            int totalItems = await query.CountAsync();
            int totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            var items = new List<Customer>();
            if (pageNumber <= totalPages)
            {
                items = await query
                    .OrderByDescending(c => c.RewardPoints)
                    .ThenBy(c => c.CustomerId)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();
            }

            return Ok(new PagedResult<Customer>
            {
                CurrentPage = pageNumber,
                PageSize = pageSize,
                TotalItems = totalItems,
                TotalPages = totalPages,
                Items = items
            });
        }

        // GET: api/customers/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await _context.Customers.FindAsync(id);

            if (customer == null)
                return NotFound(new { message = "Không tìm thấy khách hàng!" });

            return Ok(customer);
        }

        // GET: api/customers/search?keyword=...
        [HttpGet("search")]
        public async Task<IActionResult> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return BadRequest(new
                {
                    message = "Vui lòng nhập tên hoặc số điện thoại cần tìm!"
                });

            var result = await _context.Customers
                .AsNoTracking()
                .Where(c => c.CustomerName.Contains(keyword) ||
                            c.PhoneNumber.Contains(keyword))
                .ToListAsync();

            return Ok(result);
        }

        // POST: api/customers
        [HttpPost]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<IActionResult> Create(Customer customer)
        {
            // Kiểm tra số điện thoại đã tồn tại
            bool phoneExists = await _context.Customers
                .AnyAsync(c => c.PhoneNumber == customer.PhoneNumber);

            if (phoneExists)
                return Conflict(new
                {
                    message = "Số điện thoại này đã tồn tại trong hệ thống!"
                });

            customer.CustomerId = 0;

            // Thu ngân tạo thẻ mới không được tự ý gán điểm hoặc nâng hạng
            if (!User.IsInRole("Admin"))
            {
                customer.RewardPoints = 0;
                customer.MembershipRank = "Chuẩn";
            }

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = customer.CustomerId },
                customer
            );
        }

        // PUT: api/customers/1
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Cashier")]
        public async Task<IActionResult> Update(int id, Customer updatedCustomer)
        {
            var customer = await _context.Customers.FindAsync(id);

            if (customer == null)
                return NotFound(new
                {
                    message = "Không tìm thấy khách hàng cần sửa!"
                });

            // Kiểm tra số điện thoại trùng với khách hàng khác
            bool phoneExists = await _context.Customers
                .AnyAsync(c => c.PhoneNumber == updatedCustomer.PhoneNumber
                            && c.CustomerId != id);

            if (phoneExists)
                return Conflict(new
                {
                    message = "Số điện thoại này đã tồn tại trong hệ thống!"
                });

            customer.CustomerName = updatedCustomer.CustomerName;
            customer.PhoneNumber = updatedCustomer.PhoneNumber;
            customer.Address = updatedCustomer.Address;

            // Chỉ Admin mới được phép sửa tay điểm tích lũy và hạng thành viên
            if (User.IsInRole("Admin"))
            {
                customer.RewardPoints = updatedCustomer.RewardPoints;
                customer.MembershipRank = updatedCustomer.MembershipRank;
            }

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/customers/1
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _context.Customers.FindAsync(id);

            if (customer == null)
                return NotFound(new
                {
                    message = "Không tìm thấy khách hàng cần xóa!"
                });

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
