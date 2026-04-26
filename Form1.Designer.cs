namespace socialmedia
{
    partial class Form1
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
            exitbtn = new Button();
            regbtn = new Button();
            txtconpass = new TextBox();
            label5 = new Label();
            txtpass = new TextBox();
            label4 = new Label();
            txtemail = new TextBox();
            label3 = new Label();
            txtuser = new TextBox();
            label2 = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // exitbtn
            // 
            exitbtn.BackColor = Color.FromArgb(255, 224, 192);
            exitbtn.Cursor = Cursors.Hand;
            exitbtn.FlatAppearance.BorderSize = 0;
            exitbtn.FlatStyle = FlatStyle.Flat;
            exitbtn.ForeColor = Color.Violet;
            exitbtn.Location = new Point(54, 521);
            exitbtn.Margin = new Padding(5, 3, 5, 3);
            exitbtn.Name = "exitbtn";
            exitbtn.Size = new Size(338, 46);
            exitbtn.TabIndex = 32;
            exitbtn.Text = "Exit";
            exitbtn.UseVisualStyleBackColor = false;
            exitbtn.Click += close;
            // 
            // regbtn
            // 
            regbtn.BackColor = Color.FromArgb(255, 224, 192);
            regbtn.Cursor = Cursors.Hand;
            regbtn.FlatAppearance.BorderSize = 0;
            regbtn.FlatStyle = FlatStyle.Flat;
            regbtn.ForeColor = Color.Violet;
            regbtn.Location = new Point(54, 447);
            regbtn.Margin = new Padding(5, 3, 5, 3);
            regbtn.Name = "regbtn";
            regbtn.Size = new Size(338, 46);
            regbtn.TabIndex = 31;
            regbtn.Text = "Register";
            regbtn.UseVisualStyleBackColor = false;
            regbtn.Click += register;
            // 
            // txtconpass
            // 
            txtconpass.BackColor = Color.FromArgb(255, 224, 192);
            txtconpass.BorderStyle = BorderStyle.None;
            txtconpass.Font = new Font("MS Gothic", 16.2F, FontStyle.Regular, GraphicsUnit.Point);
            txtconpass.Location = new Point(54, 352);
            txtconpass.Margin = new Padding(5, 3, 5, 3);
            txtconpass.Multiline = true;
            txtconpass.Name = "txtconpass";
            txtconpass.Size = new Size(338, 37);
            txtconpass.TabIndex = 30;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(54, 310);
            label5.Margin = new Padding(5, 0, 5, 0);
            label5.Name = "label5";
            label5.Size = new Size(157, 23);
            label5.TabIndex = 29;
            label5.Text = "Confirm password";
            // 
            // txtpass
            // 
            txtpass.BackColor = Color.FromArgb(255, 224, 192);
            txtpass.BorderStyle = BorderStyle.None;
            txtpass.Font = new Font("MS Gothic", 16.2F, FontStyle.Regular, GraphicsUnit.Point);
            txtpass.Location = new Point(54, 257);
            txtpass.Margin = new Padding(5, 3, 5, 3);
            txtpass.Multiline = true;
            txtpass.Name = "txtpass";
            txtpass.Size = new Size(338, 37);
            txtpass.TabIndex = 28;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(54, 222);
            label4.Margin = new Padding(5, 0, 5, 0);
            label4.Name = "label4";
            label4.Size = new Size(84, 23);
            label4.TabIndex = 27;
            label4.Text = "Password";
            // 
            // txtemail
            // 
            txtemail.BackColor = Color.FromArgb(255, 224, 192);
            txtemail.BorderStyle = BorderStyle.None;
            txtemail.Font = new Font("MS Gothic", 16.2F, FontStyle.Regular, GraphicsUnit.Point);
            txtemail.Location = new Point(54, 168);
            txtemail.Margin = new Padding(5, 3, 5, 3);
            txtemail.Multiline = true;
            txtemail.Name = "txtemail";
            txtemail.Size = new Size(338, 37);
            txtemail.TabIndex = 26;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(54, 134);
            label3.Margin = new Padding(5, 0, 5, 0);
            label3.Name = "label3";
            label3.Size = new Size(61, 23);
            label3.TabIndex = 25;
            label3.Text = "E-mail";
            // 
            // txtuser
            // 
            txtuser.BackColor = Color.FromArgb(255, 224, 192);
            txtuser.BorderStyle = BorderStyle.None;
            txtuser.Font = new Font("MS Gothic", 16.2F, FontStyle.Regular, GraphicsUnit.Point);
            txtuser.Location = new Point(54, 94);
            txtuser.Margin = new Padding(5, 3, 5, 3);
            txtuser.Multiline = true;
            txtuser.Name = "txtuser";
            txtuser.Size = new Size(338, 37);
            txtuser.TabIndex = 24;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(54, 58);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(89, 23);
            label2.TabIndex = 23;
            label2.Text = "Username";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("MS Gothic", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(132, 9);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(159, 34);
            label1.TabIndex = 22;
            label1.Text = "Register";
            label1.Click += label1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(422, 618);
            Controls.Add(exitbtn);
            Controls.Add(regbtn);
            Controls.Add(txtconpass);
            Controls.Add(label5);
            Controls.Add(txtpass);
            Controls.Add(label4);
            Controls.Add(txtemail);
            Controls.Add(label3);
            Controls.Add(txtuser);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Nirmala UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            ForeColor = Color.FromArgb(164, 84, 174);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 3, 4, 3);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button exitbtn;
        private Button regbtn;
        private TextBox txtconpass;
        private Label label5;
        private TextBox txtpass;
        private Label label4;
        private TextBox txtemail;
        private Label label3;
        private TextBox txtuser;
        private Label label2;
        private Label label1;
    }
}