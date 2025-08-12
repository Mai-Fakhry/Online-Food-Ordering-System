using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class UpdateCustomer : Form
    {
        private int customerId;

        public UpdateCustomer(int customerId)
        {
            InitializeComponent();
            this.customerId = customerId;

            // Populate the update options dropdown
            updateBox.Items.AddRange(new string[]
            {
                "Firstname",
                "Lastname",
                "CustomerPassword",
                "City",
                "Street",
                "Apartment_no",
                "CustomerEmail"
            });
        }

        private void updateAcc_Load(object sender, EventArgs e)
        {
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string selectedField = updateBox.SelectedItem?.ToString();
            string newValue = textUpdate.Text.Trim();

            if (string.IsNullOrEmpty(selectedField) || string.IsNullOrEmpty(newValue))
            {
                MessageBox.Show("Please select a field and enter a new value.");
                return;
            }

            // Prevent updating restricted fields (like ID)
            List<string> validFields = new List<string>
            {
                "Firstname", "Lastname", "CustomerPassword", "City", "Street", "Apartment_no", "CustomerEmail"
            };

            if (!validFields.Contains(selectedField))
            {
                MessageBox.Show("Invalid field selected.");
                return;
            }

            using (SqlConnection conn = new SqlConnection("Data Source=LAPTOP-N94SGIP2;Initial Catalog=Phase2;Integrated Security=True"))
            {
                try
                {
                    conn.Open();

                    string sql = $"UPDATE Customer SET {selectedField} = @NewValue WHERE CustomerID = @CustomerID";
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    // Handle Apartment_no as an integer field
                    if (selectedField == "Apartment_no")
                    {
                        if (!int.TryParse(newValue, out int apartmentNumber))
                        {
                            MessageBox.Show("Please enter a valid number for Apartment_no.");
                            return;
                        }
                        cmd.Parameters.AddWithValue("@NewValue", apartmentNumber);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@NewValue", newValue);
                    }

                    cmd.Parameters.AddWithValue("@CustomerID", customerId);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Account updated successfully!");
                    }
                    else
                    {
                        MessageBox.Show("Update failed. Customer not found.");
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CustomerHomePage viewForm = new CustomerHomePage(customerId);
            viewForm.Show();
            this.Hide();
        }
    }
}
