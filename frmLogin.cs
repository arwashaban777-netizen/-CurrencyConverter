using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "Admin" && txtPassword.Text == "123")
            {
                MessageBox.Show("تم تسجيل الدخول بنجاح");

                frmMain main = new frmMain();
                main.Owner = this;
                main.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة", "تنبيه", 
                 MessageBoxButtons.OK, 
                  MessageBoxIcon.Warning);
                txtPassword.Clear();
                txtPassword.Focus();

            }
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
