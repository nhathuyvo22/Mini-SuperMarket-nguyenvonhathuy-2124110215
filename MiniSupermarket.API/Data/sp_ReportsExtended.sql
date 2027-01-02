-- Bài tập mở rộng Tiết 3 - Buổi 5 (MySQL)
-- Database: NhatHuy_SweetLand_POS

-- ============================================================
-- Bài tập 3.1: Báo cáo doanh thu theo thu ngân trong khoảng ngày
-- ============================================================
DROP PROCEDURE IF EXISTS sp_GetRevenueByDateRange;

DELIMITER $$
CREATE PROCEDURE sp_GetRevenueByDateRange(
    IN p_FromDate DATETIME,
    IN p_ToDate DATETIME
)
BEGIN
    SELECT
        CashierUsername,
        COUNT(OrderId) AS TotalOrders,
        SUM(FinalAmount) AS TotalRevenue,
        SUM(RewardPoints) AS TotalPointsAwarded
    FROM Orders
    WHERE CreatedDate >= p_FromDate AND CreatedDate <= p_ToDate
    GROUP BY CashierUsername
    ORDER BY TotalRevenue DESC;
END$$
DELIMITER ;

-- ============================================================
-- Bài tập 3.2: Top 5 sản phẩm bán chạy nhất
-- ============================================================
DROP PROCEDURE IF EXISTS sp_GetTop5SellingProducts;

DELIMITER $$
CREATE PROCEDURE sp_GetTop5SellingProducts()
BEGIN
    SELECT
        p.ProductId,
        p.Barcode,
        p.ProductName,
        SUM(od.Quantity) AS TotalQuantitySold,
        SUM(od.LineTotal) AS TotalRevenue
    FROM OrderDetails od
    INNER JOIN Products p ON od.ProductId = p.ProductId
    GROUP BY p.ProductId, p.Barcode, p.ProductName
    ORDER BY TotalQuantitySold DESC, TotalRevenue DESC
    LIMIT 5;
END$$
DELIMITER ;
