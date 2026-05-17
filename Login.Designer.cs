namespace WinFormsApp2
{
    partial class Loginpage
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Loginpage));
            Registerbutton = new Button();
            PasswordtextBox = new TextBox();
            usernametextBox = new TextBox();
            label1 = new Label();
            label2 = new Label();
            Cancel = new Button();
            loginbutton = new Button();
            SuspendLayout();
            // 
            // Registerbutton
            // 
            Registerbutton.BackColor = SystemColors.ControlLight;
            Registerbutton.Location = new Point(74, 222);
            Registerbutton.Name = "Registerbutton";
            Registerbutton.Size = new Size(75, 23);
            Registerbutton.TabIndex = 0;
            Registerbutton.Text = "Register";
            Registerbutton.UseVisualStyleBackColor = false;
            Registerbutton.Click += button1_Click;
            // 
            // PasswordtextBox
            // 
            PasswordtextBox.Location = new Point(74, 178);
            PasswordtextBox.Name = "PasswordtextBox";
            PasswordtextBox.PasswordChar = '*';
            PasswordtextBox.Size = new Size(270, 23);
            PasswordtextBox.TabIndex = 1;
            PasswordtextBox.TextChanged += PasswordtextBox_TextChanged;
            // 
            // usernametextBox
            // 
            usernametextBox.Location = new Point(74, 125);
            usernametextBox.Name = "usernametextBox";
            usernametextBox.Size = new Size(270, 23);
            usernametextBox.TabIndex = 2;
            usernametextBox.TextChanged += usernametextBox_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(74, 107);
            label1.Name = "label1";
            label1.Size = new Size(62, 15);
            label1.TabIndex = 3;
            label1.Text = "UserName\r\n";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(74, 160);
            label2.Name = "label2";
            label2.Size = new Size(57, 15);
            label2.TabIndex = 4;
            label2.Text = "Password";
            label2.Click += label2_Click;
            // 
            // Cancel
            // 
            Cancel.BackColor = Color.Transparent;
            Cancel.Location = new Point(269, 222);
            Cancel.Name = "Cancel";
            Cancel.Size = new Size(75, 23);
            Cancel.TabIndex = 5;
            Cancel.Text = "Cancel";
            Cancel.UseVisualStyleBackColor = false;
            // 
            // loginbutton
            // 
            loginbutton.BackColor = Color.Beige;
            loginbutton.ForeColor = Color.Navy;
            loginbutton.Location = new Point(178, 222);
            loginbutton.Name = "loginbutton";
            loginbutton.Size = new Size(75, 23);
            loginbutton.TabIndex = 7;
            loginbutton.Text = "login";
            loginbutton.UseVisualStyleBackColor = false;
            loginbutton.Click += loginbutton_Click;
            // 
            // Loginpage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(800, 450);
            Controls.Add(loginbutton);
            Controls.Add(Cancel);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(usernametextBox);
            Controls.Add(PasswordtextBox);
            Controls.Add(Registerbutton);
            ForeColor = Color.Indigo;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Loginpage";
            Text = "Login Page";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Registerbutton;
        private TextBox PasswordtextBox;
        private TextBox usernametextBox;
        private Label label1;
        private Label label2;
        private Button Cancel;
        private Button loginbutton;
    }
}
