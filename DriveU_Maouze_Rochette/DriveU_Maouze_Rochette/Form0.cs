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
    public partial class Form0 : Form
    {
        Bdd maBdd;
        List<magasin> lesMagasins;
        public Form0()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // Chargement de la fenêtre
            maBdd = new Bdd();                                                                                                                                  // Récupère les données de la base de données
            lesMagasins = maBdd.magasin.ToList();                                                                                                   // Récupère les magasins depuis la base de données dans la liste
            txtboxIdMag.Text = "U Drive ";
            txtboxMdpMag.Text = "";
            txtboxIdMag.Focus();
            txtboxIdMag.SelectionLength = 0;
            txtboxIdMag.SelectionStart = txtboxIdMag.TextLength;
        }

        private void btnConnexion_Click(object sender, EventArgs e)
        {
            // Tentative de connexion
            bool bConnexion = false;
            foreach (magasin unMagasin in lesMagasins)                                                                                          // S'execute pour chaque magasin
            {
                if (unMagasin.nom.ToUpperInvariant() == txtboxIdMag.Text.ToUpperInvariant())                                // Vérifie si le nom du magasin entré correspond au nom du magasin parcouru
                {
                    bConnexion = true;
                    if (unMagasin.motpasse == txtboxMdpMag.Text)                                                                             // Vérifie si le mot de passe entré correspond au mot de passe du magasin
                    {
                        txtboxIdMag.Text = "";
                        txtboxMdpMag.Text = "";
                        Varglobale.unMagasin = unMagasin;                                                                                            // Défini le magasin dans varglobale
                        new Fenetre().Show();                                                                                                                    // Affiche le formulaire du magasin
                        this.Hide();
                        break;                                                                                                                                           // Arrête la boucle foreach ici
                    }
                    else                                                                                                                                                  // En cas de bon identifiant mais mauvais mot de passe
                    {
                        MessageBox.Show("Le mot de passe saisi n'est pas le bon.","Impossible de se connecter");
                        txtboxMdpMag.Text = "";                                                                                                              // Vide le champ pour laisser l'utilisateur en saisir un nouveau
                        txtboxMdpMag.Focus();                                                                                                               // Focus le champ
                    }
                }
            }

            if (bConnexion == false)                                                                                                                           // Pour le cas où aucun magasin ne n'a un nom qui correspond à celui entré
            {
                MessageBox.Show("Aucun magasin n'a été trouvé.", "Impossible de se connecter");
                txtboxIdMag.Focus();
            }
        }

        #region raccourcis clavier avec la touche 'entrer'
        private void txtboxMdpMag_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnConnexion_Click(sender, e);
            }
        }

        private void txtboxIdMag_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtboxMdpMag.Focus();
            }
        }
        #endregion
    }
}
