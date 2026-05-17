using Microsoft.Data.SqlClient;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WinFormsApp2
{
    public partial class Loginpage : Form
    {
        public Loginpage()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string RegisterQuery =
        $@"INSERT INTO Users (Username, Password) 
           VALUES ('{usernametextBox.Text}', '{PasswordtextBox.Text}')";

            SqlConnection con =
                new SqlConnection("Data Source=(localdb)\\ProjectModels;Initial Catalog=Usernamedb;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False");
            con.Open();
            SqlCommand cmd =
                new SqlCommand(RegisterQuery, con);
            int count = (int)cmd.ExecuteNonQuery();
            con.Close();
            if (count == 1)
            {
                MessageBox.Show("Registration SUCCESS");
            }
            else
            {
                MessageBox.Show("registration failed ");
            }

        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void usernametextBox_TextChanged(object sender, EventArgs e)
        {

        }
        private void PasswordtextBox_TextChanged(object sender, EventArgs e)
        {

        }
        private void loginbutton_Click(object sender, EventArgs e)
        {
            string LoginQuery =
       $@"SELECT COUNT(*) 
       FROM Users 
       WHERE Username = '{usernametextBox.Text}' 
       AND Password = '{PasswordtextBox.Text}'";

            SqlConnection con =
                new SqlConnection("Data Source=(localdb)\\ProjectModels;Initial Catalog=Usernamedb;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False");
            con.Open();
            SqlCommand cmd =
                new SqlCommand(LoginQuery, con);
            int count = (int)cmd.ExecuteScalar(); 
            con.Close();
            if (count == 1)
            {
               
                Deshboard db = new Deshboard();

                
                db.Show();

                
                this.Hide();
            }
            else
            {
                MessageBox.Show("Login failed ");
            }

        }
    }
}

