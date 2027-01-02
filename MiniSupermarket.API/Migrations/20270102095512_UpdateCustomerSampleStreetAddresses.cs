using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCustomerSampleStreetAddresses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE Customers SET Address = '51 Lê Duẩn, Phường Sài Gòn, TP. Hồ Chí Minh' WHERE CustomerId = 1 AND BINARY Address = BINARY 'Phường Sài Gòn, TP. HCM';");

            migrationBuilder.Sql("UPDATE Customers SET Address = '103 Trần Quốc Thảo, Phường Xuân Hòa, TP. Hồ Chí Minh' WHERE CustomerId = 2 AND BINARY Address = BINARY 'Phường Xuân Hòa, TP. HCM';");

            migrationBuilder.Sql("UPDATE Customers SET Address = '338 Quang Trung, Phường Gò Vấp, TP. Hồ Chí Minh' WHERE CustomerId = 3 AND BINARY Address = BINARY 'Phường Gò Vấp, TP. HCM';");

            migrationBuilder.Sql("UPDATE Customers SET Address = '232 Trương Thị Hoa, Phường Tân Thới Hiệp, TP. Hồ Chí Minh' WHERE CustomerId = 4 AND BINARY Address = BINARY 'Phường Tân Thới Hiệp, TP. Hồ Chí Minh';");

            migrationBuilder.Sql("UPDATE Customers SET Address = '72 Tân Thới Nhất 14, Phường Đông Hưng Thuận, TP. Hồ Chí Minh' WHERE CustomerId = 5 AND BINARY Address = BINARY 'Phường Đông Hưng Thuận, TP. HCM';");

            migrationBuilder.Sql("UPDATE Customers SET Address = '21 Chân Lý, Phường Thủ Đức, TP. Hồ Chí Minh' WHERE CustomerId = 6 AND BINARY Address = BINARY 'Phường Thủ Đức, TP. HCM';");

            migrationBuilder.Sql("UPDATE Customers SET Address = '12 Phan Đăng Lưu, Phường Bình Thạnh, TP. Hồ Chí Minh' WHERE CustomerId = 7 AND BINARY Address = BINARY 'Phường Bình Thạnh, TP. HCM';");

            migrationBuilder.Sql("UPDATE Customers SET Address = '40/23 Ấp Bắc, Phường Tân Bình, TP. Hồ Chí Minh' WHERE CustomerId = 8 AND BINARY Address = BINARY 'Phường Tân Bình, TP. HCM';");

            migrationBuilder.Sql("UPDATE Customers SET Address = '11 Tân Phú, Phường Tân Mỹ, TP. Hồ Chí Minh' WHERE CustomerId = 9 AND BINARY Address = BINARY 'Phường Tân Mỹ, TP. HCM';");

            migrationBuilder.Sql("UPDATE Customers SET Address = '165 Nguyễn Văn Trỗi, Phường Phú Nhuận, TP. Hồ Chí Minh' WHERE CustomerId = 10 AND BINARY Address = BINARY 'Phường Phú Nhuận, TP. HCM';");

            migrationBuilder.Sql("UPDATE Customers SET Address = '416 Ngô Gia Tự, Phường Vườn Lài, TP. Hồ Chí Minh' WHERE CustomerId = 11 AND BINARY Address = BINARY 'Phường Vườn Lài, TP. HCM';");

            migrationBuilder.Sql("UPDATE Customers SET Address = '283 Hải Thượng Lãn Ông, Phường Chợ Lớn, TP. Hồ Chí Minh' WHERE CustomerId = 12 AND BINARY Address = BINARY 'Phường Chợ Lớn, TP. HCM';");

            migrationBuilder.Sql("UPDATE Customers SET Address = '8 Dương Quang Đông, Phường Chánh Hưng, TP. Hồ Chí Minh' WHERE CustomerId = 13 AND BINARY Address = BINARY 'Phường Chánh Hưng, TP. HCM';");

            migrationBuilder.Sql("UPDATE Customers SET Address = '47 Đường số 16, Phường Bình Tân, TP. Hồ Chí Minh' WHERE CustomerId = 14 AND BINARY Address = BINARY 'Phường Bình Tân, TP. HCM';");

            migrationBuilder.Sql("UPDATE Customers SET Address = '187 Lý Nam Đế, Phường Minh Phụng, TP. Hồ Chí Minh' WHERE CustomerId = 15 AND BINARY Address = BINARY 'Phường Minh Phụng, TP. HCM';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("UPDATE Customers SET Address = 'Phường Sài Gòn, TP. HCM' WHERE CustomerId = 1 AND BINARY Address = BINARY '51 Lê Duẩn, Phường Sài Gòn, TP. Hồ Chí Minh';");

            migrationBuilder.Sql("UPDATE Customers SET Address = 'Phường Xuân Hòa, TP. HCM' WHERE CustomerId = 2 AND BINARY Address = BINARY '103 Trần Quốc Thảo, Phường Xuân Hòa, TP. Hồ Chí Minh';");

            migrationBuilder.Sql("UPDATE Customers SET Address = 'Phường Gò Vấp, TP. HCM' WHERE CustomerId = 3 AND BINARY Address = BINARY '338 Quang Trung, Phường Gò Vấp, TP. Hồ Chí Minh';");

            migrationBuilder.Sql("UPDATE Customers SET Address = 'Phường Tân Thới Hiệp, TP. Hồ Chí Minh' WHERE CustomerId = 4 AND BINARY Address = BINARY '232 Trương Thị Hoa, Phường Tân Thới Hiệp, TP. Hồ Chí Minh';");

            migrationBuilder.Sql("UPDATE Customers SET Address = 'Phường Đông Hưng Thuận, TP. HCM' WHERE CustomerId = 5 AND BINARY Address = BINARY '72 Tân Thới Nhất 14, Phường Đông Hưng Thuận, TP. Hồ Chí Minh';");

            migrationBuilder.Sql("UPDATE Customers SET Address = 'Phường Thủ Đức, TP. HCM' WHERE CustomerId = 6 AND BINARY Address = BINARY '21 Chân Lý, Phường Thủ Đức, TP. Hồ Chí Minh';");

            migrationBuilder.Sql("UPDATE Customers SET Address = 'Phường Bình Thạnh, TP. HCM' WHERE CustomerId = 7 AND BINARY Address = BINARY '12 Phan Đăng Lưu, Phường Bình Thạnh, TP. Hồ Chí Minh';");

            migrationBuilder.Sql("UPDATE Customers SET Address = 'Phường Tân Bình, TP. HCM' WHERE CustomerId = 8 AND BINARY Address = BINARY '40/23 Ấp Bắc, Phường Tân Bình, TP. Hồ Chí Minh';");

            migrationBuilder.Sql("UPDATE Customers SET Address = 'Phường Tân Mỹ, TP. HCM' WHERE CustomerId = 9 AND BINARY Address = BINARY '11 Tân Phú, Phường Tân Mỹ, TP. Hồ Chí Minh';");

            migrationBuilder.Sql("UPDATE Customers SET Address = 'Phường Phú Nhuận, TP. HCM' WHERE CustomerId = 10 AND BINARY Address = BINARY '165 Nguyễn Văn Trỗi, Phường Phú Nhuận, TP. Hồ Chí Minh';");

            migrationBuilder.Sql("UPDATE Customers SET Address = 'Phường Vườn Lài, TP. HCM' WHERE CustomerId = 11 AND BINARY Address = BINARY '416 Ngô Gia Tự, Phường Vườn Lài, TP. Hồ Chí Minh';");

            migrationBuilder.Sql("UPDATE Customers SET Address = 'Phường Chợ Lớn, TP. HCM' WHERE CustomerId = 12 AND BINARY Address = BINARY '283 Hải Thượng Lãn Ông, Phường Chợ Lớn, TP. Hồ Chí Minh';");

            migrationBuilder.Sql("UPDATE Customers SET Address = 'Phường Chánh Hưng, TP. HCM' WHERE CustomerId = 13 AND BINARY Address = BINARY '8 Dương Quang Đông, Phường Chánh Hưng, TP. Hồ Chí Minh';");

            migrationBuilder.Sql("UPDATE Customers SET Address = 'Phường Bình Tân, TP. HCM' WHERE CustomerId = 14 AND BINARY Address = BINARY '47 Đường số 16, Phường Bình Tân, TP. Hồ Chí Minh';");

            migrationBuilder.Sql("UPDATE Customers SET Address = 'Phường Minh Phụng, TP. HCM' WHERE CustomerId = 15 AND BINARY Address = BINARY '187 Lý Nam Đế, Phường Minh Phụng, TP. Hồ Chí Minh';");
        }
    }
}
