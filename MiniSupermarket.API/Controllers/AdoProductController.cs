using System.Data;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;

namespace MiniSupermarket.API.Controllers
{
    public class ProductLookupDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal SellingPrice { get; set; }
        public int StockQuantity { get; set; }
    }

    [Route("api/ado-products")]
    [ApiController]
    public class AdoProductController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public AdoProductController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // ============================================================
        // THAO TÁC 1: TRA CỨU THEO MÃ VẠCH (CONNECTED MODE - DATAREADER)
        // GET: api/ado-products/barcode/SL000001
        // ============================================================
        [HttpGet("barcode/{barcode}")]
        public IActionResult GetProductByBarcode(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
            {
                return BadRequest(new { message = "Mã vạch không được để trống!" });
            }

            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using var connection = new MySqlConnection(connectionString);
            string query = @"SELECT ProductId, Barcode, ProductName, SellingPrice, StockQuantity
                             FROM Products
                             WHERE Barcode = @Barcode";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@Barcode", barcode.Trim());

            try
            {
                connection.Open();
                using MySqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    var productDto = new ProductLookupDto
                    {
                        ProductId = Convert.ToInt32(reader["ProductId"]),
                        Barcode = reader["Barcode"].ToString() ?? string.Empty,
                        ProductName = reader["ProductName"].ToString() ?? string.Empty,
                        SellingPrice = Convert.ToDecimal(reader["SellingPrice"]),
                        StockQuantity = Convert.ToInt32(reader["StockQuantity"])
                    };
                    return Ok(productDto);
                }
            }
            catch (MySqlException ex)
            {
                return StatusCode(500, new { message = "Lỗi truy vấn MySQL: " + ex.Message });
            }

            return NotFound(new { message = $"Không tìm thấy sản phẩm có mã vạch: {barcode}" });
        }

        // ============================================================
        // THAO TÁC 2: TẢI DANH SÁCH LƯU ĐỆM (DISCONNECTED MODE - DATATABLE)
        // GET: api/ado-products/disconnected-cache
        // ============================================================
        [HttpGet("disconnected-cache")]
        public IActionResult GetProductsDisconnected()
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;
            DataTable productTable = new DataTable("CachedProducts");

            try
            {
                using (var connection = new MySqlConnection(connectionString))
                {
                    string query = @"SELECT ProductId, Barcode, ProductName, SellingPrice, StockQuantity
                                     FROM Products
                                     ORDER BY ProductId ASC";
                    using var command = new MySqlCommand(query, connection);
                    using var adapter = new MySqlDataAdapter(command);
                    adapter.Fill(productTable);
                } // Kết nối CSDL đã đóng hoàn toàn tại đây
            }
            catch (MySqlException ex)
            {
                return StatusCode(500, new { message = "Lỗi truy vấn MySQL: " + ex.Message });
            }

            var resultList = new List<ProductLookupDto>();
            foreach (DataRow row in productTable.Rows)
            {
                resultList.Add(new ProductLookupDto
                {
                    ProductId = Convert.ToInt32(row["ProductId"]),
                    Barcode = row["Barcode"].ToString() ?? string.Empty,
                    ProductName = row["ProductName"].ToString() ?? string.Empty,
                    SellingPrice = Convert.ToDecimal(row["SellingPrice"]),
                    StockQuantity = Convert.ToInt32(row["StockQuantity"])
                });
            }

            return Ok(new
            {
                totalLoaded = productTable.Rows.Count,
                cachedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                data = resultList
            });
        }

        // BÀI TẬP 2.1: Lọc sản phẩm tồn kho thấp (<= minStock)
        // GET: api/ado-products/filter-stock?minStock=50
        [HttpGet("filter-stock")]
        public IActionResult FilterByStock([FromQuery] int minStock = 50)
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;
            var result = new List<ProductLookupDto>();

            using var connection = new MySqlConnection(connectionString);
            string query = @"SELECT ProductId, Barcode, ProductName, SellingPrice, StockQuantity
                             FROM Products
                             WHERE StockQuantity <= @MinStock
                             ORDER BY StockQuantity ASC";

            using var command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@MinStock", minStock);

            try
            {
                connection.Open();
                using MySqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    result.Add(new ProductLookupDto
                    {
                        ProductId = Convert.ToInt32(reader["ProductId"]),
                        Barcode = reader["Barcode"].ToString() ?? string.Empty,
                        ProductName = reader["ProductName"].ToString() ?? string.Empty,
                        SellingPrice = Convert.ToDecimal(reader["SellingPrice"]),
                        StockQuantity = Convert.ToInt32(reader["StockQuantity"])
                    });
                }
            }
            catch (MySqlException ex)
            {
                return StatusCode(500, new { message = "Lỗi truy vấn MySQL: " + ex.Message });
            }

            return Ok(result);
        }

        // BÀI TẬP 2.2: Đếm số lượng sản phẩm theo từng nhóm danh mục bằng DataTable
        // GET: api/ado-products/count-by-category
        [HttpGet("count-by-category")]
        public IActionResult CountByCategory()
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;
            DataTable table = new DataTable("CategoryCounts");

            try
            {
                using var connection = new MySqlConnection(connectionString);
                string query = @"SELECT CategoryId, COUNT(*) AS Total
                                 FROM Products
                                 GROUP BY CategoryId
                                 ORDER BY CategoryId ASC";
                using var command = new MySqlCommand(query, connection);
                using var adapter = new MySqlDataAdapter(command);
                adapter.Fill(table);
            }
            catch (MySqlException ex)
            {
                return StatusCode(500, new { message = "Lỗi truy vấn MySQL: " + ex.Message });
            }

            var result = new List<object>();
            foreach (DataRow row in table.Rows)
            {
                result.Add(new
                {
                    categoryId = Convert.ToInt32(row["CategoryId"]),
                    total = Convert.ToInt32(row["Total"])
                });
            }

            return Ok(result);
        }
    }
}

