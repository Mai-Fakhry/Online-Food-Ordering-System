using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;

namespace WindowsFormsApp1
{
    public partial class Customer : Form
    {
        public Customer()
        {
            InitializeComponent();
            SqlConnection conn = new SqlConnection("Data Source=LAPTOP-N94SGIP2;Initial Catalog=Phase2;Integrated Security=True");
            conn.Open();
            SqlCommand cmd = new SqlCommand("select * from Customer", conn);
            cmd.CommandType = CommandType.Text;
            SqlDataReader reader = cmd.ExecuteReader();
            DataTable t = new DataTable();
            t.Columns.Add("first");
            t.Columns.Add("last");
            t.Columns.Add("C_ID");
            t.Columns.Add("CustomerPassword");
            t.Columns.Add("City");
            t.Columns.Add("Street");
            t.Columns.Add("Apartment_no");
            t.Columns.Add("CustomerEmail");

            DataRow r;
            while (reader.Read())
            {
                r = t.NewRow();
                r["first"] = reader["Firstname"];
                r["last"] = reader["Lastname"];
                r["C_ID"] = reader["CustomerID"];
                r["CustomerPassword"] = reader["CustomerPassword"];
                r["City"] = reader["City"];
                r["Street"] = reader["Street"];
                r["Apartment_no"] = reader["Apartment_no"];
                r["CustomerEmail"] = reader["CustomerEmail"];
                t.Rows.Add(r);
            }
            reader.Close();
            conn.Close();
            dataGridView1.DataSource = t;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.AutoResizeColumns();


        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

    }
}
