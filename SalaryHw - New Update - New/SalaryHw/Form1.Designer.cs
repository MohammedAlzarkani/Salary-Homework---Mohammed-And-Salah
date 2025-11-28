using System;
using System.Drawing;   // ← هذا أهم شي
using System.Windows.Forms;

namespace SalaryHw

{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            lblTitle = new Label();
            comboBoxUser = new ComboBox();
            txtPassword = new TextBox();
            btnConfirm = new Button();
            btnAddUser = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(35, 90, 170);
            lblTitle.Location = new Point(80, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(340, 40);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Login in";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // comboBoxUser
            // 
            comboBoxUser.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxUser.Font = new Font("Segoe UI", 12F);
            comboBoxUser.Location = new Point(140, 80);
            comboBoxUser.Name = "comboBoxUser";
            comboBoxUser.Size = new Size(220, 29);
            comboBoxUser.TabIndex = 1;
            comboBoxUser.SelectedIndexChanged += comboBoxUser_SelectedIndexChanged;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 12F);
            txtPassword.Location = new Point(140, 130);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.PlaceholderText = "Enter Password";
            txtPassword.Size = new Size(220, 29);
            txtPassword.TabIndex = 2;
            txtPassword.Visible = false;
            // 
            // btnConfirm
            // 
            btnConfirm.BackColor = Color.FromArgb(35, 90, 170);
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.FlatStyle = FlatStyle.Flat;
            btnConfirm.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnConfirm.ForeColor = Color.White;
            btnConfirm.Location = new Point(140, 180);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(220, 36);
            btnConfirm.TabIndex = 3;
            btnConfirm.Text = "Login";
            btnConfirm.UseVisualStyleBackColor = false;
            btnConfirm.Visible = false;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // btnAddUser
            // 
            btnAddUser.BackColor = Color.FromArgb(220, 220, 220);
            btnAddUser.FlatAppearance.BorderSize = 0;
            btnAddUser.FlatStyle = FlatStyle.Flat;
            btnAddUser.Font = new Font("Segoe UI", 11F);
            btnAddUser.Location = new Point(140, 230);
            btnAddUser.Name = "btnAddUser";
            btnAddUser.Size = new Size(220, 34);
            btnAddUser.TabIndex = 4;
            btnAddUser.Text = "Add New User";
            btnAddUser.UseVisualStyleBackColor = false;
            btnAddUser.Click += btnAddUser_Click;
            // 
            // Form1
            // 
            BackColor = Color.FromArgb(245, 245, 245);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(500, 320);
            Controls.Add(lblTitle);
            Controls.Add(comboBoxUser);
            Controls.Add(txtPassword);
            Controls.Add(btnConfirm);
            Controls.Add(btnAddUser);
            Font = new Font("Segoe UI", 11F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private ComboBox comboBoxUser;
        private TextBox txtPassword;
        private Button btnConfirm;
        private Button btnAddUser;
    }
}
