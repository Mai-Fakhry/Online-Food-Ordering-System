using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Customer_Manager : Form
    {
        public Customer_Manager()
        {
            InitializeComponent();
            this.Size = new System.Drawing.Size(400, 500);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        //Manager
        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            login_register_1 managerForm = new login_register_1();
            managerForm.Show();


        }
        //Customer
        private void button2_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            login_register_2 customerForm = new login_register_2();
            customerForm.Show();
        }

        
    }
}
