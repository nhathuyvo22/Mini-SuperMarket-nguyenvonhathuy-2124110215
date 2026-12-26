using System;
using MySqlConnector;

namespace Lab05_Tiet1_AdoNet.Exercises
{
    public static class Bai1_DemSanPham_Scalar
    {
        public static void Run(string connString)
        {
            Console.WriteLine("=== BÀI 1: ĐẾM TỔNG SỐ MẶT HÀNG (ExecuteScalar) ===");

            // Khối using đảm bảo kết nối tự đóng (Close/Dispose) kể cả khi có lỗi
            using var connection = new MySqlConnection(connString);
            try
            {
                string query = "SELECT COUNT(*) FROM Products";

                using var command = new MySqlCommand(query, connection);
                connection.Open();
                Console.WriteLine("-> Đã kết nối MySQL (NhatHuy_SweetLand_POS).");

                // ExecuteScalar chỉ lấy ô đầu tiên (dòng 1, cột 1) -> trả về object
                object? result = command.ExecuteScalar();
                int totalCount = (result == null || result == DBNull.Value)
                    ? 0
                    : Convert.ToInt32(result);

                Console.WriteLine($"-> Tổng số mặt hàng trong kho: {totalCount} sản phẩm.");
            }
            catch (MySqlException ex)
            {
                Console.WriteLine($"[LỖI MYSQL]: Kiểm tra XAMPP/MySQL hoặc bảng Products. Chi tiết: {ex.Message}");
            }
        }
    }
}

