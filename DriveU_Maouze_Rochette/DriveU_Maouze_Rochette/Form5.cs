using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace DriveU
{
    public partial class Form5 : Form
    {
        Bdd maBdd;
        List<commande> lesCommandes;
        commande uneCommande;
        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
            // Chargement de la fenêtre

            maBdd = new Bdd();
            lesCommandes = maBdd.commande.ToList();

            // Gestion des éléments à afficher / masquer
            grpboxNumeroCommande.Show();                                                                                                                                              // Cache le Group Box pour afficher la commande
            grpClient.Hide();
            grpboxCommande.Hide();
            txtboxNumeroCommande.Focus();

            txtboxNumeroCommande.SelectionStart = 0;
            txtboxNumeroCommande.SelectionLength = txtboxNumeroCommande.Text.Length;
        }

        #region interactions

        private void btnNumeroCommande_Click(object sender, EventArgs e)
        {
            if (txtboxNumeroCommande.Text.Count() > 0)                                                                                                                                     // S'execute seulement si le Text Box n'est pas vide
            {
                int numeroCommande = Convert.ToInt32(txtboxNumeroCommande.Text);
                if (lesCommandes.Where(laCommande => laCommande.id == numeroCommande).ToList().Count() > 0)                                    // S'execute seulement si une commande est associée au numéro de commande
                {
                    //récupération des informations nécessaires à l'affichage
                    uneCommande = lesCommandes.Where(laCommande => laCommande.id == numeroCommande).ToList()[0];               // Définie la commande sur la variable uneCommande
                    grpboxNumeroCommande.Hide();                                                                                                                                              // Cache le Group Box pour afficher la commande
                    grpClient.Show();
                    grpboxCommande.Show();
                    client unClient = uneCommande.client;
                    List<commande> sesCommandes = maBdd.commande.Where(laCommande => laCommande.client.id == unClient.id).ToList();

                    //affichage des informations récupérées
                    //groupe client
                    string noms = unClient.nom.Trim() + "  " + unClient.prenom.Trim();
                    lblNom.Text = noms;
                    lblTelephone.Text = unClient.telephone;
                    lblMagasin.Text = unClient.magasin.nom;
                    lblCommandes.Text = sesCommandes.Count().ToString();
                    lblVille.Text = unClient.ville;
                    lblCodePostal.Text = unClient.codepostale;
                    lblAdresse.Text = unClient.adresse1;
                    lblAdresse2.Text = unClient.adresse2;
                    //groupe commande
                    lblNumero.Text = uneCommande.id.ToString();
                    lblDateCommande.Text = uneCommande.dateheure.ToString();
                    lblDateRetrait.Text = uneCommande.dateheureretrait.ToString();

                    double total = 0;
                    int articles = 0;
                    grdProduits.Rows.Clear();
                    foreach (var unProduit in uneCommande.commande_produit.ToList())
                    {
                        if (File.Exists("images/DriveU/images/" + unProduit.produit.image) != false)                                                    // Test qui évite les bugs en chargeant l'image dans le tableau seulement si elle est présente dans les fichiers
                        {
                            grdProduits.Rows.Add(unProduit.quantite, File.ReadAllBytes("images/DriveU/images/" + unProduit.produit.image), unProduit.produit.libelle, unProduit.produit.prix + "€", unProduit.produit.famille.libelle, unProduit.produit.famille.rayon.libelle);
                        }
                        else
                        {
                            grdProduits.Rows.Add(unProduit.quantite, null, unProduit.produit.libelle, unProduit.produit.prix + "€", unProduit.produit.famille.libelle, unProduit.produit.famille.rayon.libelle);
                        }
                        total = Convert.ToDouble(total + (unProduit.quantite * unProduit.produit.prix));                                                // Calcul du prix total
                        articles += Convert.ToInt32(unProduit.quantite);                                                                                                // Calcul du nombre d'article total
                    }

                    lblNbArticles.Text = articles.ToString();
                    lblPrix.Text = total.ToString() + "€";
                }
            }
        }
        private void checkboxLivree_CheckedChanged(object sender, EventArgs e)
        {
            // Enregistre la modification dans la base de données
            if (checkboxLivree.Checked)
            {
                checkboxPrepare.Checked = true;
            }
            uneCommande.livreok = checkboxLivree.Checked;
            maBdd.SaveChanges();
        }
        private void checkboxPrepare_CheckedChanged(object sender, EventArgs e)
        {
            // Enregistre la modification dans la base de données
            if (!checkboxPrepare.Checked)
            {
                checkboxLivree.Checked = false;
            }
            uneCommande.prepareok = checkboxPrepare.Checked;
            maBdd.SaveChanges();
        }
        private void txtboxNumeroCommande_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnNumeroCommande_Click(sender, e);
            }
        }
        private void lblNumero_Click(object sender, EventArgs e)
        {
            btnChangerCommande_Click(sender, e);
        }
        private void btnChangerCommande_Click(object sender, EventArgs e)
        {
            Form5_Load(sender, e);
        }
        private void linkClient_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form4 form = new Form4();
            form.MdiParent = MdiParent;
            form.Dock = DockStyle.Fill;
            form.WindowState = FormWindowState.Maximized;
            form.Show();
        }

        #endregion

        #region barre de navigation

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
        private void logo_Click(object sender, EventArgs e)
        {
            this.Close();
            new Form1().Show();
        }


        #endregion


    }
}
