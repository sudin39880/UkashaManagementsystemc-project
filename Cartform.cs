using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Menu;

namespace WinFormsApp2
{
    public partial class Cartform : Form
    {
        SqlConnection con =
            new SqlConnection(
        @"Data Source=(localdb)\ProjectModels;
        Initial Catalog=Usernamedb;
        Integrated Security=True");

        public Cartform()
        {
            InitializeComponent();
        }



        private void CartForm_Load(
           object sender,
           EventArgs e)
        {
            dataGridView1.DataSource = null;
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.DataSource = Cartstorage.Cart;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void Printbutton_Click(object sender, EventArgs e)
        {
            int grandTotal = 0;
            con.Open();
            foreach (CartIteam item
                in Cartstorage.Cart)
            {
                grandTotal += item.Total;
                string updateQuery =
                @"UPDATE ProductTable
                SET AvailableQuantity =
                AvailableQuantity - @qty
                WHERE Productname=@name";
                SqlCommand cmd =
                    new SqlCommand(
                        updateQuery, con);
                cmd.Parameters.AddWithValue(
                    "@qty", item.Quantity);
                cmd.Parameters.AddWithValue(
                    "@name",
                    item.ProductName);
                cmd.ExecuteNonQuery();
            }
            con.Close();
            MessageBox.Show(
                "Invoice Prepared\n" +
                "Total Bill = " +
                grandTotal + " TK");
            Cartstorage.Cart.Clear();
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = Cartstorage.Cart;
        }

        private void LoadCart()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = Cartstorage.Cart;
        }

        private void Cartform_Load_1(object sender, EventArgs e)
        {
            LoadCart();
        }

        private void MakePaymentbutton_Click(object sender, EventArgs e)
        {
            
            if (Cartstorage.Cart.Count == 0)
            {
                MessageBox.Show("Cart is empty! Please add products first.");
                return;
            }

            
            if (string.IsNullOrWhiteSpace(CashTextBox.Text))
            {
                MessageBox.Show("Please enter cash amount.");
                return;
            }

           
            if (!int.TryParse(CashTextBox.Text, out int cashGiven) || cashGiven <= 0)
            {
                MessageBox.Show("Please enter a valid cash amount.");
                return;
            }

            
            int grandTotal = 0;
            foreach (CartIteam item in Cartstorage.Cart)
            {
                grandTotal += item.Total;
            }

            
            if (cashGiven < grandTotal)
            {
                MessageBox.Show(
                    "Insufficient cash!\n" +
                    "Total Bill  = " + grandTotal + " TK\n" +
                    "Cash Given  = " + cashGiven + " TK\n" +
                    "Short by    = " + (grandTotal - cashGiven) + " TK");
                return;
            }

           
            int exchange = cashGiven - grandTotal;

           
            try
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();

                foreach (CartIteam item in Cartstorage.Cart)
                {
                    string updateQuery = @"UPDATE ProductTable
                SET AvailableQuantity = AvailableQuantity - @qty
                WHERE Productname = @name";

                    SqlCommand cmd = new SqlCommand(updateQuery, con);
                    cmd.Parameters.AddWithValue("@qty", item.Quantity);
                    cmd.Parameters.AddWithValue("@name", item.ProductName);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                return;
            }
            finally
            {
                con.Close();
            }

            
            MessageBox.Show(
                "Payment Method : Cash\n" +
                "Total Bill     : " + grandTotal + " TK\n" +
                "Cash Given     : " + cashGiven + " TK\n" +
                "Exchange       : " + exchange + " TK\n\n" +
                "Payment Successful!");

            
            Cartstorage.Cart.Clear();
            CashTextBox.Clear();
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = Cartstorage.Cart;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            foreach (char c in CashTextBox.Text)
            {
                if (!char.IsDigit(c))
                {
                    MessageBox.Show("Please enter numbers only.");
                    CashTextBox.Text = CashTextBox.Text.Replace(c.ToString(), "");
                    CashTextBox.SelectionStart = CashTextBox.Text.Length; 
                    return;
                }
            }

        }
    }
}