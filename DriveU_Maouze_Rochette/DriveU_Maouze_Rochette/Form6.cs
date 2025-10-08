using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity.Core.Metadata.Edm;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DriveU
{
    public partial class Form6 : Form
    {
        Bdd maBdd;
        List<commande> CommandesMagasin, lesCommandes;
        commande uneCommande;
        public Form6()
        {
            InitializeComponent();
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
            // Chargement de la fenêtre 

            maBdd = new Bdd();

            lblNumero.Text = "";
            lblPrix.Text = "";
            lblNbArticles.Text = "";
            lblDateCommande.Text = "";
            lblDateRetrait.Text = "";
            dateSelection.Value = DateTime.Now;
        }

        #region inteactions

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            // Affiche dans le combobox les commandes correspondantes au jour sélectionné
            cboCommandesSelection.Items.Clear();
            cboCommandesSelection.Text = "";
            string dateSelectionnee = dateSelection.Value.ToShortDateString();
            bool compteur = false;
            CommandesMagasin = maBdd.commande.Where(laCommande => laCommande.client.magasin_id == Varglobale.unMagasin.id).ToList();            // Récupère les commandes du magasin
            if (checkboxLivreeSelection.Checked)                                                                                                                                                                           // Application des filtres
            {
                lesCommandes = CommandesMagasin.Where(uneCommande => uneCommande.livreok == true).ToList();
            }
            else
            {
                if (checkboxPrepareSelection.Checked)
                {
                    lesCommandes = CommandesMagasin.Where(uneCommande => uneCommande.prepareok == true).ToList();
                }
                else
                {
                    lesCommandes = CommandesMagasin.ToList();
                }
            }

            // Affichage des commandes trouvées dans le combobox
            foreach (var uneCommande in lesCommandes)
            {
                if (uneCommande.dateheureretrait.Value.ToShortDateString() == dateSelectionnee)
                {
                    compteur = true;
                    MenuItem itemCommande = new MenuItem();
                    itemCommande.Text = ("N°" + uneCommande.id + " | " + uneCommande.client.nom);
                    itemCommande.Tag = uneCommande;
                    cboCommandesSelection.Items.Add(itemCommande);
                    cboCommandesSelection.DisplayMember = "Text";
                }
            }
            if (compteur)
            {
                cboCommandesSelection.SelectedIndex = 0;
            }
            else
            {
                grdProduits.Rows.Clear();
                lblNumero.Text = "";
                lblPrix.Text = "";
                lblNbArticles.Text = "";
                lblDateCommande.Text = "";
                lblDateRetrait.Text = "";
            }
        }
        private void cboCommandesSelection_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Affiche la commande sélectionnée dans le combobox
            uneCommande = (cboCommandesSelection.SelectedItem as MenuItem).Tag as commande;
            
            checkboxPrepareCommande.Checked = uneCommande.prepareok.Value;
            checkboxLivreeCommande.Checked = uneCommande.livreok.Value;
            lblNumero.Text = uneCommande.id.ToString();
            lblDateCommande.Text = uneCommande.dateheure.ToString();
            lblDateRetrait.Text = uneCommande.dateheureretrait.ToString();

            double total = 0;
            int articles = 0;
            grdProduits.Rows.Clear();
            // Ajoute pour chaque produit une ligne dans le tableau
            foreach (var unProduit in uneCommande.commande_produit.ToList())
            {
                if (File.Exists("images/DriveU/images/" + unProduit.produit.image) != false)
                {
                    grdProduits.Rows.Add(unProduit.quantite, File.ReadAllBytes("images/DriveU/images/" + unProduit.produit.image), unProduit.produit.libelle, unProduit.produit.prix + "€", unProduit.produit.famille.libelle, unProduit.produit.famille.rayon.libelle);
                }
                else
                {
                    grdProduits.Rows.Add(unProduit.quantite, null, unProduit.produit.libelle, unProduit.produit.prix + "€", unProduit.produit.famille.libelle, unProduit.produit.famille.rayon.libelle);
                }
                total = Convert.ToDouble(total + (unProduit.quantite * unProduit.produit.prix));                            // Calcul le prix total
                articles += Convert.ToInt32(unProduit.quantite);                                                                           // Calcul le nombre total d'articles
            }

            lblNbArticles.Text = articles.ToString();
            lblPrix.Text = total.ToString() + "€";
        }
        private void checkboxLivreeSelection_CheckedChanged(object sender, EventArgs e)
        {
            // Applique le filtre
            if (checkboxLivreeSelection.Checked)
            {
                checkboxPrepareSelection.Checked = true;
            }
            dateTimePicker1_ValueChanged(sender, e);
        }
        private void checkboxPrepareSelection_CheckedChanged(object sender, EventArgs e)
        {
            // Applique le filtre
            if (!checkboxPrepareSelection.Checked)
            {
                checkboxLivreeSelection.Checked = false;
            }
            dateTimePicker1_ValueChanged(sender, e);
        }
        private void checkboxLivreeCommande_CheckedChanged(object sender, EventArgs e)
        {
            // Enregistre la modification dans la base de données
            if (checkboxLivreeCommande.Checked)
            {
                checkboxPrepareCommande.Checked = true;
            }
            uneCommande.livreok = checkboxLivreeCommande.Checked;
            maBdd.SaveChanges();
        }
        private void checkboxPrepareCommande_CheckedChanged(object sender, EventArgs e)
        {
            // Enregistre la modification dans la base de données
            if (!checkboxPrepareCommande.Checked)
            {
                checkboxLivreeCommande.Checked = false;
            }
            uneCommande.prepareok = checkboxPrepareCommande.Checked;
            maBdd.SaveChanges();
        }

        #endregion

        #region barre de navigation
        private void logo_Click(object sender, EventArgs e)
        {
            this.Close();
            new Form1().Show();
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

        #endregion
    }
}