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
    public partial class seles : Form
    {
        private int currentSaleID; // store SaleID
        public seles(int saleID)
        {
            InitializeComponent();
            currentSaleID = saleID;
            LoadSaleItems(); // load items immediately
        }

        //public seles()
        //{
        //    InitializeComponent();
        //    LoadSaleItems();
        //}

        private void LoadSaleItems()
        {

            Console.WriteLine(currentSaleID);
            try
            {
                string connection = @"Data Source=.\sqlexpress;Initial Catalog=SuperMarketDB;Integrated Security=True;Encrypt=False";

                using (SqlConnection conn = new SqlConnection(connection))
                {
                    conn.Open();

                    // 🔹 Query to get all sale items for this SaleID
                    string query = @"SELECT si.SaleItemID, si.ProductID, p.ProductName, si.Quantity, si.Price
                                 FROM SaleItems si
                                 INNER JOIN Products p ON si.ProductID = p.ProductID
                                 WHERE si.SaleID = @saleId";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@saleId", currentSaleID);

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            // Assuming you have a DataGridView named dataGridView1
                            //dataGridView1.DataSource = dt;
                        }
                    }
                
                }

                // 🔹 Show it in the textbox
                showSalesID.Text = currentSaleID.ToString();

                // 🔹 After loading items → calculate actual amount
                CalculateActualAmount();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading sale items: " + ex.Message,
                    "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void CalculateActualAmount()
        {

            try
            {
                string connection = @"Data Source=.\sqlexpress;Initial Catalog=SuperMarketDB;Integrated Security=True;Encrypt=False";

                using (SqlConnection conn = new SqlConnection(connection))
                {
                    conn.Open();

                    string query = @"SELECT ISNULL(SUM(Price), 0)
                             FROM SaleItems
                             WHERE SaleID = @saleId";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@saleId", currentSaleID);

                        decimal actualAmountValue = Convert.ToDecimal(cmd.ExecuteScalar());


                        // 🔹 Calculations
                        decimal taxAmountValue = actualAmountValue * 0.10m;      // 10% tax
                        decimal discountAmountValue = actualAmountValue * 0.05m; // 5% discount
                        decimal totalAmountValue =
                            actualAmountValue + taxAmountValue - discountAmountValue;

                        // 🔹 Show in UI
                        actualAmount.Text = actualAmountValue.ToString("0.00");
                        taxAmount.Text = taxAmountValue.ToString("0.00");
                        discountPrice.Text = discountAmountValue.ToString("0.00");
                        totalPrice.Text = totalAmountValue.ToString("0.00");


                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error calculating actual amount: " + ex.Message,
                    "System Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private void casherId_TextChanged(object sender, EventArgs e)
        {

        }

        private void actualAmount_TextChanged(object sender, EventArgs e)
        {

        }

        private void taxAmount_TextChanged(object sender, EventArgs e)
        {

        }

        private void discountPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void totalPrice_TextChanged(object sender, EventArgs e)
        {

        }
        private void checkout_Click(object sender, EventArgs e)
        {

            if (currentSaleID <= 0)
            {
                MessageBox.Show(
                    "Invalid Sale ID.",
                    "Checkout Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            // 🔹 Cashier ID validation
            if (!int.TryParse(casherId.Text.Trim(), out int cashierID))
            {
                MessageBox.Show(
                    "Please enter a valid Cashier ID.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                casherId.Focus();
                return;
            }

            string custName = customerName.Text.Trim();

            if (string.IsNullOrEmpty(custName))
            {
                MessageBox.Show(
                    "Please enter customer name.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                customerName.Focus();
                return;
            }

            string phone = phoneNumber.Text.Trim();

            if (string.IsNullOrEmpty(phone))
            {
                MessageBox.Show(
                    "Please enter phone number.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                phoneNumber.Focus();
                return;
            }

            // Optional: allow digits only
            if (!phone.All(char.IsDigit))
            {
                MessageBox.Show(
                    "Phone number must contain digits only.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                phoneNumber.Focus();
                return;
            }


            // 🔹 Amount validations
            if (!decimal.TryParse(actualAmount.Text, out decimal actual))
            {
                MessageBox.Show("Invalid actual amount.", "Validation Error");
                return;
            }

            if (!decimal.TryParse(taxAmount.Text, out decimal tax))
            {
                MessageBox.Show("Invalid tax amount.", "Validation Error");
                return;
            }

            if (!decimal.TryParse(discountPrice.Text, out decimal discount))
            {
                MessageBox.Show("Invalid discount amount.", "Validation Error");
                return;
            }

            if (!decimal.TryParse(totalPrice.Text, out decimal total))
            {
                MessageBox.Show("Invalid total amount.", "Validation Error");
                return;
            }

            try
            {
                string connection = @"Data Source=.\sqlexpress;Initial Catalog=SuperMarketDB;Integrated Security=True;Encrypt=False";

                using (SqlConnection conn = new SqlConnection(connection))
                {
                    conn.Open();

                    // 🔹 Validate cashier exists
                    string cashierCheck = "SELECT COUNT(*) FROM Users WHERE UserID = @uid";

                    using (SqlCommand checkCmd = new SqlCommand(cashierCheck, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@uid", cashierID);

                        if ((int)checkCmd.ExecuteScalar() == 0)
                        {
                            MessageBox.Show(
                                "Cashier ID does not exist.",
                                "Validation Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error
                            );
                            casherId.Focus();
                            return;
                        }
                    }

                    // 🔹 Update Sales table
                    string updateQuery = @"
                UPDATE Sales
                SET 
                    CashierID = @cashier,
                    ActualAmount = @actual,
                    TaxAmount = @tax,
                    DiscountAmount = @discount,
                    TotalAmount = @total
                WHERE SaleID = @saleId";

                    using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@cashier", cashierID);
                        cmd.Parameters.AddWithValue("@actual", actual);
                        cmd.Parameters.AddWithValue("@tax", tax);
                        cmd.Parameters.AddWithValue("@discount", discount);
                        cmd.Parameters.AddWithValue("@total", total);
                        cmd.Parameters.AddWithValue("@saleId", currentSaleID);

                        cmd.ExecuteNonQuery();
                    }


                    // 🔹 Insert Customer with SaleID
                    string insertCustomer = @"
            INSERT INTO Customers (CustomerName, PhoneNumber, SaleID)
            VALUES (@name, @phone, @saleId)";

                    using (SqlCommand custCmd = new SqlCommand(insertCustomer, conn))
                    {
                        custCmd.Parameters.AddWithValue("@name", custName);
                        custCmd.Parameters.AddWithValue("@phone", phone);
                        custCmd.Parameters.AddWithValue("@saleId", currentSaleID);

                        custCmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Checkout completed successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );


                // 🔹 Optional: Disable checkout button
                checkout.Enabled = false;

                // Open receipt and pass the currentSaleID
                receipt r = new receipt(currentSaleID, cashierID);
                r.Show();
                this.Hide();

            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error during checkout: " + ex.Message,
                    "System Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void customerName_TextChanged(object sender, EventArgs e)
        {

        }

        private void phoneNumber_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
