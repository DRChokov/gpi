namespace socialmedia
{
    partial class bookface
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(bookface));
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            name = new Label();
            txtwall = new Button();
            photos = new Button();
            Friends = new Button();
            aboutme = new Button();
            txtpost = new RichTextBox();
            panel1 = new Panel();
            label1 = new Label();
            txtfriends = new RichTextBox();
            button1 = new Button();
            button2 = new Button();
            frSearcher = new RichTextBox();
            button3 = new Button();
            button4 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(-1, 202);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(145, 179);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(-1, 0);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(926, 260);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // name
            // 
            name.AutoSize = true;
            name.Font = new Font("Calibri", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            name.Location = new Point(164, 202);
            name.Name = "name";
            name.Size = new Size(67, 35);
            name.TabIndex = 2;
            name.Text = "Име";
            name.Click += label1_Click;
            // 
            // txtwall
            // 
            txtwall.BackColor = Color.FromArgb(192, 192, 255);
            txtwall.Font = new Font("MS Gothic", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            txtwall.ForeColor = Color.White;
            txtwall.Location = new Point(150, 259);
            txtwall.Name = "txtwall";
            txtwall.Size = new Size(150, 45);
            txtwall.TabIndex = 3;
            txtwall.Text = "Wall";
            txtwall.UseVisualStyleBackColor = false;
            txtwall.Click += postinfo;
            // 
            // photos
            // 
            photos.BackColor = Color.FromArgb(192, 192, 255);
            photos.Font = new Font("MS Gothic", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            photos.ForeColor = Color.White;
            photos.Location = new Point(306, 259);
            photos.Name = "photos";
            photos.Size = new Size(150, 45);
            photos.TabIndex = 4;
            photos.Text = "Photos";
            photos.UseVisualStyleBackColor = false;
            photos.Click += openGallery;
            // 
            // Friends
            // 
            Friends.BackColor = Color.FromArgb(192, 192, 255);
            Friends.Font = new Font("MS Gothic", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            Friends.ForeColor = Color.White;
            Friends.Location = new Point(462, 259);
            Friends.Name = "Friends";
            Friends.Size = new Size(150, 45);
            Friends.TabIndex = 5;
            Friends.Text = "Friends";
            Friends.UseVisualStyleBackColor = false;
            Friends.Click += friendList;
            // 
            // aboutme
            // 
            aboutme.BackColor = Color.FromArgb(192, 192, 255);
            aboutme.Font = new Font("MS Gothic", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            aboutme.ForeColor = Color.White;
            aboutme.Location = new Point(618, 259);
            aboutme.Name = "aboutme";
            aboutme.Size = new Size(150, 45);
            aboutme.TabIndex = 6;
            aboutme.Text = "About me";
            aboutme.UseVisualStyleBackColor = false;
            aboutme.Click += forMe;
            // 
            // txtpost
            // 
            txtpost.Location = new Point(55, 69);
            txtpost.Name = "txtpost";
            txtpost.Size = new Size(490, 98);
            txtpost.TabIndex = 7;
            txtpost.Text = "";
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtfriends);
            panel1.Controls.Add(txtpost);
            panel1.Location = new Point(149, 260);
            panel1.Name = "panel1";
            panel1.Size = new Size(761, 288);
            panel1.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(626, 72);
            label1.Name = "label1";
            label1.Size = new Size(73, 20);
            label1.TabIndex = 9;
            label1.Text = "Friend list";
            // 
            // txtfriends
            // 
            txtfriends.BackColor = Color.FromArgb(255, 192, 128);
            txtfriends.BorderStyle = BorderStyle.None;
            txtfriends.Location = new Point(575, 95);
            txtfriends.Name = "txtfriends";
            txtfriends.Size = new Size(160, 146);
            txtfriends.TabIndex = 8;
            txtfriends.Text = "";
            // 
            // button1
            // 
            button1.BackColor = Color.Black;
            button1.Location = new Point(122, 338);
            button1.Name = "button1";
            button1.Size = new Size(21, 15);
            button1.TabIndex = 9;
            button1.UseVisualStyleBackColor = false;
            button1.Click += changeProfilePick;
            // 
            // button2
            // 
            button2.BackColor = Color.Black;
            button2.Location = new Point(903, 235);
            button2.Name = "button2";
            button2.Size = new Size(22, 19);
            button2.TabIndex = 8;
            button2.UseVisualStyleBackColor = false;
            button2.Click += changebannerpic;
            // 
            // frSearcher
            // 
            frSearcher.Location = new Point(523, -1);
            frSearcher.Name = "frSearcher";
            frSearcher.Size = new Size(137, 38);
            frSearcher.TabIndex = 10;
            frSearcher.Text = "";
            // 
            // button3
            // 
            button3.BackColor = SystemColors.ActiveCaption;
            button3.Font = new Font("Calibri", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            button3.Location = new Point(654, -1);
            button3.Name = "button3";
            button3.Size = new Size(137, 38);
            button3.TabIndex = 11;
            button3.Text = "Search";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.Red;
            button4.Font = new Font("Calibri", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            button4.ForeColor = Color.White;
            button4.Location = new Point(788, -1);
            button4.Name = "button4";
            button4.Size = new Size(137, 38);
            button4.TabIndex = 12;
            button4.Text = "Exit";
            button4.UseVisualStyleBackColor = false;
            button4.Click += exit;
            // 
            // bookface
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 128);
            ClientSize = new Size(927, 554);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(frSearcher);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(name);
            Controls.Add(txtwall);
            Controls.Add(aboutme);
            Controls.Add(Friends);
            Controls.Add(photos);
            Controls.Add(pictureBox1);
            Controls.Add(pictureBox2);
            Controls.Add(panel1);
            Name = "bookface";
            Text = "bookface";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Label name;
        private Button txtwall;
        private Button photos;
        private Button Friends;
        private Button aboutme;
        private RichTextBox txtpost;
        private Panel panel1;
        private Button button1;
        private Button button2;
        private RichTextBox txtfriends;
        private Label label1;
        private RichTextBox frSearcher;
        private Button button3;
        private Button button4;
    }
}