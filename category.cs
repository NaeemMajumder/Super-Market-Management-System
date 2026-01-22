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
    public partial class category : Form
    {
        public category()
        {
            InitializeComponent();
            update.Visible = false;
            delete.Visible = false;
            LoadCategory();
        }

        private void LoadCategory()
        {
            try
            {
                string connection = @"Data Source=.\sqlexpress;Initial Catalog=SuperMarketDB;Integrated Security=True;Encrypt=False";

                using (SqlConnection conn = new SqlConnection(connection))
                {
                    conn.Open();

                    // 🔹 Load categories
                    string categoryQuery = "SELECT * FROM Category";
                    DataTable dtCategories = new DataTable();
                    using (SqlDataAdapter adapter = new SqlDataAdapter(categoryQuery, conn))
                    {
                        adapter.Fill(dtCategories);
                        categoryTable.DataSource = dtCategories;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message,
                    "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void description_TextChanged(object sender, EventArgs e)
        {

        }

        private void create_category_Click(object sender, EventArgs e)
        {
            string catName = categoryName.Text.Trim();
            string catDes = description.Text.Trim();

            Console.WriteLine(catName, catDes);

            // 🔹 Validation: Category Name
            if (string.IsNullOrEmpty(catName))
            {
                MessageBox.Show(
                    "Please enter category name.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                categoryName.Focus();
                return;
            }

            // 🔹 Length validation
            if (catName.Length < 3)
            {
                MessageBox.Show(
                    "Category name must be at least 3 characters long.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                categoryName.Focus();
                return;
            }

            // 🔹 Validation: Description
            if (string.IsNullOrEmpty(catDes))
            {
                MessageBox.Show(
                    "Please enter category description.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                description.Focus();
                return;
            }

            try
            {
                string connection = @"Data Source=.\sqlexpress;Initial Catalog=SuperMarketDB;Integrated Security=True;Encrypt=False";

                using (SqlConnection conn = new SqlConnection(connection))
                {
                    conn.Open();

                    // 🔹 Check if category already exists
                    string checkQuery = "SELECT COUNT(*) FROM Category WHERE CategoryName=@catName";

                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@catName", catName);

                        int exists = (int)checkCmd.ExecuteScalar();
                        if (exists > 0)
                        {
                            MessageBox.Show(
                                "This category already exists.",
                                "Duplicate Category",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error
                            );
                            categoryName.Focus();
                            return;
                        }
                    }

                    // 🔹 Insert category
                    string insertQuery = @"INSERT INTO Category (CategoryName, Description)
                                   VALUES (@catName, @catDes)";

                    using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@catName", catName);
                        insertCmd.Parameters.AddWithValue("@catDes", catDes);

                        insertCmd.ExecuteNonQuery();
                    }

                    MessageBox.Show(
                        "Category created successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    // 🔹 Clear fields
                    categoryName.Clear();
                    description.Clear();
                    categoryName.Focus();
                    LoadCategory();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error: " + ex.Message,
                    "System Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        private void categoryName_TextChanged(object sender, EventArgs e)
        {

        }

        private void back_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AdminDashboard admin = new AdminDashboard();
            admin.Show();
            this.Hide();
        }



        private void categoryTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private int selectedCategoryId = 0;

        // When a user clicks on a category row
        private void categoryTable_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Avoid header row
            if (e.RowIndex < 0) return;

            // Get CategoryID from clicked row
            int categoryId = Convert.ToInt32(categoryTable.Rows[e.RowIndex].Cells["CategoryID"].Value);
            selectedCategoryId = categoryId;

            // Show buttons
            update.Visible = true;
            delete.Visible = true;

            // Load full category details
            LoadCategoryDetails(categoryId);
        }

        // Load category details into textboxes
        private void LoadCategoryDetails(int categoryId)
        {
            string connection = @"Data Source=.\sqlexpress;Initial Catalog=SuperMarketDB;Integrated Security=True;Encrypt=False";

            using (SqlConnection conn = new SqlConnection(connection))
            {
                conn.Open();
                string query = "SELECT * FROM Category WHERE CategoryID = @id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", categoryId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string name = reader["CategoryName"].ToString();
                            string dec = reader["Description"].ToString();

                            // Fill the textboxes
                            categoryName.Text = name;
                            description.Text = dec;
                        }
                    }
                }
            }
        }

        // Update category
        private void update_Click(object sender, EventArgs e)
        {
            if (selectedCategoryId == 0)
                return;

            string name = categoryName.Text.Trim();
            string desc = description.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Category name cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string connection = @"Data Source=.\sqlexpress;Initial Catalog=SuperMarketDB;Integrated Security=True;Encrypt=False";

                using (SqlConnection conn = new SqlConnection(connection))
                {
                    conn.Open();

                    string updateQuery = @"UPDATE Category
                                   SET CategoryName = @name,
                                       Description = @desc
                                   WHERE CategoryID = @id";

                    using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedCategoryId);
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@desc", desc);

                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            MessageBox.Show("Category updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            LoadCategory(); // Reload the grid

                            // Clear inputs
                            categoryName.Clear();
                            description.Clear();
                            selectedCategoryId = 0;

                            // Hide buttons
                            update.Visible = false;
                            delete.Visible = false;
                        }
                        else
                        {
                            MessageBox.Show("No category updated. Check selection.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating category: " + ex.Message, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Delete category
        private void delete_Click_1(object sender, EventArgs e)
        {
            if (selectedCategoryId == 0)
            {
                MessageBox.Show("Please select a category to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this category?",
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

                        string deleteQuery = "DELETE FROM Category WHERE CategoryID = @id";

                        using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", selectedCategoryId);
                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Category deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadCategory(); // reload grid
                                selectedCategoryId = 0;

                                update.Visible = false;
                                delete.Visible = false;

                                // Clear inputs
                                categoryName.Clear();
                                description.Clear();
                            }
                            else
                            {
                                MessageBox.Show("Category not found or already deleted.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting category: " + ex.Message, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
