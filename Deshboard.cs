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
    public partial class Deshboard : Form
    {
        public Deshboard()
        {
            InitializeComponent();
        }

        private void PurchaseProductbutton_Click(object sender, EventArgs e)
        {
            Productsform pf = new Productsform();

            pf.Show();
        }

       
            private void Cartsbutton_Click(
    object sender,
    EventArgs e)
        {
            Cartform cf = new Cartform();

            cf.Show();
        }
        

        private void Ordersbutton_Click(object sender, EventArgs e)
        {
            AddQuantity of = new AddQuantity();
            of.Show();
        }

        private void Offersbutton_Click(object sender, EventArgs e)
        {
            AvailableProduct ap = new AvailableProduct();
            ap.Show();
        }
    }
}
