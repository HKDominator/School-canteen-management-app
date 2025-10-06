using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Cantina
{
    public partial class Meniu : Form
    {
        int i = 0;
        SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Programe\Cantina scolii atestat\Cantina\Cantina\CantinaScolii.mdf;Integrated Security=True");

        public Meniu()
        {
            InitializeComponent();
        }

        private void Meniu_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'cantinaScoliiDataSet.Meniu' table. You can move, or remove it, as needed.
            this.meniuTableAdapter.Fill(this.cantinaScoliiDataSet.Meniu);
            this.ControlBox = false;
            display();
        }

        public void display()
        {
            SqlDataAdapter show = new SqlDataAdapter("SELECT * FROM [dbo].[Meniu]", connect);
            DataTable dt = new DataTable();
            show.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                dataGridView1.DataSource = dt;
            }
            try
            {
                int sum;
                DateTime datetime = Convert.ToDateTime( dataGridView1.Rows[i].Cells[0].Value );
                DayOfWeek day = datetime.DayOfWeek;
                string daystring = day.ToString();
                if (daystring == "Monday")
                    daystring = "luni";
                else if (daystring == "Tuesday")
                    daystring = "marți";
                else if (daystring == "Wednesday")
                    daystring = "miercuri";
                else if (daystring == "Thursday")
                    daystring = "joi";
                else if (daystring == "Friday")
                    daystring = "vineri";
                datalabel.Text = Convert.ToString("În ziua de " + daystring + " meniul este următorul:");
                felul1label.Text = Convert.ToString("Pentru felul I este: " + dataGridView1.Rows[i].Cells[1].Value + " care are " + dataGridView1.Rows[i].Cells[2].Value + " calorii.");
                felul2label.Text = Convert.ToString("Pentru felul II este: " + dataGridView1.Rows[i].Cells[3].Value + " care are " + dataGridView1.Rows[i].Cells[4].Value + " calorii.");
                desertlabel.Text = Convert.ToString("Pentru felul II este: " + dataGridView1.Rows[i].Cells[5].Value + " care are " + dataGridView1.Rows[i].Cells[6].Value + " calorii.");
                sum = Convert.ToInt32(dataGridView1.Rows[i].Cells[2].Value) + Convert.ToInt32(dataGridView1.Rows[i].Cells[4].Value) + Convert.ToInt32(dataGridView1.Rows[i].Cells[6].Value);
                totalcalorii.Text = "Totalul caloriilor este: " + sum;
            }
            catch( Exception ex )
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void datalabel_Click(object sender, EventArgs e)
        {

        }

        private void next_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows[i + 1].Cells[0].Value != null)
            {
                i++;
                display();
            }
            else MessageBox.Show("Ati ajuns la ultimul element!");
        }
    
        private void back_Click(object sender, EventArgs e)
        {
            if (i > 0)
            {
                i--;
                display();
            }
            else MessageBox.Show("Ati ajuns la primul element");
        }

        private void felul1label_Click(object sender, EventArgs e)
        {

        }
    }
}
