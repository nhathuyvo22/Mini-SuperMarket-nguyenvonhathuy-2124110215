using System;
using MySqlConnector;

namespace Lab05_Tiet1_AdoNet.Exercises
{
    public static class Bai4_ThucHanhTransaction
    {
        public static void Run(string connString)
        {
            Console.WriteLine("=== THỬ NGHIỆM ĐIỀU KHIỂN TRANSACTION & ROLLBACK (TIẾT 4) ===");

            using var connection = new MySqlConnection(connString);
            try
            {
                connection.Open();
                using MySqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    Console.WriteLine("-> Bắt đầu phiên giao dịch...");

                    // Bước 1: Trừ tạm 5 đơn vị tồn kho của Sản phẩm ID = 1
                    string sqlStep1 = "UPDATE Products SET StockQuantity = StockQuantity - @Qty WHERE ProductId = @Id";
                    using (var cmd1 = new MySqlCommand(sqlStep1, connection, transaction))
                    {
                        cmd1.Parameters.AddWithValue("@Qty", 5);
                        cmd1.Parameters.AddWithValue("@Id", 1);
                        int r1 = cmd1.ExecuteNonQuery();
                        Console.WriteLine($"-> Bước 1: Đã trừ tạm tồn kho SP 1 (Số dòng tác động: {r1}).");
                    }

                    // Bước 2: Cố tình giả lập lỗi hết hàng ở sản phẩm thứ 2
                    Console.WriteLine("-> Bước 2: Chuẩn bị thực thi thao tác lỗi giả lập...");
                    bool isInventoryShortage = true;
                    if (isInventoryShortage)
                    {
                        throw new InvalidOperationException("Mặt hàng thứ hai đã hết tồn kho thực tế!");
                    }

                    transaction.Commit();
                    Console.WriteLine("-> GIAO DỊCH COMMIT THÀNH CÔNG!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[PHÁT SINH LỖI]: {ex.Message}");
                    transaction.Rollback();
                    Console.WriteLine("-> [HỆ THỐNG]: Đã kích hoạt transaction.Rollback()!");
                    Console.WriteLine("-> Toàn bộ thay đổi của Bước 1 đã được hoàn trả, tồn kho SP 1 không bị trừ!");
                }
            }
            catch (MySqlException ex)
            {
                Console.WriteLine($"[LỖI MYSQL]: {ex.Message}");
            }
        }
    }
}

