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
    public partial class Login : Form
    {
        SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Programe\Cantina scolii atestat\Cantina\Cantina\CantinaScolii.mdf;Integrated Security=True");

        public Login()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            RefreshData();
            //this.eleviTableAdapter.Fill(this.cantinaScoliiDataSet.Elevi);
            passwordtext.UseSystemPasswordChar = true;

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
                passwordtext.UseSystemPasswordChar = false;
            else
                passwordtext.UseSystemPasswordChar = true;
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {

        }

        private void iconButton7_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void passwordtext_TextChanged(object sender, EventArgs e)
        {

        }

        private void iconButton1_Click_1(object sender, EventArgs e)
        {
            if (passwordtext.Text != "" && usernametext.Text != "")
            {
                int x = 0;
                if (int.TryParse(usernametext.Text, out x))
                {
                    MessageBox.Show("User-ul trebuioe sa fie un nume!");
                    return;
                }
                if ((int)eleviTableAdapter.Cautamuser(Convert.ToString(usernametext.Text)) == 1)
                {
                    if ((int)eleviTableAdapter.CheckPassword(Convert.ToString(usernametext.Text), Convert.ToString(passwordtext.Text)) == 1)
                    {
                        Form2 f2 = new Form2();
                        if (usernametext.Text == "Admin")
                            f2.ok = true;
                        else
                            f2.ok = false;
                        f2.username = usernametext.Text;
                        f2.parola = passwordtext.Text;
                        RefreshData();
                        //MessageBox.Show(setari.username + " " + setari.parola);
                        this.Hide();
                        f2.ShowDialog();
                    }
                    MessageBox.Show("Parola incorecta!");
                    return;
                }
                else
                {
                    MessageBox.Show("User-ul si parola sunt gresite");
                    return;
                }
            }
            else MessageBox.Show("Completati campurile!");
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
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            //connect.Close();
        }
        private void usernametext_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
