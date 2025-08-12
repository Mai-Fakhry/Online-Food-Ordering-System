using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp1
{
    public partial class ManagerLogin : Form
    {

        public ManagerLogin()
        {

            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=LAPTOP-N94SGIP2;Initial Catalog=Phase2;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Connection failed: " + ex.Message);
                    return;
                }

                string email = textBox1.Text.Trim();
                string password = textBox2.Text.Trim();

                if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SqlCommand cmd = new SqlCommand(@"SELECT ManagerID, RestID FROM Manager WHERE ManagerEmail=@email AND ManagerPassword=@password", conn))
                {
                    cmd.Parameters.Add("@email", SqlDbType.VarChar, 100).Value = email;
                    cmd.Parameters.Add("@password", SqlDbType.VarChar, 50).Value = password;

                    SqlDataReader r = cmd.ExecuteReader();
                    if (r.HasRows)
                    {
                        r.Read();
                        int managerID = r.GetInt32(0);
                        int restID = r.GetInt32(1);

                        MessageBox.Show("Manager logged in successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        ManagerHomePage view = new ManagerHomePage(managerID, restID);  
                        view.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("The username or password is incorrect.", "Validation Error", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
