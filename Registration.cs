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

namespace Cafe_Managment_System
{
    public partial class Registration : Form
    {
        string un, em, pass, conpass, gend, ag;
        public Registration()
        {
            
            InitializeComponent();
             un = username.Text;
             em = email.Text;
             pass = password.Text;
             conpass = confirmpassword.Text;
             gend = gender.Text;
             ag = age.Text;

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void register_signinbtn_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();

            this.Hide();
        }

        private void register_showPass_CheckedChanged(object sender, EventArgs e)
        {
            password.PasswordChar = register_showPass.Checked ? '\0' : '*';
            confirmpassword.PasswordChar = register_showPass.Checked ? '\0' : '*';
        }
        private void register_signupbtn_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = DBConnect.Connect())
                {
                    string query = "INSERT INTO Users (UserName, Password, Email, Age, Gender, Role) " +
                                   "VALUES ('" + username.Text + "', '" +
                                   password.Text + "', '" +
                                   email.Text + "', " +
                                   age.Text + ", '" +
                                   gender.Text + "', 'User')";

                    connection.Open();

                    SqlCommand command = new SqlCommand(query, connection);
                    command.ExecuteNonQuery();

                    MessageBox.Show("Registration successful!",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Registration failed!\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            this.Hide();
            Login login = new Login();
            login.Show();

        }

        private void register_username_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
