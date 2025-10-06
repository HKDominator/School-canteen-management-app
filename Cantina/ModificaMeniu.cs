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
    public partial class ModificaMeniu : Form
    {
        SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Programe\Cantina scolii atestat\Cantina\Cantina\CantinaScolii.mdf;Integrated Security=True");
        int i = 0;
        bool schimbat = false;
        string felul1, felul2, felul3;
        int caloriiv1, caloriiv2, caloriiv3;
        public ModificaMeniu()
        {
            InitializeComponent();
        }

        private void ModificaMeniu_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'cantinaScoliiDataSet.Desert' table. You can move, or remove it, as needed.
            this.desertTableAdapter.Fill(this.cantinaScoliiDataSet.Desert);
            // TODO: This line of code loads data into the 'cantinaScoliiDataSet.Felul_2' table. You can move, or remove it, as needed.
            this.felul_2TableAdapter.Fill(this.cantinaScoliiDataSet.Felul_2);
            // TODO: This line of code loads data into the 'cantinaScoliiDataSet.Felul_1' table. You can move, or remove it, as needed.
            this.felul_1TableAdapter.Fill(this.cantinaScoliiDataSet.Felul_1);
            // TODO: This line of code loads data into the 'cantinaScoliiDataSet.Meniu' table. You can move, or remove it, as needed.
            this.meniuTableAdapter.Fill(this.cantinaScoliiDataSet.Meniu);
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

                DateTime datetime = Convert.ToDateTime(dataGridView1.Rows[i].Cells[0].Value);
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
                felul1combo.SelectedValue = dataGridView1.Rows[i].Cells[1].Value;
                felul1 = felul1combo.SelectedValue.ToString();
                caloriiv1 = Convert.ToInt32( dataGridView1.Rows[i].Cells[2].Value);
                felul2combo.SelectedValue = dataGridView1.Rows[i].Cells[3].Value;
                felul2 = felul2combo.SelectedValue.ToString();
                caloriiv2 = Convert.ToInt32(dataGridView1.Rows[i].Cells[4].Value);
                desertcombo.SelectedValue = dataGridView1.Rows[i].Cells[5].Value;
                felul3 = desertcombo.SelectedValue.ToString();
                caloriiv3 = Convert.ToInt32(dataGridView1.Rows[i].Cells[6].Value);
                sum = Convert.ToInt32(dataGridView1.Rows[i].Cells[2].Value) + Convert.ToInt32(dataGridView1.Rows[i].Cells[4].Value) + Convert.ToInt32(dataGridView1.Rows[i].Cells[6].Value);
                totalcalorii.Text = "Totalul caloriilor este: " + sum;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void next_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows[i + 1].Cells[0].Value != null)
            {
                i++;
                schimbat = false;
                display();
            }
            else MessageBox.Show("Ai ajuns deja la ultimul element!");
        }

        private void back_Click(object sender, EventArgs e)
        {
            if (i > 0)
            {
                i--;
                schimbat = false;
                display();
            }
            else MessageBox.Show("Ai ajuns deja la primul element!");
            }

            private void datalabel_Click(object sender, EventArgs e)
        {

        }

        private void felul1label_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            schimbat = true;
        }

        private void felul1combo_SelectedIndexChanged(object sender, EventArgs e)
        {
            schimbat = true;
        }

        private void desertcombo_SelectedIndexChanged(object sender, EventArgs e)
        {
            schimbat = true;
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            int calorii1 = 0, calorii2 = 0, calorii3 = 0 ;
            if ( schimbat == true )
            {
                schimbat = false;
                try
                {
                    connect.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE [dbo].[Meniu] SET [Felul I] = @felul1, [Calorii Felul I] = @calorii1, [Felul II] = @felul2, [Calorii Felul II] = @calorii2, [Desert] = @desert, [Calorii Felul III] = @calorii3 WHERE [Felul I] = @felulV1 and [Calorii Felul I] = @caloriiV1 and [Felul II] = @felulV2 and [Calorii Felul II] = @caloriiV2 and [Desert] = @desertV and [Calorii Felul III] = @caloriiV3", connect);
                    cmd.Parameters.AddWithValue("@felul1", felul1combo.SelectedValue.ToString());

                    /*foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.Cells[1].Value != null && row.Cells[1].Value.ToString() == felul1combo.SelectedValue.ToString())
                        {
                            rowIndex = row.Index;
                            break;
                        }
                    }*/


                    foreach (DataRow row in felul_1TableAdapter.GetData().Rows)
                    {
                        if (row["Denumire"]!= null && row["Denumire"].ToString() == felul1combo.SelectedValue.ToString())
                        {
                            calorii1 = Convert.ToInt32(row["Calorii / 400 de grame"]);
                            break;
                        }
                    }

                    //MessageBox.Show(Convert.ToString(calorii1));

                    cmd.Parameters.AddWithValue("@calorii1", calorii1);
                    cmd.Parameters.AddWithValue("@felul2", felul2combo.SelectedValue.ToString());
                    /*foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.Cells[3].Value != null && row.Cells[3].Value.ToString() == felul2combo.SelectedValue.ToString())
                        {
                            rowIndex = row.Index;
                            break;
                        }
                    }*/
                    foreach (DataRow row in felul_2TableAdapter.GetData().Rows)
                    {
                        if (row["Denumire"] != null && row["Denumire"].ToString() == felul2combo.SelectedValue.ToString())
                        {
                            calorii2 = Convert.ToInt32(row["Calorii / 350 grame"]);
                            break;
                        }
                    }
                    cmd.Parameters.AddWithValue("@calorii2", calorii2);
                    cmd.Parameters.AddWithValue("@desert", desertcombo.SelectedValue.ToString());
                    /*foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.Cells[5].Value != null && row.Cells[5].Value.ToString() == desertcombo.SelectedValue.ToString())
                        {
                            rowIndex = row.Index;
                            break;
                        }
                    }*/

                    foreach (DataRow row in desertTableAdapter.GetData().Rows)
                    {
                        if (row["Denumire"] != null && row["Denumire"].ToString() == desertcombo.SelectedValue.ToString())
                        {
                            calorii3 = Convert.ToInt32(row["Calorii / 150 grame"]);
                            break;
                        }
                    }
                    cmd.Parameters.AddWithValue("@calorii3", calorii3);
                    cmd.Parameters.AddWithValue("@felulV1", felul1);
                    cmd.Parameters.AddWithValue("@caloriiV1", caloriiv1);
                    cmd.Parameters.AddWithValue("@felulV2", felul2);
                    cmd.Parameters.AddWithValue("@caloriiV2", caloriiv2);
                    cmd.Parameters.AddWithValue("@desertV", felul3);
                    cmd.Parameters.AddWithValue("@caloriiV3", caloriiv3);
                    cmd.ExecuteNonQuery();
                    connect.Close();
                    MessageBox.Show("A fost actualizat!");
                    // TODO: This line of code loads data into the 'cantinaScoliiDataSet.Desert' table. You can move, or remove it, as needed.
                    //this.desertTableAdapter.Fill(this.cantinaScoliiDataSet.Desert);
                    // TODO: This line of code loads data into the 'cantinaScoliiDataSet.Felul_2' table. You can move, or remove it, as needed.
                    //this.felul_2TableAdapter.Fill(this.cantinaScoliiDataSet.Felul_2);
                    // TODO: This line of code loads data into the 'cantinaScoliiDataSet.Felul_1' table. You can move, or remove it, as needed.
                    //this.felul_1TableAdapter.Fill(this.cantinaScoliiDataSet.Felul_1);
                    // TODO: This line of code loads data into the 'cantinaScoliiDataSet.Meniu' table. You can move, or remove it, as needed.
                    //this.meniuTableAdapter.Fill(this.cantinaScoliiDataSet.Meniu);
                    display();
                }
                catch( Exception ex )
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Nu ati modificat nimic!");
            }
        }
    }
}
