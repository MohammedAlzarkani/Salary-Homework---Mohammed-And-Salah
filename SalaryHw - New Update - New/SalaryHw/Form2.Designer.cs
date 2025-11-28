namespace SalaryHw
{
    partial class Form2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            lblTitle = new Label();
            lblName = new Label();
            lblNameValue = new Label();
            lblBaseSalary = new Label();
            lblBaseSalaryValue = new Label();
            lblTransport = new Label();
            lblBonus = new Label();
            txtTransport = new TextBox();
            txtBonus = new TextBox();
            grpEducation = new GroupBox();
            chkPhD = new CheckBox();
            chkMaster = new CheckBox();
            chkBachelor = new CheckBox();
            lblEdu = new Label();
            lblEduValue = new Label();
            lblResult = new Label();
            lblResultValue = new Label();
            btnCalculate = new Button();
            btnReset = new Button();
            btnBack = new Button();
            pictureBox1 = new PictureBox();
            grpEducation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            lblTitle.ForeColor = SystemColors.ActiveCaptionText;
            lblTitle.Location = new Point(100, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(350, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Salary Slip";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblName
            // 
            lblName.Location = new Point(26, 111);
            lblName.Name = "lblName";
            lblName.Size = new Size(100, 23);
            lblName.TabIndex = 1;
            lblName.Text = "Employee:";
            // 
            // lblNameValue
            // 
            lblNameValue.Location = new Point(146, 111);
            lblNameValue.Name = "lblNameValue";
            lblNameValue.Size = new Size(100, 23);
            lblNameValue.TabIndex = 2;
            lblNameValue.Text = "---";
            lblNameValue.Click += lblNameValue_Click;
            // 
            // lblBaseSalary
            // 
            lblBaseSalary.Location = new Point(26, 146);
            lblBaseSalary.Name = "lblBaseSalary";
            lblBaseSalary.Size = new Size(100, 23);
            lblBaseSalary.TabIndex = 3;
            lblBaseSalary.Text = "Base Salary:";
            lblBaseSalary.Click += lblBaseSalary_Click;
            // 
            // lblBaseSalaryValue
            // 
            lblBaseSalaryValue.Location = new Point(146, 146);
            lblBaseSalaryValue.Name = "lblBaseSalaryValue";
            lblBaseSalaryValue.Size = new Size(100, 23);
            lblBaseSalaryValue.TabIndex = 4;
            lblBaseSalaryValue.Text = "0";
            lblBaseSalaryValue.Click += lblBaseSalaryValue_Click;
            // 
            // lblTransport
            // 
            lblTransport.Location = new Point(26, 206);
            lblTransport.Name = "lblTransport";
            lblTransport.Size = new Size(100, 23);
            lblTransport.TabIndex = 5;
            lblTransport.Text = "Transport:";
            // 
            // lblBonus
            // 
            lblBonus.Location = new Point(26, 246);
            lblBonus.Name = "lblBonus";
            lblBonus.Size = new Size(100, 23);
            lblBonus.TabIndex = 7;
            lblBonus.Text = "Bonuses:";
            // 
            // txtTransport
            // 
            txtTransport.Location = new Point(146, 201);
            txtTransport.Name = "txtTransport";
            txtTransport.Size = new Size(150, 27);
            txtTransport.TabIndex = 6;
            // 
            // txtBonus
            // 
            txtBonus.Location = new Point(146, 241);
            txtBonus.Name = "txtBonus";
            txtBonus.Size = new Size(150, 27);
            txtBonus.TabIndex = 8;
            // 
            // grpEducation
            // 
            grpEducation.Controls.Add(chkPhD);
            grpEducation.Controls.Add(chkMaster);
            grpEducation.Controls.Add(chkBachelor);
            grpEducation.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            grpEducation.Location = new Point(401, 201);
            grpEducation.Name = "grpEducation";
            grpEducation.Size = new Size(167, 143);
            grpEducation.TabIndex = 9;
            grpEducation.TabStop = false;
            grpEducation.Text = "Education Level";
            // 
            // chkPhD
            // 
            chkPhD.Location = new Point(20, 30);
            chkPhD.Name = "chkPhD";
            chkPhD.Size = new Size(104, 24);
            chkPhD.TabIndex = 0;
            chkPhD.Text = "PhD (100%)";
            chkPhD.CheckedChanged += chkPhD_CheckedChanged;
            // 
            // chkMaster
            // 
            chkMaster.Location = new Point(20, 65);
            chkMaster.Name = "chkMaster";
            chkMaster.Size = new Size(104, 24);
            chkMaster.TabIndex = 1;
            chkMaster.Text = "Master (75%)";
            chkMaster.CheckedChanged += chkMaster_CheckedChanged;
            // 
            // chkBachelor
            // 
            chkBachelor.Location = new Point(20, 100);
            chkBachelor.Name = "chkBachelor";
            chkBachelor.Size = new Size(104, 24);
            chkBachelor.TabIndex = 2;
            chkBachelor.Text = "Bachelor (45%)";
            chkBachelor.CheckedChanged += chkBachelor_CheckedChanged;
            // 
            // lblEdu
            // 
            lblEdu.Location = new Point(396, 347);
            lblEdu.Name = "lblEdu";
            lblEdu.Size = new Size(100, 23);
            lblEdu.TabIndex = 10;
            lblEdu.Text = "Education %:";
            // 
            // lblEduValue
            // 
            lblEduValue.Location = new Point(502, 347);
            lblEduValue.Name = "lblEduValue";
            lblEduValue.Size = new Size(100, 23);
            lblEduValue.TabIndex = 11;
            lblEduValue.Text = "0";
            // 
            // lblResult
            // 
            lblResult.Location = new Point(26, 287);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(100, 23);
            lblResult.TabIndex = 12;
            lblResult.Text = "Net Salary:";
            // 
            // lblResultValue
            // 
            lblResultValue.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblResultValue.ForeColor = Color.FromArgb(40, 140, 90);
            lblResultValue.Location = new Point(146, 282);
            lblResultValue.Name = "lblResultValue";
            lblResultValue.Size = new Size(100, 23);
            lblResultValue.TabIndex = 13;
            lblResultValue.Text = "0";
            lblResultValue.Click += lblResultValue_Click;
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = Color.FromArgb(35, 90, 170);
            btnCalculate.FlatStyle = FlatStyle.Flat;
            btnCalculate.ForeColor = Color.White;
            btnCalculate.Location = new Point(12, 327);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(120, 38);
            btnCalculate.TabIndex = 14;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.FromArgb(220, 220, 220);
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Location = new Point(138, 327);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(120, 38);
            btnReset.TabIndex = 15;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(200, 70, 70);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(264, 327);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(120, 38);
            btnBack.TabIndex = 16;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(421, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(147, 183);
            pictureBox1.TabIndex = 17;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // Form2
            // 
            BackColor = Color.FromArgb(245, 245, 245);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(580, 397);
            Controls.Add(pictureBox1);
            Controls.Add(lblTitle);
            Controls.Add(lblName);
            Controls.Add(lblNameValue);
            Controls.Add(lblBaseSalary);
            Controls.Add(lblBaseSalaryValue);
            Controls.Add(lblTransport);
            Controls.Add(txtTransport);
            Controls.Add(lblBonus);
            Controls.Add(txtBonus);
            Controls.Add(grpEducation);
            Controls.Add(lblEdu);
            Controls.Add(lblEduValue);
            Controls.Add(lblResult);
            Controls.Add(lblResultValue);
            Controls.Add(btnCalculate);
            Controls.Add(btnReset);
            Controls.Add(btnBack);
            Font = new Font("Segoe UI", 11F);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form2";
            Text = "Salary Slip";
            grpEducation.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle, lblName, lblNameValue, lblBaseSalary, lblBaseSalaryValue;
        private Label lblTransport, lblBonus, lblEdu, lblEduValue, lblResult, lblResultValue;
        private TextBox txtTransport, txtBonus;
        private GroupBox grpEducation;
        private CheckBox chkPhD, chkMaster, chkBachelor;
        private Button btnCalculate, btnReset, btnBack;
        private PictureBox pictureBox1;
    }
}
