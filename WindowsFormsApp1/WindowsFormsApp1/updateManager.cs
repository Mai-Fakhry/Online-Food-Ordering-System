using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class updateManager : Form
    {
        private readonly int _managerId;
        private readonly int restId;

        public updateManager(int managerId, int restId)
        {
            InitializeComponent();
            _managerId = managerId;

            updateBox.Items.AddRange(new string[]
            {
                "ManagerName", "ManagerEmail", "ManagerPassword", "RestID", "HireDate", "YearsOfWork"
            });
            this.restId = restId;
        }


        private void btnUpdateManager_Click(object sender, EventArgs e)
        {
            string selectedField = updateBox.SelectedItem?.ToString();
            string newValue = textUpdate.Text;

            if (string.IsNullOrWhiteSpace(selectedField) || string.IsNullOrWhiteSpace(newValue))
            {
                MessageBox.Show("Please select a field and enter a new value.");
                return;
            }

            // Validate field to prevent SQL injection
            List<string> allowedFields = new List<string>
            {
                "ManagerName", "ManagerEmail", "ManagerPassword", "RestID", "HireDate", "YearsOfWork"
            };
            if (!allowedFields.Contains(selectedField))
            {
                MessageBox.Show("Invalid field selected.");
                return;
            }

            using (SqlConnection conn = new SqlConnection("Data Source=LAPTOP-N94SGIP2;Initial Catalog=Phase2;Integrated Security=True"))
            {
                try
                {
                    conn.Open();
                    string sql = $"UPDATE Manager SET {selectedField} = @NewValue WHERE ManagerID = @ManagerID";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@ManagerID", _managerId);

                        // Handle specific data types
                        if (selectedField == "YearsOfWork" || selectedField == "RestID")
                        {
                            if (int.TryParse(newValue, out int intValue))
                                cmd.Parameters.AddWithValue("@NewValue", intValue);
                            else
                            {
                                MessageBox.Show("Please enter a valid number.");
                                return;
                            }
                        }
                        else if (selectedField == "HireDate")
                        {
                            if (DateTime.TryParse(newValue, out DateTime dateValue))
                                cmd.Parameters.AddWithValue("@NewValue", dateValue);
                            else
                            {
                                MessageBox.Show("Please enter a valid date (e.g., 2023-12-31).");
                                return;
                            }
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@NewValue", newValue);
                        }

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                            MessageBox.Show("Manager updated successfully.");
                        else
                            MessageBox.Show("Manager not found.");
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
            this.Hide();
            ManagerHomePage viewForm = new ManagerHomePage(_managerId, restId);
            viewForm.Show();
        }
    }
}
