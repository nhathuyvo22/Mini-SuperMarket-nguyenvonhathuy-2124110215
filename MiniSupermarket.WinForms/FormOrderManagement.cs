using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormOrderManagement : Form
    {
        public FormOrderManagement()
        {
            InitializeComponent();
        }

        private async void FormOrderManagement_Load(object? sender, EventArgs e)
        {
            this.BackColor = SweetLandTheme.MilkCream;
            SweetLandTheme.StyleDataGridView(dgvOrders);
            SweetLandTheme.StyleDataGridView(dgvOrderDetails);
            await LoadOrdersAsync();
        }

        private async Task LoadOrdersAsync(string? keyword = null)
        {
            try
            {
                string url = string.IsNullOrWhiteSpace(keyword)
                    ? "orders"
                    : $"orders?keyword={Uri.EscapeDataString(keyword.Trim())}";

                var orders = await ApiClientService.Client.GetFromJsonAsync<List<OrderListItemDto>>(url)
                    ?? new List<OrderListItemDto>();

                dgvOrders.DataSource = orders;
                ConfigureOrderGridColumns();

                decimal totalRevenue = orders.Sum(o => o.FinalAmount);
                lblSummary.Text = $"Tổng: {orders.Count:N0} đơn • Doanh thu: {totalRevenue:N0} đ";

                if (orders.Count > 0)
                {
                    await LoadOrderDetailsAsync(orders[0].OrderId, orders[0].OrderCode);
                }
                else
                {
                    dgvOrderDetails.DataSource = null;
                    lblDetailTitle.Text = "CHI TIẾT HÓA ĐƠN (Không có dữ liệu)";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách đơn hàng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureOrderGridColumns()
        {
            if (dgvOrders.Columns.Count == 0) return;

            SetColumn(dgvOrders, "OrderId", "Mã HĐ", 6, align: DataGridViewContentAlignment.MiddleCenter);
            SetColumn(dgvOrders, "OrderCode", "Mã đơn hàng", 15);
            SetColumn(dgvOrders, "CreatedDate", "Ngày tạo", 13, format: "dd/MM/yyyy HH:mm");
            SetColumn(dgvOrders, "CashierUsername", "Thu ngân", 9);
            SetColumn(dgvOrders, "CustomerName", "Khách hàng", 14);
            SetColumn(dgvOrders, "CustomerPhone", "SĐT", 10);
            SetColumn(dgvOrders, "PaymentMethod", "Thanh toán", 10, align: DataGridViewContentAlignment.MiddleCenter);
            SetColumn(dgvOrders, "TotalItems", "SL", 5, format: "N0", align: DataGridViewContentAlignment.MiddleRight);
            SetColumn(dgvOrders, "DiscountAmount", "Giảm giá", 8, format: "N0", align: DataGridViewContentAlignment.MiddleRight);
            SetColumn(dgvOrders, "FinalAmount", "Tổng tiền", 10, format: "N0", align: DataGridViewContentAlignment.MiddleRight);
            SetColumn(dgvOrders, "RewardPoints", "Điểm", 6, format: "N0", align: DataGridViewContentAlignment.MiddleRight);
        }

        private void ConfigureDetailGridColumns()
        {
            if (dgvOrderDetails.Columns.Count == 0) return;

            SetColumn(dgvOrderDetails, "OrderDetailId", "", 0, visible: false);
            SetColumn(dgvOrderDetails, "Barcode", "Mã vạch", 16);
            SetColumn(dgvOrderDetails, "ProductName", "Tên sản phẩm", 38);
            SetColumn(dgvOrderDetails, "Quantity", "Số lượng", 12, format: "N0", align: DataGridViewContentAlignment.MiddleRight);
            SetColumn(dgvOrderDetails, "UnitPrice", "Đơn giá", 16, format: "N0", align: DataGridViewContentAlignment.MiddleRight);
            SetColumn(dgvOrderDetails, "LineTotal", "Thành tiền", 18, format: "N0", align: DataGridViewContentAlignment.MiddleRight);
        }

        private static void SetColumn(
            DataGridView dgv,
            string name,
            string header,
            float fillWeight,
            string? format = null,
            DataGridViewContentAlignment? align = null,
            bool visible = true)
        {
            var col = dgv.Columns[name];
            if (col == null) return;

            col.Visible = visible;
            if (!visible) return;

            col.HeaderText = header;
            col.FillWeight = fillWeight;
            if (!string.IsNullOrEmpty(format)) col.DefaultCellStyle.Format = format;
            if (align.HasValue)
            {
                col.DefaultCellStyle.Alignment = align.Value;
                col.HeaderCell.Style.Alignment = align.Value;
            }
        }

        private async void dgvOrders_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvOrders.Rows[e.RowIndex];
            if (row.DataBoundItem is OrderListItemDto order)
            {
                await LoadOrderDetailsAsync(order.OrderId, order.OrderCode);
            }
        }

        private async Task LoadOrderDetailsAsync(int orderId, string orderCode)
        {
            try
            {
                var details = await ApiClientService.Client
                    .GetFromJsonAsync<List<OrderDetailItemDto>>($"orders/{orderId}/details")
                    ?? new List<OrderDetailItemDto>();

                dgvOrderDetails.DataSource = details;
                ConfigureDetailGridColumns();
                lblDetailTitle.Text = $"CHI TIẾT HÓA ĐƠN: {orderCode} ({details.Count} dòng sản phẩm)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết hóa đơn: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnSearch_Click(object? sender, EventArgs e)
        {
            await LoadOrdersAsync(txtKeyword.Text);
        }

        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            txtKeyword.Clear();
            await LoadOrdersAsync();
        }

        private async void txtKeyword_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await LoadOrdersAsync(txtKeyword.Text);
            }
        }

        private class OrderListItemDto
        {
            public int OrderId { get; set; }
            public string OrderCode { get; set; } = string.Empty;
            public DateTime CreatedDate { get; set; }
            public string CashierUsername { get; set; } = string.Empty;
            public string CustomerName { get; set; } = string.Empty;
            public string CustomerPhone { get; set; } = string.Empty;
            public string PaymentMethod { get; set; } = string.Empty;
            public int TotalItems { get; set; }
            public decimal DiscountAmount { get; set; }
            public decimal FinalAmount { get; set; }
            public int RewardPoints { get; set; }
        }

        private class OrderDetailItemDto
        {
            public int OrderDetailId { get; set; }
            public string Barcode { get; set; } = string.Empty;
            public string ProductName { get; set; } = string.Empty;
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }
            public decimal LineTotal { get; set; }
        }
    }
}
