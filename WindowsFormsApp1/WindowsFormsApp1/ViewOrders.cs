using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class ViewOrders : Form
    {
        private readonly int _managerId;
        private readonly int restId;
        private DataTable t = new DataTable();
        private DataTable deliveryPersons = new DataTable();

        public ViewOrders(int managerId, int restId)
        {
            InitializeComponent();
            _managerId = managerId;
            this.restId = restId;

            LoadOrders();
        }

        private void LoadOrders()
        {
            t.Clear();
            t.Columns.Clear();
            deliveryPersons.Clear();

            using (SqlConnection conn = new SqlConnection("Data Source=LAPTOP-N94SGIP2;Initial Catalog=Phase2;Integrated Security=True"))
            {
                conn.Open();

                SqlCommand dpCmd = new SqlCommand("SELECT DeliveryID, DeliveryName FROM DeliveryPerson", conn);
                SqlDataAdapter da = new SqlDataAdapter(dpCmd);
                da.Fill(deliveryPersons);

                SqlCommand cmd = new SqlCommand(@"
                    SELECT o.OrderID, o.ORDERDATE, o.ShippingStatus,
                           dd.DeliveryID, dd.CustomerID
                    FROM Orders o
                    LEFT JOIN DeliveryDetails dd ON o.OrderID = dd.OrderID AND dd.RestaurantID = @restId", conn);
                cmd.Parameters.AddWithValue("@restId", restId);

                SqlDataReader reader = cmd.ExecuteReader();

                t.Columns.Add("OrderID", typeof(int));
                t.Columns.Add("Date", typeof(DateTime));
                t.Columns.Add("ShippingStatus", typeof(string));
                t.Columns.Add("DeliveryID", typeof(int));
                t.Columns.Add("CustomerID", typeof(int)); 

                while (reader.Read())
                {
                    DataRow row = t.NewRow();
                    row["OrderID"] = reader["OrderID"];
                    row["Date"] = reader["ORDERDATE"];
                    row["ShippingStatus"] = reader["ShippingStatus"];
                    row["DeliveryID"] = reader["DeliveryID"] == DBNull.Value ? (object)DBNull.Value : reader["DeliveryID"];
                    row["CustomerID"] = reader["CustomerID"] == DBNull.Value ? (object)DBNull.Value : reader["CustomerID"];
                    t.Rows.Add(row);
                }

                reader.Close();
            }

            dataGridView1.DataSource = t;
            if (dataGridView1.Columns.Contains("ShippingStatus"))
                dataGridView1.Columns.Remove("ShippingStatus");

            DataGridViewComboBoxColumn statusCol = new DataGridViewComboBoxColumn
            {
                Name = "ShippingStatus",
                HeaderText = "Shipping Status",
                DataPropertyName = "ShippingStatus",
                Items = { "Preparing", "Pending", "Shipped", "Delivered", "Cancelled" }
            };
            dataGridView1.Columns.Insert(2, statusCol);

            if (dataGridView1.Columns.Contains("DeliveryID"))
                dataGridView1.Columns.Remove("DeliveryID");

            DataGridViewComboBoxColumn deliveryCol = new DataGridViewComboBoxColumn
            {
                Name = "DeliveryID",
                HeaderText = "Delivery Person",
                DataPropertyName = "DeliveryID",
                DisplayMember = "DeliveryName",
                ValueMember = "DeliveryID",
                DataSource = deliveryPersons
            };
            dataGridView1.Columns.Insert(3, deliveryCol);

            if (dataGridView1.Columns.Contains("CustomerID"))
                dataGridView1.Columns["CustomerID"].Visible = false;

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            dataGridView1.ReadOnly = false;
            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                col.ReadOnly = !(col.Name == "ShippingStatus" || col.Name == "DeliveryID");
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            dataGridView1.EndEdit(); 

            using (SqlConnection conn = new SqlConnection("Data Source=LAPTOP-N94SGIP2;Initial Catalog=Phase2;Integrated Security=True"))
            {
                conn.Open();

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.IsNewRow) continue;

                    int orderId = Convert.ToInt32(row.Cells["OrderID"].Value);
                    string newStatus = row.Cells["ShippingStatus"].Value?.ToString();
                    object deliveryIdObj = row.Cells["DeliveryID"].Value;
                    object customerIdObj = row.Cells["CustomerID"].Value;

                    bool parsedDeliveryId = int.TryParse(deliveryIdObj?.ToString(), out int deliveryId);
                    bool parsedCustomerId = int.TryParse(customerIdObj?.ToString(), out int customerId);

                    if (!string.IsNullOrEmpty(newStatus))
                    {
                        SqlCommand updateStatusCmd = new SqlCommand(
                            "UPDATE Orders SET ShippingStatus = @status WHERE OrderID = @id", conn);
                        updateStatusCmd.Parameters.AddWithValue("@status", newStatus);
                        updateStatusCmd.Parameters.AddWithValue("@id", orderId);
                        updateStatusCmd.ExecuteNonQuery();
                    }

                   
                    if (parsedDeliveryId && parsedCustomerId)
                    {
                        SqlCommand checkCmd = new SqlCommand(
                            "SELECT COUNT(*) FROM DeliveryDetails WHERE OrderID = @orderId AND RestaurantID = @restId", conn);
                        checkCmd.Parameters.AddWithValue("@orderId", orderId);
                        checkCmd.Parameters.AddWithValue("@restId", restId);

                        int exists = (int)checkCmd.ExecuteScalar();

                        if (exists > 0)
                        {
                            SqlCommand deleteCmd = new SqlCommand(
                                "DELETE FROM DeliveryDetails WHERE OrderID = @orderId AND RestaurantID = @restId AND CustomerID = @customerId", conn);
                            deleteCmd.Parameters.AddWithValue("@orderId", orderId);
                            deleteCmd.Parameters.AddWithValue("@restId", restId);
                            deleteCmd.Parameters.AddWithValue("@customerId", customerId);
                            deleteCmd.ExecuteNonQuery();
                        }

                        SqlCommand insertCmd = new SqlCommand(
                            "INSERT INTO DeliveryDetails (OrderID, CustomerID, RestaurantID, DeliveryID) VALUES (@orderId, @customerId, @restId, @deliveryId)", conn);
                        insertCmd.Parameters.AddWithValue("@orderId", orderId);
                        insertCmd.Parameters.AddWithValue("@customerId", customerId);
                        insertCmd.Parameters.AddWithValue("@restId", restId);
                        insertCmd.Parameters.AddWithValue("@deliveryId", deliveryId);
                        insertCmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Changes saved to database.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dataGridView1.ReadOnly = true;
            }
        }



        private void button3_Click(object sender, EventArgs e)
        {
            ManagerHomePage viewForm = new ManagerHomePage(_managerId, restId);
            viewForm.Show();
            this.Hide();
        }
    }
}
