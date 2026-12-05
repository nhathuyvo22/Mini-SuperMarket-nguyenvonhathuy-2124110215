
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class CustomersController : ControllerBase
    {
        // Danh sách khách hàng mẫu
        private static List<Customer> _customers = new List<Customer>
        {
            new Customer
            {
                CustomerId = 1,
                CustomerName = "Nguyễn Văn A",
                PhoneNumber = "0901122334",
                Address = "Quận 1, TP. HCM",
                RewardPoints = 150,
                MembershipRank = "Vàng"
            },
            new Customer
            {
                CustomerId = 2,
                CustomerName = "Trần Thị B",
                PhoneNumber = "0918877665",
                Address = "Quận 3, TP. HCM",
                RewardPoints = 50,
                MembershipRank = "Bạc"
            },
            new Customer
            {
                CustomerId = 3,
                CustomerName = "Lê Văn C",
                PhoneNumber = "0983344556",
                Address = "Quận Gò Vấp, TP. HCM",
                RewardPoints = 10,
                MembershipRank = "Chuẩn"
            },
            new Customer
            {
                CustomerId = 4,
                CustomerName = "Phạm Hồng Nhung",
                PhoneNumber = "0988456789",
                Address = "Quận Bình Thạnh, TP. HCM",
                RewardPoints = 520,
                MembershipRank = "Bạch Kim"
            },
            new Customer
            {
                CustomerId = 5,
                CustomerName = "Võ Thành Nam",
                PhoneNumber = "0909567890",
                Address = "Quận Phú Nhuận, TP. HCM",
                RewardPoints = 80,
                MembershipRank = "Bạc"
            }
        };

        // GET: api/customers
        // Lấy danh sách tất cả khách hàng
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_customers);
        }


        // GET: api/customers/{id}
        // Lấy thông tin khách hàng theo mã
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var customer = _customers.FirstOrDefault(c => c.CustomerId == id);

            if (customer == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy khách hàng!"
                });
            }

            return Ok(customer);
        }


        // GET: api/customers/search?keyword=...
        // Tìm kiếm khách hàng theo tên hoặc số điện thoại
        [HttpGet("search")]
        public IActionResult Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new
                {
                    message = "Vui lòng nhập tên hoặc số điện thoại cần tìm!"
                });
            }

            var result = _customers.Where(c =>
                c.CustomerName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                c.PhoneNumber.Contains(keyword, StringComparison.OrdinalIgnoreCase)
            ).ToList();

            return Ok(result);
        }


        // POST: api/customers
        // Thêm khách hàng mới
        [HttpPost]
        public IActionResult Create(Customer customer)
        {
            if (string.IsNullOrWhiteSpace(customer.CustomerName) ||
                string.IsNullOrWhiteSpace(customer.PhoneNumber))
            {
                return BadRequest(new
                {
                    message = "Tên khách hàng và số điện thoại không được để trống!"
                });
            }

            // Kiểm tra số điện thoại đã tồn tại
            if (_customers.Any(c => c.PhoneNumber == customer.PhoneNumber))
            {
                return Conflict(new
                {
                    message = "Số điện thoại này đã tồn tại trong hệ thống!"
                });
            }

            // Tự động tăng mã khách hàng
            customer.CustomerId = _customers.Count > 0
                ? _customers.Max(c => c.CustomerId) + 1
                : 1;

            _customers.Add(customer);

            return CreatedAtAction(
                nameof(GetById),
                new { id = customer.CustomerId },
                customer
            );
        }


        // PUT: api/customers/{id}
        // Cập nhật thông tin khách hàng
        [HttpPut("{id}")]
        public IActionResult Update(int id, Customer updatedCustomer)
        {
            var customer = _customers.FirstOrDefault(c => c.CustomerId == id);

            if (customer == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy khách hàng cần sửa!"
                });
            }

            customer.CustomerName = updatedCustomer.CustomerName;
            customer.PhoneNumber = updatedCustomer.PhoneNumber;
            customer.Address = updatedCustomer.Address;
            customer.RewardPoints = updatedCustomer.RewardPoints;
            customer.MembershipRank = updatedCustomer.MembershipRank;

            return NoContent();
        }


        // DELETE: api/customers/{id}
        // Xóa khách hàng theo mã
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var customer = _customers.FirstOrDefault(c => c.CustomerId == id);

            if (customer == null)
            {
                return NotFound(new
                {
                    message = "Không tìm thấy khách hàng cần xóa!"
                });
            }

            _customers.Remove(customer);

            return NoContent();
        }

    }
}
