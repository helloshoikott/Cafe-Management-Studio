using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Cafe_Managment_System
{
    public partial class InventoryManagement : Form
    {
        private int selectedItemId = -1;

        public InventoryManagement()
        {
            InitializeComponent();
            LoadCategories();
            LoadItems();

            // Event handlers
            dgvItems.CellClick += dgvItems_CellClick;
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

                    cmbCategory.DataSource = dt;
                    cmbCategory.DisplayMember = "CategoryName";
                    cmbCategory.ValueMember = "CategoryId";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // -------------------- LOAD ITEMS --------------------
        private void LoadItems()
        {
            try
            {
                using (SqlConnection con = DBConnect.Connect())
                {
                    string query = @"SELECT i.ItemId, i.ItemName, c.CategoryName, i.Price, i.AvailableQty
                                     FROM Items i
                                     JOIN Categories c ON i.CategoryId = c.CategoryId";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvItems.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // -------------------- SELECT ITEM --------------------
        private void dgvItems_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvItems.Rows[e.RowIndex];
                selectedItemId = Convert.ToInt32(row.Cells["ItemId"].Value);
                txtItemName.Text = row.Cells["ItemName"].Value.ToString();
                cmbCategory.Text = row.Cells["CategoryName"].Value.ToString();
                txtPrice.Text = row.Cells["Price"].Value.ToString();
                txtQty.Text = row.Cells["AvailableQty"].Value.ToString();
            }
        }

        // -------------------- ADD ITEM --------------------
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtItemName.Text == "" || txtPrice.Text == "" || txtQty.Text == "")
            {
                MessageBox.Show("Fill all fields");
                return;
            }

            try
            {
                using (SqlConnection con = DBConnect.Connect())
                {
                    string query = "INSERT INTO Items (ItemName, CategoryId, Price, AvailableQty) VALUES ('" +
                                   txtItemName.Text + "', " +
                                   cmbCategory.SelectedValue + ", " +
                                   txtPrice.Text + ", " +
                                   txtQty.Text + ")";
                    SqlCommand cmd = new SqlCommand(query, con);
                    con.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Item added successfully");
                    LoadItems();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // -------------------- UPDATE ITEM --------------------
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedItemId == -1)
            {
                MessageBox.Show("Select an item to update");
                return;
            }

            try
            {
                using (SqlConnection con = DBConnect.Connect())
                {
                    string query = "UPDATE Items SET ItemName = '" + txtItemName.Text +
                                   "', CategoryId = " + cmbCategory.SelectedValue +
                                   ", Price = " + txtPrice.Text +
                                   ", AvailableQty = " + txtQty.Text +
                                   " WHERE ItemId = " + selectedItemId;

                    SqlCommand cmd = new SqlCommand(query, con);
                    con.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Item updated successfully");
                    LoadItems();
                    ClearFields();
                    selectedItemId = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // -------------------- DELETE ITEM --------------------
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedItemId == -1)
            {
                MessageBox.Show("Select an item to delete");
                return;
            }

            try
            {
                using (SqlConnection con = DBConnect.Connect())
                {
                    string query = "DELETE FROM Items WHERE ItemId = " + selectedItemId;
                    SqlCommand cmd = new SqlCommand(query, con);
                    con.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Item deleted successfully");
                    LoadItems();
                    ClearFields();
                    selectedItemId = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // -------------------- CLEAR FIELDS --------------------
        private void ClearFields()
        {
            txtItemName.Clear();
            txtPrice.Clear();
            txtQty.Clear();
            cmbCategory.SelectedIndex = 0;
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void InventoryManagement_Load(object sender, EventArgs e)
        {

        }
    }
}
