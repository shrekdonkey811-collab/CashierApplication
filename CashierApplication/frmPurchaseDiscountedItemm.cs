using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CashierApplication
{
    public partial class frmPurchaseDiscountedItemm : Form
    {
        public frmPurchaseDiscountedItemm()
        {
            InitializeComponent();
        }


        // ==================== Business Logic ====================

        public abstract class Item
        {
            protected string item_name { get; set; }
            protected double item_price { get; set; }
            protected int item_quantity { get; set; }

            public Item() { }

            public Item(string name, double price, int quantity)
            {
                item_name = name;
                item_price = price;
                item_quantity = quantity;
            }

            public abstract double getTotalPrice();
            public abstract void SetPayment(double amount);
        }

        public class DiscountedItem : Item
        {
            private double item_discount;
            private double discounted_price;
            private double payment_amount;
            private double change;

            public DiscountedItem() { }

            public DiscountedItem(string name, double price, int quantity, double discount)
                : base(name, price, quantity)
            {
                item_discount = discount;
            }

            public override double getTotalPrice()
            {
                double total = item_price * item_quantity;
                double discountAmount = total * (item_discount / 100.0);
                discounted_price = total - discountAmount;
                return discounted_price;
            }

            public override void SetPayment(double amount)
            {
                payment_amount = amount;
            }

            public double getChange()
            {
                double total = getTotalPrice();
                change = payment_amount - total;
                return change;
            }
        }

        // ==================== Event Handlers ====================

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                var item = new DiscountedItem(
                    textBox1.Text,
                    Convert.ToDouble(textBox2.Text),
                    Convert.ToInt32(textBox4.Text),
                    Convert.ToDouble(textBox3.Text));

                double total = item.getTotalPrice();
                label5.Text = $"Total Price: ₱{total:N2}";
                label5.Visible = true;
            }
            catch
            {
                MessageBox.Show("Please enter valid numbers.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                var item = new DiscountedItem(
                    textBox1.Text,
                    Convert.ToDouble(textBox2.Text),
                    Convert.ToInt32(textBox4.Text),
                    Convert.ToDouble(textBox3.Text));

                item.SetPayment(Convert.ToDouble(textBox5.Text));
                double change = item.getChange();

                label7.Text = $"Change: ₱{change:N2}";
                label7.Visible = true;
            }
            catch
            {
                MessageBox.Show("Please enter valid numbers.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmLoginAccount loginAccount = new frmLoginAccount();
            loginAccount.ShowDialog();
        }

        private void exitApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frmPurchaseDiscountedItem_Load(object sender, EventArgs e)
        {
            label5.Visible = false;
            label7.Visible = false;
        }
    }
}