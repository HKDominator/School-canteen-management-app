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
    public partial class Creeazammeniu : Form
    {
        SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Programe\Cantina scolii atestat\Cantina\Cantina\CantinaScolii.mdf;Integrated Security=True");
        string data = "";
        int a, l, z, a1, l1, z1;
        string felul1, felul2, desert;
        int calorii1, calorii2, calorii3;

        private void Creeazammeniu_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'cantinaScoliiDataSet.Meniu' table. You can move, or remove it, as needed.
            this.meniuTableAdapter.Fill(this.cantinaScoliiDataSet.Meniu);
            // TODO: This line of code loads data into the 'cantinaScoliiDataSet.Desert' table. You can move, or remove it, as needed.
            this.desertTableAdapter.Fill(this.cantinaScoliiDataSet.Desert);
            // TODO: This line of code loads data into the 'cantinaScoliiDataSet.Felul_2' table. You can move, or remove it, as needed.
            this.felul_2TableAdapter.Fill(this.cantinaScoliiDataSet.Felul_2);
            // TODO: This line of code loads data into the 'cantinaScoliiDataSet.Felul_1' table. You can move, or remove it, as needed.
            this.felul_1TableAdapter.Fill(this.cantinaScoliiDataSet.Felul_1);
            felul1combo.Visible = false;
            felul2combo.Visible = false;
            desertcombo.Visible = false;
        }


        public Creeazammeniu()
        {
            InitializeComponent();
        }

        private void desertcombo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        int stadiu1()
        {
            a = monthCalendar1.SelectionRange.Start.Date.Year;
            l = monthCalendar1.SelectionRange.Start.Date.Month;
            z = monthCalendar1.SelectionRange.Start.Date.Day;
            a1 = DateTime.Now.Year;
            l1 = DateTime.Now.Month;
            z1 = DateTime.Now.Day;

            /*if (a > a1)
            {
                MessageBox.Show("Alege anul cel bun!");
                return 0;
            }
            else if (a == a1)
            {
                if (l1 < l)
                {
                    MessageBox.Show("Alege o lună p!");
                    return 0;
                }
                else if (l1 == l && z1 < z)
                {
                    MessageBox.Show("Alege ziua cea bună!");
                    return 0;
                }
            }*/
            data = Convert.ToString(z) + "/" + Convert.ToString(l) + "/" + Convert.ToString(a);
            DateTime datetime1 = DateTime.ParseExact(data, "d/M/yyyy", null);
            DayOfWeek day1 = datetime1.DayOfWeek;
            string daystring1 = day1.ToString();
            if (daystring1 == "Sunday" || daystring1 == "Saturday")
            {
                MessageBox.Show("Alege o zi lucrătoare!");
                return 0;
            }
            return 1;
        }

        void stadiu2()
        {
            felul1 = felul1combo.SelectedValue.ToString();
            try
            {
                connect.Open();
                SqlCommand cmd = new SqlCommand("SELECT [Calorii / 400 de grame] FROM [dbo].[Felul_1] WHERE Denumire = @felul1", connect);
                cmd.Parameters.AddWithValue("@felul1", felul1);
                object result = cmd.ExecuteScalar();
                calorii1 = Convert.ToInt32(result);
            }
            catch( Exception ex )
            {
                MessageBox.Show( ex.Message );
            }
            connect.Close();
        }

        void stadiu3()
        {
            felul2 = felul2combo.SelectedValue.ToString();
            try
            {
                connect.Open();
                SqlCommand cmd = new SqlCommand("SELECT [Calorii / 350 grame] FROM [dbo].[Felul 2] WHERE Denumire = @felul2", connect);
                cmd.Parameters.AddWithValue("@felul2", felul2);
                object result = cmd.ExecuteScalar();
                calorii2 = Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            connect.Close();
        }

        void stadiu4()
        {
            desert = desertcombo.SelectedValue.ToString();
            try
            {
                connect.Open();
                SqlCommand cmd = new SqlCommand("SELECT [Calorii / 150 grame] FROM [dbo].[Desert] WHERE Denumire = @desert", connect);
                cmd.Parameters.AddWithValue("@desert", desert);
                object result = cmd.ExecuteScalar();
                calorii3 = Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            connect.Close();
        }

        int stadiu = 1;

        private void iconButton1_Click(object sender, EventArgs e)
        {
            if (stadiu == 1)
            {
                if (stadiu1() != 0)
                {
                    label2.Text = "Alege felul I: ";
                    monthCalendar1.Visible = false;
                    felul1combo.Visible = true;
                    stadiu = 2;
                }
            }
            else if( stadiu == 2 )
            {
                stadiu2();
                label2.Text = "Alege felul II: ";
                felul1combo.Visible = false;
                felul2combo.Visible = true;
                stadiu = 3;
            }
            else if( stadiu == 3 )
            {
                stadiu3();
                label2.Text = "Alege desertul: ";
                felul2combo.Visible = false;
                desertcombo.Visible = true;
                stadiu = 4;
            }
            else if( stadiu == 4 )
            {
                stadiu4();
                stadiu = 5;
                MessageBox.Show("S-au preluat toate datele!");
                MessageBox.Show("Acestea sunt: \n" + Convert.ToString(data) + " \n Felul 1: " + Convert.ToString(felul1) + " " + Convert.ToString(calorii1) + " calorii" + " \n Felul 2: " + Convert.ToString(felul2) + " " + Convert.ToString(calorii2) + " calorii" + " \n Desert: " + Convert.ToString(desert) + " " + Convert.ToString(calorii3) + " calorii");
            }
            if( stadiu == 5 )
            {
                DateTime datetime = DateTime.ParseExact(data, "d/M/yyyy", null);
                DayOfWeek day = datetime.DayOfWeek;
                string daystring = day.ToString();
                if( daystring == "Monday" )
                {
                    try
                    {
                        connect.Open();
                        SqlCommand cmd = new SqlCommand("DELETE FROM [dbo].[Meniu]", connect);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("A fost șters meniul anterior!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                    connect.Close();
                }
                try
                {
                    connect.Open();
                    SqlCommand cmd = new SqlCommand("INSERT INTO [dbo].[Meniu] (Data, [Felul I], [Calorii Felul I], [Felul II], [Calorii Felul II], [Desert], [Calorii Felul III]) VALUES (@data, @Felul1, @Calorii1, @Felul2, @Calorii2, @Desert, @Calorii3)", connect);
                    cmd.Parameters.AddWithValue("@data", datetime);
                    cmd.Parameters.AddWithValue("@Felul1", felul1);
                    cmd.Parameters.AddWithValue("@Calorii1", calorii1);
                    cmd.Parameters.AddWithValue("@Felul2", felul2);
                    cmd.Parameters.AddWithValue("@Calorii2", calorii2);
                    cmd.Parameters.AddWithValue("@Desert", desert);
                    cmd.Parameters.AddWithValue("@Calorii3", calorii3);
                    cmd.ExecuteNonQuery();
                    SqlDataAdapter show = new SqlDataAdapter("SELECT * FROM [dbo].[Meniu]", connect);
                    DataTable dt = new DataTable();
                    show.Fill(dt);
                    if (dt.Rows.Count > 0)
                    {
                        dataGridView1.DataSource = dt;
                    }
                    MessageBox.Show("A fost adaugată!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                connect.Close();
            }
        }
        private void iconButton3_Click(object sender, EventArgs e)
        {
            if( stadiu == 1 )
            {
                MessageBox.Show("Nu ai unde sa mergi în spate!");
            }
            else if( stadiu == 2 )
            {
                felul1combo.Visible = false;
                monthCalendar1.Visible = true;
                label2.Text = "Alege ziua: ";
                stadiu = 1;
            }
            else if (stadiu == 3)
            {
                felul2combo.Visible = false;
                felul1combo.Visible = true;
                label2.Text = "Alege felul I: ";
                stadiu = 2;
            }
            else if (stadiu == 4)
            {
                desertcombo.Visible = false;
                felul2combo.Visible = true;
                label2.Text = "Alege felul II: ";
                stadiu = 3;
            }
        }
    }
}
