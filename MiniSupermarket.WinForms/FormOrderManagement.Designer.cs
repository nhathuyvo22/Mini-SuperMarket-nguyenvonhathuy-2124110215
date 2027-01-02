namespace MiniSupermarket.WinForms
{
    partial class FormOrderManagement
    {
        private System.ComponentModel.IContainer components = null!;

        private Panel panelTopSearch = null!;
        private Label lblSearch = null!;
        private TextBox txtKeyword = null!;
        private Button btnSearch = null!;
        private Button btnLoad = null!;
        private Label lblSummary = null!;
        private DataGridView dgvOrders = null!;
        private Panel panelDetails = null!;
        private Label lblDetailTitle = null!;
        private DataGridView dgvOrderDetails = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelTopSearch = new Panel();
            lblSearch = new Label();
            txtKeyword = new TextBox();
            btnSearch = new Button();
            btnLoad = new Button();
            lblSummary = new Label();
            dgvOrders = new DataGridView();
            panelDetails = new Panel();
            lblDetailTitle = new Label();
            dgvOrderDetails = new DataGridView();

            panelTopSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            panelDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).BeginInit();
            SuspendLayout();

            // panelTopSearch
            panelTopSearch.BackColor = SweetLandTheme.IvoryWhite;
            panelTopSearch.Dock = DockStyle.Top;
            panelTopSearch.Height = 56;
            panelTopSearch.Controls.Add(lblSummary);
            panelTopSearch.Controls.Add(btnLoad);
            panelTopSearch.Controls.Add(btnSearch);
            panelTopSearch.Controls.Add(txtKeyword);
            panelTopSearch.Controls.Add(lblSearch);

            lblSearch.AutoSize = true;
            lblSearch.ForeColor = SweetLandTheme.CacaoDark;
            lblSearch.Location = new Point(16, 19);
            lblSearch.Text = "Tìm đơn hàng:";

            txtKeyword.Location = new Point(116, 16);
            txtKeyword.PlaceholderText = "Mã đơn, thu ngân, tên hoặc SĐT khách hàng...";
            txtKeyword.Size = new Size(300, 23);
            txtKeyword.KeyDown += txtKeyword_KeyDown;

            btnSearch.BackColor = SweetLandTheme.CacaoDark;
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSearch.ForeColor = SweetLandTheme.IvoryWhite;
            btnSearch.Location = new Point(428, 13);
            btnSearch.Size = new Size(105, 30);
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;

            btnLoad.BackColor = SweetLandTheme.IvoryWhite;
            btnLoad.Cursor = Cursors.Hand;
            btnLoad.FlatAppearance.BorderColor = SweetLandTheme.StrawberryPastel;
            btnLoad.FlatAppearance.BorderSize = 1;
            btnLoad.FlatStyle = FlatStyle.Flat;
            btnLoad.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLoad.ForeColor = SweetLandTheme.CacaoDark;
            btnLoad.Location = new Point(544, 13);
            btnLoad.Size = new Size(95, 30);
            btnLoad.Text = "Tải lại";
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += btnLoad_Click;

            lblSummary.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSummary.AutoSize = false;
            lblSummary.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSummary.ForeColor = SweetLandTheme.CacaoDark;
            lblSummary.Location = new Point(660, 14);
            lblSummary.Size = new Size(358, 28);
            lblSummary.Text = "Tổng: 0 đơn hàng";
            lblSummary.TextAlign = ContentAlignment.MiddleRight;

            // dgvOrders (Top main table)
            dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrders.Dock = DockStyle.Fill;
            dgvOrders.CellClick += dgvOrders_CellClick;

            // panelDetails (Bottom detail section)
            panelDetails.BackColor = SweetLandTheme.IvoryWhite;
            panelDetails.Dock = DockStyle.Bottom;
            panelDetails.Height = 230;
            panelDetails.Padding = new Padding(12, 6, 12, 12);
            panelDetails.Controls.Add(dgvOrderDetails);
            panelDetails.Controls.Add(lblDetailTitle);

            lblDetailTitle.BackColor = SweetLandTheme.BlushLight;
            lblDetailTitle.Dock = DockStyle.Top;
            lblDetailTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblDetailTitle.ForeColor = SweetLandTheme.CacaoDark;
            lblDetailTitle.Height = 32;
            lblDetailTitle.Padding = new Padding(10, 0, 0, 0);
            lblDetailTitle.Text = "CHI TIẾT HÓA ĐƠN (Chọn 1 đơn hàng ở bảng trên để xem chi tiết)";
            lblDetailTitle.TextAlign = ContentAlignment.MiddleLeft;

            dgvOrderDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrderDetails.Dock = DockStyle.Fill;

            // FormOrderManagement
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SweetLandTheme.MilkCream;
            ClientSize = new Size(1034, 621);
            Controls.Add(dgvOrders);
            Controls.Add(panelDetails);
            Controls.Add(panelTopSearch);
            Name = "FormOrderManagement";
            Text = "Xem Đơn hàng";
            Load += FormOrderManagement_Load;

            panelTopSearch.ResumeLayout(false);
            panelTopSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            panelDetails.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).EndInit();
            ResumeLayout(false);
        }
    }
}
