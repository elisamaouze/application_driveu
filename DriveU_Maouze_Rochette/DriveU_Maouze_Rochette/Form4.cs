using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DriveU
{
    public partial class Form4 : Form
    {
        Bdd maBdd;
        bool modif = false;
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
            // Chargement de la fenêtre 

            maBdd = new Bdd();

            // Remplissage des éléments de la fenêtre
            cboMagasin.DataSource = maBdd.magasin.OrderBy(unMagasin => unMagasin.nom).ToList();                         // Charge les magasins dans le combobox Magasins
            cboMagasin.DisplayMember = "Nom";
            cboMagasin.Text = "";
            foreach (client unClient in maBdd.client)                                                                                                               // Affiche les clients dans le dataGridView
            {
                grdClients.Rows.Add(unClient.id.ToString(), unClient.nom, unClient.prenom, unClient.adresse1, unClient.adresse2, unClient.codepostale, unClient.ville, unClient.telephone, unClient.mail, unClient.magasin.nom);
            }
        }

        #region fonctions 
        private void viderLesChamps()
        {
            txtboxNom.Text = "";
            txtboxPrenom.Text = "";
            txtboxTelephone.Text = "";
            txtboxMail.Text = "";
            txtboxVille.Text = "";
            txtboxCodePostal.Text = "";
            txtboxAdresse.Text = "";
            txtboxAdresse2.Text = "";
            cboMagasin.Text = "";
            cboMagasin.Text = "";
        }


        #endregion

        #region interactions
        private void grdClients_CurrentCellChanged(object sender, EventArgs e)
        {
            if (grdClients.SelectedCells.Count > 0)
            {
                lblMotDePasse.Hide();
                txtboxMotDePasse.Hide();

                btnModifier.BackColor = Color.SteelBlue;
                btnModifier.ForeColor = Color.Black;
                btnAjouter.BackColor = Color.LightGray;
                btnAjouter.ForeColor = Color.DimGray;

                modif = true;

                int idClient = Convert.ToInt32(grdClients.SelectedCells[0].Value);
                client unClient = maBdd.client.Where(unC => unC.id == idClient).First();
                txtboxNom.Text = unClient.nom.Trim();
                txtboxPrenom.Text = unClient.prenom.Trim();
                txtboxTelephone.Text = unClient.telephone.Trim();
                txtboxMail.Text = unClient.mail.Trim();
                txtboxVille.Text = unClient.ville.Trim();
                txtboxCodePostal.Text = unClient.codepostale.Trim();
                txtboxAdresse.Text = unClient.adresse1.Trim();
                txtboxAdresse2.Text = unClient.adresse2.Trim();
                cboMagasin.Text = "";
                cboMagasin.SelectedIndex = cboMagasin.FindStringExact(unClient.magasin.nom);
            }
        }
        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            client leClient = new client();

            if (modif)
            {
                int idClient = Convert.ToInt32(grdClients.SelectedCells[0].Value);
                leClient = maBdd.client.Where(unClient => unClient.id == idClient).First();
                leClient.nom = txtboxNom.Text;
                leClient.prenom = txtboxPrenom.Text;
                leClient.mail = txtboxMail.Text;
                leClient.telephone = txtboxTelephone.Text;
                leClient.adresse1 = txtboxAdresse.Text;
                leClient.adresse2 = txtboxAdresse2.Text;
                leClient.magasin_id = Convert.ToInt32((cboMagasin.SelectedValue as magasin).id);

            }
            else
            {
                leClient = new client();
                leClient.nom =txtboxNom.Text;
                leClient.prenom =txtboxPrenom.Text;
                leClient.telephone = txtboxTelephone.Text;
                leClient.mail = txtboxMail.Text;
                leClient.ville =txtboxVille.Text;
                leClient.codepostale =txtboxCodePostal.Text;
                leClient.adresse1 = txtboxAdresse.Text;
                leClient.adresse2 = txtboxAdresse2.Text;
                leClient.motpasse = txtboxMotDePasse.Text;
                leClient.magasin_id = (cboMagasin.SelectedItem as magasin).id;

                maBdd.client.Add(leClient);
            }
            maBdd.SaveChanges();
            viderLesChamps();
            grdClients.Rows.Clear();
            foreach (client unClient in maBdd.client)
            {
                grdClients.Rows.Add(unClient.id.ToString(), unClient.nom, unClient.prenom, unClient.adresse1, unClient.adresse2, unClient.codepostale, unClient.ville, unClient.telephone, unClient.mail, unClient.magasin.nom);
            }
            grdClients.Refresh();
        }
        private void btnVider_Click(object sender, EventArgs e)
        {
            viderLesChamps();
        }
        private void btnAjouter_Click(object sender, EventArgs e)
        {
            modif = false;
            lblMotDePasse.Show();
            txtboxMotDePasse.Show();
            
            btnAjouter.BackColor = Color.SteelBlue;
            btnAjouter.ForeColor = Color.Black;
            btnModifier.BackColor = Color.LightGray;
            btnModifier.ForeColor = Color.DimGray;

            viderLesChamps();
        }
        private void btnModifier_Click(object sender, EventArgs e)
        {
            
            grdClients_CurrentCellChanged(this, new EventArgs());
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
