using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class CustomerHomePage : Form
    {
        private int customerId;

        public CustomerHomePage(int customerId)
        {
            InitializeComponent();
            this.customerId = customerId;
            this.Size = new System.Drawing.Size(900, 500);
            this.Load += new EventHandler(CustomerHomePage_Load);
        }

        private void CustomerHomePage_Load(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection("Data Source=LAPTOP-N94SGIP2;Initial Catalog=Phase2;Integrated Security=True"))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Customer WHERE CustomerID = @CustomerID", conn);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);
                SqlDataReader reader = cmd.ExecuteReader();

                DataTable t = new DataTable();
                t.Columns.Add("first");
                t.Columns.Add("last");
                t.Columns.Add("C_ID");
                t.Columns.Add("CustomerPassword");
                t.Columns.Add("City");
                t.Columns.Add("Street");
                t.Columns.Add("Apartment_no");
                t.Columns.Add("CustomerEmail");

                DataRow r;
                while (reader.Read())
                {
                    r = t.NewRow();
                    r["first"] = reader["Firstname"];
                    r["last"] = reader["Lastname"];
                    r["C_ID"] = reader["CustomerID"];
                    r["CustomerPassword"] = reader["CustomerPassword"];
                    r["City"] = reader["City"];
                    r["Street"] = reader["Street"];
                    r["Apartment_no"] = reader["Apartment_no"];
                    r["CustomerEmail"] = reader["CustomerEmail"];
                    t.Rows.Add(r);
                }

                dataGridView2.DataSource = t;
                dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dataGridView2.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                dataGridView2.ScrollBars = ScrollBars.None;


                dataGridView2.Width = dataGridView2.PreferredSize.Width;
                dataGridView2.Height = dataGridView2.PreferredSize.Height;
                reader.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            ViewRestaurantCustomer rateForm = new ViewRestaurantCustomer(customerId);
            rateForm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
           Rate rateForm = new Rate(customerId);
           rateForm.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection("Data Source=LAPTOP-N94SGIP2;Initial Catalog=Phase2;Integrated Security=True"))
            {
                try
                {
                    conn.Open();
                    SqlTransaction transaction = conn.BeginTransaction();

                    try
                    {
                        SqlCommand cmdDeleteRates = new SqlCommand("DELETE FROM Rate WHERE CustomerID = @CustomerID", conn, transaction);
                        cmdDeleteRates.Parameters.AddWithValue("@CustomerID", customerId);
                        cmdDeleteRates.ExecuteNonQuery();

                        SqlCommand cmdCustomerPhone = new SqlCommand("DELETE FROM CustomersPhone WHERE FK_CustomerID = @CustomerID", conn, transaction);
                        cmdCustomerPhone.Parameters.AddWithValue("@CustomerID", customerId);
                        cmdCustomerPhone.ExecuteNonQuery();

                        SqlCommand cmdDeliveryDetails = new SqlCommand("DELETE FROM DeliveryDetails WHERE CustomerID = @CustomerID", conn, transaction);
                        cmdDeliveryDetails.Parameters.AddWithValue("@CustomerID", customerId);
                        cmdDeliveryDetails.ExecuteNonQuery();

                        SqlCommand cmdDeleteCustomer = new SqlCommand("DELETE FROM Customer WHERE CustomerID = @CustomerID", conn, transaction);
                        cmdDeleteCustomer.Parameters.AddWithValue("@CustomerID", customerId);
                        cmdDeleteCustomer.ExecuteNonQuery();

                        transaction.Commit();
                        MessageBox.Show("Your account has been deleted successfully.");
                        Application.Exit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("An error occurred while deleting your account: " + ex.Message);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error connecting to the database: " + ex.Message);
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            UpdateCustomer Form = new UpdateCustomer(customerId);
            Form.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ViewOrdersCustomer Form = new ViewOrdersCustomer(customerId);
            Form.Show();
        }
    }
}
