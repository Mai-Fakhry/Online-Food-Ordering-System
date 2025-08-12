using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp1
{
    public partial class ManagerRegistration : Form
    {

        public ManagerRegistration()
        {
            InitializeComponent();
            this.Size = new System.Drawing.Size(400, 500);
        }
        private void label1_Click_1(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void textBox5_TextChanged(object sender, EventArgs e) { }
        private void textBox6_TextChanged(object sender, EventArgs e) { }

        private void button1_Click(object sender, EventArgs e)
        {
            string managerName = textBox1.Text.Trim();
            string managerEmail = textBox2.Text.Trim();
            string managerPassword = textBox3.Text.Trim();
            string restID = textBox4.Text.Trim();
            string hireDate = textBox5.Text.Trim();
            string yearsOfWork = textBox6.Text.Trim();

            if (string.IsNullOrWhiteSpace(managerName) || string.IsNullOrWhiteSpace(managerEmail) ||
                string.IsNullOrWhiteSpace(managerPassword) || string.IsNullOrWhiteSpace(restID) ||
                string.IsNullOrWhiteSpace(yearsOfWork))
            {
                MessageBox.Show("Please fill in all required fields.");
                return;
            }

            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(managerEmail, emailPattern))
            {
                MessageBox.Show("Please enter a valid email address.");
                return;
            }

            string datePattern = @"^\d{2}/\d{2}/\d{4}$";
            if (!string.IsNullOrWhiteSpace(hireDate) && !Regex.IsMatch(hireDate, datePattern))
            {
                MessageBox.Show("Please enter a valid Hire Date in the format 'dd/MM/yyyy'.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection("Data Source=LAPTOP-N94SGIP2;Initial Catalog=Phase2;Integrated Security=True"))
                {
                    conn.Open();

                   
                    int newManagerID = 1;
                    SqlCommand cmdGetMaxId = new SqlCommand("SELECT ISNULL(MAX(ManagerID), 0) FROM Manager", conn);
                    object result = cmdGetMaxId.ExecuteScalar();
                    if (result != null)
                    {
                        newManagerID = Convert.ToInt32(result) + 1;
                    }

                    SqlCommand cmdInsert = new SqlCommand(
                        @"INSERT INTO Manager (ManagerID, ManagerName, ManagerEmail, ManagerPassword, RestID, HireDate, YearsOfWork) 
                          VALUES (@ManagerID, @Name, @Email, @Password, @RestID, @HireDate, @YearsOfWork)", conn);

                    cmdInsert.Parameters.AddWithValue("@ManagerID", newManagerID);
                    cmdInsert.Parameters.AddWithValue("@Name", managerName);
                    cmdInsert.Parameters.AddWithValue("@Email", managerEmail);
                    cmdInsert.Parameters.AddWithValue("@Password", managerPassword);
                    cmdInsert.Parameters.AddWithValue("@RestID", restID);
                    cmdInsert.Parameters.AddWithValue("@HireDate", string.IsNullOrWhiteSpace(hireDate) ? (object)DBNull.Value : hireDate);
                    cmdInsert.Parameters.AddWithValue("@YearsOfWork", yearsOfWork);

                    cmdInsert.ExecuteNonQuery();

                    MessageBox.Show($"Manager registered successfully with ID = {newManagerID}!");


                    ManagerHomePage home = new ManagerHomePage(newManagerID, Convert.ToInt32(restID));
                    home.Show();
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

    }
}
