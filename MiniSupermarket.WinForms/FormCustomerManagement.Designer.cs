namespace MiniSupermarket.WinForms
{
    partial class FormCustomerManagement
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvCustomers = new DataGridView();
            txtCustomerId = new TextBox();
            txtPhoneNumber = new TextBox();
            txtCustomerName = new TextBox();
            txtAddress = new TextBox();
            txtKeyword = new TextBox();
            cboMembershipRank = new ComboBox();
            txtRewardPoints = new TextBox();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnSearch = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            SuspendLayout();
            // 
            // dgvCustomers
            // 
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomers.Location = new Point(12, 230);
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.Size = new Size(664, 162);
            dgvCustomers.TabIndex = 0;
            dgvCustomers.CellContentClick += dgvCustomers_CellContentClick;
            // 
            // txtCustomerId
            // 
            txtCustomerId.Location = new Point(26, 35);
            txtCustomerId.Name = "txtCustomerId";
            txtCustomerId.Size = new Size(136, 23);
            txtCustomerId.TabIndex = 1;
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.Location = new Point(26, 88);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(136, 23);
            txtPhoneNumber.TabIndex = 2;
            // 
            // txtCustomerName
            // 
            txtCustomerName.Location = new Point(246, 35);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(135, 23);
            txtCustomerName.TabIndex = 3;
            txtCustomerName.TextChanged += txtCustomerName_TextChanged;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(246, 88);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(135, 23);
            txtAddress.TabIndex = 4;
            // 
            // txtKeyword
            // 
            txtKeyword.Location = new Point(424, 12);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Size = new Size(153, 23);
            txtKeyword.TabIndex = 5;
            // 
            // cboMembershipRank
            // 
            cboMembershipRank.FormattingEnabled = true;
            cboMembershipRank.Location = new Point(246, 138);
            cboMembershipRank.Name = "cboMembershipRank";
            cboMembershipRank.Size = new Size(156, 23);
            cboMembershipRank.TabIndex = 6;
            cboMembershipRank.SelectedIndexChanged += cboMembershipRank_SelectedIndexChanged;
            // 
            // txtRewardPoints
            // 
            txtRewardPoints.Location = new Point(26, 138);
            txtRewardPoints.Name = "txtRewardPoints";
            txtRewardPoints.Size = new Size(136, 23);
            txtRewardPoints.TabIndex = 7;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(600, 41);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(75, 23);
            btnLoad.TabIndex = 8;
            btnLoad.Text = "Tải Lại";
            btnLoad.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(77, 189);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(103, 23);
            btnAdd.TabIndex = 9;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(198, 189);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 23);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "Cập Nhật";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(298, 189);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(113, 23);
            btnDelete.TabIndex = 11;
            btnDelete.Text = "Xoá";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(600, 12);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 23);
            btnSearch.TabIndex = 12;
            btnSearch.Text = "Tìm Kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // FormCustomerManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(687, 397);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(btnLoad);
            Controls.Add(txtRewardPoints);
            Controls.Add(cboMembershipRank);
            Controls.Add(txtKeyword);
            Controls.Add(txtAddress);
            Controls.Add(txtCustomerName);
            Controls.Add(txtPhoneNumber);
            Controls.Add(txtCustomerId);
            Controls.Add(dgvCustomers);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormCustomerManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản Lý Khách Hàng";
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvCustomers;
        private TextBox txtCustomerId;
        private TextBox txtPhoneNumber;
        private TextBox txtCustomerName;
        private TextBox txtAddress;
        private TextBox txtKeyword;
        private ComboBox cboMembershipRank;
        private TextBox txtRewardPoints;
        private Button btnLoad;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnSearch;
    }
}