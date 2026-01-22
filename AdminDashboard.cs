using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperMarket
{
    public partial class AdminDashboard : Form
    {
        public AdminDashboard()
        {
            InitializeComponent();
        }

        private void product_Click(object sender, EventArgs e)
        {
            Products productsForm = new Products();
            productsForm.Show();
            this.Hide();
        }

        private void category_Click(object sender, EventArgs e)
        {
            category categoryForm = new category();
            categoryForm.Show();
            this.Hide();
        }

        private void ragisterUser_Click(object sender, EventArgs e)
        {
            Registration registrationForm = new Registration();
            registrationForm.Show();
            this.Hide();
        }

        private void logout_Click(object sender, EventArgs e)
        {
            Login LoginForm = new Login();
            LoginForm.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            userManage userManageForm = new userManage();
            userManageForm.Show();
            this.Hide();

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void sales_Click(object sender, EventArgs e)
        {
            adminSales adminSalesForm = new adminSales();
            adminSalesForm.Show();
            this.Hide();
        }
    }
}
