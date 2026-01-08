using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Cafe_Managment_System
{
    public partial class categoryManagement : Form
    {
        public categoryManagement()
        {
            InitializeComponent();
            LoadCategories();

            // Event handlers
            dgvCategories.CellClick += dgvCategories_CellClick;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
        }

        // -------------------- LOAD CATEGORIES --------------------
        private void LoadCategories()
        {
            try
            {
                using (SqlConnection con = DBConnect.Connect())
                {
                    string query = "SELECT CategoryId, CategoryName FROM Categories";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvCategories.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // -------------------- ADD CATEGORY --------------------
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtCategoryName.Text == "")
            {
                MessageBox.Show("Enter category name");
                return;
            }

            try
            {
                using (SqlConnection con = DBConnect.Connect())
                {
                    string query = "INSERT INTO Categories (CategoryName) VALUES ('" + txtCategoryName.Text + "')";
                    SqlCommand cmd = new SqlCommand(query, con);
                    con.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Category added successfully");
                    LoadCategories();
                    txtCategoryName.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // -------------------- SELECT CATEGORY FROM GRID --------------------
        private int selectedCategoryId = -1;
        private void dgvCategories_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCategories.Rows[e.RowIndex];
                selectedCategoryId = Convert.ToInt32(row.Cells["CategoryId"].Value);
                txtCategoryName.Text = row.Cells["CategoryName"].Value.ToString();
            }
        }

        // -------------------- UPDATE CATEGORY --------------------
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedCategoryId == -1)
            {
                MessageBox.Show("Select a category to update");
                return;
            }

            if (txtCategoryName.Text == "")
            {
                MessageBox.Show("Enter category name");
                return;
            }

            try
            {
                using (SqlConnection con = DBConnect.Connect())
                {
                    string query = "UPDATE Categories SET CategoryName = '" + txtCategoryName.Text +
                                   "' WHERE CategoryId = " + selectedCategoryId;
                    SqlCommand cmd = new SqlCommand(query, con);
                    con.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Category updated successfully");
                    LoadCategories();
                    txtCategoryName.Clear();
                    selectedCategoryId = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // -------------------- DELETE CATEGORY --------------------
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedCategoryId == -1)
            {
                MessageBox.Show("Select a category to delete");
                return;
            }

            try
            {
                using (SqlConnection con = DBConnect.Connect())
                {
                    string query = "DELETE FROM Categories WHERE CategoryId = " + selectedCategoryId;
                    SqlCommand cmd = new SqlCommand(query, con);
                    con.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Category deleted successfully");
                    LoadCategories();
                    txtCategoryName.Clear();
                    selectedCategoryId = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
