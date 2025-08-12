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
    public partial class login_register_1 : Form
    {
        public login_register_1()
        {
            InitializeComponent();
            this.Size = new System.Drawing.Size(400, 500);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            ManagerLogin myForm2 = new ManagerLogin();
            myForm2.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            ManagerRegistration myForm3 = new ManagerRegistration();
            myForm3.Show();
        }
    }
}

