using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cantina
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Random rnd = new Random();
            panel2.Width += rnd.Next(2,10);
            if (panel2.Width >= 700 )
            { 
                timer1.Stop();
                Login lg = new Login();
                this.Hide();
                lg.ShowDialog();
                /*Form2 f2 = new Form2();
                this.Hide();
                f2.ShowDialog();*/
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
