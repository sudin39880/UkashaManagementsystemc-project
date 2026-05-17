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

namespace WinFormsApp2
{
    public partial class AvailableProduct : Form
    {
        SqlConnection con = new SqlConnection(
            @"Data Source=(localdb)\ProjectModels;
            Initial Catalog=Usernamedb;
            Integrated Security=True");
        public AvailableProduct()
        {
            InitializeComponent();
            this.Load += new EventHandler(AvailableProduct_Load);
        }
        private void AvailableProduct_Load(object sender, EventArgs e)
        {
            ShowAllProducts();
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Searchbutton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Please enter a coupon code.");
                return;
            }

            try
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();

                string query = "SELECT * FROM ProductTable WHERE Cuponcode = @coupon";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@coupon", textBox1.Text.Trim());

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("No product found with this coupon code.");
                }

                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void ShowAllProductbutton_Click(object sender, EventArgs e)
        {
            ShowAllProducts();
            textBox1.Clear();
        }
        private void ShowAllProducts()
        {
            try
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();

                string query = "SELECT * FROM ProductTable";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex < 0) return;

            textBox1.Text = dataGridView1.Rows[e.RowIndex]
                .Cells["Cuponcode"].Value.ToString();
        }
    }
}
