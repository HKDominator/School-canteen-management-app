using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;
using System.Data.SqlClient;

namespace Cantina
{
    public partial class Setari : Form
    {
        public string username { set; get; }
        public string parola { set; get; }

        SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Programe\Cantina scolii atestat\Cantina\Cantina\CantinaScolii.mdf;Integrated Security=True");

        public Setari()
        {
            InitializeComponent();
            var materialSkinManager = MaterialSkinManager.Instance;
            //materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;

        }
        MaterialSkinManager ThemeManager = MaterialSkinManager.Instance;

        private void Setari_Load(object sender, EventArgs e)
        {
            RefreshData();
            Usernamelabel.Text = username;
            parolalabel.Text = parola;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void iconButton1_Click(object sender, EventArgs e)
        {
            if( parolamodificata.Text == parolamodificata.Text && parolamodificata.Text != string.Empty )
            {
                try
                {
                    connect.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE [dbo].[Elevi] SET Password = @Password WHERE Username = @Username AND Password = @Passwordvechi", connect);
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("Password", parolamodificata.Text);
                    cmd.Parameters.AddWithValue("Passwordvechi", parola);
                    cmd.ExecuteNonQuery();
                    RefreshData();
                    parola = parolamodificata.Text;
                    parolalabel.Text = parola;
                    MessageBox.Show("A fost modificata parola");
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                connect.Close();
            }    
            else
            {
                MessageBox.Show("Nu coincid cele doua parole rescrise!");
            }
            RefreshData();
        }

        private void RefreshData()
        {
            try
            {
                //connect.Open();
                SqlCommand cmd = new SqlCommand("Select * FROM [dbo].[Elevi]", connect);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable datatable = new DataTable();
                adapter.Fill(datatable);
                if (datatable.Rows.Count > 0)
                {
                    dataGridView1.DataSource = datatable;
                }
                //cmd.ExecuteNonQuery();
            }
            catch( Exception ex )
            {
                MessageBox.Show(ex.Message);
            }
            //connect.Close();
        }

        private void parolamodificata_TextChanged(object sender, EventArgs e)
        {

        }

        private void Usernamelabel_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
