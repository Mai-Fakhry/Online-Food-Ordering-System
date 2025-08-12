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
    public partial class AddProduct : Form
    {
        private readonly int _managerId;
        private readonly int restId;

        public AddProduct(int managerId, int restId)
        {
            InitializeComponent();
            _managerId = managerId;
            this.restId = restId;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string ProductName = textBox1.Text.Trim();
            string Availability = textBox2.Text.Trim();
            string Price = textBox3.Text.Trim();
            string Description = textBox4.Text.Trim();

            if (string.IsNullOrEmpty(ProductName))
            {
                MessageBox.Show("Please fill in all required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SqlConnection con = new SqlConnection("Data Source=LAPTOP-N94SGIP2;Initial Catalog=Phase2;Integrated Security=True");

            try
            {
                con.Open();


                int cuisineID = 0;
                string getCuisineQuery = "SELECT CuisineID FROM Consistsof WHERE RestID = @RestID";
                using (SqlCommand getCuisineCmd = new SqlCommand(getCuisineQuery, con))
                {
                    getCuisineCmd.Parameters.AddWithValue("@RestID", restId);
                    object result = getCuisineCmd.ExecuteScalar();
                    if (result != null)
                        cuisineID = Convert.ToInt32(result);
                    else
                        throw new Exception("Cuisine ID not found for this restaurant.");
                }


                int newProductID = 1;
                string getMaxIdQuery = "SELECT ISNULL(MAX(ProductID), 0) + 1 FROM Product";
                using (SqlCommand getMaxIdCmd = new SqlCommand(getMaxIdQuery, con))
                {
                    newProductID = (int)getMaxIdCmd.ExecuteScalar();
                }

                
                string insertProductQuery = "INSERT INTO Product (ProductID, ProductName, Availability, Price, Description,CuisineID) " +
                                            "VALUES (@ProductID, @ProductName, @Availability, @Price, @Description,@CuisineID)";
                using (SqlCommand cmd = new SqlCommand(insertProductQuery, con))
                {
                    cmd.Parameters.AddWithValue("@ProductID", newProductID);
                    cmd.Parameters.AddWithValue("@ProductName", ProductName);
                    cmd.Parameters.AddWithValue("@Availability", Availability);
                    cmd.Parameters.AddWithValue("@Price", Price);
                    cmd.Parameters.AddWithValue("@Description", Description);
                    cmd.Parameters.AddWithValue("@CuisineID", cuisineID);
                    cmd.ExecuteNonQuery();
                }

                string insertConsistsofQuery = "INSERT INTO Consistsof (ProductID, CuisineID, RestID) VALUES (@ProductID, @CuisineID, @RestID)";
                using (SqlCommand cmd = new SqlCommand(insertConsistsofQuery, con))
                {
                    cmd.Parameters.AddWithValue("@ProductID", newProductID);
                    cmd.Parameters.AddWithValue("@CuisineID", cuisineID);
                    cmd.Parameters.AddWithValue("@RestID", restId);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Product added and linked to restaurant successfully!");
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
            ManagerHomePage viewForm = new ManagerHomePage(_managerId, restId);
            viewForm.Show();
            this.Hide();
        }
    }
}
