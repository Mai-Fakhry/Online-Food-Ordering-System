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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp1
{
    public partial class DeleteProduct : Form
    {
        private readonly int _managerId;
        private readonly int restID;
        public DeleteProduct(int managerId, int restID)
        {
            InitializeComponent();
            _managerId = managerId;
            this.restID = restID;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string ProductID = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(ProductID))
            {
                MessageBox.Show("Please enter the Product ID to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SqlConnection con = new SqlConnection("Data Source=LAPTOP-N94SGIP2;Initial Catalog=Phase2;Integrated Security=True");

            try
            {
                con.Open();


                string deleteOrderDetails = "DELETE FROM OrderDetails WHERE ProductID = @ProductID";
                SqlCommand cmdOrderDetails = new SqlCommand(deleteOrderDetails, con);
                cmdOrderDetails.Parameters.AddWithValue("@ProductID", ProductID);
                cmdOrderDetails.ExecuteNonQuery();


                string deleteConsistsof = "DELETE FROM Consistsof WHERE ProductID = @ProductID";
                SqlCommand cmdConsistsof = new SqlCommand(deleteConsistsof, con);
                cmdConsistsof.Parameters.AddWithValue("@ProductID", ProductID);
                cmdConsistsof.ExecuteNonQuery();


                string deleteProduct = "DELETE FROM Product WHERE ProductID = @ProductID";
                SqlCommand cmdProduct = new SqlCommand(deleteProduct, con);
                cmdProduct.Parameters.AddWithValue("@ProductID", ProductID);
                int rowsAffected = cmdProduct.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Product and all related data deleted successfully!");
                }
                else
                {
                    MessageBox.Show("No product found with the given ID.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            ManagerHomePage view = new ManagerHomePage(_managerId, restID);
            view.Show();
        }
    }
}

