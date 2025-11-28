using System;
using System.Windows.Forms;

namespace SalaryHw
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void LoadUsers()
        {
            
            foreach (var user in UsersData.Users)
            {
                comboBoxUser.Items.Add(user.Username);
            }
        }

        private void comboBoxUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtPassword.Visible = true;
            btnConfirm.Visible = true;
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            string selectedUser = comboBoxUser.Text;
            string enteredPass = txtPassword.Text;

            bool found = false;
            decimal baseSalary = 0;
            Image userImage = null;

            foreach (var user in UsersData.Users)
            {
                if (user.Username == selectedUser && user.Password == enteredPass)
                {
                    found = true;
                    baseSalary = user.BaseSalary;
                    userImage = user.UserImage;
                    break;
                }
            }

            if (found)
            {

                Form2 f2 = new Form2(selectedUser, baseSalary, userImage);
                f2.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("اسم المستخدم او كلمة المرور خطأ", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            AddUser add = new AddUser();
            add.Show();


            add.FormClosed += (s, args) => LoadUsers();
        }

        public Form1(string name, decimal value)
        {
            InitializeComponent();
            
        }
    }
}