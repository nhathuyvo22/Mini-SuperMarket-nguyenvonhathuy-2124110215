using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Bắt buộc phải có Token hợp lệ mới gọi được các API trong Controller này
    public class CategoriesController : ControllerBase
    {
        // Dữ liệu mẫu lưu tạm trên bộ nhớ RAM (In-Memory) phục vụ kiểm thử khi chưa có Database
        private static readonly List<Category> _categories = new()
        {
            new Category { CategoryId = 1, CategoryName = "Bánh kẹo & Đồ ăn vặt", Description = "Snack, bánh quy, kẹo dẻo" },
            new Category { CategoryId = 2, CategoryName = "Nước giải khát & Trà", Description = "Nước ngọt, nước khoáng, trà" },
            new Category { CategoryId = 3, CategoryName = "Sữa & Sản phẩm từ sữa", Description = "Sữa tươi, sữa chua, phô mai" },
            new Category { CategoryId = 4, CategoryName = "Mì gói & Thực phẩm ăn liền", Description = "Mì ăn liền, phở khô, cháo gói" },
            new Category { CategoryId = 5, CategoryName = "Gia vị & Dầu ăn", Description = "Nước mắm, hạt nêm, dầu thực vật" }
        };

        // 1. READ: Lấy toàn bộ danh sách nhóm hàng (GET /api/categories)
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_categories);
        }

        // 2. READ BY ID: Lấy chi tiết nhóm hàng theo ID (GET /api/categories/{id})
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var category = _categories.FirstOrDefault(c => c.CategoryId == id);
            if (category == null)
                return NotFound(new { message = $"Không tìm thấy nhóm hàng có ID = {id}." });

            return Ok(category);
        }

        // 3. SEARCH: Tìm kiếm nhóm hàng theo tên hoặc mô tả (GET /api/categories/search?keyword=...)
        [HttpGet("search")]
        public IActionResult Search([FromQuery] string? keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return Ok(_categories);

            var result = _categories
                .Where(c => c.CategoryName.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                        || (c.Description != null && c.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            return Ok(result);
        }

        // 4. CREATE: Thêm nhóm hàng mới (POST /api/categories)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult Create([FromBody] Category newCategory)
        {
            if (string.IsNullOrWhiteSpace(newCategory.CategoryName))
                return BadRequest(new { message = "Tên nhóm hàng không được để trống." });

            int nextId = _categories.Count > 0 ? _categories.Max(c => c.CategoryId) + 1 : 1;
            newCategory.CategoryId = nextId;
            _categories.Add(newCategory);

            return CreatedAtAction(nameof(GetById), new { id = newCategory.CategoryId }, newCategory);
        }

        // 5. UPDATE: Cập nhật nhóm hàng (PUT /api/categories/{id})
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Update(int id, [FromBody] Category updatedCategory)
        {
            var existing = _categories.FirstOrDefault(c => c.CategoryId == id);
            if (existing == null)
                return NotFound(new { message = $"Không tìm thấy nhóm hàng có ID = {id}." });

            if (string.IsNullOrWhiteSpace(updatedCategory.CategoryName))
                return BadRequest(new { message = "Tên nhóm hàng không được để trống." });

            existing.CategoryName = updatedCategory.CategoryName;
            existing.Description = updatedCategory.Description;

            return Ok(existing);
        }

        // 6. DELETE: Xóa nhóm hàng (DELETE /api/categories/{id})
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var existing = _categories.FirstOrDefault(c => c.CategoryId == id);
            if (existing == null)
                return NotFound(new { message = $"Không tìm thấy nhóm hàng có ID = {id}." });

            _categories.Remove(existing);
            return Ok(new { message = $"Đã xóa nhóm hàng có ID = {id}." });
        }

        // 7. Kiểm tra quyền Admin (Chỉ tài khoản có Role = Admin mới được gọi)
        [HttpGet("admin-dashboard")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAdminDashboard()
        {
            return Ok(new { message = "Chào mừng Admin! Bạn có toàn quyền quản trị hệ thống siêu thị mini." });
        }

        // 8. Kiểm tra quyền chung cho nhân viên (Cả Admin và Cashier đều gọi được)
        [HttpGet("staff-pos")]
        [Authorize(Roles = "Admin,Cashier")]
        public IActionResult GetStaffPos()
        {
            return Ok(new { message = "Màn hình POS Thu ngân sẵn sàng phục vụ bán hàng." });
        }
    }
}