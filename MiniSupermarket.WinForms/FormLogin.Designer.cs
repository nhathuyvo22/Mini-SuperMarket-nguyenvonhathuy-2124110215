namespace MiniSupermarket.WinForms
{
    partial class FormLogin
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
            components = new System.ComponentModel.Container();
            contextMenuStrip1 = new ContextMenuStrip(components);
            txtUser = new TextBox();
            txtPass = new TextBox();
            btgLogin = new Button();
            SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // txtUser
            // 
            txtUser.Location = new Point(220, 63);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(245, 23);
            txtUser.TabIndex = 1;
            // 
            // txtPass
            // 
            txtPass.Location = new Point(220, 133);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(245, 23);
            txtPass.TabIndex = 2;
            txtPass.UseSystemPasswordChar = true;
            // 
            // btgLogin
            // 
            btgLogin.Location = new Point(266, 181);
            btgLogin.Name = "btgLogin";
            btgLogin.Size = new Size(163, 38);
            btgLogin.TabIndex = 3;
            btgLogin.Text = "Đăng nhập hệ thống";
            btgLogin.UseVisualStyleBackColor = false;
            btgLogin.Click += btnLogin_Click;
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(686, 284);
            Controls.Add(btgLogin);
            Controls.Add(txtPass);
            Controls.Add(txtUser);
            Name = "FormLogin";
            Text = "FormLogin";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ContextMenuStrip contextMenuStrip1;
        private TextBox txtUser;
        private TextBox txtPass;
        private Button btgLogin;
    }
}