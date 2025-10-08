using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DriveU
{
    public partial class Fenetre : Form
    {
        public Fenetre()
        {
            InitializeComponent();
            this.IsMdiContainer = true;
        }
        
        private void Fenetre_Load(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.MdiParent = this;
            form.WindowState = FormWindowState.Maximized;
            form.Show();
        }

        private void toutFermer()
        {
            foreach (Form uneFenetre in this.MdiChildren)
            {
                uneFenetre.Close();
            }
        }

        #region barre de navigation

        private void MenuCommandes_DropDownOpened(object sender, EventArgs e)
        {
            MenuCommandes.ForeColor = Color.SteelBlue;
        }

        private void MenuCommandes_DropDownClosed(object sender, EventArgs e)
        {
            MenuCommandes.ForeColor = Color.White;
        }

        private void fermerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void MenuBtnDeconnecter_Click(object sender, EventArgs e)
        {
            Varglobale.unMagasin = new magasin();
            new Form0().Show();
            this.Close();
        }

        public void MenuMagasin_Click(object sender, EventArgs e)
        {
            toutFermer();
            Form2 form = new Form2();
            form.MdiParent = this;
            form.Dock = DockStyle.Fill;
            form.WindowState = FormWindowState.Maximized;
            form.Show();
        }

        public void MenuBtnProduits_Click(object sender, EventArgs e)
        {
            toutFermer();
            Form3 form = new Form3();
            form.MdiParent = this;
            form.Dock = DockStyle.Fill;
            form.WindowState = FormWindowState.Maximized;
            form.Show();
        }

        public void MenuBtnClients_Click(object sender, EventArgs e)
        {
            toutFermer();
            Form4 form = new Form4();
            form.MdiParent = this;
            form.Dock = DockStyle.Fill;
            form.WindowState = FormWindowState.Maximized;
            form.Show();
        }

        public void voirUnCommandeClientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            toutFermer();
            Form5 form = new Form5();
            form.MdiParent = this;
            form.Dock = DockStyle.Fill;
            form.WindowState = FormWindowState.Maximized;
            form.Show();
        }

        public void voirLesCommandesDuneJournéeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            toutFermer();
            Form6 form = new Form6();
            form.MdiParent = this;
            form.Dock = DockStyle.Fill;
            form.WindowState = FormWindowState.Maximized;
            form.Show();
        }

        private void logo_Click(object sender, EventArgs e)
        {
            toutFermer();
            Form1 form = new Form1();
            form.MdiParent = this;
            form.WindowState = FormWindowState.Maximized;
            form.Show();
            form.Refresh();
        }

        #endregion



        private void Fenetre_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (ActiveForm.Name != "Form0")
            {
                Application.Exit();
            }
        }

        private void MenuCommandes_DropDownOpened_1(object sender, EventArgs e)
        {
            MenuCommandes.ForeColor = Color.SteelBlue;
        }

        private void MenuCommandes_DropDownClosed_1(object sender, EventArgs e)
        {
            MenuCommandes.ForeColor = Color.White;
        }
    }
}
    