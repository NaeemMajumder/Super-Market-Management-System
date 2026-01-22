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
    public partial class userManage : Form
    {
        private int selectedUserId = 0;
        public userManage()
        {
            InitializeComponent();
            update.Visible = false;
            delete.Visible = false;
            LoadUsers();
        }

        // Call this to load all users into the grid
        private void LoadUsers()
        {
            try
            {
                string connection = @"Data Source=.\sqlexpress;Initial Catalog=SuperMarketDB;Integrated Security=True;Encrypt=False";

                using (SqlConnection conn = new SqlConnection(connection))
                {
                    conn.Open();

                    string query = "SELECT UserID, FullName, Username, Role, CreatedDate FROM Users";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        userTable.DataSource = dt;

                        // Optional: clear selection
                        userTable.ClearSelection();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading users: " + ex.Message,
                    "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Handle row click to select a user
        private void userTable_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // ignore header click

            selectedUserId = Convert.ToInt32(userTable.Rows[e.RowIndex].Cells["UserID"].Value);

            // Show update/delete buttons
            update.Visible = true;
            delete.Visible = true;

            // Load full user details
            LoadUserDetails(selectedUserId);
        }

        // Load selected user details into textboxes
        private void LoadUserDetails(int UserId)
        {
            string connection = @"Data Source=.\sqlexpress;Initial Catalog=SuperMarketDB;Integrated Security=True;Encrypt=False";

            using (SqlConnection conn = new SqlConnection(connection))
            {
                conn.Open();

                string query = "SELECT * FROM Users WHERE UserID = @id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", UserId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            userId.Text = selectedUserId.ToString();
                            fullName.Text = reader["FullName"].ToString();
                            username.Text = reader["Username"].ToString();
                            role.Text = reader["Role"].ToString();
                            // you can add more fields if needed


                        }
                    }
                }
            }
        }

        private void userId_TextChanged(object sender, EventArgs e)
        {

        }

        private void fullName_TextChanged(object sender, EventArgs e)
        {

        }

        private void username_TextChanged(object sender, EventArgs e)
        {

        }

        private void role_TextChanged(object sender, EventArgs e)
        {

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

                    // 🔹 Get the selected UserID
                    if (!int.TryParse(userId.Text.Trim(), out int selectedUserId))
                    {
                        MessageBox.Show("Invalid User ID", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // 🔹 Get the new role
                    string newRole = role.Text.Trim();
                    if (string.IsNullOrEmpty(newRole))
                    {
                        MessageBox.Show("Role cannot be empty", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // 🔹 Update query (only role)
                    string updateQuery = "UPDATE Users SET Role = @role WHERE UserID = @id";

                    using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedUserId);
                        cmd.Parameters.AddWithValue("@role", newRole);

                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            MessageBox.Show("User role updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // 🔹 Reload users grid
                            LoadUsers();

                            // 🔹 Clear selection
                            userId.Clear();
                            fullName.Clear();
                            username.Clear();
                            role.Clear();

                            // 🔹 Hide update/delete buttons
                            update.Visible = false;
                            delete.Visible = false;
                        }
                        else
                        {
                            MessageBox.Show("No record updated. Check User ID.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating user role: " + ex.Message, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void userTable_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void delete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(userId.Text.Trim(), out int selectedUserId) || selectedUserId == 0)
            {
                MessageBox.Show("Please select a user to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Ask for confirmation
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this user?",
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

                        string deleteQuery = "DELETE FROM Users WHERE UserID = @id";

                        using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", selectedUserId);
                            int rowsAffected = cmd.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("User deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                // Reload users grid
                                LoadUsers();

                                // Clear selection
                                userId.Clear();
                                fullName.Clear();
                                username.Clear();
                                role.Clear();

                                // Hide buttons
                                update.Visible = false;
                                delete.Visible = false;
                            }
                            else
                            {
                                MessageBox.Show("User not found or already deleted.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting user: " + ex.Message, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void back_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AdminDashboard AdminDashboardForm = new AdminDashboard();
            AdminDashboardForm.Show();
            this.Hide();
        }
    }
}
