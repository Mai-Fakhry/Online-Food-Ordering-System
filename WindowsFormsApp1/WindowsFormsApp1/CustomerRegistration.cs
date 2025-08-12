using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp1
{
    public partial class CustomerRegistration : Form
    {
        public CustomerRegistration()
        {
            InitializeComponent();
            this.Size = new System.Drawing.Size(400, 500);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=LAPTOP-N94SGIP2;Initial Catalog=Phase2;Integrated Security=Truee";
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

                int newCustomerID = 1;
                SqlCommand cmdGetMaxId = new SqlCommand("SELECT ISNULL(MAX(CustomerID), 0) FROM Customer", conn);
                object result = cmdGetMaxId.ExecuteScalar();
                if (result != null)
                {
                    newCustomerID = Convert.ToInt32(result) + 1;
                }

                string firstname = textBox1.Text.Trim();
                string lastname = textBox2.Text.Trim();
                string password = textBox3.Text.Trim();
                string email = textBox4.Text.Trim();
                string city = textBox5.Text.Trim();
                string street = textBox6.Text.Trim();
                string apartmentNoText = textBox7.Text.Trim();
                string phonenum = textBox8.Text.Trim();

                if (string.IsNullOrEmpty(firstname) || string.IsNullOrEmpty(lastname) ||
                    string.IsNullOrEmpty(password) || string.IsNullOrEmpty(email) ||
                    string.IsNullOrEmpty(city) || string.IsNullOrEmpty(street) ||
                    string.IsNullOrEmpty(apartmentNoText))
                {
                    MessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                if (!System.Text.RegularExpressions.Regex.IsMatch(email, emailPattern))
                {
                    MessageBox.Show("Please enter a valid email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(apartmentNoText, out int apartmentNo))
                {
                    MessageBox.Show("Apartment number must be a valid integer.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    using (SqlCommand cmd = new SqlCommand(@"INSERT INTO Customer (CustomerID, Firstname, Lastname, CustomerPassword, City, Street, Apartment_no, CustomerEmail) VALUES (@Id, @Firstname, @Lastname, @CustomerPassword, @City, @Street, @Apartment_no, @CustomerEmail)", conn, transaction))
                    {
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = newCustomerID;
                        cmd.Parameters.Add("@Firstname", SqlDbType.NVarChar, 50).Value = firstname;
                        cmd.Parameters.Add("@Lastname", SqlDbType.NVarChar, 50).Value = lastname;
                        cmd.Parameters.Add("@CustomerPassword", SqlDbType.NVarChar, 50).Value = password;
                        cmd.Parameters.Add("@City", SqlDbType.NVarChar, 100).Value = city;
                        cmd.Parameters.Add("@Street", SqlDbType.NVarChar, 100).Value = street;
                        cmd.Parameters.Add("@Apartment_no", SqlDbType.Int).Value = apartmentNo;
                        cmd.Parameters.Add("@CustomerEmail", SqlDbType.NVarChar, 100).Value = email;

                        cmd.ExecuteNonQuery();
                    }

                    using (SqlCommand cmd = new SqlCommand(@"INSERT INTO CustomersPhone (FK_CustomerID, CustomerPhonenum) VALUES (@Id, @CustomerPhonenum)", conn, transaction))
                    {
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = newCustomerID;
                        cmd.Parameters.Add("@CustomerPhonenum", SqlDbType.VarChar, 11).Value = phonenum;
                        cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    MessageBox.Show("Customer inserted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Hide();
                    CustomerHomePage nextForm = new CustomerHomePage(newCustomerID);
                    nextForm.Show();

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Error inserting customer: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
