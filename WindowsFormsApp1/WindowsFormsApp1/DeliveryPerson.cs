using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class DeliveryPerson : Form
    {
        string connStr = "Data Source=LAPTOP-N94SGIP2;Initial Catalog=Phase2;Integrated Security=True";
        HashSet<int> existingIds = new HashSet<int>();
        private readonly int _managerId;
        private readonly int restId;
        public DeliveryPerson(int managerId, int restId)
        {
            _managerId = managerId;
            this.restId = restId;
            InitializeComponent();
            LoadTable();
            dataGridView1.DefaultValuesNeeded += dataGridView1_DefaultValuesNeeded;
        }

        private void LoadTable()
        {
            string connStr = "Data Source=LAPTOP-N94SGIP2;Initial Catalog=Phase2;Integrated Security=True";
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT DeliveryID, DeliveryName, DeliveryPhoneNo FROM DeliveryPerson ORDER BY DeliveryID";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
            }

            existingIds.Clear();
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (!row.IsNewRow)
                {
                    if (int.TryParse(row.Cells["DeliveryID"].Value?.ToString(), out int id))
                    {
                        existingIds.Add(id);
                    }
                }
            }
        }

        private int GetNextAvailableId()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(DeliveryID), 0) FROM DeliveryPerson", conn);
                return (int)cmd.ExecuteScalar() + 1;
            }

        }

        private void dataGridView1_DefaultValuesNeeded(object sender, DataGridViewRowEventArgs e)
        {
            e.Row.Cells["DeliveryID"].Value = GetNextAvailableId();
            e.Row.Cells["DeliveryName"].Value = "New Delivery Person";
            e.Row.Cells["DeliveryPhoneNo"].Value = "0000000000";
        }

        private void btnAddRow_Click(object sender, EventArgs e)
        {
            var dt = (DataTable)dataGridView1.DataSource;
            var newRow = dt.NewRow();
            newRow["DeliveryID"] = GetNextAvailableId();
            newRow["DeliveryName"] = "New Delivery Person";
            newRow["DeliveryPhoneNo"] = "0000000000";
            dt.Rows.Add(newRow);
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                if (!int.TryParse(row.Cells["DeliveryID"].Value?.ToString(), out int id)) continue;
                string name = row.Cells["DeliveryName"].Value?.ToString();
                string phone = row.Cells["DeliveryPhoneNo"].Value?.ToString();

                if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(phone)) continue;
                if (existingIds.Contains(id)) continue; 

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO DeliveryPerson (DeliveryID, DeliveryName, DeliveryPhoneNo) VALUES (@id, @name, @phone)", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@phone", phone);

                    try
                    {
                        cmd.ExecuteNonQuery();
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("Insert Error: " + ex.Message);
                        return;
                    }
                }

                MessageBox.Show("New records inserted.");
                LoadTable();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to update.");
                return;
            }

            var row = dataGridView1.SelectedRows[0];
            if (!int.TryParse(row.Cells["DeliveryID"].Value?.ToString(), out int id) || !existingIds.Contains(id))
            {
                MessageBox.Show("Selected record is not valid for update.");
                return;
            }

            string newName = row.Cells["DeliveryName"].Value?.ToString();
            string newPhone = row.Cells["DeliveryPhoneNo"].Value?.ToString();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    @"UPDATE DeliveryPerson
              SET DeliveryName = @name, DeliveryPhoneNo = @phone
              WHERE DeliveryID = @id", conn);
                cmd.Parameters.AddWithValue("@name", newName);
                cmd.Parameters.AddWithValue("@phone", newPhone);
                cmd.Parameters.AddWithValue("@id", id);

                try
                {
                    int affected = cmd.ExecuteNonQuery();
                    MessageBox.Show(affected > 0 ? "Record updated." : "Update failed.");
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Update Error: " + ex.Message);
                }

                LoadTable();
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row to delete.");
                return;
            }

            var row = dataGridView1.SelectedRows[0];
            if (!int.TryParse(row.Cells["DeliveryID"].Value?.ToString(), out int id) || !existingIds.Contains(id))
            {
                MessageBox.Show("Selected record is not valid for deletion.");
                return;
            }

            var confirm = MessageBox.Show("Delete this record?", "Confirm", MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();


                    SqlCommand checkCmd = new SqlCommand("SELECT 1 FROM DeliveryPerson WHERE DeliveryID = @id", conn);
                    checkCmd.Parameters.AddWithValue("@id", id);
                    object result = checkCmd.ExecuteScalar();

                    if (result == null)
                    {
                        MessageBox.Show("Delivery person not found.");
                        return;
                    }

                    SqlCommand deleteCmd = new SqlCommand("DELETE FROM DeliveryPerson WHERE DeliveryID = @id", conn);
                    deleteCmd.Parameters.AddWithValue("@id", id);
                    deleteCmd.ExecuteNonQuery();

                    MessageBox.Show("Record deleted.");
                    LoadTable();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Delete Error: " + ex.Message);
            }
        }


    }
}
