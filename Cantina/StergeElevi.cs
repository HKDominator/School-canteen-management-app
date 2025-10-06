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
    public partial class StergeElevi : Form
    {
        SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Programe\Cantina scolii atestat\Cantina\Cantina\CantinaScolii.mdf;Integrated Security=True");
        public StergeElevi()
        {
            InitializeComponent();
        }

        private void StergeElevi_Load(object sender, EventArgs e)
        {
            this.eleviTableAdapter.Fill(this.cantinaScoliiDataSet.Elevi);
            display();
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if( e.RowIndex > 0 )
            {
                DataGridViewRow row = this.dataGridView1.Rows[e.RowIndex];
                Nume.Text = row.Cells[0].Value.ToString();
                Prenume.Text = row.Cells[1].Value.ToString();
                Clasa.Text = row.Cells[2].Value.ToString();
            }
        }

        public void display()
        {
            SqlDataAdapter show = new SqlDataAdapter("SELECT * FROM [dbo].[Elevi]", connect);
            DataTable dt = new DataTable();
            show.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                dataGridView1.DataSource = dt;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (Nume.Text != "" && Prenume.Text != "" && Clasa.Text != "")
            {
                try
                {
                    connect.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM [dbo].[Elevi] WHERE Nume = @Nume AND Prenume = @Prenume AND Clasa = @Clasa", connect);
                    cmd.Parameters.AddWithValue("@Nume", Nume.Text);
                    cmd.Parameters.AddWithValue("@Prenume", Prenume.Text);
                    cmd.Parameters.AddWithValue("@Clasa", Convert.ToInt32(Clasa.Text));
                    cmd.ExecuteNonQuery();
                    display();
                    Nume.Text = "";
                    Prenume.Text = "";
                    Clasa.Text = "";
                    MessageBox.Show("A fost șters elevul!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                connect.Close();
            }
            else
            {
                MessageBox.Show("Introduceți toate datele!");
            }
        }
    }
}
