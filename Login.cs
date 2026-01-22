using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;
//using System.Data.SqlClient;

namespace SuperMarket
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Console.WriteLine("hello world");

            string enteredUsername = username_login.Text.Trim();
            string enteredPassword = password_login.Text.Trim();

            if (string.IsNullOrEmpty(enteredUsername) || string.IsNullOrEmpty(enteredPassword))
            {
                MessageBox.Show("Please enter both username and password.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                // Connection string to your local database
                string connection = @"Data Source=.\sqlexpress;Initial Catalog=SuperMarketDB;Integrated Security=True;Encrypt=False";

                using (SqlConnection conn = new SqlConnection(connection))
                {
                    conn.Open();
                    Console.WriteLine("Connection successful!"); // confirm connection

                    // Query to get all users
                    //string query = $"SELECT * from Users where username=@username"; // adjust table and columns
                    string query = "SELECT UserID, Username, Password, Role FROM Users WHERE Username = @username";



                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", enteredUsername);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read()) // Username FOUND
                            {
                                int userId = reader.GetInt32(0);
                                string dbUsername = reader.GetString(1);
                                string dbPassword = reader.GetString(2);
                                string dbRole = reader.GetString(3);


                                // ✅ Check password
                                if (dbPassword == enteredPassword)
                                {
                                    MessageBox.Show(
                                        "Correct password!",
                                        "Login Successfully",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Information
                                    );
                                    Console.WriteLine($"Welcome {dbUsername}, Role: {dbRole}");

                                    //Optional: open dashboard based on role
                                     if (dbRole == "Admin") {
                                        AdminDashboard AdminDashboardForm = new AdminDashboard();
                                        AdminDashboardForm.Show();
                                        this.Hide();   // hide login form

                                    }
                                    else {
                                        sellerDashboard sellerDashboardForm = new sellerDashboard(userId);
                                        sellerDashboardForm.Show();
                                        this.Hide();   // hide login form
                                    }
                                }
                                else
                                {
                                    MessageBox.Show(
                                        "Incorrect password!",
                                        "Login Failed",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error
                                    );
                                    password_login.Clear();
                                    password_login.Focus();
                                    Console.WriteLine("Password mismatch");
                                }
                            }
                            else
                            {
                                // ❌ Username NOT found
                                MessageBox.Show(
                                    "No account found with this username.\nPlease check and try again.",
                                    "User Not Found",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning
                                );
                                username_login.Clear();
                                password_login.Clear();
                                username_login.Focus();
                                Console.WriteLine("Username not found");
                            }
                        }
                    }


                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void username_login_TextChanged(object sender, EventArgs e)
        {

        }

        private void password_login_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
