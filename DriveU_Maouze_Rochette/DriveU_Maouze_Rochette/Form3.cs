using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Data.Entity.Core.Metadata.Edm;
using System.Data.Entity.ModelConfiguration.Configuration;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DriveU
{
    public partial class Form3 : Form
    {
        Bdd maBdd;
        List<produit> lesProduits;
        produit unProduit;
        public Form3()
        {
            InitializeComponent();
        }
        private void Form3_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
            // Chargement de la fenêtre

            maBdd = new Bdd();

            #region association des bases de données aux combobox

            // Combobox de familles dans la partie d'ajout d'un produit
            cboFamilleAjouter.DisplayMember = "Libelle";
            cboFamilleAjouter.ValueMember = "rayon_id";
            cboFamilleAjouter.DataSource = maBdd.famille.OrderBy(x => x.libelle).ToList();

            // Combobox de produits dans la partie recherche d'un produit
            cboRayonProduitRecherche.DisplayMember = "Libelle";
            cboRayonProduitRecherche.ValueMember = "id";
            cboRayonProduitRecherche.DataSource = maBdd.rayon.OrderBy(x => x.libelle).ToList();

            // Combobox de famille dans la partie recherche d'un produit
            cboFamilleProduitRecherche.DisplayMember = "Libelle";
            cboFamilleProduitRecherche.ValueMember = "id";
            cboFamilleProduitRecherche.DataSource = maBdd.famille.OrderBy(x => x.libelle).ToList();

            #endregion

            lblQuantiteProduits.Visible = false;
            barreChargement.Visible = false;

            cboRayonProduitRecherche.Text = "";
            cboFamilleProduitRecherche.Text = "";
        }

        #region fonctions
        private void rechercheProduit()
        {
            // Permet de trier les produits en fonction des filtres renseignés

            grdRecherche.Rows.Clear();                                                                                                                      // Vide le tableau pour rajouter des données par la suite
            List<produit> lesProduits = maBdd.produit.ToList();                                                                                   // Récupère tous les produits

            // Filtre du plus simple au plus précis pour économiser des ressources
            if (cboFamilleProduitRecherche.Text.Count() > 0)
            {
                lesProduits = lesProduits.Where(leProduit => leProduit.famille_id == Convert.ToInt32(cboFamilleProduitRecherche.SelectedValue)).ToList();
            }
            if (cboRayonProduitRecherche.Text.Count() > 0)
            {
                lesProduits = lesProduits.Where(leProduit => leProduit.famille.rayon.id == Convert.ToInt32(cboRayonProduitRecherche.SelectedValue)).ToList();
            }

            if (NumeroProduitRecherche.Value > 0)
            {
                lesProduits = lesProduits.Where(leProduit => leProduit.id.ToString().Contains(NumeroProduitRecherche.Value.ToString())).ToList();
            }

            if (txtboxNomProduitRecherche.Text.Count() > 0)
            {
                lesProduits = lesProduits.Where(leProduit => leProduit.libelle.ToUpper().Contains(txtboxNomProduitRecherche.Text.ToUpper())).ToList();
            }

            // Affichage des données dans la fenêtre
            int nbProduits = lesProduits.Count();
            barreChargement.Show();
            lblQuantiteProduits.Hide();
            barreChargement.Value = 0;
            foreach (produit unProduit in lesProduits)
            {
                barreChargement.Value += 100 / nbProduits;
                if (File.Exists("images/DriveU/images/" + unProduit.image) != false)                                                    // Test qui évite les bugs en chargeant l'image dans le tableau seulement si elle est présente dans les fichiers
                {
                    grdRecherche.Rows.Add(unProduit.id, File.ReadAllBytes("images/DriveU/images/" + unProduit.image), unProduit.libelle, unProduit.prix + "€", unProduit.famille.libelle, unProduit.famille.rayon.libelle);
                }
                else
                {
                    grdRecherche.Rows.Add(unProduit.id, null, unProduit.libelle, unProduit.prix + "€", unProduit.famille.libelle, unProduit.famille.rayon.libelle);
                }
            }
            lblQuantiteProduits.Text = "Nombre de produits correspondants:  " + lesProduits.Count.ToString();
            lblQuantiteProduits.Show();
            barreChargement.Hide();
        }

        #endregion

        #region interactions
        private void btnRechercher_Click(object sender, EventArgs e)
        {
            rechercheProduit();
        }
        private void btnAjouter_Click(object sender, EventArgs e)
        {
            // Ajout d'un produit
            unProduit = new produit();
            unProduit.libelle = txtboxAjout.Text;
            unProduit.prix = Convert.ToDouble(numPrixAjout.Value);
            unProduit.famille_id = Convert.ToInt32((cboFamilleAjouter.SelectedItem as famille).id);                 // Récupération de l'identifiant de la famille sélectionnée

            maBdd.produit.Add(unProduit);                                                                                                         // Ajout à la liste
            maBdd.SaveChanges();                                                                                                                    // Enregistrement dans la base de données
            txtboxAjout.Text = "";
            linklabelNouveauProduit.Tag = unProduit;                                                                                        // Donne le produit au linklabel
            linklabelNouveauProduit.Show();
        }
        private void cboFamilleAjouter_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Affiche dans un label le rayon correspondant à la catégorie sélectionnée
            if (cboFamilleAjouter.Text.Length != 0)
            {
                lblRayon.Show();
                lblTitreRayon.Show();
                string selectedValue = Convert.ToString(cboFamilleAjouter.SelectedValue);
                int idfamille = Convert.ToInt32(selectedValue);
                lblRayon.Text = maBdd.rayon.Where(unRayon => unRayon.id == idfamille).ToList()[0].libelle;      // Recherche du rayon ayant le même id que la catégorie sélectionnnée
            }
            else
            {
                lblRayon.Hide();
                lblTitreRayon.Hide();
            }
        }
        private void cboFamilleAjouter_TextChanged(object sender, EventArgs e)
        {
            if (cboFamilleAjouter.Text.Length == 0)
            {
                lblRayon.Hide();
                lblTitreRayon.Hide();
            }
            else
            {
                lblRayon.Show();
                lblTitreRayon.Show();
            }
        }
        private void cboFamilleProduitRecherche_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Sélectionne dans le combobox Rayon le rayon associé à la catégorie sélectionnée
            if ((cboFamilleProduitRecherche.Text.Length != 0)  )
            {
                famille familleSelectionnee = cboFamilleProduitRecherche.SelectedItem as famille;
                int index = 0;
                foreach (var item in cboRayonProduitRecherche.Items)
                {
                    rayon unRayon = item as rayon;
                    if (unRayon == familleSelectionnee.rayon )
                    {
                        cboRayonProduitRecherche.SelectedIndex = index;
                        break;
                    }
                    index++;
                }
            }
        }
        private void cboRayonProduitRecherche_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Change les éléments du combobox Famille pour ceux du rayon sélectionné
            if ((cboRayonProduitRecherche.Text.Length != 0) )
            {
                rayon rayonSelectionne = cboRayonProduitRecherche.SelectedItem as rayon;
                if (cboFamilleProduitRecherche.Text.Length != 0)
                {
                    int familleSelectionne = (cboFamilleProduitRecherche.SelectedItem as famille).id;
                    if (familleSelectionne == rayonSelectionne.id)
                    {
                        cboFamilleProduitRecherche.DataSource = maBdd.famille.Where(uneFamille => uneFamille.rayon_id == rayonSelectionne.id).OrderBy(x => x.libelle).ToList();
                        for (int i = 0; i <= cboFamilleProduitRecherche.Items.Count -1; i++)
                        {
                            if ((cboFamilleProduitRecherche.Items[i] as famille).id == familleSelectionne)
                            {
                                cboFamilleProduitRecherche.SelectedIndex = i;
                            }
                        }

                    }
                    else
                    {
                        cboFamilleProduitRecherche.DataSource = maBdd.famille.Where(uneFamille => uneFamille.rayon_id == rayonSelectionne.id).OrderBy(x => x.libelle).ToList();
                        cboFamilleProduitRecherche.Text = "";
                    }

                }

            }
            else
            {
                cboFamilleProduitRecherche.DataSource = maBdd.famille.OrderBy(x => x.libelle).ToList();
            }
        }
        private void btnReinitialiserRecherche_Click(object sender, EventArgs e)
        {
            // Vide toutes les entrées de filtrage
            cboFamilleProduitRecherche.DataSource = maBdd.famille.OrderBy(x => x.libelle).ToList();
            cboFamilleProduitRecherche.Text = "";
            cboRayonProduitRecherche.Text = "";
            txtboxNomProduitRecherche.Text = "";
            NumeroProduitRecherche.Value = 0;
        }
        private void linklabelNouveauProduit_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string nomProduit = (linklabelNouveauProduit.Tag as produit).libelle;
            txtboxNomProduitRecherche.Text = nomProduit;
            rechercheProduit();
            linklabelNouveauProduit.Hide();
        }
        private void txtboxNomProduitRecherche_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                rechercheProduit();
            }
        }

        #endregion

        #region barre de navigation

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
        private void fermerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void logo_Click(object sender, EventArgs e)
        {
            this.Close();
            new Form1().Show();
        }

        #endregion

        private void MenuCommandes_DropDownClosed(object sender, EventArgs e)
        {

        }

        private void MenuCommandes_DropDownOpened(object sender, EventArgs e)
        {

        }
    }
}
