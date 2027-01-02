using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormProductManagement : Form
    {
        private static readonly Color WarningCellBack = ColorTranslator.FromHtml("#FEF3C7");

        private const int PageSize = 5;
        private int _currentPage = 1;
        private int _totalPages;
        private int _totalItems;
        private string _activeKeyword = string.Empty;
        private int _activeCategoryId;
        private bool _isLoading;

        public FormProductManagement()
        {
            InitializeComponent();
            cboOrigin.Items.AddRange(new object[]
            {
                "Nhật Bản",
                "Hàn Quốc",
                "Mỹ",
                "Châu Âu",
                "Bỉ",
                "Đan Mạch",
                "Thái Lan",
                "Nhập khẩu"
            });
            cboOrigin.SelectedIndex = 0;
            dtpExpiryDate.Value = DateTime.Today.AddMonths(6);
        }

        private async void FormProductManagement_Load(object? sender, EventArgs e)
        {
            this.BackColor = SweetLandTheme.MilkCream;
            SweetLandTheme.StyleDataGridView(dgvProducts);

            bool canManage =
                SessionManager.CurrentRole == "Admin" ||
                SessionManager.CurrentRole == "Warehouse";

            btnAdd.Visible = canManage;
            btnUpdate.Visible = canManage;
            btnDelete.Visible = canManage;
            btnAdd.Enabled = canManage;
            btnUpdate.Enabled = canManage;
            btnDelete.Enabled = canManage;

            // Nếu là Cashier (hoặc không có quyền quản lý): chế độ chỉ xem để tra cứu giá, tồn kho, xuất xứ, HSD
            txtBarcode.ReadOnly = !canManage;
            txtProductName.ReadOnly = !canManage;
            cboCategory.Enabled = canManage;
            nudCostPrice.Enabled = canManage;
            nudPrice.Enabled = canManage;
            nudStock.Enabled = canManage;
            txtUnit.ReadOnly = !canManage;
            cboOrigin.Enabled = canManage;
            dtpExpiryDate.Enabled = canManage;

            await LoadCategoriesToComboAsync();
            await LoadProductsAsync();
        }

        private async Task LoadCategoriesToComboAsync()
        {
            try
            {
                var categories = await ApiClientService.Client.GetFromJsonAsync<List<CategoryDto>>("categories")
                    ?? new List<CategoryDto>();

                cboCategory.DataSource = new List<CategoryDto>(categories);
                cboCategory.DisplayMember = "CategoryName";
                cboCategory.ValueMember = "CategoryId";

                var filterList = new List<CategoryDto>
                {
                    new CategoryDto { CategoryId = 0, CategoryName = "-- Tất cả danh mục --" }
                };
                filterList.AddRange(categories);
                cboFilterCategory.DataSource = filterList;
                cboFilterCategory.DisplayMember = "CategoryName";
                cboFilterCategory.ValueMember = "CategoryId";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp danh mục: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadProductsAsync(int? pageNumber = null, string? keyword = null, int? categoryId = null)
        {
            if (_isLoading) return;

            int requestedPage = pageNumber ?? _currentPage;
            string requestedKeyword = keyword ?? _activeKeyword;
            int requestedCategoryId = categoryId ?? _activeCategoryId;

            _isLoading = true;
            UpdatePagingControls();
            try
            {
                var response = await FetchProductsPageAsync(requestedPage, requestedKeyword, requestedCategoryId);
                // If a delete or filter leaves the current page outside the range, return to the last available page.
                int validPage = Math.Max(1, response.TotalPages);
                if (requestedPage > validPage)
                {
                    response = await FetchProductsPageAsync(validPage, requestedKeyword, requestedCategoryId);
                }

                _currentPage = response.CurrentPage;
                _totalPages = response.TotalPages;
                _totalItems = response.TotalItems;
                _activeKeyword = requestedKeyword;
                _activeCategoryId = requestedCategoryId;

                dgvProducts.DataSource = response.Items;
                ConfigureProductGridColumns();
                dgvProducts.ClearSelection();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp sản phẩm: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoading = false;
                UpdatePagingControls();
            }
        }

        private async Task<PagedResult<ProductItemDto>> FetchProductsPageAsync(
            int pageNumber, string keyword, int categoryId)
        {
            string url = $"products/paged?keyword={Uri.EscapeDataString(keyword)}&categoryId={categoryId}&pageNumber={pageNumber}&pageSize={PageSize}";
            return await ApiClientService.Client.GetFromJsonAsync<PagedResult<ProductItemDto>>(url)
                ?? throw new InvalidOperationException("API không trả về dữ liệu phân trang.");
        }

        private void UpdatePagingControls()
        {
            lblPaging.Text = $"Trang {(_totalPages == 0 ? 0 : _currentPage)} / {_totalPages}  |  {_totalItems} SP";
            btnPrev.Enabled = !_isLoading && _currentPage > 1;
            btnNext.Enabled = !_isLoading && _currentPage < _totalPages;
            btnSearch.Enabled = !_isLoading;
            btnLoad.Enabled = !_isLoading;
            dgvProducts.Enabled = !_isLoading;

            bool canManage = SessionManager.CurrentRole == "Admin" || SessionManager.CurrentRole == "Warehouse";
            btnAdd.Enabled = !_isLoading && canManage;
            btnUpdate.Enabled = !_isLoading && canManage;
            btnDelete.Enabled = !_isLoading && canManage;
        }

        private async void btnPrev_Click(object? sender, EventArgs e)
        {
            if (_currentPage > 1) await LoadProductsAsync(_currentPage - 1);
        }

        private async void btnNext_Click(object? sender, EventArgs e)
        {
            if (_currentPage < _totalPages) await LoadProductsAsync(_currentPage + 1);
        }

        private void ConfigureProductGridColumns()
        {
            if (dgvProducts.Columns.Count == 0) return;

            SetColumn("CategoryId", "", 0, visible: false);
            SetColumn("ProductId", "Mã", 50);
            SetColumn("Barcode", "Mã vạch", 115);
            SetColumn("ProductName", "Tên sản phẩm", 200);
            SetColumn("CategoryName", "Danh mục", 135);
            SetColumn("CostPrice", "Giá nhập", 95, format: "N0", alignRight: true);
            SetColumn("SellingPrice", "Giá bán", 95, format: "N0", alignRight: true);
            SetColumn("StockQuantity", "Tồn kho", 80, format: "N0", alignRight: true);
            SetColumn("Unit", "ĐVT", 65);
            SetColumn("Origin", "Xuất xứ", 95);
            SetColumn("ExpiryDate", "HSD", 95, format: "dd/MM/yyyy");
        }

        private void SetColumn(string name, string header, int width, string? format = null, bool alignRight = false, bool visible = true)
        {
            var col = dgvProducts.Columns[name];
            if (col == null) return;

            col.Visible = visible;
            if (!visible) return;

            col.HeaderText = header;
            col.Width = width;
            if (!string.IsNullOrEmpty(format))
            {
                col.DefaultCellStyle.Format = format;
            }
            if (alignRight)
            {
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void dgvProducts_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvProducts.Rows.Count) return;
            if (dgvProducts.Rows[e.RowIndex].DataBoundItem is not ProductItemDto item) return;

            string colName = dgvProducts.Columns[e.ColumnIndex].Name;
            if (colName != "StockQuantity" && colName != "ExpiryDate") return;

            if (item.StockQuantity == 0)
            {
                e.CellStyle!.ForeColor = SweetLandTheme.DangerRed;
                e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                return;
            }

            bool isLowStock = item.StockQuantity <= 10;
            bool isNearExpiry = item.ExpiryDate.HasValue &&
                item.ExpiryDate.Value.Date <= DateTime.Today.AddDays(30);

            if (isLowStock || isNearExpiry)
            {
                e.CellStyle!.BackColor = WarningCellBack;
                e.CellStyle.ForeColor = SweetLandTheme.WarningAmber;
                e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            }
        }

        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            txtSearchBarcode.Clear();
            if (cboFilterCategory.Items.Count > 0)
            {
                cboFilterCategory.SelectedIndex = 0;
            }
            await LoadProductsAsync(1, string.Empty, 0);
        }

        private async void btnSearch_Click(object? sender, EventArgs e)
        {
            string keyword = txtSearchBarcode.Text.Trim();
            int categoryId = cboFilterCategory.SelectedValue is int cid ? cid : 0;
            await LoadProductsAsync(1, keyword, categoryId);
        }

        private void dgvProducts_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvProducts.Rows[e.RowIndex];
            txtId.Text = row.Cells["ProductId"].Value?.ToString() ?? string.Empty;
            txtBarcode.Text = row.Cells["Barcode"].Value?.ToString() ?? string.Empty;
            txtProductName.Text = row.Cells["ProductName"].Value?.ToString() ?? string.Empty;
            nudCostPrice.Value = Convert.ToDecimal(row.Cells["CostPrice"].Value ?? 0);
            nudPrice.Value = Convert.ToDecimal(row.Cells["SellingPrice"].Value ?? 0);
            nudStock.Value = Convert.ToInt32(row.Cells["StockQuantity"].Value ?? 0);
            txtUnit.Text = row.Cells["Unit"].Value?.ToString() ?? string.Empty;

            if (row.Cells["CategoryId"].Value != null)
            {
                cboCategory.SelectedValue = Convert.ToInt32(row.Cells["CategoryId"].Value);
            }

            string origin = row.Cells["Origin"].Value?.ToString() ?? "Nhập khẩu";
            cboOrigin.Text = string.IsNullOrWhiteSpace(origin) ? "Nhập khẩu" : origin;

            if (row.Cells["ExpiryDate"].Value is DateTime exp)
            {
                dtpExpiryDate.Value = exp;
            }
            else
            {
                dtpExpiryDate.Value = DateTime.Today.AddMonths(6);
            }
        }

        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBarcode.Text) || string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Vui lòng nhập mã vạch và tên sản phẩm!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newProd = new
            {
                Barcode = txtBarcode.Text.Trim(),
                ProductName = txtProductName.Text.Trim(),
                CategoryId = cboCategory.SelectedValue is int cid ? cid : 1,
                CostPrice = nudCostPrice.Value,
                SellingPrice = nudPrice.Value,
                StockQuantity = (int)nudStock.Value,
                Unit = string.IsNullOrWhiteSpace(txtUnit.Text) ? "Gói" : txtUnit.Text.Trim(),
                Origin = string.IsNullOrWhiteSpace(cboOrigin.Text) ? "Nhập khẩu" : cboOrigin.Text.Trim(),
                ExpiryDate = dtpExpiryDate.Value.Date
            };

            var res = await ApiClientService.Client.PostAsJsonAsync("products", newProd);
            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show("Thêm mới sản phẩm thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadProductsAsync();
                ClearInputs();
            }
            else
            {
                string err = await res.Content.ReadAsStringAsync();
                MessageBox.Show("Thêm sản phẩm thất bại: " + err, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần cập nhật!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var updateProd = new
            {
                ProductId = id,
                Barcode = txtBarcode.Text.Trim(),
                ProductName = txtProductName.Text.Trim(),
                CategoryId = cboCategory.SelectedValue is int cid ? cid : 1,
                CostPrice = nudCostPrice.Value,
                SellingPrice = nudPrice.Value,
                StockQuantity = (int)nudStock.Value,
                Unit = string.IsNullOrWhiteSpace(txtUnit.Text) ? "Gói" : txtUnit.Text.Trim(),
                Origin = string.IsNullOrWhiteSpace(cboOrigin.Text) ? "Nhập khẩu" : cboOrigin.Text.Trim(),
                ExpiryDate = dtpExpiryDate.Value.Date
            };

            var res = await ApiClientService.Client.PutAsJsonAsync($"products/{id}", updateProd);
            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show("Cập nhật sản phẩm thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadProductsAsync();
            }
            else
            {
                string err = await res.Content.ReadAsStringAsync();
                MessageBox.Show("Cập nhật thất bại: " + err, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Xác nhận xóa sản phẩm ID = {id}?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var res = await ApiClientService.Client.DeleteAsync($"products/{id}");
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Đã xóa sản phẩm!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadProductsAsync();
                    ClearInputs();
                }
                else
                {
                    string err = await res.Content.ReadAsStringAsync();
                    MessageBox.Show("Xóa thất bại: " + err, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void ClearInputs()
        {
            txtId.Clear();
            txtBarcode.Clear();
            txtProductName.Clear();
            nudCostPrice.Value = 0;
            nudPrice.Value = 0;
            nudStock.Value = 0;
            txtUnit.Text = "Gói";
            if (cboOrigin.Items.Count > 0) cboOrigin.SelectedIndex = 0;
            dtpExpiryDate.Value = DateTime.Today.AddMonths(6);
        }

        public class PagedResult<T>
        {
            public int CurrentPage { get; set; }
            public int PageSize { get; set; }
            public int TotalItems { get; set; }
            public int TotalPages { get; set; }
            public List<T> Items { get; set; } = new();
        }

        public class ProductItemDto
        {
            public int ProductId { get; set; }
            public string Barcode { get; set; } = string.Empty;
            public string ProductName { get; set; } = string.Empty;
            public int CategoryId { get; set; }
            public string CategoryName { get; set; } = string.Empty;
            public decimal CostPrice { get; set; }
            public decimal SellingPrice { get; set; }
            public int StockQuantity { get; set; }
            public string Unit { get; set; } = string.Empty;
            public string Origin { get; set; } = string.Empty;
            public DateTime? ExpiryDate { get; set; }
        }
    }
}
