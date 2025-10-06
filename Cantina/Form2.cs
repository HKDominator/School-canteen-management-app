using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace Cantina
{
    public partial class Form2 : Form
    {
        public bool ok { set; get; }
        public string username { set; get; }
        public string parola { set; get; }

        private int marimeborder = 2;
        private Size formSize;

        /*Meniu meniu;
        Elevi elevi;
        Setari setari;
        AdaugaElevi adaugaelevi;*/
        //Constructor
        public Form2()
        {
            InitializeComponent();
            CollapseMenu();
            this.Padding = new Padding(marimeborder);
            this.BackColor = Color.FromArgb(93, 115, 126);
        }

        public void formloader(object Form)
        {
            if (this.panel1.Controls.Count > 0)
                this.panel1.Controls.RemoveAt(0);
            Form f = Form as Form;
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            this.panel1.Controls.Add(f);
            //this.paneldeskop.
            f.Show();
        }

        //Drag form

        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();

        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);

        /// sterg bara implicita de la windows + toate functiile oeverridden
        protected override void WndProc(ref Message m)
        {
            // mai multe informatii: https://learn.microsoft.com/en-us/windows/win32/inputdev/wm-nchittest
            const int WM_NCCALCSIZE = 0x0083;//standard title bar - Sanp window
            const int WM_SYSCOMMAND = 0x0112;
            const int SC_MINIMIZE = 0xF020;//minimalizez ca inainte
            const int SC_RESTORE = 0xF120; // fac sa fie ca inainte
            const int WM_NCHITTEST = 0x0084; // Mouse imput notification pentru restaurarea formularului
            const int restaurareMarime = 10;

            #region Form Resize
            // Resize/WM_NCHITTEST values
            const int HTCLIENT = 1; //Marimea ferestrei clientului
            const int HTLEFT = 10;  //Marginea din stanga a ferestrei -> si pentru a modifica marimea
            const int HTRIGHT = 11; //Marginea din dreapta a ferestrei -> si pentru a modifica marimea
            const int HTTOP = 12;   //Marginea de sus a ferestrei -> si pentru a modifica marimea
            const int HTTOPLEFT = 13;//Colt stanga sus, poti modifica marimea pe diagonala spre stanga
            const int HTTOPRIGHT = 14;//Colt dreapta sus, poti modifica marimea pe diagonala spre dreapta
            const int HTBOTTOM = 15; //Marginea de jos a ferestrei -> si pentru a modifica marimea
            const int HTBOTTOMLEFT = 16;//Colt stanga jos, poti modifica marimea pe diagonala spre stanga
            const int HTBOTTOMRIGHT = 17;//Colt dreapta jos, poti modifica marimea pe diagonala spre dreapta

            if (m.Msg == WM_NCHITTEST)
            {
                base.WndProc(ref m);
                if (this.WindowState == FormWindowState.Normal)//resetam la forma initiala
                {
                    if ((int)m.Result == HTCLIENT) // daca mouse-ul este in zona clientului
                    {
                        Point screenPoint = new Point(m.LParam.ToInt32());//gaseste coordonatele in XOY a mouse-ului
                        Point clientPoint = this.PointToClient(screenPoint); // tranmsforma coordonatele aflate in sistemul clientului
                        if (clientPoint.Y <= restaurareMarime) // daca e la marginea de sus a formularului( in interiorul marimii restaurate - x )
                        {
                            if (clientPoint.X <= restaurareMarime)// daca e la la x = 0 sau mai mica decat marimea restaurate
                                m.Result = (IntPtr)HTTOPLEFT; // restauram pe diagonala sper stanga
                            else if (clientPoint.X < (this.Size.Width - restaurareMarime))// daca pointerul este la coordonata 11 sau mai mica decat marimea formului( x= Form.Width - restaurareMarime)
                                m.Result = (IntPtr)HTTOP;// modificam direct spre sus
                            else
                                m.Result = (IntPtr)HTTOPRIGHT;//modificam direct spre drepta
                        }
                        else if (clientPoint.Y <= (this.Size.Height - restaurareMarime)) // daca e la coordonata y in interiorul formularului
                        {
                            if (clientPoint.X <= restaurareMarime) // modificam orizontal spre stanga
                                m.Result = (IntPtr)HTLEFT;
                            else if (clientPoint.X > (this.Width - restaurareMarime)) // modificam orizontal spre dreapta
                                m.Result = (IntPtr)HTRIGHT;
                        }
                        else
                        {
                            if (clientPoint.X <= restaurareMarime) // modificam diagonal spre stanga
                                m.Result = (IntPtr)HTBOTTOMLEFT;
                            else if (clientPoint.X < (this.Size.Width - restaurareMarime)) // modificam vertical in jos
                                m.Result = (IntPtr)HTBOTTOM;
                            else // modificam diagonal spre dreapta
                                m.Result = (IntPtr)HTBOTTOMRIGHT;

                        }
                    }
                }
                return;
            }
            #endregion


            if (m.Msg == WM_NCCALCSIZE && m.WParam.ToInt32() == 1)
            {
                return;
            }

            if (m.Msg == WM_SYSCOMMAND)
            {
                int wParam = (m.WParam.ToInt32() & 0xFFF0);
                if (wParam == SC_MINIMIZE) // inainte
                    formSize = this.ClientSize;
                if (wParam == SC_RESTORE) // modificata inainte
                    this.Size = formSize;
            }
            base.WndProc(ref m);
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'cantinaScoliiDataSet.Felul_1' table. You can move, or remove it, as needed.
            this.felul_1TableAdapter.Fill(this.cantinaScoliiDataSet.Felul_1);
            formSize = this.ClientSize;
            if (ok == false)
                flowPanel.Visible = false;
            Acasa acasa = new Acasa();
            acasa.user = username;
            formloader(acasa);

        }

        private void iconButton2_Click(object sender, EventArgs e)
        {
            formloader(new Elevi());
            timer1.Start();
        }

        private void paneldeskop_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panelTitlu_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }

        private void iconButton7_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        //Sa se potriveasca pagina in ecran cum trebuie

        private void AdjustForm()
        {
            switch( this.WindowState)
            {
                case FormWindowState.Maximized:
                    this.Padding = new Padding(8, 8, 8, 0);
                    break;
                case FormWindowState.Normal:
                    if (this.Padding.Top != marimeborder)
                        this.Padding = new Padding(marimeborder);
                    break;
            }
        }
        // Apelez functia
        private void Form2_Resize(object sender, EventArgs e)
        {
            AdjustForm();
        }

        // Minimalizat

        private void iconButton9_Click(object sender, EventArgs e)
        {
            formSize = this.ClientSize;
            this.WindowState = FormWindowState.Minimized;
        }

        // Maximalizat

        private void ButtonMaximized_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)
            {
                formSize = this.ClientSize;
                this.WindowState = FormWindowState.Maximized;
            }
            else
            {
                this.WindowState = FormWindowState.Normal;
                this.ClientSize = formSize;
            }
        }

        //meniu slide

        private void iconButton1_Click(object sender, EventArgs e)
        {
            CollapseMenu();
        }
        /// /////////////////////////////////////////////////////////////////
        //subprogram pentru meniu

        private void CollapseMenu()/// il fac mic
        {
            if( this.panelMenu.Width > 100 )
            {
                panelMenu.Width = 100;
                titlu.Visible = false;
                ButtonMeniu.Dock = DockStyle.Fill; // l-am facut sa umple tot spatiul
                flowPanel.Width = 100;
                flowLayoutPanel1.Width = 100;
                foreach (Button menuButton in flowPanel.Controls.OfType<Button>())
                {
                    menuButton.Text = "";
                    menuButton.Width = 100;
                    ///MessageBox.Show(menuButton.Width.ToString());
                    //menuButton.Anchor = AnchorStyles.;
                    menuButton.ImageAlign = ContentAlignment.MiddleCenter;
                    menuButton.Padding = new Padding(0);
                }
                foreach ( Button menuButton in panelMenu.Controls.OfType<Button>())
                {
                    menuButton.Text = "";
                    //menuButton.Anchor = AnchorStyles.;
                    menuButton.ImageAlign = ContentAlignment.MiddleCenter;
                    menuButton.Padding = new Padding(0);
                }
                foreach (Button menuButton in flowLayoutPanel1.Controls.OfType<Button>())
                {
                    menuButton.Text = "";
                    //menuButton.Anchor = AnchorStyles.;
                    menuButton.Width = 100;
                    menuButton.ImageAlign = ContentAlignment.MiddleCenter;
                    menuButton.Padding = new Padding(0);
                }

            }
            else///il fac mare
            {
                panelMenu.Width = 260;
                titlu.Visible = true;
                ButtonMeniu.Dock = DockStyle.None;
                foreach (Button menuButton in panelMenu.Controls.OfType<Button>())
                {
                    menuButton.Text = "   " + menuButton.Tag.ToString();
                    menuButton.ImageAlign = ContentAlignment.MiddleLeft;
                    menuButton.Padding = new Padding(13, 0, 0, 0);
                }
                flowPanel.Width = 260; 
                foreach (Button menuButton in flowPanel.Controls.OfType<Button>())
                {
                    menuButton.Width = 260;
                    menuButton.Text = "   " + menuButton.Tag.ToString();
                    menuButton.ImageAlign = ContentAlignment.MiddleLeft;
                    menuButton.Padding = new Padding(13, 0, 0, 0);
                }
                flowLayoutPanel1.Width = 260;
                foreach (Button menuButton in flowLayoutPanel1.Controls.OfType<Button>())
                {
                    menuButton.Width = 260;
                    menuButton.Text = "   " + menuButton.Tag.ToString();
                    menuButton.ImageAlign = ContentAlignment.MiddleLeft;
                    menuButton.Padding = new Padding(13, 0, 0, 0);
                }

            }
        }
        /// ///////////////////////////////////////////////////////////////////////
        private void iconButton5_Click(object sender, EventArgs e)
        {

        }

        private void iconButton9_Click_1(object sender, EventArgs e)
        {
            /*if (setari == null)
            {
                setari = new Setari();
                setari.FormClosed += Setari_FormCLosed;
                setari.MdiParent = this;
                setari.Dock = DockStyle.Fill;
                setari.Show();
            }
            else
            {
                setari.Activate();
            }*/
            Setari set = new Setari();
            set.username = username;
            set.parola = parola;
            formloader(set);
        }

        /*private void Setari_FormCLosed(object sender, FormClosedEventArgs e)
        {
            setari = null;
        }*/

        private void iconButton4_Click(object sender, EventArgs e)
        {
            /*if( elevi == null )
            {
                elevi = new Elevi();
                elevi.FormClosed += Elevi_FormClosed;
                elevi.MdiParent = this;
                elevi.Dock = DockStyle.Fill;
                //elevi.Size = 
                elevi.Show();
            }
            else
            {
                elevi.Activate();
            }*/
            Acasa acasa = new Acasa();
            acasa.user = username;
            formloader(acasa);
        }

        /*private void Elevi_FormClosed(object sender, FormClosedEventArgs e)
        {
            elevi = null;
        }
        */ 
        private void iconButton3_Click(object sender, EventArgs e)
        {
            /*if( meniu == null )
            {
                meniu = new Meniu();
                meniu.FormClosed += Meniu_FormClosed;
                meniu.MdiParent = this;
                meniu.Dock = DockStyle.Fill;
                meniu.Show();
            }
            else
            {
                meniu.Activate();
            }*/
            formloader(new Meniu());
            if( ok != false ) 
                timer2.Start();
        }

        /*private void Meniu_FormClosed(object sender, FormClosedEventArgs e)
        {
            meniu = null;
        }*/

        private void panelMenu_Paint(object sender, PaintEventArgs e)
        {

        }

        bool emare = false;

        private void timer1_Tick(object sender, EventArgs e)
        {
            if( emare == false )
            {
                flowPanel.Height += 3;
                if(flowPanel.Height >= 246 )
                {
                    timer1.Stop();
                    emare = true;
                }
            }
            else
            {
                flowPanel.Height -= 3;
                if( flowPanel.Height <= 57)
                {
                    timer1.Stop();
                    emare = false;
                }
            }
        }

        bool emare1 = false;

        private void Timertick2(object sender, EventArgs e)
        {
            if (emare1 == false)
            {
                flowLayoutPanel1.Height += 3;
                if (flowLayoutPanel1.Height >= 181)
                {
                    timer2.Stop();
                    emare1 = true;
                }
            }
            else
            {
                flowLayoutPanel1.Height -= 3;
                if (flowLayoutPanel1.Height <= 57)
                {
                    timer2.Stop();
                    emare1 = false;
                }
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void iconButton1_Click_1(object sender, EventArgs e)
        {
            formloader(new AdaugaElevi());
        }

        private void iconButton10_Click(object sender, EventArgs e)
        {
            formloader(new Cautaelevi());
        }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void iconButton8_Click(object sender, EventArgs e)
        {
            formloader(new StergeElevi());
        }

        private void iconButton6_Click(object sender, EventArgs e)
        {
            Login lg = new Login();
            this.Hide();
            lg.ShowDialog();
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Titlu_proiect_Paint(object sender, PaintEventArgs e)
        {

        }

        private void iconButton11_Click(object sender, EventArgs e)
        {
            formloader(new ModificaMeniu());
        }

        private void iconButton12_Click(object sender, EventArgs e)
        {
            formloader(new Creeazammeniu());
        }
    }
}
