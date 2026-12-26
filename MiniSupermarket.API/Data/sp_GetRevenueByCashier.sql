-- Stored Procedure báo cáo doanh thu theo thu ngân (MySQL)
-- Database: NhatHuy_SweetLand_POS

DROP PROCEDURE IF EXISTS sp_GetRevenueByCashier;

DELIMITER $$
CREATE PROCEDURE sp_GetRevenueByCashier()
BEGIN
    SELECT
        CashierUsername,
        COUNT(OrderId) AS TotalOrders,
        SUM(FinalAmount) AS TotalRevenue,
        SUM(RewardPoints) AS TotalPointsAwarded
    FROM Orders
    GROUP BY CashierUsername
    ORDER BY TotalRevenue DESC;
END$$
DELIMITER ;

