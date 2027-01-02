using System.Data;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;
using MySqlConnector;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public ReportsController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // GET: api/reports/revenue-by-cashier
        [HttpGet("revenue-by-cashier")]
        public IActionResult GetRevenueByCashier()
        {
            var reportList = new List<CashierRevenueDto>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using var connection = new MySqlConnection(connectionString);
            using var command = new MySqlCommand("sp_GetRevenueByCashier", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            try
            {
                connection.Open();
                using MySqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    reportList.Add(new CashierRevenueDto
                    {
                        CashierUsername = reader["CashierUsername"].ToString() ?? string.Empty,
                        TotalOrders = Convert.ToInt32(reader["TotalOrders"]),
                        TotalRevenue = reader["TotalRevenue"] != DBNull.Value
                            ? Convert.ToDecimal(reader["TotalRevenue"])
                            : 0m,
                        TotalPointsAwarded = reader["TotalPointsAwarded"] != DBNull.Value
                            ? Convert.ToInt32(reader["TotalPointsAwarded"])
                            : 0
                    });
                }
            }
            catch (MySqlException ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Lỗi thực thi Stored Procedure trên MySQL: " + ex.Message
                });
            }

            return Ok(new
            {
                success = true,
                generatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                totalCashiers = reportList.Count,
                grandTotalRevenue = reportList.Sum(x => x.TotalRevenue),
                data = reportList
            });
        }

        // BÀI TẬP 3.1: Báo cáo doanh thu theo khoảng ngày (Stored Procedure có tham số)
        // GET: api/reports/revenue-by-date-range?fromDate=2026-11-27&toDate=2026-12-12
        [HttpGet("revenue-by-date-range")]
        public IActionResult GetRevenueByDateRange(
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate)
        {
            DateTime start = (fromDate ?? DateTime.Today.AddDays(-30)).Date;
            DateTime end = (toDate ?? DateTime.Today).Date.AddDays(1).AddTicks(-1);

            if (start > end)
            {
                return BadRequest(new { success = false, message = "Ngày bắt đầu không được lớn hơn ngày kết thúc!" });
            }

            var reportList = new List<CashierRevenueDto>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using var connection = new MySqlConnection(connectionString);
            using var command = new MySqlCommand("sp_GetRevenueByDateRange", connection)
            {
                CommandType = CommandType.StoredProcedure
            };
            command.Parameters.AddWithValue("@p_FromDate", start);
            command.Parameters.AddWithValue("@p_ToDate", end);

            try
            {
                connection.Open();
                using MySqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    reportList.Add(new CashierRevenueDto
                    {
                        CashierUsername = reader["CashierUsername"].ToString() ?? string.Empty,
                        TotalOrders = Convert.ToInt32(reader["TotalOrders"]),
                        TotalRevenue = reader["TotalRevenue"] != DBNull.Value
                            ? Convert.ToDecimal(reader["TotalRevenue"])
                            : 0m,
                        TotalPointsAwarded = reader["TotalPointsAwarded"] != DBNull.Value
                            ? Convert.ToInt32(reader["TotalPointsAwarded"])
                            : 0
                    });
                }
            }
            catch (MySqlException ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Lỗi thực thi sp_GetRevenueByDateRange: " + ex.Message
                });
            }

            return Ok(new
            {
                success = true,
                fromDate = start.ToString("yyyy-MM-dd"),
                toDate = end.ToString("yyyy-MM-dd"),
                totalCashiers = reportList.Count,
                grandTotalRevenue = reportList.Sum(x => x.TotalRevenue),
                data = reportList
            });
        }

        // BÀI TẬP 3.2: Top 5 sản phẩm bán chạy nhất (Stored Procedure)
        // GET: api/reports/top-5-products
        [HttpGet("top-5-products")]
        public IActionResult GetTop5SellingProducts()
        {
            var topList = new List<TopSellingProductDto>();
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;

            using var connection = new MySqlConnection(connectionString);
            using var command = new MySqlCommand("sp_GetTop5SellingProducts", connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            try
            {
                connection.Open();
                using MySqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    topList.Add(new TopSellingProductDto
                    {
                        ProductId = Convert.ToInt32(reader["ProductId"]),
                        Barcode = reader["Barcode"].ToString() ?? string.Empty,
                        ProductName = reader["ProductName"].ToString() ?? string.Empty,
                        TotalQuantitySold = reader["TotalQuantitySold"] != DBNull.Value
                            ? Convert.ToInt32(reader["TotalQuantitySold"])
                            : 0,
                        TotalRevenue = reader["TotalRevenue"] != DBNull.Value
                            ? Convert.ToDecimal(reader["TotalRevenue"])
                            : 0m
                    });
                }
            }
            catch (MySqlException ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Lỗi thực thi sp_GetTop5SellingProducts: " + ex.Message
                });
            }

            return Ok(new
            {
                success = true,
                generatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                data = topList
            });
        }
    }
}

