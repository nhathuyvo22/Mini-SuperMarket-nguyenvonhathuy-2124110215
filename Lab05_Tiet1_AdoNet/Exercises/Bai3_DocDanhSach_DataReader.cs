using System;
using MySqlConnector;

namespace Lab05_Tiet1_AdoNet.Exercises
{
    public static class Bai3_DocDanhSach_DataReader
    {
        public static void Run(string connString)
        {
            Console.WriteLine("=== BÀI 3: DUYỆT DANH SÁCH SẢN PHẨM (DataReader) ===");

            using var connection = new MySqlConnection(connString);
            try
            {
                string query = @"SELECT ProductId, Barcode, ProductName, SellingPrice, StockQuantity
                                 FROM Products
                                 ORDER BY ProductId ASC";

                using var command = new MySqlCommand(query, connection);
                connection.Open();

                // DataReader cần connection mở trong suốt quá trình đọc (Connected Mode)
                using MySqlDataReader reader = command.ExecuteReader();
                Console.WriteLine(new string('-', 90));
                Console.WriteLine($"| {"MÃ SP",-6} | {"MÃ VẠCH",-12} | {"TÊN SẢN PHẨM",-34} | {"GIÁ BÁN",12} | {"TỒN",6} |");
                Console.WriteLine(new string('-', 90));

                int count = 0;
                while (reader.Read())
                {
                    count++;
                    int id = reader.GetInt32(reader.GetOrdinal("ProductId"));
                    string barcode = reader["Barcode"] == DBNull.Value ? "" : reader["Barcode"].ToString()!;
                    string name = reader["ProductName"] == DBNull.Value ? "" : reader["ProductName"].ToString()!;
                    decimal price = reader["SellingPrice"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["SellingPrice"]);
                    int stock = reader["StockQuantity"] == DBNull.Value ? 0 : Convert.ToInt32(reader["StockQuantity"]);

                    Console.WriteLine($"| {id,-6} | {barcode,-12} | {name,-34} | {price,12:N0} | {stock,6} |");
                }

                Console.WriteLine(new string('-', 90));
                Console.WriteLine($"-> Đã đọc thành công {count} mặt hàng.");
            }
            catch (MySqlException ex)
            {
                Console.WriteLine($"[LỖI MYSQL]: {ex.Message}");
            }
        }
    }
}

