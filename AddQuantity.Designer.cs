namespace WinFormsApp2
{
    partial class AddQuantity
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddQuantity));
            dataGridView1 = new DataGridView();
            textBoxQuantity = new TextBox();
            EnterQuantity = new Label();
            AddQuantitybutton = new Button();
            ProductcomboBox = new ComboBox();
            Productlabel = new Label();
            NewProducttextBox = new TextBox();
            AddNewProductbutton = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(22, 26);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(366, 170);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // textBoxQuantity
            // 
            textBoxQuantity.Location = new Point(39, 271);
            textBoxQuantity.Name = "textBoxQuantity";
            textBoxQuantity.Size = new Size(198, 23);
            textBoxQuantity.TabIndex = 1;
            textBoxQuantity.TextChanged += textBox1_TextChanged;
            // 
            // EnterQuantity
            // 
            EnterQuantity.AutoSize = true;
            EnterQuantity.BackColor = SystemColors.ActiveCaption;
            EnterQuantity.Location = new Point(42, 253);
            EnterQuantity.Name = "EnterQuantity";
            EnterQuantity.Size = new Size(80, 15);
            EnterQuantity.TabIndex = 2;
            EnterQuantity.Text = "EnterQuantity";
            // 
            // AddQuantitybutton
            // 
            AddQuantitybutton.BackColor = Color.Coral;
            AddQuantitybutton.Location = new Point(89, 300);
            AddQuantitybutton.Name = "AddQuantitybutton";
            AddQuantitybutton.Size = new Size(106, 23);
            AddQuantitybutton.TabIndex = 3;
            AddQuantitybutton.Text = "Add Quantity";
            AddQuantitybutton.UseVisualStyleBackColor = false;
            AddQuantitybutton.Click += AddQuantitybutton_Click;
            // 
            // ProductcomboBox
            // 
            ProductcomboBox.FormattingEnabled = true;
            ProductcomboBox.Location = new Point(39, 227);
            ProductcomboBox.Name = "ProductcomboBox";
            ProductcomboBox.Size = new Size(198, 23);
            ProductcomboBox.TabIndex = 4;
            ProductcomboBox.SelectedIndexChanged += ProductcomboBox_SelectedIndexChanged;
            // 
            // Productlabel
            // 
            Productlabel.AutoSize = true;
            Productlabel.BackColor = SystemColors.ActiveCaption;
            Productlabel.Location = new Point(39, 209);
            Productlabel.Name = "Productlabel";
            Productlabel.Size = new Size(83, 15);
            Productlabel.TabIndex = 5;
            Productlabel.Text = "Select Product";
            // 
            // NewProducttextBox
            // 
            NewProducttextBox.Location = new Point(447, 245);
            NewProducttextBox.Name = "NewProducttextBox";
            NewProducttextBox.Size = new Size(220, 23);
            NewProducttextBox.TabIndex = 6;
            NewProducttextBox.TextChanged += NewProducttextBox_TextChanged;
            // 
            // AddNewProductbutton
            // 
            AddNewProductbutton.BackColor = SystemColors.Highlight;
            AddNewProductbutton.Location = new Point(484, 271);
            AddNewProductbutton.Name = "AddNewProductbutton";
            AddNewProductbutton.Size = new Size(126, 23);
            AddNewProductbutton.TabIndex = 7;
            AddNewProductbutton.Text = "AddNewProduct";
            AddNewProductbutton.UseVisualStyleBackColor = false;
            AddNewProductbutton.Click += AddNewProductbutton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ActiveCaption;
            label1.Location = new Point(447, 227);
            label1.Name = "label1";
            label1.Size = new Size(100, 15);
            label1.TabIndex = 8;
            label1.Text = "EnterNewProduct";
            label1.Click += label1_Click;
            // 
            // AddQuantity
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(AddNewProductbutton);
            Controls.Add(NewProducttextBox);
            Controls.Add(Productlabel);
            Controls.Add(ProductcomboBox);
            Controls.Add(AddQuantitybutton);
            Controls.Add(EnterQuantity);
            Controls.Add(textBoxQuantity);
            Controls.Add(dataGridView1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "AddQuantity";
            Text = "AddQuantity";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private TextBox textBoxQuantity;
        private Label EnterQuantity;
        private Button AddQuantitybutton;
        private ComboBox ProductcomboBox;
        private Label Productlabel;
        private TextBox NewProducttextBox;
        private Button AddNewProductbutton;
        private Label label1;
    }
}