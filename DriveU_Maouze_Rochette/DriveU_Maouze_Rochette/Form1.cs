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
    public partial class Form1 : Form
    {
        Bdd maBdd;
        List<magasin> lesMagasins;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
            // Chargement de la fenêtre

            maBdd = new Bdd();                                                                                                                                                                                      // Chargement de la base de données

            #region replissage des labels informatifs
            // Informations sur le magasin
            lblNom.Text = Varglobale.unMagasin.nom;
            lblAdresse.Text = Varglobale.unMagasin.adresse1;
            lblAdresse2.Text = Varglobale.unMagasin.adresse2;
            lblVille.Text = Varglobale.unMagasin.ville;
            lblCodePostal.Text = Varglobale.unMagasin.codepostal;
            lblTelephone.Text = Varglobale.unMagasin.telephone;

            // Informations sur les produits
            lblNbrProduits.Text = maBdd.produit.Count().ToString();
            lblProduitsAjoutes.Text = maBdd.produit.Where(unProduit => unProduit.image == null).Count().ToString();

            // Informations sur les clients
            lblNbrClients.Text = maBdd.client.Where(unClient => unClient.magasin_id == Varglobale.unMagasin.id).Count().ToString();
            lblClientsTotal.Text = maBdd.client.Count().ToString();

            // Informations sur les commandes du magasin
            lblNbrCmdPrevues.Text = maBdd.commande.Where(uneCommande => uneCommande.client.magasin_id == Varglobale.unMagasin.id).ToList().Where(uneCommande => uneCommande.dateheureretrait > DateTime.Now).Count().ToString();
            lblCommandesAjourdhui.Text = maBdd.commande.Where(uneCommande => uneCommande.client.magasin_id == Varglobale.unMagasin.id).ToList().Where(uneCommande => uneCommande.dateheureretrait.Value.ToShortDateString() == DateTime.Now.ToShortDateString()).Count().ToString();
            lblNbrCmdTerminees.Text = maBdd.commande.Where(uneCommande => uneCommande.client.magasin_id == Varglobale.unMagasin.id).ToList().Where(uneCommande => uneCommande.dateheureretrait < DateTime.Now).Count().ToString();
            #endregion
        }

        #region interactions
        private void linkMagasin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form2 form = new Form2();
            form.MdiParent = MdiParent;
            form.WindowState = FormWindowState.Maximized;
            form.Show();
        }
        private void linkProduits_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form3 form = new Form3();
            form.MdiParent = MdiParent;
            form.WindowState = FormWindowState.Maximized;
            form.Show();
        }
        private void linkClients_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form4 form = new Form4();
            form.MdiParent = MdiParent;
            form.WindowState = FormWindowState.Maximized;
            form.Show();
        }
        private void linkCmdCode_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form5 form = new Form5();
            form.MdiParent = MdiParent;
            form.WindowState = FormWindowState.Maximized;
            form.Show();
        }
        private void linkCmdDate_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form6 form = new Form6();
            form.MdiParent = MdiParent;
            form.WindowState = FormWindowState.Maximized;
            form.Show();
        }
        #endregion

        #region barre de navigation

        private void fermerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void MenuBtnDeconnecter_Click(object sender, EventArgs e)
        {
            Varglobale.unMagasin = new magasin();
            this.Close();
            new Form0().Show();
        }

        private void MenuMagasin_Click(object sender, EventArgs e)
        {
            this.Close();
            new Form2().Show();
        }

        private void MenuBtnProduits_Click(object sender, EventArgs e)
        {
            this.Close();
            new Form3().Show();
        }

        private void MenuBtnClients_Click(object sender, EventArgs e)
        {
            this.Close();
            new Form4().Show();
        }

        private void voirUnCommandeClientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
            new Form5().Show();
        }

        private void voirLesCommandesDuneJournéeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
            new Form6().Show();
        }

        private void logo_Click(object sender, EventArgs e)
        {
            this.Close();
            new Form1().Show();
        }
        #endregion
    }
}
