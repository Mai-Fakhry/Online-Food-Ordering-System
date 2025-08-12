using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class ManagerHomePage : Form
    {
        private int managerId; 
        private int restId;
        public ManagerHomePage(int managerId, int restID)
        {
            InitializeComponent();
            this.restId = restID;
            this.managerId = managerId;
            this.Size = new System.Drawing.Size(900, 500);
            this.Load += new System.EventHandler(this.mainManager_Load); 
        }


        private void mainManager_Load(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection("Data Source=LAPTOP-N94SGIP2;Initial Catalog=Phase2;Integrated Security=True"))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Manager WHERE ManagerID = @managerId", conn);
                cmd.Parameters.AddWithValue("@managerId", managerId);
                SqlDataReader reader = cmd.ExecuteReader();
                DataTable t = new DataTable();
                t.Columns.Add("ManagerID");
                t.Columns.Add("ManagerName");
                t.Columns.Add("ManagerEmail");
                t.Columns.Add("ManagerPassword");
                t.Columns.Add("RestID");
                t.Columns.Add("HireDate");
                t.Columns.Add("YearsOfWork");

                DataRow r;
                while (reader.Read())
                {
                    r = t.NewRow();
                    r["ManagerID"] = reader["ManagerID"];
                    r["ManagerName"] = reader["ManagerName"];
                    r["ManagerEmail"] = reader["ManagerEmail"];
                    r["ManagerPassword"] = reader["ManagerPassword"];
                    r["RestID"] = reader["RestID"];
                    r["HireDate"] = reader["HireDate"];
                    r["YearsOfWork"] = reader["YearsOfWork"];

                    t.Rows.Add(r);
                }

                dataGridView1.DataSource = t;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                dataGridView1.ScrollBars = ScrollBars.None;

                dataGridView1.Width = dataGridView1.PreferredSize.Width;
                dataGridView1.Height = dataGridView1.PreferredSize.Height;

                reader.Close();
            }
        }




        private void btnViewRestaurants_Click(object sender, EventArgs e)
        {
            
            ViewRestaurantManager viewForm = new ViewRestaurantManager(managerId);
            viewForm.Show(); 
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            this.Hide();
            updateManager viewForm = new updateManager(managerId, restId);
            viewForm.Show(); 
        }

        private void btnDeleteManager_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection("Data Source=LAPTOP-N94SGIP2;Initial Catalog=Phase2;Integrated Security=True"))
            {
                try
                {
                    conn.Open();


                    SqlCommand getRestIdCmd = new SqlCommand("SELECT RestID FROM Manager WHERE ManagerID = @ManagerID", conn);
                    getRestIdCmd.Parameters.AddWithValue("@ManagerID", managerId);
                    object restIdObj = getRestIdCmd.ExecuteScalar();

                    if (restIdObj == null)
                    {
                        MessageBox.Show("Manager not found.");
                        return;
                    }

                    int restId = Convert.ToInt32(restIdObj);


                    SqlCommand deleteManager = new SqlCommand("DELETE FROM Manager WHERE ManagerID = @ManagerID", conn);
                    deleteManager.Parameters.AddWithValue("@ManagerID", managerId);
                    deleteManager.ExecuteNonQuery();

                    MessageBox.Show("Manager and associated data deleted successfully.");
                    Application.Exit(); 
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void btnRate_Click(object sender, EventArgs e)
        {
            Customer viewForm = new Customer();
            viewForm.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
           ViewOrders viewForm = new ViewOrders(managerId, restId);
            viewForm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
          AddProduct viewForm = new AddProduct(managerId, restId);
          viewForm.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Cuisine viewForm = new Cuisine(managerId, restId);
             viewForm.Show();
        }


        private void button4_Click(object sender, EventArgs e)
        {
            ViewProduct viewForm = new ViewProduct(managerId, restId);
            viewForm.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Hide();
           DeleteProduct viewForm = new DeleteProduct(managerId, restId);
            viewForm.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            
           DeliveryPerson viewForm = new DeliveryPerson(managerId, restId);
            viewForm.Show();
        }
    }
}
