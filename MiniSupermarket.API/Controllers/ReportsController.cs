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
    }
}

