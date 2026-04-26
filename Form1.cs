namespace socialmedia
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void close(object sender, EventArgs e)
        {
           
                this.Close();
            
        }

        private void register(object sender, EventArgs e)
        {
            if (txtuser.Text == "" || txtemail.Text == "" || txtpass.Text == "" || txtconpass.Text == "")
            {
                MessageBox.Show("Username and password are empty please fill them", "Invalid registration", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (txtpass.Text != txtconpass.Text)
            {
                MessageBox.Show("Passwords dont match", "Try again", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                using (StreamWriter streamWriter = new StreamWriter("users.txt"))
                {
                    streamWriter.WriteLine(txtuser.Text);
                }

                this.Hide();
                bookface bookface = new bookface();
                bookface.ShowDialog();
            }
        }
    }
}