namespace WinFormsApp2
{
    partial class Cartform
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Cartform));
            dataGridView1 = new DataGridView();
            Printbutton = new Button();
            MakePaymentbutton = new Button();
            CashTextBox = new TextBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(74, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(574, 212);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Printbutton
            // 
            Printbutton.BackColor = Color.Tomato;
            Printbutton.Location = new Point(74, 249);
            Printbutton.Name = "Printbutton";
            Printbutton.Size = new Size(182, 23);
            Printbutton.TabIndex = 1;
            Printbutton.Text = "Prepare Invoice";
            Printbutton.UseVisualStyleBackColor = false;
            Printbutton.Click += Printbutton_Click;
            // 
            // MakePaymentbutton
            // 
            MakePaymentbutton.BackColor = Color.DarkSeaGreen;
            MakePaymentbutton.Location = new Point(295, 294);
            MakePaymentbutton.Name = "MakePaymentbutton";
            MakePaymentbutton.Size = new Size(146, 23);
            MakePaymentbutton.TabIndex = 2;
            MakePaymentbutton.Text = "Make Payment";
            MakePaymentbutton.UseVisualStyleBackColor = false;
            MakePaymentbutton.Click += MakePaymentbutton_Click;
            // 
            // CashTextBox
            // 
            CashTextBox.Location = new Point(295, 265);
            CashTextBox.Name = "CashTextBox";
            CashTextBox.Size = new Size(146, 23);
            CashTextBox.TabIndex = 3;
            CashTextBox.TextChanged += textBox1_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ActiveCaption;
            label1.Location = new Point(295, 247);
            label1.Name = "label1";
            label1.Size = new Size(81, 15);
            label1.TabIndex = 4;
            label1.Text = "Enter Amount";
            // 
            // Cartform
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(CashTextBox);
            Controls.Add(MakePaymentbutton);
            Controls.Add(Printbutton);
            Controls.Add(dataGridView1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Cartform";
            Text = "Cartform";
            Load += Cartform_Load_1;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button Printbutton;
        private Button MakePaymentbutton;
        private TextBox CashTextBox;
        private Label label1;
    }
}