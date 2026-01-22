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
    public partial class selesItems : Form
    {
        private int sellerId;
        public selesItems(int sellerId)
        {
            InitializeComponent();
            LoadAllProducts();
            this.sellerId = sellerId;
        }

        private void LoadAllProducts()
        {
            try
            {
                string connection = @"Data Source=.\sqlexpress;Initial Catalog=SuperMarketDB;Integrated Security=True;Encrypt=False";

                using (SqlConnection conn = new SqlConnection(connection))
                {
                    conn.Open();

                    string productQuery = @"
                SELECT 
                    ProductID AS [ID],
                    ProductName AS [Product Name],
                    BuyingPrice AS [Buying Price],
                    SellingPrice AS [Selling Price],
                    StockQuantity AS [Stock],
                    ExpiryDate AS [Expiry Date]
                FROM Products
                ORDER BY ProductID ASC";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(productQuery, conn))
                    {
                        DataTable dtProducts = new DataTable();
                        adapter.Fill(dtProducts);

                        productList.DataSource = dtProducts;
                        productList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                        productList.ClearSelection();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message,
                    "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 🔹 Load purchase items for a given SaleID into purchaseItems DataGridView
        private void LoadPurchaseItems(int currentSaleID)
        {
            try
            {
                string connection = @"Data Source=.\sqlexpress;Initial Catalog=SuperMarketDB;Integrated Security=True;Encrypt=False";

                using (SqlConnection conn = new SqlConnection(connection))
                {
                    conn.Open();

                    string purchaseQuery = @"
                SELECT 
                    si.SaleItemID AS [Item ID],
                    si.ProductID AS [Product ID],
                    p.ProductName AS [Product Name],
                    si.Quantity AS [Qty],
                    si.Price AS [Price]
                FROM SaleItems si
                INNER JOIN Products p ON si.ProductID = p.ProductID
                WHERE si.SaleID = @saleId
                ORDER BY si.SaleItemID ASC";

                    using (SqlCommand cmd = new SqlCommand(purchaseQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@saleId", currentSaleID);

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dtPurchase = new DataTable();
                            adapter.Fill(dtPurchase);

                            purchaseItems.DataSource = dtPurchase;
                            purchaseItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                            purchaseItems.ClearSelection();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading purchase items: " + ex.Message,
                    "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void SeleItemsTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            DataTable table = new DataTable();
        }

        private void textBox3_ReadOnlyChanged(object sender, EventArgs e)
        {
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void saleItems_Click(object sender, EventArgs e)
        {
            try
            {
                // 🔹 Connection string
                string connection = @"Data Source=.\sqlexpress;Initial Catalog=SuperMarketDB;Integrated Security=True;Encrypt=False";

                using (SqlConnection conn = new SqlConnection(connection))
                {
                    conn.Open();

                    // 🔹 Insert a new row into Sales table with default values
                    // Since SaleDate has default GETDATE() and all other fields can be NULL, we can insert a blank row
                    string insertQuery = @"INSERT INTO Sales DEFAULT VALUES; SELECT SCOPE_IDENTITY();";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                    {
                        // 🔹 Execute the insert and get the auto-generated SaleID
                        int saleID = Convert.ToInt32(cmd.ExecuteScalar());

                        // 🔹 Show it in the textbox
                        showSalesID.Text = saleID.ToString();

                        // 🔹 Disable the button
                        saleItems.Enabled = false;

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "System Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void showSalesID_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Done_Click(object sender, EventArgs e)
        {
            // 🔹 Make sure SaleID exists
            if (string.IsNullOrEmpty(showSalesID.Text))
            {
                MessageBox.Show("No Sale ID found. Please create a sale first.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(showSalesID.Text, out int saleId))
            {
                MessageBox.Show("Invalid Sale ID.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

             //🔹 Open the seles form and pass SaleID
            seles salesForm = new seles(saleId);
            salesForm.Show();

            // 🔹 Optionally hide or close current form
            this.Hide();
        }


        private void AddItem_Click(object sender, EventArgs e)
        {
            // 🔹 Trim and get text values from inputs
            string productIdText = ProductID.Text.Trim();
            string quantityText = quantity.Text.Trim();
            string priceText = price.Text.Trim();
            string saleIdText = showSalesID.Text.Trim();

            // 🔹 Validation: SaleID must exist
            if (string.IsNullOrEmpty(saleIdText))
            {
                MessageBox.Show("No Sale ID found. Please create a sale first.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 🔹 Validate and parse SaleID
            if (!int.TryParse(saleIdText, out int saleId))
            {
                MessageBox.Show("Invalid Sale ID.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 🔹 Validate and parse ProductID
            if (!int.TryParse(productIdText, out int productId))
            {
                MessageBox.Show("Please enter a valid Product ID.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ProductID.Focus();
                return;
            }

            // 🔹 Validate and parse Quantity
            if (!int.TryParse(quantityText, out int quantityValue) || quantityValue <= 0)
            {
                MessageBox.Show("Please enter a valid quantity.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                quantity.Focus();
                return;
            }

            // 🔹 Validate and parse Price
            if (!decimal.TryParse(priceText, out decimal priceValue) || priceValue <= 0)
            {
                MessageBox.Show("Please enter a valid price.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                price.Focus();
                return;
            }

            try
            {
                string connection = @"Data Source=.\sqlexpress;Initial Catalog=SuperMarketDB;Integrated Security=True;Encrypt=False";

                using (SqlConnection conn = new SqlConnection(connection))
                {
                    conn.Open();

                    // 🔹 Optional: Check if ProductID exists in Products table
                    string checkProductQuery = "SELECT COUNT(*) FROM Products WHERE ProductID=@prodId";
                    using (SqlCommand checkCmd = new SqlCommand(checkProductQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@prodId", productId);
                        if ((int)checkCmd.ExecuteScalar() == 0)
                        {
                            MessageBox.Show("Product ID does not exist.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            ProductID.Focus();
                            return;
                        }
                    }

                    // 🔹 Insert sale item into SaleItems table
                    string insertQuery = @"INSERT INTO SaleItems (SaleID, ProductID, Quantity, Price)
                                   VALUES (@saleId, @prodId, @qty, @price)";
                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@saleId", saleId);
                        cmd.Parameters.AddWithValue("@prodId", productId);
                        cmd.Parameters.AddWithValue("@qty", quantityValue);
                        cmd.Parameters.AddWithValue("@price", priceValue);

                        cmd.ExecuteNonQuery();
                    }
                }

                // 🔹 Success message
                MessageBox.Show("Item added successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadPurchaseItems(saleId);

                // 🔹 Clear input fields
                ProductID.Clear();
                quantity.Clear();
                price.Clear();
                ProductID.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "System Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void ProductID_TextChanged(object sender, EventArgs e)
        {

        }

        private void price_TextChanged(object sender, EventArgs e)
        {

        }

        private void quantity_TextChanged(object sender, EventArgs e)
        {
            // 🔹 Trim inputs
            string productIdText = ProductID.Text.Trim();
            string quantityText = quantity.Text.Trim();

            // 🔹 Check if ProductID and Quantity are valid
            if (!int.TryParse(productIdText, out int productId) || productId <= 0)
            {
                price.Clear(); // Clear price if invalid
                return;
            }

            if (!int.TryParse(quantityText, out int qty) || qty <= 0)
            {
                price.Clear(); // Clear price if invalid
                return;
            }

            try
            {
                string connection = @"Data Source=.\sqlexpress;Initial Catalog=SuperMarketDB;Integrated Security=True;Encrypt=False";

                using (SqlConnection conn = new SqlConnection(connection))
                {
                    conn.Open();

                    // 🔹 Get the selling price of the product
                    string query = "SELECT SellingPrice FROM Products WHERE ProductID=@prodId";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@prodId", productId);

                        object result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            decimal sellingPrice = Convert.ToDecimal(result);

                            // 🔹 Calculate total price
                            decimal totalPrice = sellingPrice * qty;

                            // 🔹 Set price TextBox
                            price.Text = totalPrice.ToString("0.00"); // format with 2 decimals
                        }
                        else
                        {
                            price.Clear(); // ProductID not found
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "System Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Back_Click(object sender, EventArgs e)
        {
            sellerDashboard sellerDashboardForm = new sellerDashboard(sellerId);
            sellerDashboardForm.Show();
            this.Hide();
        }

        private void productList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void purchaseItems_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
