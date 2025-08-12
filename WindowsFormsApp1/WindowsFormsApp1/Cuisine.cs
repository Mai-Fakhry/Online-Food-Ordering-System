using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Cuisine : Form
    {
        DataTable t = new DataTable();
        int currentManagerRestID; 


        public Cuisine(int managerId, int currentManagerRestID)
        {
            InitializeComponent();
            this.currentManagerRestID = currentManagerRestID; 
            LoadData(); 
        }

        private void LoadData()
        {
            string connectionString = "Data Source=LAPTOP-N94SGIP2;Initial Catalog=Phase2;Integrated Security=True";
            string query = @"
                SELECT DISTINCT c.CuisineID, c.CusinineName
                FROM Cuisine c
                JOIN Consistsof rc ON c.CuisineID = rc.CuisineID
                WHERE rc.RestID = @RestID"; 

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter dataAdapter = new SqlDataAdapter(query, conn);
                dataAdapter.SelectCommand.Parameters.AddWithValue("@RestID", currentManagerRestID);
                t.Clear();
                dataAdapter.Fill(t);
            }

          
            dataGridView1.DataSource = t;

            dataGridView1.AutoResizeColumns();
        }



       
        private void UpdateDatabase()
        {
            string connectionString = "Data Source=LAPTOP-N94SGIP2;Initial Catalog=Phase2;Integrated Security=True";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                foreach (DataRow row in t.Rows)
                {

                    if (row.RowState == DataRowState.Modified)
                    {
                        try
                        {
                            string query = @"
                                UPDATE Cuisine
                                SET CusinineName = @CusinineName
                                WHERE CuisineID = @CuisineID";

                            using (SqlCommand cmd = new SqlCommand(query, conn))
                            {

                                cmd.Parameters.AddWithValue("@CuisineID", row["CuisineID"]);
                                cmd.Parameters.AddWithValue("@CusinineName", row["CusinineName"]);

                                cmd.ExecuteNonQuery();
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error updating cuisine: " + ex.Message);
                        }
                    }
                }
            }


            LoadData();
            MessageBox.Show("Data updated successfully.");
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            UpdateDatabase();
        }
    }
}

