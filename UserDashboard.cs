using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Cafe_Managment_System
{
    public partial class UserDashboard : Form
    {
        DataTable cartTable = new DataTable();
        int loggedInUserId = -1;

        public UserDashboard()
        {
            InitializeComponent();

            // Get logged-in user ID
            if (!GetLoggedInUserId())
            {
                MessageBox.Show("User not logged in or not found!");
                this.Shown += (s, e) => this.Close();
                return;
            }

            // Attach category change event
            cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;

            // Load categories and setup cart
            LoadCategories();
            SetupCartTable();

            // Attach buttons
            btnAddToCart.Click += btnAddToCart_Click;
            btnPlaceOrder.Click += btnPlaceOrder_Click;
        }

        // -------------------- GET LOGGED-IN USER ID --------------------
        private bool GetLoggedInUserId()
        {
            if (string.IsNullOrEmpty(DBConnect.loggedinusername))
                return false;

            try
            {
                using (SqlConnection con = DBConnect.Connect())
                {
                    string query = "SELECT UserId, Role FROM Users WHERE UserName = '" + DBConnect.loggedinusername + "'";
                    SqlCommand cmd = new SqlCommand(query, con);
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        loggedInUserId = Convert.ToInt32(reader["UserId"]);
                        DBConnect.loggedinuserrole = reader["Role"].ToString();
                        reader.Close();
                        return true;
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error fetching user info: " + ex.Message);
            }

            return false;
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

                    // Load items for first category explicitly
                    if (cmbCategory.Items.Count > 0)
                    {
                        cmbCategory.SelectedIndex = 0;
                        LoadItemsForCategory(Convert.ToInt32(cmbCategory.SelectedValue));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading categories: " + ex.Message);
            }
        }

        // -------------------- LOAD ITEMS FOR CATEGORY --------------------
        private void LoadItemsForCategory(int categoryId)
        {
            try
            {
                using (SqlConnection con = DBConnect.Connect())
                {
                    string query = "SELECT ItemId, ItemName, Price, AvailableQty " +
                                   "FROM Items WHERE CategoryId = " + categoryId;
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvItems.DataSource = dt;

                    // Optional: nicer headers
                    dgvItems.Columns["ItemId"].HeaderText = "ID";
                    dgvItems.Columns["ItemName"].HeaderText = "Item Name";
                    dgvItems.Columns["Price"].HeaderText = "Price";
                    dgvItems.Columns["AvailableQty"].HeaderText = "Stock";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading items: " + ex.Message);
            }
        }

        // -------------------- CATEGORY CHANGE EVENT --------------------
        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCategory.SelectedValue == null)
                return;

            if (cmbCategory.SelectedValue is DataRowView) // ignore during binding
                return;

            LoadItemsForCategory(Convert.ToInt32(cmbCategory.SelectedValue));
        }

        // -------------------- SETUP CART --------------------
        private void SetupCartTable()
        {
            cartTable.Columns.Add("ItemId", typeof(int));
            cartTable.Columns.Add("ItemName", typeof(string));
            cartTable.Columns.Add("Price", typeof(decimal));
            cartTable.Columns.Add("Qty", typeof(int));
            cartTable.Columns.Add("Total", typeof(decimal));

            dgvCart.DataSource = cartTable;
        }

        // -------------------- ADD TO CART --------------------
        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (dgvItems.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select an item first");
                return;
            }

            DataGridViewRow row = dgvItems.SelectedRows[0];

            int itemId = Convert.ToInt32(row.Cells["ItemId"].Value);
            string itemName = row.Cells["ItemName"].Value.ToString();
            decimal price = Convert.ToDecimal(row.Cells["Price"].Value);
            int qty = Convert.ToInt32(numQty.Value);

            // Merge duplicates
            foreach (DataRow r in cartTable.Rows)
            {
                if ((int)r["ItemId"] == itemId)
                {
                    r["Qty"] = (int)r["Qty"] + qty;
                    r["Total"] = (decimal)r["Qty"] * price;
                    return;
                }
            }

            decimal total = price * qty;
            cartTable.Rows.Add(itemId, itemName, price, qty, total);
        }

        // -------------------- PLACE ORDER --------------------
        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            if (cartTable.Rows.Count == 0)
            {
                MessageBox.Show("Cart is empty!");
                return;
            }

            try
            {
                using (SqlConnection con = DBConnect.Connect())
                {
                    con.Open();
                    SqlTransaction transaction = con.BeginTransaction();

                    try
                    {
                        // Insert order
                        string orderQuery = "INSERT INTO Orders (UserId, Status) VALUES (" +
                                            loggedInUserId + ", 'Pending'); SELECT SCOPE_IDENTITY();";
                        SqlCommand orderCmd = new SqlCommand(orderQuery, con, transaction);
                        int orderId = Convert.ToInt32(orderCmd.ExecuteScalar());

                        // Insert order items and update stock
                        foreach (DataRow row in cartTable.Rows)
                        {
                            string orderItemQuery = "INSERT INTO OrderItems (OrderId, ItemId, OrderedQty) VALUES (" +
                                                    orderId + ", " + row["ItemId"] + ", " + row["Qty"] + ")";
                            SqlCommand cmdItem = new SqlCommand(orderItemQuery, con, transaction);
                            cmdItem.ExecuteNonQuery();

                            string updateStockQuery = "UPDATE Items SET AvailableQty = AvailableQty - " +
                                                      row["Qty"] + " WHERE ItemId = " + row["ItemId"];
                            SqlCommand cmdStock = new SqlCommand(updateStockQuery, con, transaction);
                            cmdStock.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        MessageBox.Show("Order placed successfully!");
                        cartTable.Rows.Clear();

                        // Reload items to reflect updated stock
                        LoadItemsForCategory(Convert.ToInt32(cmbCategory.SelectedValue));
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Order failed! Transaction rolled back.\n" + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database connection failed: " + ex.Message);
            }
        }
    }
}
