using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormCustomerManagement : Form
    {
        private const int PageSize = 5;
        private int _currentPage = 1;
        private int _totalPages;
        private int _totalItems;
        private string _activeKeyword = string.Empty;
        private bool _isLoading;

        public FormCustomerManagement()
        {
            InitializeComponent();
            cboMembershipRank.Items.AddRange(new object[]
            {
                "Chuẩn",
                "Bạc",
                "Vàng",
                "Kim Cương"
            });
            cboMembershipRank.SelectedIndex = 0;
        }

        private async void FormCustomerManagement_Load(object? sender, EventArgs e)
        {
            this.BackColor = SweetLandTheme.MilkCream;
            SweetLandTheme.StyleDataGridView(dgvCustomers);

            bool isAdmin = SessionManager.CurrentRole == "Admin";
            bool isCashier = SessionManager.CurrentRole == "Cashier";

            if (isAdmin)
            {
                btnAdd.Visible = true;
                btnUpdate.Visible = true;
                btnDelete.Visible = true;
                btnAdd.Enabled = true;
                btnUpdate.Enabled = true;
                btnDelete.Enabled = true;
                nudRewardPoints.Enabled = true;
                cboMembershipRank.Enabled = true;
            }
            else if (isCashier)
            {
                btnAdd.Visible = true;
                btnUpdate.Visible = true;
                btnAdd.Enabled = true;
                btnUpdate.Enabled = true;
                btnDelete.Visible = false;
                nudRewardPoints.Enabled = false;
                cboMembershipRank.Enabled = false;
            }
            else
            {
                btnAdd.Visible = false;
                btnUpdate.Visible = false;
                btnDelete.Visible = false;
                nudRewardPoints.Enabled = false;
                cboMembershipRank.Enabled = false;
            }

            this.Text = $"Quản lý Khách hàng - Quyền hiện tại: {SessionManager.CurrentRole}";
            await LoadCustomersAsync();
        }

        private async Task LoadCustomersAsync(int? pageNumber = null, string? keyword = null)
        {
            if (_isLoading) return;

            int requestedPage = pageNumber ?? _currentPage;
            string requestedKeyword = keyword ?? _activeKeyword;

            _isLoading = true;
            UpdatePagingControls();
            try
            {
                var response = await FetchCustomersPageAsync(requestedPage, requestedKeyword);
                int validPage = Math.Max(1, response.TotalPages);
                if (requestedPage > validPage)
                {
                    response = await FetchCustomersPageAsync(validPage, requestedKeyword);
                }

                _currentPage = response.CurrentPage;
                _totalPages = response.TotalPages;
                _totalItems = response.TotalItems;
                _activeKeyword = requestedKeyword;

                dgvCustomers.DataSource = response.Items;
                ConfigureCustomerGridColumns();
                dgvCustomers.ClearSelection();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp khách hàng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoading = false;
                UpdatePagingControls();
            }
        }

        private async Task<PagedResult<CustomerDto>> FetchCustomersPageAsync(int pageNumber, string keyword)
        {
            string url = $"customers/paged?keyword={Uri.EscapeDataString(keyword)}&pageNumber={pageNumber}&pageSize={PageSize}";
            return await ApiClientService.Client.GetFromJsonAsync<PagedResult<CustomerDto>>(url)
                ?? throw new InvalidOperationException("API không trả về dữ liệu phân trang.");
        }

        private void UpdatePagingControls()
        {
            lblPaging.Text = $"Trang {(_totalPages == 0 ? 0 : _currentPage)} / {_totalPages}  |  {_totalItems} KH";
            btnPrev.Enabled = !_isLoading && _currentPage > 1;
            btnNext.Enabled = !_isLoading && _currentPage < _totalPages;
            btnSearch.Enabled = !_isLoading;
            btnLoad.Enabled = !_isLoading;
            dgvCustomers.Enabled = !_isLoading;

            bool isAdmin = SessionManager.CurrentRole == "Admin";
            bool isCashier = SessionManager.CurrentRole == "Cashier";
            btnAdd.Enabled = !_isLoading && (isAdmin || isCashier);
            btnUpdate.Enabled = !_isLoading && (isAdmin || isCashier);
            btnDelete.Enabled = !_isLoading && isAdmin;
        }

        private async void btnPrev_Click(object? sender, EventArgs e)
        {
            if (_currentPage > 1) await LoadCustomersAsync(_currentPage - 1);
        }

        private async void btnNext_Click(object? sender, EventArgs e)
        {
            if (_currentPage < _totalPages) await LoadCustomersAsync(_currentPage + 1);
        }

        private void ConfigureCustomerGridColumns()
        {
            if (dgvCustomers.Columns.Count == 0) return;

            SetColumn("CustomerId", "Mã KH", 10);
            SetColumn("CustomerName", "Họ và tên", 22);
            SetColumn("PhoneNumber", "Số điện thoại", 16);
            SetColumn("Address", "Địa chỉ", 26);
            SetColumn("RewardPoints", "Điểm tích lũy", 13, format: "N0", alignment: DataGridViewContentAlignment.MiddleRight);
            SetColumn("MembershipRank", "Hạng thẻ", 13, alignment: DataGridViewContentAlignment.MiddleCenter);
        }

        private void SetColumn(string name, string header, float fillWeight, string? format = null, DataGridViewContentAlignment? alignment = null)
        {
            var col = dgvCustomers.Columns[name];
            if (col == null) return;

            col.HeaderText = header;
            col.FillWeight = fillWeight;
            if (!string.IsNullOrEmpty(format))
            {
                col.DefaultCellStyle.Format = format;
            }
            if (alignment.HasValue)
            {
                col.DefaultCellStyle.Alignment = alignment.Value;
                col.HeaderCell.Style.Alignment = alignment.Value;
            }
        }

        private void dgvCustomers_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvCustomers.Columns[e.ColumnIndex].Name != "MembershipRank") return;

            string rank = e.Value?.ToString() ?? string.Empty;
            e.CellStyle!.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            e.CellStyle.ForeColor = rank switch
            {
                "Vàng" => SweetLandTheme.WarningAmber,
                "Bạc" => ColorTranslator.FromHtml("#475569"),
                "Kim Cương" => ColorTranslator.FromHtml("#2563EB"),
                _ => SweetLandTheme.CacaoDark
            };
        }

        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            txtKeyword.Clear();
            await LoadCustomersAsync(1, string.Empty);
        }

        private void dgvCustomers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];
            txtCustomerId.Text = row.Cells["CustomerId"].Value?.ToString() ?? string.Empty;
            txtCustomerName.Text = row.Cells["CustomerName"].Value?.ToString() ?? string.Empty;
            txtPhoneNumber.Text = row.Cells["PhoneNumber"].Value?.ToString() ?? string.Empty;
            txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? string.Empty;
            nudRewardPoints.Value = Convert.ToDecimal(row.Cells["RewardPoints"].Value ?? 0);

            string rank = row.Cells["MembershipRank"].Value?.ToString() ?? "Chuẩn";
            cboMembershipRank.SelectedItem = rank;
            if (cboMembershipRank.SelectedIndex == -1)
            {
                cboMembershipRank.SelectedIndex = 0;
            }
        }

        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCustomerName.Text) ||
                    string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên và số điện thoại!", "Cảnh báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var newCustomer = new
                {
                    CustomerName = txtCustomerName.Text.Trim(),
                    PhoneNumber = txtPhoneNumber.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    RewardPoints = (int)nudRewardPoints.Value,
                    MembershipRank = cboMembershipRank.SelectedItem?.ToString() ?? "Chuẩn"
                };

                var response = await ApiClientService.Client.PostAsJsonAsync("customers", newCustomer);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm khách hàng thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Thêm khách hàng thất bại: " + error, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtCustomerId.Text, out int id))
                {
                    MessageBox.Show("Vui lòng chọn khách hàng cần cập nhật!", "Cảnh báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtCustomerName.Text) ||
                    string.IsNullOrWhiteSpace(txtPhoneNumber.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên và số điện thoại!", "Cảnh báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var updatedCustomer = new
                {
                    CustomerId = id,
                    CustomerName = txtCustomerName.Text.Trim(),
                    PhoneNumber = txtPhoneNumber.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    RewardPoints = (int)nudRewardPoints.Value,
                    MembershipRank = cboMembershipRank.SelectedItem?.ToString() ?? "Chuẩn"
                };

                var response = await ApiClientService.Client.PutAsJsonAsync($"customers/{id}", updatedCustomer);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật khách hàng thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Cập nhật thất bại: " + error, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtCustomerId.Text, out int id))
                {
                    MessageBox.Show("Vui lòng chọn khách hàng cần xóa!", "Cảnh báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa khách hàng này không?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.No) return;

                var response = await ApiClientService.Client.DeleteAsync($"customers/{id}");
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Xóa khách hàng thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Xóa thất bại: " + error, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnSearch_Click(object? sender, EventArgs e)
        {
            await LoadCustomersAsync(1, txtKeyword.Text.Trim());
        }

        private void ClearInputs()
        {
            txtCustomerId.Clear();
            txtCustomerName.Clear();
            txtPhoneNumber.Clear();
            txtAddress.Clear();
            nudRewardPoints.Value = 0;
            cboMembershipRank.SelectedIndex = 0;
        }

        public class PagedResult<T>
        {
            public int CurrentPage { get; set; }
            public int PageSize { get; set; }
            public int TotalItems { get; set; }
            public int TotalPages { get; set; }
            public List<T> Items { get; set; } = new();
        }

        public class CustomerDto
        {
            public int CustomerId { get; set; }
            public string CustomerName { get; set; } = string.Empty;
            public string PhoneNumber { get; set; } = string.Empty;
            public string? Address { get; set; }
            public int RewardPoints { get; set; }
            public string MembershipRank { get; set; } = "Chuẩn";
        }
    }
}
