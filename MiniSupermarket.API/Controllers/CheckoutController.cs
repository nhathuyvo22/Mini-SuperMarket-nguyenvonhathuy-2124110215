using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;
using MySqlConnector;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CheckoutController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public CheckoutController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // POST: api/checkout
        // Thanh toán hóa đơn, lưu chi tiết, trừ tồn kho và tích điểm trong 1 MySqlTransaction (ACID)
        [HttpPost]
        public IActionResult ProcessCheckout([FromBody] CheckoutTransactionRequestDto request)
        {
            if (request.Items == null || request.Items.Count == 0)
            {
                return BadRequest(new { message = "Giỏ hàng rỗng, không thể tiến hành thanh toán!" });
            }

            if (string.IsNullOrWhiteSpace(request.CashierUsername))
            {
                return BadRequest(new { message = "Thiếu thông tin tài khoản thu ngân lập hóa đơn!" });
            }

            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;
            using var connection = new MySqlConnection(connectionString);
            connection.Open();
            using MySqlTransaction transaction = connection.BeginTransaction();

            try
            {
                decimal finalAmount = request.Items.Sum(i => i.Quantity * i.UnitPrice);
                int totalItems = request.Items.Sum(i => i.Quantity);
                int rewardPoints = (int)(finalAmount / 10000m);
                string orderCode = $"HD-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString()[..4].ToUpper()}";

                // Bước 1: Tạo hóa đơn tổng trong Orders và lấy OrderId vừa sinh
                string insertOrderSql = @"INSERT INTO Orders
                    (OrderCode, CreatedDate, CashierUsername, CustomerId, TotalItems, FinalAmount, RewardPoints, PaymentMethod, DiscountAmount)
                    VALUES (@OrderCode, NOW(), @CashierUsername, @CustomerId, @TotalItems, @FinalAmount, @RewardPoints, 'Tiền mặt', 0);
                    SELECT LAST_INSERT_ID();";

                int orderId;
                using (var cmdOrder = new MySqlCommand(insertOrderSql, connection, transaction))
                {
                    cmdOrder.Parameters.AddWithValue("@OrderCode", orderCode);
                    cmdOrder.Parameters.AddWithValue("@CashierUsername", request.CashierUsername.Trim());
                    cmdOrder.Parameters.AddWithValue("@CustomerId", request.CustomerId);
                    cmdOrder.Parameters.AddWithValue("@TotalItems", totalItems);
                    cmdOrder.Parameters.AddWithValue("@FinalAmount", finalAmount);
                    cmdOrder.Parameters.AddWithValue("@RewardPoints", rewardPoints);
                    orderId = Convert.ToInt32(cmdOrder.ExecuteScalar());
                }

                // Bước 2 & 3: Kiểm tra tồn kho, lưu OrderDetails và trừ tồn kho Products
                foreach (var item in request.Items)
                {
                    if (item.Quantity <= 0)
                    {
                        throw new InvalidOperationException("Số lượng mua phải lớn hơn 0!");
                    }

                    int currentStock;
                    string productName;

                    string checkStockSql = "SELECT StockQuantity, ProductName FROM Products WHERE ProductId = @ProductId";
                    using (var cmdCheck = new MySqlCommand(checkStockSql, connection, transaction))
                    {
                        cmdCheck.Parameters.AddWithValue("@ProductId", item.ProductId);
                        using MySqlDataReader reader = cmdCheck.ExecuteReader();
                        if (!reader.Read())
                        {
                            throw new InvalidOperationException($"Không tìm thấy sản phẩm có ID: {item.ProductId}");
                        }
                        currentStock = Convert.ToInt32(reader["StockQuantity"]);
                        productName = reader["ProductName"].ToString() ?? string.Empty;
                    }

                    if (currentStock < item.Quantity)
                    {
                        throw new InvalidOperationException(
                            $"Sản phẩm '{productName}' (ID: {item.ProductId}) không đủ tồn kho! " +
                            $"(Tồn kho thực tế: {currentStock}, Số lượng yêu cầu mua: {item.Quantity})");
                    }

                    string insertDetailSql = @"INSERT INTO OrderDetails (OrderId, ProductId, Quantity, UnitPrice, LineTotal)
                                               VALUES (@OrderId, @ProductId, @Quantity, @UnitPrice, @LineTotal)";
                    using (var cmdDetail = new MySqlCommand(insertDetailSql, connection, transaction))
                    {
                        cmdDetail.Parameters.AddWithValue("@OrderId", orderId);
                        cmdDetail.Parameters.AddWithValue("@ProductId", item.ProductId);
                        cmdDetail.Parameters.AddWithValue("@Quantity", item.Quantity);
                        cmdDetail.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);
                        cmdDetail.Parameters.AddWithValue("@LineTotal", item.Quantity * item.UnitPrice);
                        cmdDetail.ExecuteNonQuery();
                    }

                    string updateStockSql = "UPDATE Products SET StockQuantity = StockQuantity - @Qty WHERE ProductId = @ProductId";
                    using (var cmdStock = new MySqlCommand(updateStockSql, connection, transaction))
                    {
                        cmdStock.Parameters.AddWithValue("@Qty", item.Quantity);
                        cmdStock.Parameters.AddWithValue("@ProductId", item.ProductId);
                        cmdStock.ExecuteNonQuery();
                    }
                }

                // Bước 4: Cộng điểm tích lũy cho khách hàng
                if (rewardPoints > 0)
                {
                    string updatePointsSql = "UPDATE Customers SET RewardPoints = RewardPoints + @Points WHERE CustomerId = @CustomerId";
                    using var cmdCustomer = new MySqlCommand(updatePointsSql, connection, transaction);
                    cmdCustomer.Parameters.AddWithValue("@Points", rewardPoints);
                    cmdCustomer.Parameters.AddWithValue("@CustomerId", request.CustomerId);
                    cmdCustomer.ExecuteNonQuery();
                }

                transaction.Commit();

                return Ok(new
                {
                    success = true,
                    message = "Thanh toán hóa đơn POS thành công!",
                    orderId,
                    orderCode,
                    totalItems,
                    finalAmount,
                    rewardPointsAdded = rewardPoints
                });
            }
            catch (Exception ex)
            {
                try
                {
                    transaction.Rollback();
                }
                catch (Exception rollbackEx)
                {
                    return StatusCode(500, new
                    {
                        success = false,
                        message = "Lỗi nghiêm trọng khi thực thi Rollback: " + rollbackEx.Message
                    });
                }

                return BadRequest(new
                {
                    success = false,
                    message = "Giao dịch thanh toán bị hủy và đã được Rollback an toàn!",
                    errorDetail = ex.Message
                });
            }
        }

        // DELETE: api/checkout/cancel/{orderId}
        // Bài tập mở rộng: Hủy đơn hàng, hoàn trả tồn kho và trừ điểm thưởng trong 1 MySqlTransaction
        [HttpDelete("cancel/{orderId:int}")]
        public IActionResult CancelOrder(int orderId)
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection")!;
            using var connection = new MySqlConnection(connectionString);
            connection.Open();
            using MySqlTransaction transaction = connection.BeginTransaction();

            try
            {
                int customerId;
                int pointsToDeduct;

                string getOrderSql = "SELECT CustomerId, RewardPoints FROM Orders WHERE OrderId = @OrderId";
                using (var cmdGet = new MySqlCommand(getOrderSql, connection, transaction))
                {
                    cmdGet.Parameters.AddWithValue("@OrderId", orderId);
                    using MySqlDataReader reader = cmdGet.ExecuteReader();
                    if (!reader.Read())
                    {
                        throw new InvalidOperationException($"Không tìm thấy hóa đơn ID = {orderId} để hủy!");
                    }
                    customerId = Convert.ToInt32(reader["CustomerId"]);
                    pointsToDeduct = Convert.ToInt32(reader["RewardPoints"]);
                }

                var itemsToRestore = new List<(int ProductId, int Quantity)>();
                string getDetailsSql = "SELECT ProductId, Quantity FROM OrderDetails WHERE OrderId = @OrderId";
                using (var cmdDetails = new MySqlCommand(getDetailsSql, connection, transaction))
                {
                    cmdDetails.Parameters.AddWithValue("@OrderId", orderId);
                    using MySqlDataReader reader = cmdDetails.ExecuteReader();
                    while (reader.Read())
                    {
                        itemsToRestore.Add((
                            Convert.ToInt32(reader["ProductId"]),
                            Convert.ToInt32(reader["Quantity"])));
                    }
                }

                foreach (var item in itemsToRestore)
                {
                    string restoreStockSql = "UPDATE Products SET StockQuantity = StockQuantity + @Qty WHERE ProductId = @ProductId";
                    using var cmdRestore = new MySqlCommand(restoreStockSql, connection, transaction);
                    cmdRestore.Parameters.AddWithValue("@Qty", item.Quantity);
                    cmdRestore.Parameters.AddWithValue("@ProductId", item.ProductId);
                    cmdRestore.ExecuteNonQuery();
                }

                if (pointsToDeduct > 0)
                {
                    string deductPointsSql = @"UPDATE Customers
                        SET RewardPoints = CASE
                            WHEN RewardPoints >= @Pts THEN RewardPoints - @Pts
                            ELSE 0
                        END
                        WHERE CustomerId = @CustomerId";
                    using var cmdDeduct = new MySqlCommand(deductPointsSql, connection, transaction);
                    cmdDeduct.Parameters.AddWithValue("@Pts", pointsToDeduct);
                    cmdDeduct.Parameters.AddWithValue("@CustomerId", customerId);
                    cmdDeduct.ExecuteNonQuery();
                }

                string deleteDetailsSql = "DELETE FROM OrderDetails WHERE OrderId = @OrderId";
                using (var cmdDelDetails = new MySqlCommand(deleteDetailsSql, connection, transaction))
                {
                    cmdDelDetails.Parameters.AddWithValue("@OrderId", orderId);
                    cmdDelDetails.ExecuteNonQuery();
                }

                string deleteOrderSql = "DELETE FROM Orders WHERE OrderId = @OrderId";
                using (var cmdDelOrder = new MySqlCommand(deleteOrderSql, connection, transaction))
                {
                    cmdDelOrder.Parameters.AddWithValue("@OrderId", orderId);
                    cmdDelOrder.ExecuteNonQuery();
                }

                transaction.Commit();

                return Ok(new
                {
                    success = true,
                    message = $"Đã hủy thành công hóa đơn #{orderId} và hoàn trả toàn bộ tồn kho vào CSDL!"
                });
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return BadRequest(new
                {
                    success = false,
                    message = "Hủy đơn thất bại, giao dịch đã được Rollback!",
                    errorDetail = ex.Message
                });
            }
        }
    }
}

