namespace SalaryHw
{
    partial class AddUser
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddUser));
            lblTitle = new Label();
            lblUser = new Label();
            lblPass = new Label();
            lblSalary = new Label();
            txtNewUser = new TextBox();
            txtNewPass = new TextBox();
            txtSalary = new TextBox();
            btnSave = new Button();
            picUser = new PictureBox();
            openFileDialog1 = new OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)picUser).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(138, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(200, 40);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Add New User";
            lblTitle.Click += lblTitle_Click;
            // 
            // lblUser
            // 
            lblUser.Location = new Point(20, 70);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(100, 23);
            lblUser.TabIndex = 1;
            lblUser.Text = "Username:";
            // 
            // lblPass
            // 
            lblPass.Location = new Point(20, 110);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(100, 23);
            lblPass.TabIndex = 2;
            lblPass.Text = "Password:";
            // 
            // lblSalary
            // 
            lblSalary.Location = new Point(20, 150);
            lblSalary.Name = "lblSalary";
            lblSalary.Size = new Size(100, 23);
            lblSalary.TabIndex = 3;
            lblSalary.Text = "Base Salary:";
            // 
            // txtNewUser
            // 
            txtNewUser.Location = new Point(147, 67);
            txtNewUser.Name = "txtNewUser";
            txtNewUser.Size = new Size(150, 23);
            txtNewUser.TabIndex = 4;
            // 
            // txtNewPass
            // 
            txtNewPass.Location = new Point(147, 107);
            txtNewPass.Name = "txtNewPass";
            txtNewPass.Size = new Size(150, 23);
            txtNewPass.TabIndex = 5;
            // 
            // txtSalary
            // 
            txtSalary.Location = new Point(147, 147);
            txtSalary.Name = "txtSalary";
            txtSalary.Size = new Size(150, 23);
            txtSalary.TabIndex = 6;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(159, 188);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 30);
            btnSave.TabIndex = 7;
            btnSave.Text = "Save";
            btnSave.Click += btnSave_Click;
            // 
            // picUser
            // 
            picUser.Location = new Point(322, 52);
            picUser.Name = "picUser";
            picUser.Size = new Size(100, 150);
            picUser.SizeMode = PictureBoxSizeMode.StretchImage;
            picUser.TabIndex = 8;
            picUser.TabStop = false;
            picUser.Click += picUser_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.tif;*.tiff|All Files|*.*";
            // 
            // AddUser
            // 
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(434, 260);
            Controls.Add(picUser);
            Controls.Add(lblTitle);
            Controls.Add(lblUser);
            Controls.Add(lblPass);
            Controls.Add(lblSalary);
            Controls.Add(txtNewUser);
            Controls.Add(txtNewPass);
            Controls.Add(txtSalary);
            Controls.Add(btnSave);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddUser";
            Text = "Add User";
            ((System.ComponentModel.ISupportInitialize)picUser).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblUser;
        private Label lblPass;
        private Label lblSalary;

        private TextBox txtNewUser;
        private TextBox txtNewPass;
        private TextBox txtSalary;

        private Button btnSave;
        private PictureBox picUser;
        private OpenFileDialog openFileDialog1;
    }
}
