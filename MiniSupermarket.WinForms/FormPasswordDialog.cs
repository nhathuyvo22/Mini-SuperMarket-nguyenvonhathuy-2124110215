using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public sealed class FormPasswordDialog : Form
    {
        private readonly bool _isSelf;
        private readonly int? _userId;
        private readonly TextBox _current = new() { UseSystemPasswordChar = true, Dock = DockStyle.Fill };
        private readonly TextBox _new = new() { UseSystemPasswordChar = true, Dock = DockStyle.Fill, MaxLength = 128 };
        private readonly TextBox _confirm = new() { UseSystemPasswordChar = true, Dock = DockStyle.Fill, MaxLength = 128 };
        private readonly Button _save = new() { Text = "Xác nhận", Width = 110, Height = 34 };
        private readonly Button _cancel = new() { Text = "Hủy", Width = 84, Height = 34, DialogResult = DialogResult.Cancel };
        private bool _busy;

        public FormPasswordDialog(string username, bool isSelf, int? userId = null)
        {
            _isSelf = isSelf;
            _userId = userId;
            Text = isSelf ? "Đổi mật khẩu cá nhân" : "Đặt lại mật khẩu nhân viên";
            Font = new Font("Segoe UI", 10F);
            BackColor = SweetLandTheme.IvoryWhite;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(440, isSelf ? 292 : 250);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20),
                ColumnCount = 2,
                RowCount = isSelf ? 6 : 5
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57));

            int row = 0;
            var title = new Label
            {
                Text = $"Tài khoản: {username}",
                ForeColor = SweetLandTheme.CacaoDark,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            layout.Controls.Add(title, 0, row++);
            layout.SetColumnSpan(title, 2);

            void AddPasswordRow(string label, TextBox input)
            {
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
                layout.Controls.Add(new Label
                {
                    Text = label,
                    ForeColor = SweetLandTheme.CacaoDark,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft
                }, 0, row);
                input.Margin = new Padding(3, 8, 3, 4);
                layout.Controls.Add(input, 1, row++);
            }

            if (isSelf) AddPasswordRow("Mật khẩu hiện tại", _current);
            AddPasswordRow("Mật khẩu mới", _new);
            AddPasswordRow("Xác nhận mật khẩu", _confirm);

            var hint = new Label
            {
                Text = "Mật khẩu mới: tối thiểu 8 ký tự.",
                ForeColor = SweetLandTheme.CacaoDark,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            layout.Controls.Add(hint, 0, row++);
            layout.SetColumnSpan(hint, 2);

            _save.BackColor = SweetLandTheme.SuccessGreen;
            _save.ForeColor = Color.White;
            _save.FlatStyle = FlatStyle.Flat;
            _save.FlatAppearance.BorderSize = 0;
            _cancel.BackColor = SweetLandTheme.BlushLight;
            _cancel.ForeColor = SweetLandTheme.CacaoDark;
            _cancel.FlatStyle = FlatStyle.Flat;
            _cancel.FlatAppearance.BorderColor = SweetLandTheme.SoftBorder;
            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            buttons.Controls.Add(_save);
            buttons.Controls.Add(_cancel);
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.Controls.Add(buttons, 0, row);
            layout.SetColumnSpan(buttons, 2);

            Controls.Add(layout);
            AcceptButton = _save;
            CancelButton = _cancel;
            _save.Click += SaveAsync;
            FormClosing += (_, e) => { if (_busy) e.Cancel = true; };
            Shown += (_, _) => (isSelf ? _current : _new).Focus();
        }

        private async void SaveAsync(object? sender, EventArgs e)
        {
            if (_busy) return;
            if (_isSelf && string.IsNullOrWhiteSpace(_current.Text))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu hiện tại.", "Cảnh báo");
                return;
            }
            if (string.IsNullOrWhiteSpace(_new.Text) || _new.Text.Length < 8 || _new.Text.Length > 128)
            {
                MessageBox.Show("Mật khẩu mới phải có từ 8 đến 128 ký tự.", "Cảnh báo");
                return;
            }
            if (!string.Equals(_new.Text, _confirm.Text, StringComparison.Ordinal))
            {
                MessageBox.Show("Xác nhận mật khẩu mới không khớp.", "Cảnh báo");
                return;
            }

            _busy = true;
            _save.Enabled = false;
            _cancel.Enabled = false;
            try
            {
                using var response = _isSelf
                    ? await ApiClientService.Client.PutAsJsonAsync("auth/change-password",
                        new { CurrentPassword = _current.Text, NewPassword = _new.Text, ConfirmPassword = _confirm.Text })
                    : await ApiClientService.Client.PutAsJsonAsync($"users/{_userId}/reset-password",
                        new { NewPassword = _new.Text, ConfirmPassword = _confirm.Text });

                if (!response.IsSuccessStatusCode)
                {
                    string message = "Không thể cập nhật mật khẩu. Vui lòng kiểm tra lại.";
                    try
                    {
                        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                        if (json.RootElement.TryGetProperty("message", out var value) && value.ValueKind == JsonValueKind.String)
                            message = value.GetString() ?? message;
                    }
                    catch (JsonException) { }
                    MessageBox.Show(message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _current.Clear();
                _new.Clear();
                _confirm.Clear();
                _busy = false;
                MessageBox.Show(_isSelf ? "Đổi mật khẩu thành công. Hãy sử dụng mật khẩu mới cho lần đăng nhập tiếp theo."
                    : "Đã đặt lại mật khẩu cho nhân viên.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception)
            {
                MessageBox.Show("Không thể kết nối máy chủ. Vui lòng thử lại.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _busy = false;
                if (!IsDisposed)
                {
                    _save.Enabled = true;
                    _cancel.Enabled = true;
                }
            }
        }
    }
}
