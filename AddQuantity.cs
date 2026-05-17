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
    public partial class AddQuantity : Form
    {
        SqlConnection con = new SqlConnection(
            @"Data Source=(localdb)\ProjectModels;
            Initial Catalog=Usernamedb;
            Integrated Security=True");
        public AddQuantity()
        {
            InitializeComponent();
            this.Load += new EventHandler(AddQuantity_Load);
        }
        private void AddQuantity_Load(object sender, EventArgs e)
        {
            LoadProducts();
            LoadComboBox();
        }
        private void LoadComboBox()
        {
            try
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();

                string query = "SELECT Productname FROM ProductTable";
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader reader = cmd.ExecuteReader();

                ProductcomboBox.Items.Clear();
                while (reader.Read())
                {
                    ProductcomboBox.Items.Add(reader["Productname"].ToString());
                }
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

        private void LoadProducts()
        {
            try
            {
                if (con.State == ConnectionState.Closed) // ✅ Add this check
                    con.Open();

                string query = "SELECT Productname, AvailableQuantity FROM ProductTable";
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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void AddQuantitybutton_Click(object sender, EventArgs e)
        {

            if (ProductcomboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a product first.");
                return;
            }


            if (string.IsNullOrWhiteSpace(textBoxQuantity.Text))
            {
                MessageBox.Show("Please enter a quantity.");
                return;
            }


            if (!int.TryParse(textBoxQuantity.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Please enter a valid positive number.");
                return;
            }

            string selectedProduct = ProductcomboBox.SelectedItem.ToString();

            try
            {
                con.Open();
                string updateQuery = @"UPDATE ProductTable 
                                       SET AvailableQuantity = AvailableQuantity + @qty 
                                       WHERE Productname = @name";

                SqlCommand cmd = new SqlCommand(updateQuery, con);
                cmd.Parameters.AddWithValue("@qty", qty);
                cmd.Parameters.AddWithValue("@name", selectedProduct);
                cmd.ExecuteNonQuery();

                MessageBox.Show($"{qty} units added to {selectedProduct} successfully!");
                textBoxQuantity.Clear();


                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating quantity: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void ProductcomboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ProductcomboBox.SelectedItem == null) return;

            string selectedProduct = ProductcomboBox.SelectedItem.ToString();

            try
            {

                con.Open();
                string query = "SELECT AvailableQuantity FROM ProductTable WHERE Productname = @name";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", selectedProduct);
                int currentQty = (int)cmd.ExecuteScalar();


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

        private void NewProducttextBox_TextChanged(object sender, EventArgs e)
        {
            AddNewProductbutton.Enabled = !string.IsNullOrWhiteSpace(NewProducttextBox.Text);
        }

        private void AddNewProductbutton_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(NewProducttextBox.Text))
            {
                MessageBox.Show("Please enter a product name.");
                return;
            }

            string newProduct = NewProducttextBox.Text.Trim();

            try
            {
                if (con.State == ConnectionState.Closed)
                    con.Open();


                string checkQuery = "SELECT COUNT(*) FROM ProductTable WHERE Productname = @name";
                SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                checkCmd.Parameters.AddWithValue("@name", newProduct);
                int exists = (int)checkCmd.ExecuteScalar();

                if (exists > 0)
                {
                    MessageBox.Show(newProduct + " already exists in the database.");
                    return;
                }


                string insertQuery = @"INSERT INTO ProductTable (Productname, AvailableQuantity, Productprice) 
                               VALUES (@name, 0, 0)";
                SqlCommand insertCmd = new SqlCommand(insertQuery, con);
                insertCmd.Parameters.AddWithValue("@name", newProduct);
                insertCmd.ExecuteNonQuery();

                MessageBox.Show(newProduct + " added successfully!");
                NewProducttextBox.Clear();


                LoadProducts();
                LoadComboBox();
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

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}

