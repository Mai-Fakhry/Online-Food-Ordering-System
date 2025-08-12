using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using OrderDetaiWindowsFormsApp1ls;

namespace WindowsFormsApp1
{
    public partial class ViewRestaurantCustomer : Form
    {
        private int customerId;

        public ViewRestaurantCustomer(int customerId)
        {
            InitializeComponent();
            this.customerId = customerId;
            LoadRestaurantData();
        }

        private void LoadRestaurantData()
        {
            SqlConnection conn = new SqlConnection("Data Source=LAPTOP-N94SGIP2;Initial Catalog=Phase2;Integrated Security=True");
            conn.Open();
            SqlCommand cmd = new SqlCommand("select RestaurantID, RestaurantName from Restaurant", conn);
            cmd.CommandType = CommandType.Text;
            SqlDataReader reader = cmd.ExecuteReader();
            DataTable t = new DataTable();
            t.Columns.Add("Restaurant ID");
            t.Columns.Add("Restaurant Name");

            DataRow r;
            while (reader.Read())
            {
                r = t.NewRow();
                r["Restaurant ID"] = reader["RestaurantID"];
                r["Restaurant Name"] = reader["RestaurantName"];
                t.Rows.Add(r);
            }
            reader.Close();
            conn.Close();

            dataGridView1.DataSource = t;
            dataGridView1.Dock = DockStyle.Fill;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            CustomerHomePage viewForm = new CustomerHomePage(customerId);
            viewForm.Show();
            this.Hide();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            Order viewForm = new Order(customerId);
            viewForm.Show();
            

        }
    }
}
