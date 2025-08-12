using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class ViewProduct : Form
    {
        DataTable t = new DataTable();
        int currentManagerRestID;
        private int managerId;

        public ViewProduct(int managerId, int currentManagerRestID)

        {

            InitializeComponent();

            this.currentManagerRestID = currentManagerRestID; 

            LoadData();
            this.managerId = managerId;
        }

        private void dataGrideView1_CellContentClick(object sender, EventArgs e) { }
        private void LoadData()
        {
            string connectionString = "Data Source=LAPTOP-N94SGIP2;Initial Catalog=Phase2;Integrated Security=True";
            string query = @"
                SELECT p.ProductID, p.ProductName, p.Availability, p.Description, p.CuisineID
                FROM Product p
                JOIN Consistsof c ON p.ProductID = c.ProductID
                WHERE p.Availability = 1 AND c.RestID = @RestID";  // Filter by the manager's restaurant ID

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter dataAdapter = new SqlDataAdapter(query, conn);
                dataAdapter.SelectCommand.Parameters.AddWithValue("@RestID", currentManagerRestID);
                t.Clear();
                // Load data into DataTable
                dataAdapter.Fill(t);
            }

            // Bind data to DataGridView
            dataGridView1.DataSource = t;

            // Disable editing of ProductID column
            dataGridView1.Columns["ProductID"].ReadOnly = true;

        }


        private void button1_Click(object sender, EventArgs e)
        {
            UpdateDatabase(); // Call method to update the database with changes from the DataGridView
        }

        private void UpdateDatabase()
        {
            string connectionString = "Data Source=LAPTOP-N94SGIP2;Initial Catalog=Phase2;Integrated Security=True";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                foreach (DataRow row in t.Rows)
                {
                    // Only update rows that have been modified
                    if (row.RowState == DataRowState.Modified)
                    {
                        try
                        {
                            string query = @"
                                UPDATE Product
                                SET ProductName = @ProductName, 
                                    Availability = @Availability, 
                                    Description = @Description
                                WHERE ProductID = @ProductID";

                            using (SqlCommand cmd = new SqlCommand(query, conn))
                            {
                                // Add parameters to the query
                                cmd.Parameters.AddWithValue("@ProductID", row["ProductID"]);
                                cmd.Parameters.AddWithValue("@ProductName", row["ProductName"]);
                                cmd.Parameters.AddWithValue("@Availability", row["Availability"]);
                                cmd.Parameters.AddWithValue("@Description", row["Description"]);

                                // Execute the query
                                cmd.ExecuteNonQuery();
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error updating product: " + ex.Message);
                        }
                    }
                }
            }

            // Reload data to reflect changes
            LoadData();
            MessageBox.Show("Data updated successfully.");
        }
    }
}