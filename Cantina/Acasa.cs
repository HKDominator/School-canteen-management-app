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
    public partial class Acasa : Form
    {
        public string user { set; get; }
        public Acasa()
        {
            InitializeComponent();
        }

        private void Acasa_Load(object sender, EventArgs e)
        {
            welcome.Text = "Bine ai venit " + user + "!"+  '\n' + " Laughter is brightest in the place where food is good. - Irish Proverb";
        }
    }
}
