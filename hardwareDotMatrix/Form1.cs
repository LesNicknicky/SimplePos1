using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using hardwareDotMatrix.Classes;

namespace hardwareDotMatrix
{
    public partial class Form1 : Form
    {
        private List<Order> cart = new List<Order>();
        private Dictionary<string, decimal> hardwareItems = new Dictionary<string, decimal>();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnGenerateItems_Click(object sender, EventArgs e)
        {
            hardwareItems = new Dictionary<string, decimal>
            {
                { "Hammer", 150.00m },
                { "Nails (Pack)", 45.00m },
                { "Screwdriver", 120.00m },
                { "Paint (1L)", 230.00m },
                { "Cement (1 Bag)", 280.00m },
                { "Wrench", 180.00m },
                { "Plywood (Sheet)", 700.00m }
            };

            cbItems.Items.Clear();
            cbItems.Items.AddRange(hardwareItems.Keys.ToArray());
            MessageBox.Show("Items have been generated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void cbItems_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbItems.SelectedItem != null)
            {
                string selected = cbItems.SelectedItem.ToString();
                txtPrice.Text = hardwareItems[selected].ToString("0.00");
            }
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (cbItems.SelectedItem == null)
            {
                MessageBox.Show("Please select an item first.");
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Please enter a valid quantity.");
                return;
            }

            string itemName = cbItems.SelectedItem.ToString();
            decimal price = hardwareItems[itemName];
            decimal subtotal = price * qty;

            cart.Add(new Order
            {
                Item = itemName,
                Quantity = qty,
                Price = price
            });

            UpdateCartDisplay();
            txtQuantity.Clear();
        }
        private void UpdateCartDisplay()
        {
            dgvCart.DataSource = null;
            dgvCart.DataSource = cart.Select(o => new
            {
                o.Item,
                o.Quantity,
                Price = o.Price.ToString("₱0.00"),
                Subtotal = o.Subtotal.ToString("₱0.00")
            }).ToList();

            decimal total = cart.Sum(o => o.Subtotal);
            lblTotal.Text = $"₱ {total:0.00}";
        }

      
        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (cart.Count == 0)
            {
                MessageBox.Show("Cart is empty. Please add items first.");
                return;
            }

            decimal totalPrice = cart.Sum(o => o.Subtotal);

            var printdocu = new DotMatrixPrinter();
            printdocu.Print(cart, totalPrice);
        }

        
        private void btnClear_Click(object sender, EventArgs e)
        {
            cart.Clear();
            dgvCart.DataSource = null;
            lblTotal.Text = "₱ 0.00";
        }
    }
}
