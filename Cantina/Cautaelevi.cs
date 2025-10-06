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
    public partial class Cautaelevi : Form
    {
        SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Programe\Cantina scolii atestat\Cantina\Cantina\CantinaScolii.mdf;Integrated Security=True");
        bool ok = false;
        int coloana = -1;
        public Cautaelevi()
        {
            InitializeComponent();
        }

        private void Cautaelevi_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'cantinaScoliiDataSet.Elevi' table. You can move, or remove it, as needed.
            this.eleviTableAdapter.Fill(this.cantinaScoliiDataSet.Elevi);
            SqlDataAdapter show = new SqlDataAdapter("SELECT * FROM [dbo].[Elevi]", connect);
            DataTable dt = new DataTable();
            show.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                dataGridView1.DataSource = dt;
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            coloana = e.ColumnIndex;
        }

        private void clasatext_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            /*string nume, prenume;
            int clasa;
            if (numetext.Text == "")
                nume = null;
            else
                nume = numetext.Text;
            if (prenumetext.Text == "")
                prenume = null;
            else
                prenume = numetext.Text;
            if (clasatext.Text == "")
                clasa = -1;
            else
                clasa = Convert.ToInt32(clasatext.Text);
            if( ok == true )
            {
                string data = "";
                int a, l, z, a1, l1, z1;
                a = dateTimePicker1.Value.Year;
                l = dateTimePicker1.Value.Month;
                z = dateTimePicker1.Value.Day;
                a1 = DateTime.Now.Year;
                l1 = DateTime.Now.Month;
                z1 = DateTime.Now.Day;

                if (a > a1)
                {
                    MessageBox.Show("Alege anul cel bun!");
                    return;
                }
                else if (a == a1)
                {
                    if (l1 < l)
                    {
                        MessageBox.Show("Alege luna cea bună!");
                        return;
                    }
                    else if (l1 == l && z1 < z)
                    {
                        MessageBox.Show("Alege ziua cea bună!");
                        return;
                    }
                }

                if( clasa == -1 )
                {
                    foreach( DataGridViewRow row in dataGridView1.Rows )
                    {
                        if(row.Cells[0].Value != null && row.)
                    }
                }
            }*/
            try
            {
                string cuvant = valoare.Text.Trim();
                if (string.IsNullOrEmpty(cuvant))
                {
                    return;
                }
                if (coloana == -1)
                {
                    MessageBox.Show("Alegeti o coloana!");
                    return;
                }
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    DataGridViewCell cell = row.Cells[coloana];
                    if (cell.Value != null && cell.Value.ToString().IndexOf(cuvant, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        row.Selected = true;
                        dataGridView1.FirstDisplayedScrollingRowIndex = row.Index;
                        //return;
                    }
                    //return;
                }
            }
            catch( Exception ex )
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            ok = true;
        }

        private void numetext_TextChanged(object sender, EventArgs e)
        {

        }

        private void prenumetext_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
