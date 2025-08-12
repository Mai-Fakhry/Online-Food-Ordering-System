using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp1
{
    public partial class CustomerLogin : Form
    {
        public CustomerLogin()
        {
            InitializeComponent();
            this.Size = new System.Drawing.Size(400, 500);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=LAPTOP-N94SGIP2;Initial Catalog=Phase2;Integrated Security=True";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Connection failed: " + ex.Message);
                    return;
                }

                string email = textBox1.Text.Trim();
                string password = textBox2.Text.Trim();

                if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Customer WHERE CustomerEmail = @email AND CustomerPassword = @password", conn))
                {
                    cmd.Parameters.Add("@email", SqlDbType.VarChar, 100).Value = email;
                    cmd.Parameters.Add("@password", SqlDbType.VarChar, 50).Value = password;

                    SqlDataReader r = cmd.ExecuteReader();

                    if (r.HasRows)
                    {
                        r.Read();
                        int customerId = Convert.ToInt32(r["CustomerID"]);

                        MessageBox.Show("Customer logged in successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Hide();
                        CustomerHomePage homeForm = new CustomerHomePage(customerId);
                        homeForm.Show();

                    }
                    else
                    {
                        MessageBox.Show("The email or password is incorrect.", "Login Failed", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
