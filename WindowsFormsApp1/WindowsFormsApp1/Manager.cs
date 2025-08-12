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
    public partial class Manager : Form
    {
        public Manager()
        {


            InitializeComponent();
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-10519JR;Initial Catalog=Project2;Integrated Security=True");
            conn.Open();
            SqlCommand cmd = new SqlCommand("select * from Manager", conn);
            cmd.CommandType = CommandType.Text;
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




            reader.Close();
            conn.Close();
            dataGridView1.DataSource = t;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.AutoResizeColumns();


        }


       
    }

}
