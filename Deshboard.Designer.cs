namespace WinFormsApp2
{
    partial class Deshboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Deshboard));
            AddProductbutton = new Button();
            Addquantitybutton = new Button();
            cartsbutton = new Button();
            Availableproduct = new Button();
            SuspendLayout();
            // 
            // AddProductbutton
            // 
            AddProductbutton.BackColor = Color.YellowGreen;
            AddProductbutton.Location = new Point(53, 44);
            AddProductbutton.Name = "AddProductbutton";
            AddProductbutton.Size = new Size(136, 84);
            AddProductbutton.TabIndex = 0;
            AddProductbutton.Text = "Add Product";
            AddProductbutton.UseVisualStyleBackColor = false;
            AddProductbutton.Click += PurchaseProductbutton_Click;
            // 
            // Addquantitybutton
            // 
            Addquantitybutton.BackColor = Color.SandyBrown;
            Addquantitybutton.Location = new Point(534, 44);
            Addquantitybutton.Name = "Addquantitybutton";
            Addquantitybutton.Size = new Size(136, 84);
            Addquantitybutton.TabIndex = 1;
            Addquantitybutton.Text = "Add quantity";
            Addquantitybutton.UseVisualStyleBackColor = false;
            Addquantitybutton.Click += Ordersbutton_Click;
            // 
            // cartsbutton
            // 
            cartsbutton.BackColor = Color.Coral;
            cartsbutton.Location = new Point(283, 44);
            cartsbutton.Name = "cartsbutton";
            cartsbutton.Size = new Size(145, 86);
            cartsbutton.TabIndex = 2;
            cartsbutton.Text = "carts";
            cartsbutton.UseVisualStyleBackColor = false;
            cartsbutton.Click += Cartsbutton_Click;
            // 
            // Availableproduct
            // 
            Availableproduct.BackColor = Color.ForestGreen;
            Availableproduct.Location = new Point(53, 210);
            Availableproduct.Name = "Availableproduct";
            Availableproduct.Size = new Size(136, 84);
            Availableproduct.TabIndex = 3;
            Availableproduct.Text = "Available Products";
            Availableproduct.UseVisualStyleBackColor = false;
            Availableproduct.Click += Offersbutton_Click;
            // 
            // Deshboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 450);
            Controls.Add(Availableproduct);
            Controls.Add(cartsbutton);
            Controls.Add(Addquantitybutton);
            Controls.Add(AddProductbutton);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Deshboard";
            Text = "Deshboard";
            ResumeLayout(false);
        }

        #endregion

        private Button AddProductbutton;
        private Button Addquantitybutton;
        private Button cartsbutton;
        private Button Availableproduct;
    }
}