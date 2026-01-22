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
    public partial class receipt : Form
    {
        private int currentSaleID; // store SaleID in receipt form
        private int sellerId; // store SaleID in receipt form


        public receipt(int saleID, int id)
        {
            InitializeComponent();
            currentSaleID = saleID;
            sellerId = id;

            // 🔹 Load receipt details immediately
            LoadReceiptDetails();
        }

        private void LoadReceiptDetails()
        {
            try
            {
                string connection = @"Data Source=.\sqlexpress;Initial Catalog=SuperMarketDB;Integrated Security=True;Encrypt=False";

                using (SqlConnection conn = new SqlConnection(connection))
                {
                    conn.Open();

                    // Get Sale + Customer info
                    string query = @"
                SELECT s.SaleID, s.ActualAmount, s.TaxAmount, s.DiscountAmount, s.TotalAmount,
                       c.CustomerName, c.PhoneNumber
                FROM Sales s
                INNER JOIN Customers c ON s.SaleID = c.SaleID
                WHERE s.SaleID = @saleId";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@saleId", currentSaleID);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Fill customer info
                                saleId.Text = reader["SaleID"].ToString();
                                name.Text = reader["CustomerName"].ToString();
                                phoneNumber.Text = reader["PhoneNumber"].ToString();

                                // Fill amounts
                                decimal actual = Convert.ToDecimal(reader["ActualAmount"]);
                                decimal tax = Convert.ToDecimal(reader["TaxAmount"]);
                                decimal discount = Convert.ToDecimal(reader["DiscountAmount"]);
                                decimal total = Convert.ToDecimal(reader["TotalAmount"]);

                                actualAmount.Text = actual.ToString("0.00");
                                TaxAmount.Text = tax.ToString("0.00");
                                DiscountAmount.Text = discount.ToString("0.00");
                                TotalAmount.Text = total.ToString("0.00");

                                // Cash received = TotalAmount
                                cash.Text = total.ToString("0.00");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading receipt: " + ex.Message,
                    "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void DiscountAmount_Click(object sender, EventArgs e)
        {

        }

        private void cash_Click(object sender, EventArgs e)
        {

        }

        private void TotalAmount_Click(object sender, EventArgs e)
        {

        }

        private void TaxAmount_Click(object sender, EventArgs e)
        {

        }

        private void actualAmount_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void saleId_Click(object sender, EventArgs e)
        {

        }

        private void name_Click(object sender, EventArgs e)
        {

        }

        private void phoneNumber_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void print_Click(object sender, EventArgs e)
        {

            // 🔹 Show success popup
            MessageBox.Show("Print successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // 🔹 Open Seller Dashboard
            sellerDashboard dashboard = new sellerDashboard(sellerId);
            dashboard.Show();
            this.Hide();
        }
    }
}
