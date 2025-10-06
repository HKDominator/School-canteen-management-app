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
    public partial class AdaugaElevi : Form
    {
        SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Programe\Cantina scolii atestat\Cantina\Cantina\CantinaScolii.mdf;Integrated Security=True");
        string username, password = "";
        int lungime;
        public AdaugaElevi()
        {
            InitializeComponent();
        }

        private void AdaugaElevi_Load(object sender, EventArgs e)
        {
            this.eleviTableAdapter1.Fill(this.cantinaScoliiDataSet.Elevi);
            display();
        }

        private void usergenerator( )
        {
            username = Convert.ToString(Nume.Text) + Convert.ToString(Clasa.Text);
            string toatecaracterele = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ!@#$%&*=+-_?/1234567890";
            password = "";
            Random rnd = new Random();
            lungime = rnd.Next(5, 12);
            for (int i = 0; i < lungime; i++)
            {
                int randomnumber = rnd.Next(0, toatecaracterele.Length);
                password += toatecaracterele[randomnumber];
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        public void display() 
        {
            /*SqlDataAdapter show = new SqlDataAdapter("SELECT * FROM [dbo].[Elevi]", connect);
            show.Fill(cantinaScoliiDataSet.Elevi);
            if(cantinaScoliiDataSet.Elevi.Rows.Count > 0 )
            {
                dataGridView1.DataSource = cantinaScoliiDataSet.Elevi;
            }*/
            SqlDataAdapter show = new SqlDataAdapter("SELECT * FROM [dbo].[Elevi]", connect);
            DataTable dt = new DataTable();
            show.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                dataGridView1.DataSource = dt;
            }
        }

        private void Nume_TextChanged(object sender, EventArgs e)
        {

        }

        private void Prenume_TextChanged(object sender, EventArgs e)
        {

        }

        private void Clasa_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            usergenerator();
            string data = "";
            int a, l, z, a1, l1, z1;
            a = monthCalendar1.SelectionRange.Start.Date.Year;
            l = monthCalendar1.SelectionRange.Start.Date.Month;
            z = monthCalendar1.SelectionRange.Start.Date.Day;
            a1 = DateTime.Now.Year;
            l1 = DateTime.Now.Month;
            z1 = DateTime.Now.Day;

            if (a > a1)
            {
                MessageBox.Show("Alege anul cel bun!");
                return;
            }
            else if( a == a1 )
            {
                if( l1 < l )
                {
                    MessageBox.Show("Alege luna cea bună!");
                    return;
                }
                else if( l1 == l && z1 < z )
                {
                    MessageBox.Show("Alege ziua cea bună!");
                    return;
                }
            }

            if( Convert.ToInt32(Clasa.Text) > 12 || Convert.ToInt32(Clasa.Text) < 5 )
            {
                MessageBox.Show("Alege o clasă potrivită!");
                return;
            }

            if (Nume.Text != "" && Prenume.Text != "" && Clasa.Text != "" && Email.Text != "")
            {
                data = Convert.ToString(z) + "/" + Convert.ToString(l) + "/" + Convert.ToString(a);
                //MessageBox.Show(data);
                DateTime datetime = DateTime.ParseExact(data, "d/M/yyyy", null);
                //MessageBox.Show(username + " " + password + " " + data);
                try
                {
                    connect.Open();
                    SqlCommand cmd = new SqlCommand("INSERT INTO [dbo].[Elevi] (Username, Password, Nume, Prenume, Clasa, Email, Data_abonării) VALUES (@Username, @Password, @Nume, @Prenume, @Clasa, @Email, @DataAbonarii)", connect);
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Password", password);
                    cmd.Parameters.AddWithValue("@Nume", Nume.Text);
                    cmd.Parameters.AddWithValue("@Prenume", Prenume.Text);
                    cmd.Parameters.AddWithValue("@Clasa", Convert.ToInt32(Clasa.Text));
                    cmd.Parameters.AddWithValue("@Email", Email.Text);
                    cmd.Parameters.AddWithValue("@DataAbonarii", datetime);
                    cmd.ExecuteNonQuery();
                    display();
                    MessageBox.Show("a FOST ADAugata!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                connect.Close();
            }
            else
            {
                MessageBox.Show("Introduceti toate datele!");
            }
        }
    }
}
