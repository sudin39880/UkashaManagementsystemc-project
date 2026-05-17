using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Menu;
using static WinFormsApp2.Cartform;
using System.Drawing.Printing;
namespace WinFormsApp2
{
    public partial class Productsform : Form
    {
        SqlConnection con = new SqlConnection(
"Data Source=(localdb)\\ProjectModels;Initial Catalog=Usernamedb;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False");
        public Productsform()
        {

            InitializeComponent();
            LoadQuantity();

            OptioncomboBox.Items.Clear();
            OptioncomboBox.Items.Add("Cash");
            OptioncomboBox.SelectedIndex = 0;
        }
        private void AddToCart(CheckBox cb,
    ComboBox combo,
    string productName)
        {
            if (cb.Checked && combo.SelectedItem != null)
            {
                int qty =
                    Convert.ToInt32(combo.SelectedItem);

                string query =
                @"SELECT Productprice,
          AvailableQuantity
          FROM ProductTable
          WHERE Productname=@name";

                SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@name",
                    productName);

                con.Open();

                SqlDataReader reader =
                    cmd.ExecuteReader();

                if (reader.Read())
                {
                    int price =
                        Convert.ToInt32(
                        reader["Productprice"]);

                    int available =
                        Convert.ToInt32(
                        reader["AvailableQuantity"]);

                    if (qty <= available)
                    {
                        CartIteam item =
                            new CartIteam();

                        item.ProductName =
                            productName;

                        item.Quantity = qty;

                        item.Price = price;

                        Cartstorage.Cart.Add(item);

                        MessageBox.Show(
                            productName +
                            " Added To Cart");
                    }
                    else
                    {
                        MessageBox.Show(
                            productName +
                            " stock not available");
                    }
                }

                reader.Close();

                con.Close();
            }
        }
        private void DrinkocheckBox_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void OilcheckBox_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void MojocheckBox_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }

        private void RicecheckBox_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void OnioncheckBox_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void panel15_Paint(object sender, PaintEventArgs e)
        {

        }

        private void SaltcheckBox_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void panel7_Paint(object sender, PaintEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel14_Paint(object sender, PaintEventArgs e)
        {

        }

        private void PotatocheckBox_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void CocomocheckBox_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void ShampoocheckBox_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void KitkatcheckBox_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void SoapcheckBox_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void RafellocheckBox_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void DisconecheckBox_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void DairymilkcheckBox_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void FarrerocheckBox_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void BreadcheckBox_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void SugercheckBox_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void FlourcheckBox_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void RafellofcomboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void MojocomboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void KitkatcomboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void soapcomboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void DisconecomboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void DairymilkcomboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void CocomocomboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void FarrerocomboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void BreadcomboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void OilcomboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void RicecomboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void OnioncomboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void SugercomboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void saltcomboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void PotatocomboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void FlourcomboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Productsform_Load(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel8_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel9_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel10_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel11_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel12_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel13_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel16_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel17_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel18_Paint(object sender, PaintEventArgs e)
        {

        }

        private void LoadQuantity()
        {
            for (int i = 1; i <= 10; i++)
            {
                ShampoocomboBox.Items.Add(i);
                soapcomboBox.Items.Add(i);
                MojocomboBox.Items.Add(i);
                DrinkocomboBox.Items.Add(i);
                KitkatcomboBox.Items.Add(i);
                RafellofcomboBox.Items.Add(i);
                DisconecomboBox.Items.Add(i);
                DairymilkcomboBox.Items.Add(i);
                CocomocomboBox.Items.Add(i);
                FarrerocomboBox.Items.Add(i);
                BreadcomboBox.Items.Add(i);
                OilcomboBox.Items.Add(i);
                RicecomboBox.Items.Add(i);
                OnioncomboBox.Items.Add(i);
                SugercomboBox.Items.Add(i);
                saltcomboBox.Items.Add(i);
                PotatocomboBox.Items.Add(i);
                FlourcomboBox.Items.Add(i);
            }

        }
        private int CalculateItem(CheckBox cb, ComboBox combo, string productname)
        {
            if (cb.Checked && combo.SelectedItem != null)
            {
                int qty = Convert.ToInt32(combo.SelectedItem);

                string query =
                @"SELECT Productprice, AvailableQuantity
          FROM ProductTable
          WHERE Productname=@name";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@name", productname);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    int price = Convert.ToInt32(reader["Productprice"]);
                    int available = Convert.ToInt32(reader["AvailableQuantity"]);

                    reader.Close();

                    if (qty <= available)
                    {
                        int total = qty * price;

                        string updateQuery =
                        @"UPDATE ProductTable
                  SET AvailableQuantity = AvailableQuantity - @qty
                  WHERE Productname=@name";

                        SqlCommand updateCmd =
                            new SqlCommand(updateQuery, con);

                        updateCmd.Parameters.AddWithValue("@qty", qty);
                        updateCmd.Parameters.AddWithValue("@name", productname);

                        updateCmd.ExecuteNonQuery();

                        con.Close();

                        return total;
                    }
                    else
                    {
                        con.Close();

                        MessageBox.Show(productname +
                            " stock not available");
                    }
                }
                else
                {
                    con.Close();

                    MessageBox.Show(productname +
                        " not found in database");
                }
            }

            return 0;
        }
        private void Billbutton_Click(object sender, EventArgs e)
        {
            int totalBill = 0;

            totalBill += CalculateItem(ShampoocheckBox, ShampoocomboBox, "Shampoo");
            totalBill += CalculateItem(SoapcheckBox, soapcomboBox, "Soap");
            totalBill += CalculateItem(MojocheckBox, MojocomboBox, "Mojo");
            totalBill += CalculateItem(DrinkocheckBox, DrinkocomboBox, "Drinko");
            totalBill += CalculateItem(KitkatcheckBox, KitkatcomboBox, "Kitkat");
            totalBill += CalculateItem(RafellocheckBox, RafellofcomboBox, "Rafello");
            totalBill += CalculateItem(DisconecheckBox, DisconecomboBox, "Discone");
            totalBill += CalculateItem(DairymilkcheckBox, DairymilkcomboBox, "Dairymilk");
            totalBill += CalculateItem(CocomocheckBox, CocomocomboBox, "Cocomo");
            totalBill += CalculateItem(FarrerocheckBox, FarrerocomboBox, "Farrero");
            totalBill += CalculateItem(BreadcheckBox, BreadcomboBox, "Bread");
            totalBill += CalculateItem(OilcheckBox, OilcomboBox, "Oil");
            totalBill += CalculateItem(RicecheckBox, RicecomboBox, "Rice");
            totalBill += CalculateItem(OnioncheckBox, OnioncomboBox, "Onion");
            totalBill += CalculateItem(SugercheckBox, SugercomboBox, "Suger");
            totalBill += CalculateItem(SaltcheckBox, saltcomboBox, "Salt");
            totalBill += CalculateItem(PotatocheckBox, PotatocomboBox, "Potato");
            totalBill += CalculateItem(FlourcheckBox, FlourcomboBox, "Flour");

            MessageBox.Show("Total Bill = " + totalBill + " TK");
        }

        private void cartbutton_Click(object sender, EventArgs e)
        {
            AddToCart(ShampoocheckBox,
       ShampoocomboBox,
       "Shampoo");

            AddToCart(SoapcheckBox,
                soapcomboBox,
                "Soap");

            AddToCart(MojocheckBox,
                MojocomboBox,
                "Mojo");

            AddToCart(DrinkocheckBox,
                DrinkocomboBox,
                "Drinko");

            AddToCart(KitkatcheckBox,
                KitkatcomboBox,
                "Kitkat");

            AddToCart(RafellocheckBox,
                RafellofcomboBox,
                "Rafello");

            AddToCart(DisconecheckBox,
                DisconecomboBox,
                "Discone");

            AddToCart(DairymilkcheckBox,
                DairymilkcomboBox,
                "Dairymilk");

            AddToCart(CocomocheckBox,
                CocomocomboBox,
                "Cocomo");

            AddToCart(FarrerocheckBox,
                FarrerocomboBox,
                "Farrero");

            AddToCart(BreadcheckBox,
                BreadcomboBox,
                "Bread");

            AddToCart(OilcheckBox,
                OilcomboBox,
                "Oil");

            AddToCart(RicecheckBox,
                RicecomboBox,
                "Rice");

            AddToCart(OnioncheckBox,
                OnioncomboBox,
                "Onion");

            AddToCart(SugercheckBox,
                SugercomboBox,
                "Suger");

            AddToCart(SaltcheckBox,
                saltcomboBox,
                "Salt");

            AddToCart(PotatocheckBox,
                PotatocomboBox,
                "Potato");

            AddToCart(FlourcheckBox,
                FlourcomboBox,
                "Flour");




        }

        private void Invoicebutton_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.Document = printDocument1;

            printPreviewDialog1.ShowDialog();
        }



        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;

            Font titleFont =
                new Font("Arial", 18, FontStyle.Bold);

            Font textFont =
                new Font("Arial", 12);

            int y = 50;

            g.DrawString("Super Shop Invoice",
                titleFont,
                Brushes.Black,
                250,
                y);

            y += 50;

            g.DrawString("Product\tQty\tPrice\tTotal",
                textFont,
                Brushes.Black,
                50,
                y);

            y += 30;

            int grandTotal = 0;

            foreach (CartIteam item in Cartstorage.Cart)
            {
                g.DrawString(
                    item.ProductName + "\t" +
                    item.Quantity + "\t" +
                    item.Price + "\t" +
                    item.Total,

                    textFont,
                    Brushes.Black,
                    50,
                    y);

                grandTotal += item.Total;

                y += 30;
            }

            y += 20;

            g.DrawString("Grand Total = " +
                grandTotal + " TK",

                titleFont,
                Brushes.Black,
                50,
                y);
        }

        private void printPreviewDialog1_Load_1(object sender, EventArgs e)
        {

        }

        private void MakePaymentbutton_Click(object sender, EventArgs e)
        {
          
            if (Cartstorage.Cart.Count == 0)
            {
                MessageBox.Show("Cart is empty! Please add products first.");
                return;
            }

           
            if (OptioncomboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a payment option.");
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
                MessageBox.Show("Insufficient cash! \nTotal Bill = " + grandTotal + " TK" +
                                "\nCash Given = " + cashGiven + " TK" +
                                "\nShort by = " + (grandTotal - cashGiven) + " TK");
                return;
            }

            int exchange = cashGiven - grandTotal;

           
            MessageBox.Show(
                "Payment Method : " + OptioncomboBox.SelectedItem.ToString() + "\n" +
                "Total Bill     : " + grandTotal + " TK\n" +
                "Cash Given     : " + cashGiven + " TK\n" +
                "Exchange       : " + exchange + " TK\n\n" +
                "Payment Successful!");

           
            Cartstorage.Cart.Clear();
            CashTextBox.Clear();

        }

        private void OptioncomboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void CashTextBox_TextChanged(object sender, EventArgs e)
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

