using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace OrderDetaiWindowsFormsApp1ls
{
    public partial class Order : Form
    {
        private int customerId;

        public Order(int customerId)
        {
            InitializeComponent();
            this.Load += new EventHandler(Form10_Load);
            comboBoxRestaurant.SelectedIndexChanged += ComboBoxRestaurant_SelectedIndexChanged;
            this.customerId = customerId;
        }

        private void Form10_Load(object sender, EventArgs e)
        {
           
            listBox2.Items.AddRange(new string[] { "Credit Card", "PayPal", "Cash", "Bank Transfer" });

            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.RowHeadersVisible = false;

            
            SetUpDataGridViewColumns();

           
            LoadRestaurantData();
        }

        private void SetUpDataGridViewColumns()
        {
            var selectColumn = new DataGridViewCheckBoxColumn()
            {
                Name = "Select",
                HeaderText = "",
                Width = 20,
                ReadOnly = false
            };
            dataGridView1.Columns.Add(selectColumn);

            var idColumn = new DataGridViewTextBoxColumn()
            {
                Name = "ProductID",
                HeaderText = "Product ID",
                Visible = false,
                ReadOnly = true
            };
            dataGridView1.Columns.Add(idColumn);

            var nameColumn = new DataGridViewTextBoxColumn()
            {
                Name = "ProductName",
                HeaderText = "Product Name",
                Width = 150,
                ReadOnly = true
            };
            dataGridView1.Columns.Add(nameColumn);

            var priceColumn = new DataGridViewTextBoxColumn()
            {
                Name = "Price",
                HeaderText = "Price",
                Width = 80,
                ReadOnly = true
            };
            dataGridView1.Columns.Add(priceColumn);

            var qtyColumn = new DataGridViewTextBoxColumn()
            {
                Name = "Quantity",
                HeaderText = "Quantity",
                Width = 60,
                ReadOnly = false
            };
            dataGridView1.Columns.Add(qtyColumn);


            dataGridView1.CellValueChanged += DataGridView1_CellValueChanged;
            dataGridView1.CurrentCellDirtyStateChanged += DataGridView1_CurrentCellDirtyStateChanged;
        }

        private void LoadRestaurantData()
        {
            using (SqlConnection con = new SqlConnection("Data Source=LAPTOP-N94SGIP2;Initial Catalog=Phase2;Integrated Security=True"))
            {
                con.Open();

                SqlCommand cmdRestaurant = new SqlCommand("SELECT RestaurantID, RestaurantName FROM Restaurant", con);
                SqlDataReader r1 = cmdRestaurant.ExecuteReader();
                while (r1.Read())
                    comboBoxRestaurant.Items.Add(r1["RestaurantID"] + " - " + r1["RestaurantName"]);
                r1.Close();

                SqlCommand cmdAddress = new SqlCommand("SELECT City, Street, Apartment_no FROM Customer WHERE CustomerID = 1", con);
                SqlDataReader r2 = cmdAddress.ExecuteReader();
                if (r2.Read())
                {
                    string address = $"{r2["Street"]}, Apt {r2["Apartment_no"]}, {r2["City"]}";
                    comboBoxAddress.Items.Add(address);
                    comboBoxAddress.SelectedIndex = 0;
                }
                r2.Close();
            }
        }

        private void ComboBoxRestaurant_SelectedIndexChanged(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();

            if (comboBoxRestaurant.SelectedItem == null) return;

            int restaurantID = int.Parse(comboBoxRestaurant.SelectedItem.ToString().Split('-')[0].Trim());

            LoadProducts(restaurantID);
        }

        private void LoadProducts(int restaurantID)
        {
            using (SqlConnection con = new SqlConnection("Data Source=LAPTOP-N94SGIP2;Initial Catalog=Phase2;Integrated Security=True"))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(@"
                SELECT p.ProductID, p.ProductName, p.Price
                FROM Product p
                INNER JOIN Consistsof c ON p.ProductID = c.ProductID
                WHERE c.RestID = @RestID", con);
                cmd.Parameters.AddWithValue("@RestID", restaurantID);

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {

                    decimal price = reader["Price"] != DBNull.Value ? (decimal)reader["Price"] : 0;
                    dataGridView1.Rows.Add(false, reader["ProductID"], reader["ProductName"], price, 1);
                }
                reader.Close();
            }
        }

        private void DataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && (e.ColumnIndex == dataGridView1.Columns["Quantity"].Index || e.ColumnIndex == dataGridView1.Columns["Select"].Index))
            {
                UpdateTotalPrice();
            }
        }

        private void DataGridView1_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dataGridView1.IsCurrentCellDirty)
            {
                dataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void UpdateTotalPrice()
        {
            decimal totalPrice = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                bool isSelected = row.Cells["Select"].Value != null && (bool)row.Cells["Select"].Value;
                if (isSelected)
                {
                    int quantity = Convert.ToInt32(row.Cells["Quantity"].Value);
                    decimal price = Convert.ToDecimal(row.Cells["Price"].Value);

                    if (quantity <= 0)
                    {
                        MessageBox.Show("Quantity must be greater than zero.");
                        return;
                    }

                    totalPrice += price * quantity;
                }
            }

            labelTotalPrice.Text = "Total Price: " + totalPrice.ToString("C");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBoxRestaurant.SelectedItem == null ||
                listBox2.SelectedItem == null ||
                comboBoxAddress.SelectedItem == null ||
                string.IsNullOrWhiteSpace(textBoxPhone.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            string phoneNumber = textBoxPhone.Text.Trim();
            if (phoneNumber.Length != 11 || !long.TryParse(phoneNumber, out _))
            {
                MessageBox.Show("Please enter a valid 11-digit phone number.");
                return;
            }

            List<(int productID, int quantity, decimal price)> selectedProducts = new List<(int, int, decimal)>();
            decimal totalPrice = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                bool isSelected = row.Cells["Select"].Value != null && (bool)row.Cells["Select"].Value;
                if (isSelected)
                {
                    int productID = Convert.ToInt32(row.Cells["ProductID"].Value);
                    int quantity = Convert.ToInt32(row.Cells["Quantity"].Value);
                    decimal price = Convert.ToDecimal(row.Cells["Price"].Value);

                    if (quantity <= 0)
                    {
                        MessageBox.Show("Quantity must be greater than zero.");
                        return;
                    }

                    selectedProducts.Add((productID, quantity, price));


                    totalPrice += price * quantity;
                }
            }

            if (selectedProducts.Count == 0)
            {
                MessageBox.Show("Please select at least one product.");
                return;
            }

            labelTotalPrice.Text = "Total Price: " + totalPrice.ToString("C");

            int restaurantID = int.Parse(comboBoxRestaurant.SelectedItem.ToString().Split('-')[0].Trim());
            string paymentMethod = listBox2.SelectedItem.ToString();
            SaveOrderDetails(restaurantID, paymentMethod, selectedProducts, phoneNumber);
        }

        private void SaveOrderDetails(int restaurantID, string paymentMethod, List<(int productID, int quantity, decimal price)> selectedProducts, string phoneNumber)
        {
            using (SqlConnection con = new SqlConnection("Data Source=LAPTOP-N94SGIP2;Initial Catalog=Phase2;Integrated Security=True"))
            {
                try
                {
                    con.Open();

                    SqlCommand getMaxOrderId = new SqlCommand("SELECT ISNULL(MAX(OrderID), 0) + 1 FROM Orders", con);
                    int orderID = (int)getMaxOrderId.ExecuteScalar();

                    SqlCommand insertOrder = new SqlCommand("INSERT INTO Orders (OrderID, ORDERDATE) VALUES (@OrderID, GETDATE())", con);
                    insertOrder.Parameters.AddWithValue("@OrderID", orderID);
                    insertOrder.ExecuteNonQuery();

                    SqlCommand insertPayment = new SqlCommand("INSERT INTO PaymentMethod (OrderID, Paymentmethod) VALUES (@OrderID, @Method)", con);
                    insertPayment.Parameters.AddWithValue("@OrderID", orderID);
                    insertPayment.Parameters.AddWithValue("@Method", paymentMethod);
                    insertPayment.ExecuteNonQuery();

                    foreach (var item in selectedProducts)
                    {
                        SqlCommand insertDetails = new SqlCommand("INSERT INTO OrderDetails (RestaurantID, ProductID, OrderID, Quantity) VALUES (@RestID, @ProdID, @OrderID, @Qty)", con);
                        insertDetails.Parameters.AddWithValue("@RestID", restaurantID);
                        insertDetails.Parameters.AddWithValue("@ProdID", item.productID);
                        insertDetails.Parameters.AddWithValue("@OrderID", orderID);
                        insertDetails.Parameters.AddWithValue("@Qty", item.quantity);
                        insertDetails.ExecuteNonQuery();
                    }

                    SqlCommand insertPhone = new SqlCommand(@"
                    INSERT INTO CustomersPhone (FK_CustomerID, CustomerPhonenum) 
                    VALUES (1, @Phone)", con);
                    insertPhone.Parameters.AddWithValue("@Phone", phoneNumber);
                    insertPhone.ExecuteNonQuery();

                    int deliveryID = 1;  
                    SqlCommand insertDeliveryDetails = new SqlCommand(@"
                    INSERT INTO DeliveryDetails (OrderID, CustomerID, RestaurantID, DeliveryID)
                    VALUES (@OrderID, @CustomerID, @RestaurantID, @DeliveryID)", con);
                    insertDeliveryDetails.Parameters.AddWithValue("@OrderID", orderID);
                    insertDeliveryDetails.Parameters.AddWithValue("@CustomerID", customerId);
                    insertDeliveryDetails.Parameters.AddWithValue("@RestaurantID", restaurantID);
                    insertDeliveryDetails.Parameters.AddWithValue("@DeliveryID", deliveryID);
                    insertDeliveryDetails.ExecuteNonQuery();

                    MessageBox.Show("Order successfully inserted!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
    }
}
