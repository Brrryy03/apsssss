using System;
using System.Data;
using System.Data.SqlClient; // Use this for SQL Server
using System.Windows.Forms;

namespace CLEARANCE_WITH_DB
{
    public partial class Form1 : Form
    {
        // Connection string for your specific SQL Server instance
        string connectionString = "Data Source=LAPTOP-KUUECDES\\SQLEXPRESS;Initial Catalog=INFO_DB;Integrated Security=True;TrustServerCertificate=True";
        
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Check if the textboxes are empty first
            if (string.IsNullOrWhiteSpace(USERNAMETXT.Text) || string.IsNullOrWhiteSpace(PASSWORDTXT.Text))
            {
                MessageBox.Show("Please enter both Username and Password.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Use SqlConnection (NOT OleDb)
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open(); // Open the connection object 'con'

                    // 3. Query should match your SQL Server table [SALON_DB] and columns [Username]/[Password]
                    string query = "SELECT COUNT(*) FROM [INFO_DB].[dbo].[SALON_DB] WHERE [Username] = @User AND [Password] = @Pass";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        // 4. Use named parameters (@User) for SQL Server
                        cmd.Parameters.AddWithValue("@User", USERNAMETXT.Text.Trim());
                        cmd.Parameters.AddWithValue("@Pass", PASSWORDTXT.Text.Trim());

                        int count = Convert.ToInt32(cmd.ExecuteScalar());

                        if (count > 0)
                        {
                            // SUCCESS: Match found
                            MessageBox.Show("Login Successful! Welcome to the Dashboard.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Open Form 3 (Dashboard)
                            Form3 f3 = new Form3();
                            f3.Show();

                            // Hide the Login Form
                            this.Hide();
                        }
                        else
                        {
                            // FAILED: No match found
                            MessageBox.Show("Invalid Username or Password. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            PASSWORDTXT.Clear();
                            PASSWORDTXT.Focus();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database Error: " + ex.Message);
                }
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Open Registration Form (Form 2)
            Form2 f2 = new Form2();
            f2.Show();
        }

        // Keep these empty placeholders so your Designer doesn't break
        private void Form1_Load(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void pictureBox1_Click_1(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void pictureBox1_Click_2(object sender, EventArgs e) { }
        private void PASSWORDTXT_TextChanged(object sender, EventArgs e) { }
        private void USERNAMETXT_TextChanged(object sender, EventArgs e) { }
    }
}