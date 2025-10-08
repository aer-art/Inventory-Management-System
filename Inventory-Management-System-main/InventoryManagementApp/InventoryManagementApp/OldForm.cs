using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Drawing.Printing;
using System.Configuration;

namespace InventoryManagementApp
{
    public partial class OldForm : Form
    {
        private List<Product> products = new List<Product>();
        private PrintDocument printDocument = new PrintDocument();
        private int rowIndex = 0;

        public OldForm()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Validate input fields before adding a new row
            if (string.IsNullOrWhiteSpace(txtBoxId.Text) ||
                string.IsNullOrWhiteSpace(txtBoxName.Text) ||
                string.IsNullOrWhiteSpace(combobxCategory.Text) ||
                string.IsNullOrWhiteSpace(txtBoxQuantity.Text) ||
                string.IsNullOrWhiteSpace(txtBoxPrice.Text) ||
                string.IsNullOrWhiteSpace(txtBoxWeight.Text))
            {
                MessageBox.Show("Please fill in all required fields.", "Add Product", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Optionally, validate numeric fields
            if (!int.TryParse(txtBoxQuantity.Text, out int quantity) ||
                !decimal.TryParse(txtBoxPrice.Text, out decimal price) ||
                !decimal.TryParse(txtBoxWeight.Text, out decimal weight))
            {
                MessageBox.Show("Please enter valid numbers for Quantity, Price, and Weight.", "Add Product", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            datagridInventory.Rows.Add(
                txtBoxId.Text,
                txtBoxName.Text,
                combobxCategory.Text,
                quantity,
                price,
                weight,
                richtxtBoxDescription.Text
            );
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            // Remove the selected row from datagridInventory if any row is selected
            if (datagridInventory.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in datagridInventory.SelectedRows)
                {
                    if (!row.IsNewRow)
                    {
                        datagridInventory.Rows.Remove(row);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a row to remove.", "Remove Row", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtBoxId.Clear();
            txtBoxName.Clear();
            txtBoxQuantity.Clear();
            txtBoxPrice.Clear();
            txtBoxWeight.Clear();
            combobxCategory.SelectedIndex = -1;
            richtxtBoxDescription.Clear();
            picBoxImage.Image = null;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
        }
        private void btnAddImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Select an Image";
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    // Load the selected image into the PictureBox
                    picBoxImage.Image = Image.FromFile(openFileDialog.FileName);
                    picBoxImage.SizeMode = PictureBoxSizeMode.StretchImage;
                }               
            }
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            rowIndex = 0;
            printDocument.PrintPage += PrintDocument_PrintPage;
            PrintPreviewDialog printPreviewDialog = new PrintPreviewDialog
            {
                Document = printDocument,
                Width = 800,
                Height = 600
            };
            printPreviewDialog.ShowDialog();
            printDocument.PrintPage -= PrintDocument_PrintPage;
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            int y = 100;
            int x = 50;
            int rowHeight = 30;
            Font font = new Font("Arial", 10);
            Brush brush = Brushes.Black;

            // Print column headers
            for (int i = 0; i < datagridInventory.Columns.Count; i++)
            {
                e.Graphics.DrawString(datagridInventory.Columns[i].HeaderText, font, brush, x + i * 120, y);
            }
            y += rowHeight;

            // Print rows
            while (rowIndex < datagridInventory.Rows.Count)
            {
                DataGridViewRow row = datagridInventory.Rows[rowIndex];
                if (!row.IsNewRow)
                {
                    for (int i = 0; i < row.Cells.Count; i++)
                    {
                        string value = row.Cells[i].Value?.ToString() ?? "";
                        e.Graphics.DrawString(value, font, brush, x + i * 120, y);
                    }
                    y += rowHeight;
                    // Check if page is full
                    if (y > e.MarginBounds.Bottom - rowHeight)
                    {
                        e.HasMorePages = true;
                        rowIndex++;
                        return;
                    }
                }
                rowIndex++;
            }
            e.HasMorePages = false;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void picBoxImage_Click(object sender, EventArgs e)
        {

        }
    }
}
