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
    public partial class sellerDashboard : Form
    {
        private int sellerId; // store SaleID
        public sellerDashboard(int userId)
        {
            sellerId = userId;
            InitializeComponent();
        }

        private void sallReport_Click(object sender, EventArgs e)
        {
            showSellerReport showSellerReportForm = new showSellerReport(sellerId);
            showSellerReportForm.Show();
            this.Hide();
        }

        private void pos_Click(object sender, EventArgs e)
        {
            selesItems selesItemsForm = new selesItems(sellerId);
            selesItemsForm.Show();
            this.Hide();
        }

        private void logout_Click(object sender, EventArgs e)
        {
            Login LoginForm = new Login();
            LoginForm.Show();
            this.Hide();
        }

        private void changePass_Click(object sender, EventArgs e)
        {
            changePass changePassForm = new changePass(sellerId);
            changePassForm.Show();
            this.Hide();
        }
    }
}
