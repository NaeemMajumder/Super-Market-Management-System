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
    public partial class Registration : Form
    {
        public Registration()
        {
            InitializeComponent();
        }

        private void Role_Seller_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Role_Admin_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void fullname_TextChanged(object sender, EventArgs e)
        {

        }

        private void register_Click(object sender, EventArgs e)
        {
            Console.WriteLine("HELLO WORLD");

            string enteredFullName = fullname.Text.Trim();

            // 🔹 Validation: Full name
            if (string.IsNullOrEmpty(enteredFullName))
            {
                MessageBox.Show(
                    "Please enter full name.",
                    "Registration Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                fullname.Focus();
                return;
            }

            // 🔹 Role validation
            if (!Role_Admin.Checked && !Role_Seller.Checked)
            {
                MessageBox.Show(
                    "Please select a role.",
                    "Registration Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            string role = Role_Admin.Checked ? "Admin" : "Seller";

            // 🔹 Create username & password from full name
            string username = enteredFullName
                                .ToLower()
                                .Replace(" ", "");

            string password = username; // for now (college project)

            Console.WriteLine("Full Name: " + enteredFullName);
            Console.WriteLine("Role: " + role);
            Console.WriteLine("Username: " + username);
            Console.WriteLine("Password: " + password);

            try
            {
                string connection = @"Data Source=.\sqlexpress;Initial Catalog=SuperMarketDB;Integrated Security=True;Encrypt=False";

                using (SqlConnection conn = new SqlConnection(connection))
                {
                    conn.Open();

                    // 🔹 Check if username already exists
                    string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @username";

                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@username", username);

                        int userExists = (int)checkCmd.ExecuteScalar();

                        if (userExists > 0)
                        {
                            MessageBox.Show(
                                "Username already exists.\nPlease use a different name.",
                                "Registration Failed",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error
                            );
                            return;
                        }
                    }

                    // 🔹 Insert new user
                    string insertQuery = @"INSERT INTO Users (FullName, Username, Password, Role)
                                   VALUES (@fullname, @username, @password, @role)";

                    using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@fullname", enteredFullName);
                        insertCmd.Parameters.AddWithValue("@username", username);
                        insertCmd.Parameters.AddWithValue("@password", password);
                        insertCmd.Parameters.AddWithValue("@role", role);

                        insertCmd.ExecuteNonQuery();
                    }

                    MessageBox.Show(
                        "Registration successful!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    // 🔹 Clear fields
                    fullname.Clear();
                    Role_Admin.Checked = false;
                    Role_Seller.Checked = false;

                    // 🔹 Go back to login
                    AdminDashboard AdminDashboardForm = new AdminDashboard();
                    AdminDashboardForm.Show();
                    this.Hide();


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


        private void back_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            AdminDashboard admin = new AdminDashboard();
            admin.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
