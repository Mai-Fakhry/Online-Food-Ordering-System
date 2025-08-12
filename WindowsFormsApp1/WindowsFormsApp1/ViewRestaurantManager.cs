using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class ViewRestaurantManager : Form
    {
        private readonly int _managerId;
        private readonly string connectionString = "Data Source=LAPTOP-N94SGIP2;Initial Catalog=Phase2;Integrated Security=True";

        // Dictionary to keep track of original keys
        private Dictionary<DataGridViewRow, (int id, string phone, string location)> originalKeys = new Dictionary<DataGridViewRow, (int id, string phone, string location)>();

        public ViewRestaurantManager(int managerId)
        {
            InitializeComponent();
            _managerId = managerId;

            LoadManagerRestaurantData(_managerId);
            dataGridView1.DefaultValuesNeeded += dataGridView1_DefaultValuesNeeded;
        }

        private void LoadManagerRestaurantData(int managerId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        R.RestaurantID,
                        R.RestaurantName,
                        E.RestaurantPhonenumber,
                        E.RestaurantLocation
                    FROM Restaurant R
                    JOIN Manager M ON R.RestaurantID = M.RestID
                    LEFT JOIN RestaurantExpansion E ON R.RestaurantID = E.RestaurantID
                    WHERE M.ManagerID = @ManagerID
                    ORDER BY R.RestaurantID;";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@ManagerID", managerId);

                DataTable table = new DataTable();
                adapter.Fill(table);

                dataGridView1.DataSource = table;

                dataGridView1.Columns["RestaurantID"].ReadOnly = true;
                dataGridView1.Columns["RestaurantName"].ReadOnly = true;

                dataGridView1.ReadOnly = false;
                dataGridView1.AllowUserToAddRows = true;
            }


            originalKeys.Clear();
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (!row.IsNewRow)
                {
                    int id = Convert.ToInt32(row.Cells["RestaurantID"].Value);
                    string phone = row.Cells["RestaurantPhonenumber"].Value?.ToString();
                    string location = row.Cells["RestaurantLocation"].Value?.ToString();
                    originalKeys[row] = (id, phone, location);
                }
            }
        }

        private void dataGridView1_DefaultValuesNeeded(object sender, DataGridViewRowEventArgs e)
        {
            int restaurantId = 1;
            string restaurantName = "New Restaurant";

            if (e.Row.Index > 0)
            {
                var previousRow = dataGridView1.Rows[e.Row.Index - 2];
                if (previousRow.Cells["RestaurantID"].Value != null)
                {
                    restaurantId = Convert.ToInt32(previousRow.Cells["RestaurantID"].Value);
                }
                if (previousRow.Cells["RestaurantName"].Value != null)
                {
                    restaurantName = previousRow.Cells["RestaurantName"].Value.ToString();
                }
            }

            e.Row.Cells["RestaurantID"].Value = restaurantId;
            e.Row.Cells["RestaurantName"].Value = restaurantName;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count > 1)
            {
                var newRow = dataGridView1.Rows[dataGridView1.Rows.Count - 2];

                if (newRow.Cells["RestaurantID"].Value == null ||
                    newRow.Cells["RestaurantName"].Value == null ||
                    string.IsNullOrWhiteSpace(newRow.Cells["RestaurantName"].Value.ToString()) ||
                    newRow.Cells["RestaurantPhonenumber"].Value == null ||
                    newRow.Cells["RestaurantLocation"].Value == null)
                {
                    MessageBox.Show("Please fill in all fields.");
                    return;
                }

                int restaurantId = Convert.ToInt32(newRow.Cells["RestaurantID"].Value);
                string restaurantPhone = newRow.Cells["RestaurantPhonenumber"].Value.ToString();
                string restaurantLocation = newRow.Cells["RestaurantLocation"].Value.ToString();

                if (string.IsNullOrWhiteSpace(restaurantPhone))
                {
                    MessageBox.Show("Please provide a valid phone number.");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
                        INSERT INTO RestaurantExpansion (RestaurantID, RestaurantPhonenumber, RestaurantLocation)
                        VALUES (@RestaurantID, @RestaurantPhonenumber, @RestaurantLocation);";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@RestaurantID", restaurantId);
                    cmd.Parameters.AddWithValue("@RestaurantPhonenumber", restaurantPhone);
                    cmd.Parameters.AddWithValue("@RestaurantLocation", restaurantLocation);

                    conn.Open();
                    try
                    {
                        cmd.ExecuteNonQuery();
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("SQL Error: " + ex.Message);
                        return;
                    }
                }

                LoadManagerRestaurantData(_managerId);
            }
            else
            {
                MessageBox.Show("No new row to add.");
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to update.");
                return;
            }

            DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

            if (!originalKeys.TryGetValue(selectedRow, out var originalKey))
            {
                MessageBox.Show("Original key data not found. Please reload the form.");
                return;
            }

            string newPhone = selectedRow.Cells["RestaurantPhonenumber"].EditedFormattedValue?.ToString();
            string newLocation = selectedRow.Cells["RestaurantLocation"].EditedFormattedValue?.ToString();

            if (string.IsNullOrWhiteSpace(newPhone) || string.IsNullOrWhiteSpace(newLocation))
            {
                MessageBox.Show("Please fill in both phone number and location.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    UPDATE RestaurantExpansion
                    SET RestaurantPhonenumber = @NewPhone,
                        RestaurantLocation = @NewLocation
                    WHERE RestaurantID = @Id
                      AND RestaurantPhonenumber = @OldPhone
                      AND RestaurantLocation = @OldLocation;";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@NewPhone", newPhone);
                cmd.Parameters.AddWithValue("@NewLocation", newLocation);
                cmd.Parameters.AddWithValue("@Id", originalKey.id);
                cmd.Parameters.AddWithValue("@OldPhone", originalKey.phone);
                cmd.Parameters.AddWithValue("@OldLocation", originalKey.location);

                conn.Open();
                try
                {
                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Restaurant info updated successfully.");
                    }
                    else
                    {
                        MessageBox.Show("Update failed. The original entry may not exist.");
                    }
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627)
                    {
                        MessageBox.Show("Update failed: duplicate entry with this phone and location.");
                    }
                    else
                    {
                        MessageBox.Show("SQL Error: " + ex.Message);
                    }
                }

                LoadManagerRestaurantData(_managerId);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to delete.");
                return;
            }

            DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

            if (!originalKeys.TryGetValue(selectedRow, out var originalKey))
            {
                MessageBox.Show("Original key data not found. Please reload the form.");
                return;
            }

            var confirmResult = MessageBox.Show("Are you sure you want to delete this entry?", "Confirm Deletion", MessageBoxButtons.YesNo);
            if (confirmResult == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
                        DELETE FROM RestaurantExpansion
                        WHERE RestaurantID = @RestaurantID
                          AND RestaurantPhonenumber = @RestaurantPhonenumber
                          AND RestaurantLocation = @RestaurantLocation;";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@RestaurantID", originalKey.id);
                    cmd.Parameters.AddWithValue("@RestaurantPhonenumber", originalKey.phone);
                    cmd.Parameters.AddWithValue("@RestaurantLocation", originalKey.location);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                dataGridView1.Rows.Remove(selectedRow);
                LoadManagerRestaurantData(_managerId);
            }
        }

        
    }
}
