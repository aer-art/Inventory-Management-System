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
using System.Configuration;
using System.Xml.Linq;

namespace InventoryManagementApp
{
    public partial class Form1 : Form
    {
        private string connectionString;
        private List<Product> products = new List<Product>();
        public Form1()
        {
            InitializeComponent();
            connectionString = ConfigurationManager.ConnectionStrings["InventoryDB"].ConnectionString;
            LoadCategories();
            LoadProducts();
            ShowLatestProductID();
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
        }

        private void LoadCategories()
        {
            cmbCategory.Items.AddRange(new string[] { "Electronics", "Furniture", "Food", "Clothing", "Tools" });
        }

        private void LoadProducts()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Products", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Products (Name, Category, Quantity, Price, Supplier, DateAdded, ImagePath) 
              VALUES (@Name, @Category, @Quantity, @Price, @Supplier, @DateAdded,@ImagePath)";
                SqlCommand cmd = new SqlCommand(query, conn);


                cmd.Parameters.AddWithValue("@Name", txtName.Text);
                cmd.Parameters.AddWithValue("@Category", cmbCategory.Text);
                cmd.Parameters.AddWithValue("@Quantity", numQuantity.Value);
                cmd.Parameters.AddWithValue("@Price", decimal.Parse(txtPrice.Text));
                cmd.Parameters.AddWithValue("@Supplier", txtSupplier.Text);
                cmd.Parameters.AddWithValue("@DateAdded", dtpDateAdded.Value);
                cmd.Parameters.AddWithValue("@ImagePath", txtImagePath.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Product added successfully!");
                LoadProducts();
                ClearFields();
            }
        }

        private void ClearFields()
        {
            txtProductID.Clear();
            txtName.Clear();
            cmbCategory.SelectedIndex = -1;
            numQuantity.Value = 0;
            txtPrice.Clear();
            txtSupplier.Clear();
            txtImagePath.Clear();
            picProduct.Image = null;
        }

        private void numQuantity_Load(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Products (Name, Category, Quantity, Price, Supplier, DateAdded, ImagePath) 
              VALUES (@Name, @Category, @Quantity, @Price, @Supplier, @DateAdded,@ImagePath)";
                SqlCommand cmd = new SqlCommand(query, conn);


                cmd.Parameters.AddWithValue("@Name", txtName.Text);
                cmd.Parameters.AddWithValue("@Category", cmbCategory.Text);
                cmd.Parameters.AddWithValue("@Quantity", numQuantity.Value);
                cmd.Parameters.AddWithValue("@Price", decimal.Parse(txtPrice.Text));
                cmd.Parameters.AddWithValue("@Supplier", txtSupplier.Text);
                cmd.Parameters.AddWithValue("@DateAdded", dtpDateAdded.Value);
                cmd.Parameters.AddWithValue("@ImagePath", txtImagePath.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Product added successfully!");
                LoadProducts();
                ClearFields();
                ShowLatestProductID();
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int productId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ProductID"].Value);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM Products WHERE ProductID=@ProductID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ProductID", productId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();

                    LoadProducts();
                    ClearFields();
                    MessageBox.Show("Product deleted successfully!");

                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductID.Text))
            {
                MessageBox.Show("Please select a product to update.");
                return;
            }
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Products 
                   SET Name=@Name, 
                       Category=@Category, 
                       Quantity=@Quantity, 
                       Price=@Price,
                       Supplier=@Supplier, 
                       DateAdded=@DateAdded, 
                       ImagePath=@ImagePath 
                   WHERE ProductID=@ProductID";

                SqlCommand cmd = new SqlCommand(query, conn);

                // Pass values from form controls to query
                cmd.Parameters.AddWithValue("@ProductID", Convert.ToInt32(txtProductID.Text));
                cmd.Parameters.AddWithValue("@Name", txtName.Text);
                cmd.Parameters.AddWithValue("@Category", cmbCategory.Text);
                cmd.Parameters.AddWithValue("@Quantity", numQuantity.Value);
                cmd.Parameters.AddWithValue("@Price", decimal.Parse(txtPrice.Text));
                cmd.Parameters.AddWithValue("@Supplier", txtSupplier.Text);
                cmd.Parameters.AddWithValue("@DateAdded", dtpDateAdded.Value);
                cmd.Parameters.AddWithValue("@ImagePath", txtImagePath.Text);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                conn.Close();

                // Check if update succeeded
                if (rows > 0)
                {
                    MessageBox.Show("Product updated successfully!");

                    // Refresh DataGridView
                    LoadProducts();

                    // Clear fields after update
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Update failed. Please select a valid product.");
                }
            }

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Products WHERE Name LIKE @Search OR Category LIKE @Search OR Supplier LIKE @Search";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@Search", "%" + txtSearch.Text + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }

        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                txtImagePath.Text = ofd.FileName;
                picProduct.ImageLocation = ofd.FileName;
            }

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // ignore header row
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtProductID.Text = row.Cells["ProductID"].Value.ToString();
                txtName.Text = row.Cells["Name"].Value.ToString();
                cmbCategory.Text = row.Cells["Category"].Value.ToString();
                numQuantity.Value = Convert.ToDecimal(row.Cells["Quantity"].Value);
                txtPrice.Text = row.Cells["Price"].Value.ToString();
                txtSupplier.Text = row.Cells["Supplier"].Value.ToString();
                dtpDateAdded.Value = Convert.ToDateTime(row.Cells["DateAdded"].Value);

                if (row.Cells["ImagePath"].Value != DBNull.Value)
                {
                    txtImagePath.Text = row.Cells["ImagePath"].Value.ToString();
                    picProduct.ImageLocation = txtImagePath.Text;
                }
                else
                {
                    txtImagePath.Clear();
                    picProduct.Image = null;
                }
            }

        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadProducts();   // Refresh DataGridView with all products
            ClearFields();

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void txtProductID_TextChanged(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
        private void ShowLatestProductID()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT IDENT_CURRENT('Products') + 1";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                int latestId = Convert.ToInt32(cmd.ExecuteScalar());
                conn.Close();
                txtProductID.Text = latestId.ToString();
            }
        }

        private void picProduct_Click(object sender, EventArgs e)
        {
            picProduct.SizeMode = PictureBoxSizeMode.StretchImage;
        }
    }
}
