using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace Cafe_Managment_System
{
    public partial class Form1 : Form
    {
        SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\Shoikot\OneDrive\Documents\cafe.mdf;Integrated Security=True;Connect Timeout=30");
        public Form1()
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
          login_password.PasswordChar = login_showPass.Checked ? '\0' : '*';
        }

        public bool emptyFields()
        {
            if (login_username.Text == "" || login_password.Text == "")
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
            if (emptyFields())
            {
                MessageBox.Show("Please fill in all fields.", "Error Message", MessageBoxButtons.OK);
            }
            else
            {
                if(connect.State == ConnectionState.Closed)
                
                try 
                {
                        connect.Open();

                        string selectAccount = "SELECT * FROM Users WHERE username = @usern AND password = @pass AND status =@status";
                        using (SqlCommand cmd = new SqlCommand(selectAccount, connect))
                        {
                            cmd.Parameters.AddWithValue("@usern", login_username.Text.Trim());
                            cmd.Parameters.AddWithValue("@pass", login_password.Text.Trim());
                            cmd.Parameters.AddWithValue("@status", "Active");
                            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                            DataTable table = new DataTable();
                            adapter.Fill(table);
                            if (table.Rows.Count >= 1)
                            {
                       
                                MessageBox.Show("Login successfully! ", "Message Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            
                            }
                            else
                            {
                                MessageBox.Show("Invalid username or password.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Connection failed: " +ex, "Error Message", MessageBoxButtons.OK,MessageBoxIcon.Error);
                }
                finally
                {
                    connect.Close();
                }

            }
        }
    }
}
