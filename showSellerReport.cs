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
    public partial class showSellerReport : Form
    {
        private int sellerId;
        public showSellerReport(int id)
        {
            sellerId = id;
            InitializeComponent();
            LoadSellerReport(sellerId);
        }

        private void LoadSellerReport(int sellerId)
        {
            try
            {
                int cashierId = sellerId; // 🔴 replace with your actual cashier id variable

                string connection = @"Data Source=.\sqlexpress;Initial Catalog=SuperMarketDB;Integrated Security=True;Encrypt=False";

                using (SqlConnection conn = new SqlConnection(connection))
                {
                    conn.Open();

                    /* ===============================
                       1️⃣ TODAY SALE COUNT
                       =============================== */
                    string todayCountQuery = @"
                SELECT COUNT(*) 
                FROM Sales 
                WHERE CashierID = @cashierId
                AND CAST(SaleDate AS DATE) = CAST(GETDATE() AS DATE)";

                    using (SqlCommand cmd = new SqlCommand(todayCountQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@cashierId", cashierId);
                        todaySell.Text = cmd.ExecuteScalar().ToString();
                    }

                    /* ===============================
                       2️⃣ TODAY TOTAL SALE AMOUNT
                       =============================== */
                    string todayAmountQuery = @"
                SELECT ISNULL(SUM(TotalAmount), 0)
                FROM Sales 
                WHERE CashierID = @cashierId
                AND CAST(SaleDate AS DATE) = CAST(GETDATE() AS DATE)";

                    using (SqlCommand cmd = new SqlCommand(todayAmountQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@cashierId", cashierId);
                        todaySellTaka.Text = Convert.ToDecimal(cmd.ExecuteScalar()).ToString("0.00");
                    }

                    /* ===============================
                       3️⃣ LAST 1 MONTH SALE COUNT & AMOUNT
                       =============================== */
                    string monthQuery = @"
                SELECT 
                    COUNT(*) AS SaleCount,
                    ISNULL(SUM(TotalAmount),0) AS TotalAmount
                FROM Sales
                WHERE CashierID = @cashierId
                AND SaleDate >= DATEADD(MONTH, -1, GETDATE())";

                    using (SqlCommand cmd = new SqlCommand(monthQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@cashierId", cashierId);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                monthlySell.Text =
                                    Convert.ToDecimal(reader["TotalAmount"]).ToString("0.00");
                            }
                        }
                    }

                    /* ===============================
                       4️⃣ TODAY SALES LIST (DATAGRIDVIEW)
                       =============================== */
                    string gridQuery = @"
                SELECT SaleID, TotalAmount, SaleDate
                FROM Sales
                WHERE CashierID = @cashierId
                AND CAST(SaleDate AS DATE) = CAST(GETDATE() AS DATE)
                ORDER BY SaleDate DESC";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(gridQuery, conn))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@cashierId", cashierId);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dailySale.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading seller report: " + ex.Message,
                    "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void todaySell_Click(object sender, EventArgs e)
        {

        }

        private void dailySale_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void todaySellTaka_Click(object sender, EventArgs e)
        {

        }

        private void monthlySell_Click(object sender, EventArgs e)
        {

        }

        private void Back_Click(object sender, EventArgs e)
        {
            sellerDashboard sellerDashboardForm = new sellerDashboard(sellerId);
            sellerDashboardForm.Show();
            this.Hide();
        }
    }
}
