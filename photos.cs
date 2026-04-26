using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace socialmedia
{
    public partial class photos : Form
    {
        int i = 1;
        public photos()
        {
            InitializeComponent();
            changeImage(1);
        }

        private void goNExt(object sender, EventArgs e)
        {
            i++;
            if (i > 13)
            {
                i = 1;
            }
            changeImage(i);
        }

        private void goBAck(object sender, EventArgs e)
        {
            i--;
            if (i < 1)
            {
                i = 13;
            }
            changeImage(i);
        }
        private void changeImage(int num)
        {
            switch (num)
            {
                case 1:
                    pictureBox1.Image = Properties.Resources._20221009_133340;
                    break;
                case 2:
                    pictureBox1.Image = Properties.Resources._20221112_034010;
                    break;
                case 3:
                    pictureBox1.Image = Properties.Resources._20221118_192712;
                    break;
                case 4:
                    pictureBox1.Image = Properties.Resources._20230118_120136;
                    break;
                case 5:
                    pictureBox1.Image = Properties.Resources._20230121_224015;
                    break;
                case 6:
                    pictureBox1.Image = Properties.Resources.FB_IMG_1624425333861;
                    break;
                case 7:
                    pictureBox1.Image = Properties.Resources.FB_IMG_1657273852776;
                    break;
                case 8:
                    pictureBox1.Image = Properties.Resources.FB_IMG_1660232337887;
                    break;
                case 9:
                    pictureBox1.Image = Properties.Resources.FB_IMG_1665134126972;
                    break;
                case 10:
                    pictureBox1.Image = Properties.Resources.FB_IMG_1680583364656;
                    break;
                case 11:
                    pictureBox1.Image = Properties.Resources.IMG_20230305_162907_974;
                    break;
                case 12:
                    pictureBox1.Image = Properties.Resources.the_boys;
                    break;
                case 13:
                    pictureBox1.Image = Properties.Resources.banner;
                    break;
            }
        }
    }
}
