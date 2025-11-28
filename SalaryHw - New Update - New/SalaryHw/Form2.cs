using System;
using System.Drawing;
using System.Windows.Forms;

namespace SalaryHw
{
    public partial class Form2 : Form
    {
        private decimal salbv = 0;   
        private int Edu = 0;         

        public Form2(string empName, decimal baseSalary, Image userImage)
        {
            InitializeComponent();

            lblNameValue.Text = empName;
            lblBaseSalaryValue.Text = baseSalary.ToString();
            salbv = baseSalary;

          
            if (userImage != null)
            {
                pictureBox1.Image = userImage;
                pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        private void chkBachelor_CheckedChanged(object sender, EventArgs e)
        {
            if (chkBachelor.Checked)
            {
                Edu = 45;
                chkPhD.Checked = false;
                chkMaster.Checked = false;

                chkPhD.Enabled = false;
                chkMaster.Enabled = false;

                lblEduValue.Text = "45%";
            }
            else
            {
                Edu = 0;
                chkPhD.Enabled = true;
                chkMaster.Enabled = true;
                lblEduValue.Text = "0";
            }

            lblResultValue.Text = "";
        }

        private void chkPhD_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPhD.Checked)
            {
                chkMaster.Checked = false;
                chkBachelor.Checked = false;

                Edu = 100;

                chkMaster.Enabled = false;
                chkBachelor.Enabled = false;
            }
            else
            {
                Edu = 0;
                chkMaster.Enabled = true;
                chkBachelor.Enabled = true;
            }

            lblEduValue.Text = $"{Edu}%";
            lblResultValue.Text = "";
        }

        private void chkMaster_CheckedChanged(object sender, EventArgs e)
        {
            if (chkMaster.Checked)
            {
                chkPhD.Checked = false;
                chkBachelor.Checked = false;

                Edu = 75;

                chkPhD.Enabled = false;
                chkBachelor.Enabled = false;
            }
            else
            {
                Edu = 0;
                chkPhD.Enabled = true;
                chkBachelor.Enabled = true;
            }

            lblEduValue.Text = $"{Edu}%";
            lblResultValue.Text = "";
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            decimal tr, bo;

            if (decimal.TryParse(txtTransport.Text, out tr) &&
                decimal.TryParse(txtBonus.Text, out bo))
            {
                decimal result = salbv + tr + bo + ((Edu * salbv) / 100);

                lblResultValue.Text = result.ToString();
            }
            else
            {
                MessageBox.Show("يرجى إدخال قيم صحيحة.");
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtTransport.Text = "";
            txtBonus.Text = "";

            lblResultValue.Text = "";
            lblEduValue.Text = "0";

            chkPhD.Checked = false;
            chkMaster.Checked = false;
            chkBachelor.Checked = false;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Form1 f1 = Application.OpenForms["Form1"] as Form1;

            if (f1 != null)
            {
                this.Hide();
                f1.Show();
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void lblResultValue_Click(object sender, EventArgs e)
        {

        }

        private void lblBaseSalaryValue_Click(object sender, EventArgs e)
        {

        }

        private void lblBaseSalary_Click(object sender, EventArgs e)
        {

        }

        private void lblNameValue_Click(object sender, EventArgs e)
        {

        }
    }
}