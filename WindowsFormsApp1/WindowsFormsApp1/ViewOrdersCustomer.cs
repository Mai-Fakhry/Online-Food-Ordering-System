using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class ViewOrdersCustomer : Form
    {
        private int customerId;

        public ViewOrdersCustomer(int customerId)
        {
            InitializeComponent();
            this.customerId = customerId;

            LoadCustomerOrders();
        }

        private void LoadCustomerOrders()
        {
            string connectionString = "Data Source=LAPTOP-N94SGIP2;Initial Catalog=Phase2;Integrated Security=True";
            string query = @"
    SELECT 
        o.OrderID,
        p.ProductName,
        r.RestaurantName,
        d.DeliveryName,
        od.Quantity,                  
        o.ShippingStatus,
        o.ORDERDATE
    FROM DeliveryDetails dd
    JOIN Orders o ON dd.OrderID = o.OrderID
    JOIN OrderDetails od ON o.OrderID = od.OrderID
    JOIN Product p ON od.ProductID = p.ProductID
    JOIN Restaurant r ON od.RestaurantID = r.RestaurantID
    JOIN DeliveryPerson d ON dd.DeliveryID = d.DeliveryID
    WHERE dd.CustomerID = @CustomerID";


            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CustomerID", customerId);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dataGridView1.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading orders: " + ex.Message);
            }
        }
    }
 }
