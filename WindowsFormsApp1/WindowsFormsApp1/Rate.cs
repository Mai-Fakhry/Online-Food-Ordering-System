using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Rate : Form
    {
        private int customerId;


        public Rate(int customerId)
        {
            InitializeComponent();
            this.customerId = customerId;

            rateBox.Items.Add("1 star");
            rateBox.Items.Add("2 stars");
            rateBox.Items.Add("3 stars");
            rateBox.Items.Add("4 stars");
            rateBox.Items.Add("5 stars");
            recBox.Items.Add("Yes");
            recBox.Items.Add("No");

            using (SqlConnection conn = new SqlConnection("Data Source=LAPTOP-N94SGIP2;Initial Catalog=Phase2;Integrated Security=True"))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT OrderID FROM DeliveryDetails WHERE CustomerID = @CustomerID", conn);
                    cmd.Parameters.AddWithValue("@CustomerID", customerId);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        orderBox.Items.Add(reader["OrderID"].ToString());
                    }

                    reader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading orders: " + ex.Message);
                }
            }
        }

       

        private void button1_Click(object sender, EventArgs e)
        {
            if (rateBox.SelectedItem == null || orderBox.SelectedItem == null || recBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a rating and an order before submitting.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int stars = int.Parse(rateBox.SelectedItem.ToString().Substring(0, 1));
            int selectedOrderId = int.Parse(orderBox.SelectedItem.ToString());

            using (SqlConnection conn = new SqlConnection("Data Source=LAPTOP-N94SGIP2;Initial Catalog=Phase2;Integrated Security=True"))
            {
                conn.Open();

                SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Rate WHERE OrderID = @OrderID AND CustomerID = @CustomerID", conn);
                checkCmd.Parameters.AddWithValue("@OrderID", selectedOrderId);
                checkCmd.Parameters.AddWithValue("@CustomerID", customerId);

                int count = (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    // Update existing record
                    SqlCommand updateCmd = new SqlCommand("UPDATE Rate SET Stars = @Stars WHERE OrderID = @OrderID AND CustomerID = @CustomerID", conn);
                    updateCmd.Parameters.AddWithValue("@Stars", stars);
                    updateCmd.Parameters.AddWithValue("@OrderID", selectedOrderId);
                    updateCmd.Parameters.AddWithValue("@CustomerID", customerId);
                    updateCmd.ExecuteNonQuery();
                }
                else
                {
                    // Insert new record
                    SqlCommand insertCmd = new SqlCommand("INSERT INTO Rate (CustomerID, OrderID, Stars) VALUES (@CustomerID, @OrderID, @Stars)", conn);
                    insertCmd.Parameters.AddWithValue("@CustomerID", customerId);
                    insertCmd.Parameters.AddWithValue("@OrderID", selectedOrderId);
                    insertCmd.Parameters.AddWithValue("@Stars", stars);
                    insertCmd.ExecuteNonQuery();
                }

                MessageBox.Show("Rating submitted successfully!");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            CustomerHomePage homeForm = new CustomerHomePage(customerId);
            homeForm.Show();
            this.Close();
        }
    }
}
