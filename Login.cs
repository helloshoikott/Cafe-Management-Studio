using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Cafe_Managment_System
{
    public partial class Login : Form
    {
        
        public Login()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Registration regForm = new Registration();
            regForm.Show();

            this.Hide();
        }

        private void close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void login_showPass_CheckedChanged(object sender, EventArgs e)
        {
          password.PasswordChar = login_showPass.Checked ? '\0' : '*';
        }

        public bool emptyFields()
        {
            if (username.Text == "" || password.Text == "")
            {
                return true;
            }
            else
            {
                return false;
            }
   
        }
        private void login_btn_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = DBConnect.Connect())
                {
                    string query = "SELECT Role FROM Users " +
                                   "WHERE UserName = '" + username.Text +
                                   "' AND Password = '" + password.Text + "'";

                    connection.Open();

                    SqlCommand command = new SqlCommand(query, connection);
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        string role = reader["Role"].ToString();
                        MessageBox.Show(role);
                        MessageBox.Show("Login successful!",
                            "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Example role check
                        if (role == "Admin")
                        {
                            DBConnect.loggedinusername = username.Text;
                            DBConnect.loggedinuserrole = role;

                            this.Hide();
                            new AdminDash().Show();

                        }
                        else
                        {
                            DBConnect.loggedinusername = username.Text;
                            DBConnect.loggedinuserrole = role;
                            // open user dashboard
                            // new UserDashboard().Show();
                            this.Hide();
                            new UserDashboard().Show();

                        }

                        // this.Hide(); // optional
                    }
                    else
                    {
                        MessageBox.Show("Invalid username or password",
                            "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login error!\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void login_password_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
