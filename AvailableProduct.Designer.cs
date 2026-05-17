namespace WinFormsApp2
{
    partial class AvailableProduct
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AvailableProduct));
            textBox1 = new TextBox();
            label1 = new Label();
            Searchbutton = new Button();
            ShowAllProductbutton = new Button();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(47, 77);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(291, 23);
            textBox1.TabIndex = 0;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ActiveCaption;
            label1.Location = new Point(47, 59);
            label1.Name = "label1";
            label1.Size = new Size(121, 15);
            label1.TabIndex = 1;
            label1.Text = "Enter cupon Number ";
            // 
            // Searchbutton
            // 
            Searchbutton.BackColor = Color.SkyBlue;
            Searchbutton.Location = new Point(135, 106);
            Searchbutton.Name = "Searchbutton";
            Searchbutton.Size = new Size(75, 23);
            Searchbutton.TabIndex = 2;
            Searchbutton.Text = "Search";
            Searchbutton.UseVisualStyleBackColor = false;
            Searchbutton.Click += Searchbutton_Click;
            // 
            // ShowAllProductbutton
            // 
            ShowAllProductbutton.BackColor = Color.BurlyWood;
            ShowAllProductbutton.Location = new Point(101, 135);
            ShowAllProductbutton.Name = "ShowAllProductbutton";
            ShowAllProductbutton.Size = new Size(132, 23);
            ShowAllProductbutton.TabIndex = 3;
            ShowAllProductbutton.Text = "Show All Products";
            ShowAllProductbutton.UseVisualStyleBackColor = false;
            ShowAllProductbutton.Click += ShowAllProductbutton_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(344, 29);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(383, 309);
            dataGridView1.TabIndex = 4;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // AvailableProduct
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView1);
            Controls.Add(ShowAllProductbutton);
            Controls.Add(Searchbutton);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "AvailableProduct";
            Text = "AvailableProduct";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Label label1;
        private Button Searchbutton;
        private Button ShowAllProductbutton;
        private DataGridView dataGridView1;
    }
}