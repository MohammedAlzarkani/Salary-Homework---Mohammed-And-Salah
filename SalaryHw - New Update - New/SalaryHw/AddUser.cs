using System;
using System.Drawing;
using System.Windows.Forms;

namespace SalaryHw
{
    public partial class AddUser : Form
    {
        public AddUser()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string u = txtNewUser.Text.Trim();
            string p = txtNewPass.Text.Trim();
            string s = txtSalary.Text.Trim();

            if (u == "" || p == "" || s == "")
            {
                MessageBox.Show("يرجى إدخال جميع الحقول!", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!decimal.TryParse(s, out decimal salary))
            {
                MessageBox.Show("الراتب يجب أن يكون رقم!", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            if (UsersData.Users.Any(user => user.Username == u))
            {
                MessageBox.Show("اسم المستخدم موجود مسبقاً!", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            UsersData.Users.Add((u, p, salary, picUser.Image));

            MessageBox.Show("تمت الإضافة بنجاح!");
            this.Close();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void picUser_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.png;*.jpeg";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
               
                picUser.Image = Image.FromFile(ofd.FileName);
            }
        }
    }
}