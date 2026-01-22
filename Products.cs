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
    public partial class Products : Form
    {
        public Products()
        {
            InitializeComponent();
            update.Visible = false;
            delete.Visible = false;
            LoadProducts(); // load items immediately
        }

        private void LoadProducts()
        {
            try
            {
                string connection = @"Data Source=.\sqlexpress;Initial Catalog=SuperMarketDB;Integrated Security=True;Encrypt=False";

                using (SqlConnection conn = new SqlConnection(connection))
                {
                    conn.Open();

                    // 🔹 Load products
                    string productQuery = "SELECT * FROM Products";
                    DataTable dtProducts = new DataTable();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(productQuery, conn))
                    {
                        adapter.Fill(dtProducts);
                        productTable.DataSource = dtProducts;
                    }

                    // 🔹 Load categories
                    string categoryQuery = "SELECT * FROM Category";
                    DataTable dtCategories = new DataTable();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(categoryQuery, conn))
                    {
                        adapter.Fill(dtCategories);
                        CategoryTable.DataSource = dtCategories;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message,
                    "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void ProductName_TextChanged(object sender, EventArgs e)
        {
            Console.WriteLine("this is product nme api");
        }

        private void stock_TextChanged(object sender, EventArgs e)
        {

        }

        private void sellingPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void buyingPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void CategoryID_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void addProduct_Click(object sender, EventArgs e)
        {
            string productName = ProductName.Text.Trim();
            string categoryIdText = CategoryID.Text.Trim();
            string buyingPriceText = buyingPrice.Text.Trim();
            string sellingPriceText = sellingPrice.Text.Trim();
            string stockText = stock.Text.Trim();
            DateTime expiryDate = dateTimePicker1.Value.Date;

            Console.WriteLine(productName);
            Console.WriteLine(categoryIdText);
            Console.WriteLine(buyingPriceText);
            Console.WriteLine(sellingPriceText);
            Console.WriteLine(stockText);
            Console.WriteLine(expiryDate);

            // 🔹 Validation: Product Name
            if (string.IsNullOrEmpty(productName))
            {
                MessageBox.Show("Please enter product name.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ProductName.Focus();
                return;
            }

            // 🔹 Validation: Category ID
            if (!int.TryParse(categoryIdText, out int categoryId))
            {
                MessageBox.Show("Please enter a valid Category ID.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CategoryID.Focus();
                return;
            }

            // 🔹 Validation: Buying Price
            if (!decimal.TryParse(buyingPriceText, out decimal buyingPriceValue) || buyingPriceValue <= 0)
            {
                MessageBox.Show("Please enter a valid buying price.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                buyingPrice.Focus();  // now this correctly refers to the TextBox
                return;
            }

            // 🔹 Validation: Selling Price
            if (!decimal.TryParse(sellingPriceText, out decimal sellingPriceValue) || sellingPriceValue <= 0)
            {
                MessageBox.Show("Please enter a valid selling price.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                sellingPrice.Focus();
                return;
            }

            // 🔹 Business rule
            if (sellingPriceValue < buyingPriceValue)
            {
                MessageBox.Show("Selling price cannot be lower than buying price.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                sellingPrice.Focus();
                return;
            }

            // 🔹 Validation: Stock
            if (!int.TryParse(stockText, out int stockQty) || stockQty < 0)
            {
                MessageBox.Show("Please enter a valid stock quantity.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                stock.Focus();
                return;
            }

            try
            {
                string connection = @"Data Source=.\sqlexpress;Initial Catalog=SuperMarketDB;Integrated Security=True;Encrypt=False";

                Console.WriteLine("Hello");
                using (SqlConnection conn = new SqlConnection(connection))
                {
                    conn.Open();

                    // 🔹 Check Category exists (FK safety)
                    string catCheckQuery = "SELECT COUNT(*) FROM Category WHERE CategoryID = @catId";
                    using (SqlCommand catCmd = new SqlCommand(catCheckQuery, conn))
                    {
                        catCmd.Parameters.AddWithValue("@catId", categoryIdText);
                        if ((int)catCmd.ExecuteScalar() == 0)
                        {
                            MessageBox.Show("Category ID does not exist.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            CategoryID.Focus();
                            return;
                        }
                    }

                    // 🔹 Check duplicate product name in same category
                    string productCheckQuery =
                        "SELECT COUNT(*) FROM Products WHERE ProductName = @pname AND CategoryID = @catId";

                    using (SqlCommand prodCheckCmd = new SqlCommand(productCheckQuery, conn))
                    {
                        prodCheckCmd.Parameters.AddWithValue("@pname", productName);
                        prodCheckCmd.Parameters.AddWithValue("@catId", categoryIdText);

                        if ((int)prodCheckCmd.ExecuteScalar() > 0)
                        {
                            MessageBox.Show("This product already exists in this category.",
                                "Duplicate Product", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            ProductName.Focus();
                            return;
                        }
                    }

                    // 🔹 Insert product
                    string insertQuery = @"INSERT INTO Products
                (ProductName, CategoryID, BuyingPrice, SellingPrice, StockQuantity, ExpiryDate)
                VALUES
                (@name, @catId, @buy, @sell, @stock, @expiry)";

                    using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@name", productName);
                        insertCmd.Parameters.AddWithValue("@catId", categoryId);
                        insertCmd.Parameters.AddWithValue("@buy", buyingPriceValue);
                        insertCmd.Parameters.AddWithValue("@sell", sellingPriceValue);
                        insertCmd.Parameters.AddWithValue("@stock", stockQty);
                        insertCmd.Parameters.AddWithValue("@expiry", expiryDate);

                        insertCmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Product added successfully!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 🔹 Clear fields
                ProductName.Clear();
                CategoryID.Clear();
                buyingPrice.Clear();
                sellingPrice.Clear();
                stock.Clear();
                dateTimePicker1.Value = DateTime.Now;
                ProductName.Focus();

                // 🔹 Immediately refresh the DataGridView
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message,
                    "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void back_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AdminDashboard admin = new AdminDashboard();
            admin.Show();
            this.Hide();
        }

        private void productTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void CategoryTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        private int selectedProductId = 0;
        private void productTable_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Make sure user didn’t click the header
            if (e.RowIndex < 0) return;

            // Get ProductID from the clicked row
            int productId = Convert.ToInt32(productTable.Rows[e.RowIndex].Cells["ProductID"].Value);
            selectedProductId=productId;
            update.Visible = true;
            delete.Visible = true;
            // Call a function to load full product details
            LoadProductDetails(productId);
        }



  
        // Example function to load product details
        private void LoadProductDetails(int productId)
        {
            string connection = @"Data Source=.\sqlexpress;Initial Catalog=SuperMarketDB;Integrated Security=True;Encrypt=False";

            using (SqlConnection conn = new SqlConnection(connection))
            {
                conn.Open();
                string query = "SELECT * FROM Products WHERE ProductID = @id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", productId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string name = reader["ProductName"].ToString();
                            int categoryId = Convert.ToInt32(reader["CategoryID"]);
                            decimal buy = Convert.ToDecimal(reader["BuyingPrice"]);
                            decimal sell = Convert.ToDecimal(reader["SellingPrice"]);
                            int stocks = Convert.ToInt32(reader["StockQuantity"]);
                            DateTime? expiry = reader["ExpiryDate"] as DateTime?;


                            // Now you have all the product info and can show it in textboxes
                            ProductName.Text = name;
                            CategoryID.Text = categoryId.ToString();
                            buyingPrice.Text = buy.ToString("0.00");
                            sellingPrice.Text = sell.ToString("0.00");
                            stock.Text = stocks.ToString();
                            dateTimePicker1.Value = expiry ?? DateTime.Now;
                        }
                    }
                }
            }
        }

        private void update_Click(object sender, EventArgs e)
        {
            try
            {
                // 🔹 Connection string
                string connection = @"Data Source=.\sqlexpress;Initial Catalog=SuperMarketDB;Integrated Security=True;Encrypt=False";

                using (SqlConnection conn = new SqlConnection(connection))
                {
                    conn.Open();
                    string productName = ProductName.Text.Trim();
                    if (string.IsNullOrEmpty(productName))
                    {
                        MessageBox.Show("Product Name cannot be empty", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (!int.TryParse(CategoryID.Text.Trim(), out int categoryId))
                    {
                        MessageBox.Show("Invalid Category ID", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (!decimal.TryParse(buyingPrice.Text.Trim(), out decimal BuyingPrice))
                    {
                        MessageBox.Show("Invalid Buying Price", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (!decimal.TryParse(sellingPrice.Text.Trim(), out decimal SellingPrice))
                    {
                        MessageBox.Show("Invalid Selling Price", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (!int.TryParse(stock.Text.Trim(), out int stockQty))
                    {
                        MessageBox.Show("Invalid Stock Quantity", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    DateTime? expiryDate = null;
                    if (DateTime.TryParse(dateTimePicker1.Text.Trim(), out DateTime parsedDate))
                        expiryDate = parsedDate;


                    // 🔹 Update query
                    string updateQuery = @"
                UPDATE Products
                SET ProductName = @name,
                    CategoryID = @catId,
                    BuyingPrice = @buy,
                    SellingPrice = @sell,
                    StockQuantity = @stock,
                    ExpiryDate = @expiry
                WHERE ProductID = @id";

                    using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedProductId);
                        cmd.Parameters.AddWithValue("@name", productName);
                        cmd.Parameters.AddWithValue("@catId", categoryId);
                        cmd.Parameters.AddWithValue("@buy", BuyingPrice);
                        cmd.Parameters.AddWithValue("@sell", SellingPrice);
                        cmd.Parameters.AddWithValue("@stock", stockQty);
                        cmd.Parameters.AddWithValue("@expiry", (object)expiryDate ?? DBNull.Value);

                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            MessageBox.Show("Product updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // 🔹 Reload DataGridView
                            LoadProducts();

                            // 🔹 Clear input fields
                            ProductName.Clear();
                            CategoryID.Clear();
                            buyingPrice.Clear();
                            sellingPrice.Clear();
                            stock.Clear();
                            dateTimePicker1.Value = DateTime.Today; // reset date picker if used

                            // 🔹 Disable update button
                            update.Visible = false;
                            delete.Visible = false;
                        }
                        else
                        {
                            MessageBox.Show("No record updated. Check Product ID.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating product: " + ex.Message, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void delete_Click(object sender, EventArgs e)
        {
            if (selectedProductId == 0)
            {
                MessageBox.Show("Please select a product to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Ask for confirmation
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this product?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    string connection = @"Data Source=.\sqlexpress;Initial Catalog=SuperMarketDB;Integrated Security=True;Encrypt=False";

                    using (SqlConnection conn = new SqlConnection(connection))
                    {
                        conn.Open();

                        string deleteQuery = "DELETE FROM Products WHERE ProductID = @id";

                        using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", selectedProductId);
                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Product deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadProducts(); // Reload the grid
                                selectedProductId = 0; // reset selection
                                update.Visible = false;
                                delete.Visible = false;
                            }
                            else
                            {
                                MessageBox.Show("Product not found or already deleted.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting product: " + ex.Message, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

    }
}
