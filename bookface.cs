using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace socialmedia
{
    public partial class bookface : Form
    {
        private const string userListFilePath = "friends.txt";
        public bookface()
        {
            InitializeComponent();
            txtpost.KeyDown += TextBoxPost_KeyDown;
        }

        private void label1_Click(object sender, EventArgs e)
        {
            name.Text = File.ReadAllText("D:\\gpicoursework\\socialmedia\\socialmedia\\bin\\Debug\\net6.0-windows\\users.txt");
        }

        private void postinfo(object sender, EventArgs e)
        {

        }
        private void TextBoxPost_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string postText = txtpost.Text;

                System.Windows.Forms.Label newLabel = new System.Windows.Forms.Label
                {
                    Text = postText,
                    Width = panel1.Width - 10,
                    Location = new System.Drawing.Point(250, 250),
                     Font = new System.Drawing.Font("Arial", 20),  
                    AutoSize = true
                };

                panel1.Controls.Add(newLabel);

                txtpost.Clear();
            }
        }

        private void openGallery(object sender, EventArgs e)
        {
            photos pics = new photos();
            pics.Show();
        }

        private void changeProfilePick(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "(*.jpg; *.jpeg; *.png)|*.jpg; *.jpeg; *.png;";
            if (open.ShowDialog() == DialogResult.OK)
            {

                pictureBox1.Image = new Bitmap(open.FileName);
                pictureBox1.Text = open.FileName;
            }
        }

        private void changebannerpic(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "(*.jpg; *.jpeg; *.png;)|*.jpg; *.jpeg; *.png;";
            if (open.ShowDialog() == DialogResult.OK)
            {

                pictureBox2.Image = new Bitmap(open.FileName);
                pictureBox2.Text = open.FileName;
            }
        }

        private void friendList(object sender, EventArgs e)
        {
            List<string> userNames = LoadUserNames();

            if (userNames.Count > 0)
            {
                string userList = string.Join(Environment.NewLine, userNames);
                txtfriends.Text = userList;
            }
            else
            {
                MessageBox.Show("No users found.");
            }
        }
        private List<string> LoadUserNames()
        {
            List<string> userNames = new List<string>();

            try
            {
                if (File.Exists("D:\\gpicoursework\\socialmedia\\socialmedia\\bin\\Debug\\friends.txt"))
                {
                    userNames = new List<string>(File.ReadAllLines("D:\\gpicoursework\\socialmedia\\socialmedia\\bin\\Debug\\friends.txt"));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while loading user names: " + ex.Message);
            }

            return userNames;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string text = frSearcher.Text;

            File.AppendAllText("D:\\gpicoursework\\socialmedia\\socialmedia\\bin\\Debug\\friends.txt", text +

                Environment.NewLine);
            frSearcher.Text = string.Empty;
        }


        private void forMe(object sender, EventArgs e)
        {

        }

        private void exit(object sender, EventArgs e)
        {
            this.Close();
        }
    }


}
