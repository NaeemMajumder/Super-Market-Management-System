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
    public partial class changePass : Form
    {
        private int sellerId;
        public changePass(int id)
        {
            InitializeComponent();
            LoadUsername(id);
            sellerId = id;
        }

        // 🔹 Load username based on sellerId
        private void LoadUsername(int sellerId)
        {
            try
            {
                string connection = @"Data Source=.\sqlexpress;Initial Catalog=SuperMarketDB;Integrated Security=True;Encrypt=False";

                using (SqlConnection conn = new SqlConnection(connection))
                {
                    conn.Open();


                    string query = "SELECT Username FROM Users WHERE UserID = @id";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", sellerId);

                        object result = cmd.ExecuteScalar(); // get single value

                        if (result != null)
                        {
                            username.Text = result.ToString(); // set to textbox
                            userId.Text = sellerId.ToString();
                        }
                        else
                        {
                            MessageBox.Show("User not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading username: " + ex.Message, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void username_TextChanged(object sender, EventArgs e)
        {

        }

        private void currentPass_TextChanged(object sender, EventArgs e)
        {

        }

        private void newPass_TextChanged(object sender, EventArgs e)
        {

        }

        private void back_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            sellerDashboard sellerDashboardForm = new sellerDashboard(sellerId);
            sellerDashboardForm.Show();
            this.Hide();
        }

        private void changePassword_Click(object sender, EventArgs e)
        {
            try
            {
                string currentPasswordInput = currentPass.Text.Trim();
                string newPasswordInput = newPass.Text.Trim();

                // 🔹 Validation
                if (string.IsNullOrEmpty(currentPasswordInput))
                {
                    MessageBox.Show("Please enter your current password.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    currentPass.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(newPasswordInput))
                {
                    MessageBox.Show("Please enter a new password.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    newPass.Focus();
                    return;
                }

                if (newPasswordInput.Length < 6)
                {
                    MessageBox.Show("New password must be at least 6 characters long.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    newPass.Focus();
                    return;
                }

                string connection = @"Data Source=.\sqlexpress;Initial Catalog=SuperMarketDB;Integrated Security=True;Encrypt=False";

                using (SqlConnection conn = new SqlConnection(connection))
                {
                    conn.Open();

                    // 🔹 First, get current password from DB
                    string getPasswordQuery = "SELECT Password FROM Users WHERE UserID = @id";
                    using (SqlCommand cmd = new SqlCommand(getPasswordQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", sellerId);
                        object result = cmd.ExecuteScalar();

                        if (result == null)
                        {
                            MessageBox.Show("User not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        string currentPasswordDB = result.ToString();

                        // 🔹 Check if entered current password matches DB
                        if (currentPasswordInput != currentPasswordDB)
                        {
                            MessageBox.Show("Current password is incorrect.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            currentPass.Clear();
                            currentPass.Focus();
                            return;
                        }
                    }

                    // 🔹 Update password in DB
                    string updateQuery = "UPDATE Users SET Password = @newPass WHERE UserID = @id";
                    using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
                    {
                        updateCmd.Parameters.AddWithValue("@newPass", newPasswordInput);
                        updateCmd.Parameters.AddWithValue("@id", sellerId);

                        int rowsAffected = updateCmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Password changed successfully!", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // 🔹 Clear textboxes after success
                            currentPass.Clear();
                            newPass.Clear();

                            Login LoginForm = new Login();
                            LoginForm.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Failed to update password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error changing password: " + ex.Message, "System Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void userId_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
