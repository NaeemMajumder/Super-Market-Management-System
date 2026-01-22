using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperMarket
{
    public partial class adminSales : Form
    {
        public adminSales()
        {
            InitializeComponent();
            LoadTodaySales();
            LoadAllSales();
            LoadDashboardCounts();
        }

        private void back_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AdminDashboard admin = new AdminDashboard();
            admin.Show();
            this.Hide();
        }

        private void LoadTodaySales()
        {
            string connection = @"Data Source=.\sqlexpress;Initial Catalog=SuperMarketDB;Integrated Security=True;Encrypt=False";

            string query = @"
SELECT 
    SaleID,
    SaleDate,
    ISNULL(TotalAmount, 0)      AS TotalAmount,
    ISNULL(TaxAmount, 0)        AS TaxAmount,
    ISNULL(DiscountAmount, 0)   AS DiscountAmount,
    ISNULL(ActualAmount, 0)     AS ActualAmount
FROM Sales
WHERE CAST(SaleDate AS DATE) = CAST(GETDATE() AS DATE)";


            using (SqlConnection conn = new SqlConnection(connection))
            using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                todaySaleGrid.DataSource = dt;
            }
        }

        private void LoadAllSales()
        {
            string connection = @"Data Source=.\sqlexpress;Initial Catalog=SuperMarketDB;Integrated Security=True;Encrypt=False";

            string query = @"
SELECT 
    SaleID,
    SaleDate,
    ISNULL(TotalAmount, 0) AS TotalAmount,
    ISNULL(TaxAmount, 0) AS TaxAmount,
    ISNULL(DiscountAmount, 0) AS DiscountAmount,
    ISNULL(ActualAmount, 0) AS ActualAmount
FROM Sales";


            using (SqlConnection conn = new SqlConnection(connection))
            using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                totalSaleGrid.DataSource = dt;
            }
        }

        private void LoadDashboardCounts()
        {
            string connection = @"Data Source=.\sqlexpress;Initial Catalog=SuperMarketDB;Integrated Security=True;Encrypt=False";

            using (SqlConnection conn = new SqlConnection(connection))
            {
                conn.Open();

                // 🔹 Total Customers
                string customerQuery = "SELECT COUNT(*) FROM Customers";
                allCustomers.Text = new SqlCommand(customerQuery, conn).ExecuteScalar().ToString();

                // 🔹 Total Sales Amount
                string totalSalesQuery = "SELECT ISNULL(SUM(TotalAmount), 0) FROM Sales";
                totalSales.Text = Convert.ToDecimal(
                    new SqlCommand(totalSalesQuery, conn).ExecuteScalar()
                ).ToString("0.00");

                // 🔹 Total Orders Count
                string totalOrderQuery = "SELECT COUNT(*) FROM Sales";
                totalOrder.Text = new SqlCommand(totalOrderQuery, conn).ExecuteScalar().ToString();
            }
        }



        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void totalSaleGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void limitedStockProductGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void todaySaleGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void allCustomers_Click(object sender, EventArgs e)
        {

        }

        private void totalSales_Click(object sender, EventArgs e)
        {

        }

        private void totalOrder_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
