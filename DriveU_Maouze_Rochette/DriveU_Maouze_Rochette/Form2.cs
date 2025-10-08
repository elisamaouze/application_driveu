using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DriveU
{
    public partial class Form2 : Form
    {
        Bdd maBdd;
        List<jour_magasin> lesJoursMagasin;
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // Chargement de la fenêtre
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;

            maBdd = new Bdd();

            #region remplissage des inforamtions du magasin

            // Affichage des données textuelles
            txtboxNumMagasin.Text = Varglobale.unMagasin.id.ToString();
            txtboxNomMag.Text = Varglobale.unMagasin.nom;
            txtboxAdresse1Mag.Text = Varglobale.unMagasin.adresse1;
            txtboxAdresse2Mag.Text = Varglobale.unMagasin.adresse2;
            txtboxVilleMag.Text = Varglobale.unMagasin.ville;
            txtboxCodePostaleMag.Text = Varglobale.unMagasin.codepostal;
            txtboxTelephoneMag.Text = Varglobale.unMagasin.telephone;
            
            // Par défaut tous les jours sont fermés
            ckboxLu.Checked = true;
            ckboxMa.Checked = true;
            ckboxMe.Checked = true;
            ckboxJe.Checked = true;
            ckboxVe.Checked = true;
            ckboxSa.Checked = true;
            ckboxDi.Checked = true;

            // Affichage des horaires
            lesJoursMagasin = maBdd.jour_magasin.Where(unJourMagasin => unJourMagasin.magasin_id == Varglobale.unMagasin.id).ToList();

            if (lesJoursMagasin.Count == 7)                                                                                        // Vérification que tous les jours ont une valeur associée
            {
                foreach (jour_magasin unJourMagasin in lesJoursMagasin)                                         // Répétition pour chaque jour
                {
                    // Utilisation de la fonction pour transformer une variable DateTime en liste de variable Int pour définir la valeur de temps du NumericUpDown
                    if (unJourMagasin.jour_id == 0 && unJourMagasin.heuredebut != null)
                    {
                        LuOuHe.Value = transformerHeureEnNombre(unJourMagasin.heuredebut)[0];
                        LuOuMi.Value = transformerHeureEnNombre(unJourMagasin.heuredebut)[1];
                        LuFeHe.Value = transformerHeureEnNombre(unJourMagasin.heurefin)[0];
                        LuFeMi.Value = transformerHeureEnNombre(unJourMagasin.heurefin)[1];
                        ckboxMa.Checked = false;                                                                                    // Des données ont été ajoutées donc les jour n'est pas fermé
                    }

                    if (unJourMagasin.jour_id == 1 && unJourMagasin.heuredebut != null)
                    {
                        MaOuHe.Value = transformerHeureEnNombre(unJourMagasin.heuredebut)[0];
                        MaOuMi.Value = transformerHeureEnNombre(unJourMagasin.heuredebut)[1];
                        MaFeHe.Value = transformerHeureEnNombre(unJourMagasin.heurefin)[0];
                        MaFeMi.Value = transformerHeureEnNombre(unJourMagasin.heurefin)[1];
                        ckboxMa.Checked = false;
                    }

                    if (unJourMagasin.jour_id == 2 && unJourMagasin.heuredebut != null)
                    {
                        MeOuHe.Value = transformerHeureEnNombre(unJourMagasin.heuredebut)[0];
                        MeOuMi.Value = transformerHeureEnNombre(unJourMagasin.heuredebut)[1];
                        MeFeHe.Value = transformerHeureEnNombre(unJourMagasin.heurefin)[0];
                        MeFeMi.Value = transformerHeureEnNombre(unJourMagasin.heurefin)[1];
                        ckboxMe.Checked = false;
                    }

                    if (unJourMagasin.jour_id == 3 && unJourMagasin.heuredebut != null)
                    {
                        JeOuHe.Value = transformerHeureEnNombre(unJourMagasin.heuredebut)[0];
                        JeOuMi.Value = transformerHeureEnNombre(unJourMagasin.heuredebut)[1];
                        JeFeHe.Value = transformerHeureEnNombre(unJourMagasin.heurefin)[0];
                        JeFeMi.Value = transformerHeureEnNombre(unJourMagasin.heurefin)[1];
                        ckboxJe.Checked = false;
                    }

                    if (unJourMagasin.jour_id == 4 && unJourMagasin.heuredebut != null)
                    {
                        VeOuHe.Value = transformerHeureEnNombre(unJourMagasin.heuredebut)[0];
                        VeOuMi.Value = transformerHeureEnNombre(unJourMagasin.heuredebut)[1];
                        VeFeHe.Value = transformerHeureEnNombre(unJourMagasin.heurefin)[0];
                        VeFeMi.Value = transformerHeureEnNombre(unJourMagasin.heurefin)[1];
                        ckboxVe.Checked = false;
                    }

                    if (unJourMagasin.jour_id == 5 && unJourMagasin.heuredebut != null)
                    {
                        SaOuHe.Value = transformerHeureEnNombre(unJourMagasin.heuredebut)[0];
                        SaOuMi.Value = transformerHeureEnNombre(unJourMagasin.heuredebut)[1];
                        SaFeHe.Value = transformerHeureEnNombre(unJourMagasin.heurefin)[0];
                        SaFeMi.Value = transformerHeureEnNombre(unJourMagasin.heurefin)[1];
                        ckboxSa.Checked = false;
                    }

                    if (unJourMagasin.jour_id == 6 && unJourMagasin.heuredebut != null)
                    {
                        DiOuHe.Value = transformerHeureEnNombre(unJourMagasin.heuredebut)[0];
                        DiOuMi.Value = transformerHeureEnNombre(unJourMagasin.heuredebut)[1];
                        DiFeHe.Value = transformerHeureEnNombre(unJourMagasin.heurefin)[0];
                        DiFeMi.Value = transformerHeureEnNombre(unJourMagasin.heurefin)[1];
                        ckboxDi.Checked = false;
                    }
                }
            }
            else                                                                                                                                    // Création des données pour les journées n'ayant aucun horaires enregistrés
            {
                if (ckboxLu.Checked)                                                                                                    // Vérifie si le jour est déclaré pour lui crée son horaire
                {
                    jour_magasin jmLu = new jour_magasin();
                    jmLu.jour_id = 0;
                    jmLu.magasin_id = Varglobale.unMagasin.id;
                    jmLu.heuredebut = transformerNombreEnHeure(LuOuHe.Value, LuOuMi.Value); // Utilisation de la fonction pour transformer des variables Int en une variable DateTime
                    jmLu.heurefin = transformerNombreEnHeure(LuFeHe.Value, LuFeMi.Value);
                    maBdd.jour_magasin.Add(jmLu);                                                                            // Enregistrement à la base de données
                }

                if (ckboxMa.Checked)
                {
                    jour_magasin jmMa = new jour_magasin();
                    jmMa.jour_id = 1;
                    jmMa.magasin_id = Varglobale.unMagasin.id;
                    jmMa.heuredebut = transformerNombreEnHeure(MaOuHe.Value, MaOuMi.Value);
                    jmMa.heurefin = transformerNombreEnHeure(MaFeHe.Value, MaFeMi.Value);
                    maBdd.jour_magasin.Add(jmMa);
                }

                if (ckboxMe.Checked)
                {
                    jour_magasin jmMe = new jour_magasin();
                    jmMe.jour_id = 2;
                    jmMe.magasin_id = Varglobale.unMagasin.id;
                    jmMe.heuredebut = transformerNombreEnHeure(MeOuHe.Value, MeOuMi.Value);
                    jmMe.heurefin = transformerNombreEnHeure(MeFeHe.Value, MaFeMi.Value);
                    maBdd.jour_magasin.Add(jmMe);
                }

                if (ckboxJe.Checked)
                {
                    jour_magasin jmJe = new jour_magasin();
                    jmJe.jour_id = 3;
                    jmJe.magasin_id = Varglobale.unMagasin.id;
                    jmJe.heuredebut = transformerNombreEnHeure(JeOuHe.Value, JeOuMi.Value);
                    jmJe.heurefin = transformerNombreEnHeure(JeFeHe.Value, JeFeMi.Value);
                    maBdd.jour_magasin.Add(jmJe);
                }

                if (ckboxVe.Checked)
                {
                    jour_magasin jmVe = new jour_magasin();
                    jmVe.jour_id = 4;
                    jmVe.magasin_id = Varglobale.unMagasin.id;
                    jmVe.heuredebut = transformerNombreEnHeure(VeOuHe.Value, VeOuMi.Value);
                    jmVe.heurefin = transformerNombreEnHeure(VeFeHe.Value, VeFeMi.Value);
                    maBdd.jour_magasin.Add(jmVe);
                }

                if (ckboxSa.Checked)
                {
                    jour_magasin jmSa = new jour_magasin();
                    jmSa.jour_id = 5;
                    jmSa.magasin_id = Varglobale.unMagasin.id;
                    jmSa.heuredebut = transformerNombreEnHeure(SaOuHe.Value, SaOuMi.Value);
                    jmSa.heurefin = transformerNombreEnHeure(SaFeHe.Value, SaFeMi.Value);
                    maBdd.jour_magasin.Add(jmSa);
                }

                if (ckboxDi.Checked)
                {
                    jour_magasin jmDi = new jour_magasin();
                    jmDi.jour_id = 6;
                    jmDi.magasin_id = Varglobale.unMagasin.id;
                    jmDi.heuredebut = transformerNombreEnHeure(DiOuHe.Value, DiOuMi.Value);
                    jmDi.heurefin = transformerNombreEnHeure(DiFeHe.Value, DiFeMi.Value);
                    maBdd.jour_magasin.Add(jmDi);

                }

                maBdd.SaveChanges();
            }
            #endregion
        }

        #region fonctions
        public string transformerNombreEnHeure(decimal heure, decimal minutes)
        {
            return (Convert.ToInt32(heure).ToString() + ":" + Convert.ToInt32(minutes).ToString());
        }

        public List<int> transformerHeureEnNombre(string horaire)
        {
            List<int> horaires = new List<int>();
            if (horaire == null)
            {
                horaires.Add(0);
                horaires.Add(0);
                return horaires;
            }
            foreach (string s in horaire.Split(':'))
            {
                horaires.Add(Convert.ToInt32(s));
            }
            return horaires;
        }

        #endregion

        #region interactions
        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            magasin unMagasin = new magasin();
            unMagasin = maBdd.magasin.Where(param => param.id == Varglobale.unMagasin.id).FirstOrDefault();
            unMagasin.nom = txtboxNomMag.Text;
            unMagasin.adresse1 = txtboxAdresse1Mag.Text;
            if (txtboxAdresse2Mag.Text.Count() == 0) { unMagasin.adresse2 = null; }
            else { unMagasin.adresse2 = txtboxAdresse2Mag.Text; }
            unMagasin.ville = txtboxVilleMag.Text;
            unMagasin.codepostal = txtboxCodePostaleMag.Text;
            unMagasin.telephone = txtboxTelephoneMag.Text;

            lesJoursMagasin = maBdd.jour_magasin.Where(param => param.magasin_id == Varglobale.unMagasin.id).ToList();
            foreach (jour_magasin unJourMagasin in lesJoursMagasin)
            {
                if (unJourMagasin.jour_id == 0)
                {
                    if (ckboxLu.Checked == false)
                    {
                        unJourMagasin.heuredebut = transformerNombreEnHeure(LuOuHe.Value, LuOuMi.Value);
                        unJourMagasin.heurefin = transformerNombreEnHeure(LuFeHe.Value, LuFeMi.Value);
                    }
                    else
                    {
                        unJourMagasin.heuredebut = null;
                        unJourMagasin.heurefin = null;
                    }
                }
                if (unJourMagasin.jour_id == 1)
                {
                    if (ckboxMa.Checked == false)
                    {
                        unJourMagasin.heuredebut = transformerNombreEnHeure(MaOuHe.Value, MaOuMi.Value);
                        unJourMagasin.heurefin = transformerNombreEnHeure(MaFeHe.Value, MaFeMi.Value);
                    }
                    else
                    {
                        unJourMagasin.heuredebut = null;
                        unJourMagasin.heurefin = null;
                    }
                }
                if (unJourMagasin.jour_id == 2)
                {
                    if (ckboxMe.Checked == false)
                    {
                        unJourMagasin.heuredebut = transformerNombreEnHeure(MeOuHe.Value, MeOuMi.Value);
                        unJourMagasin.heurefin = transformerNombreEnHeure(MeFeHe.Value, MeFeMi.Value);
                    }
                    else
                    {
                        unJourMagasin.heuredebut = null;
                        unJourMagasin.heurefin = null;
                    }
                }
                if (unJourMagasin.jour_id == 3)
                {
                    if (ckboxJe.Checked == false)
                    {
                        unJourMagasin.heuredebut = transformerNombreEnHeure(JeOuHe.Value, JeOuMi.Value);
                        unJourMagasin.heurefin = transformerNombreEnHeure(JeFeHe.Value, JeFeMi.Value);
                    }
                    else
                    {
                        unJourMagasin.heuredebut = null;
                        unJourMagasin.heurefin = null;
                    }
                }
                if (unJourMagasin.jour_id == 4)
                {
                    if (ckboxVe.Checked == false)
                    {
                        unJourMagasin.heuredebut = transformerNombreEnHeure(VeOuHe.Value, VeOuMi.Value);
                        unJourMagasin.heurefin = transformerNombreEnHeure(VeFeHe.Value, VeFeMi.Value);
                    }
                    else
                    {
                        unJourMagasin.heuredebut = null;
                        unJourMagasin.heurefin = null;
                    }
                }
                if (unJourMagasin.jour_id == 5)
                {
                    if (ckboxSa.Checked == false)
                    {
                        unJourMagasin.heuredebut = transformerNombreEnHeure(SaOuHe.Value, SaOuMi.Value);
                        unJourMagasin.heurefin = transformerNombreEnHeure(SaFeHe.Value, SaFeMi.Value);
                    }
                    else
                    {
                        unJourMagasin.heuredebut = null;
                        unJourMagasin.heurefin = null;
                    }
                }
                if (unJourMagasin.jour_id == 6)
                {
                    if (ckboxDi.Checked == false)
                    {
                        unJourMagasin.heuredebut = transformerNombreEnHeure(DiOuHe.Value, DiOuMi.Value);
                        unJourMagasin.heurefin = transformerNombreEnHeure(DiFeHe.Value, DiFeMi.Value);
                    }
                    else
                    {
                        unJourMagasin.heuredebut = null;
                        unJourMagasin.heurefin = null;
                    }
                }
            }


            maBdd.SaveChanges();
            MessageBox.Show("Les modifications ont bien été enregistrées","Modification des informations du magasin");
        }

        #region changements des minutes
        private void LuOuMi_ValueChanged(object sender, EventArgs e)
        {
            if (LuOuMi.Value < 0)
            {
                if (LuOuHe.Value > 0)
                {
                    LuOuMi.Value = 55;
                    LuOuHe.Value -= 1;
                }
                else
                {
                    LuOuMi.Value = 0;
                }
            }
            else
            {
                if (LuOuMi.Value > 55)
                {
                    if (LuOuHe.Value < 23)
                    {
                        LuOuMi.Value = 0;
                        LuOuHe.Value += 1;
                    }
                    else
                    {
                        LuOuMi.Value = 55;
                    }
                }
            }
         }

        private void LuFeMi_ValueChanged(object sender, EventArgs e)
        {
            if (LuFeMi.Value < 0)
            {
                if (LuFeHe.Value > 0)
                {
                    LuFeMi.Value = 55;
                    LuFeHe.Value -= 1;
                }
                else
                {
                    LuFeMi.Value = 0;
                }
            }
            else
            {
                if (LuFeMi.Value > 55)
                {
                    if (LuFeHe.Value < 23)
                    {
                        LuFeMi.Value = 0;
                        LuFeHe.Value += 1;
                    }
                    else
                    {
                        LuFeMi.Value = 55;
                    }
                }
            }
        }

        private void MaOuMi_ValueChanged(object sender, EventArgs e)
        {
            if (MaOuMi.Value < 0)
            {
                if (MaOuHe.Value > 0)
                {
                    MaOuMi.Value = 55;
                    MaOuHe.Value -= 1;
                }
                else
                {
                    MaOuMi.Value = 0;
                }
            }
            else
            {
                if (MaOuMi.Value > 55)
                {
                    if (MaOuHe.Value < 23)
                    {
                        MaOuMi.Value = 0;
                        MaOuHe.Value += 1;
                    }
                    else
                    {
                        MaOuMi.Value = 55;
                    }
                }
            }
        }

        private void MaFeMi_ValueChanged(object sender, EventArgs e)
        {
            if (MaFeMi.Value < 0)
            {
                if (MaFeHe.Value > 0)
                {
                    MaFeMi.Value = 55;
                    MaFeHe.Value -= 1;
                }
                else
                {
                    MaFeMi.Value = 0;
                }
            }
            else
            {
                if (MaFeMi.Value > 55)
                {
                    if (MaFeHe.Value < 23)
                    {
                        MaFeMi.Value = 0;
                        MaFeHe.Value += 1;
                    }
                    else
                    {
                        MaFeMi.Value = 55;
                    }
                }
            }
        }

        private void MeOuMi_ValueChanged(object sender, EventArgs e)
        {
            if (MeOuMi.Value < 0)
            {
                if (MeOuHe.Value > 0)
                {
                    MeOuMi.Value = 55;
                    MeOuHe.Value -= 1;
                }
                else
                {
                    MeOuMi.Value = 0;
                }
            }
            else
            {
                if (MeOuMi.Value > 55)
                {
                    if (MeOuHe.Value < 23)
                    {
                        MeOuMi.Value = 0;
                        MeOuHe.Value += 1;
                    }
                    else
                    {
                        MeOuMi.Value = 55;
                    }
                }
            }
        }

        private void MeFeMi_ValueChanged(object sender, EventArgs e)
        {
            if (MeFeMi.Value < 0)
            {
                if (MeFeHe.Value > 0)
                {
                    MeFeMi.Value = 55;
                    MeFeHe.Value -= 1;
                }
                else
                {
                    MeFeMi.Value = 0;
                }
            }
            else
            {
                if (MeFeMi.Value > 55)
                {
                    if (MeFeHe.Value < 23)
                    {
                        MeFeMi.Value = 0;
                        MeFeHe.Value += 1;
                    }
                    else
                    {
                        MeFeMi.Value = 55;
                    }
                }
            }
        }

        private void JeOuMi_ValueChanged(object sender, EventArgs e)
        {
            if (JeOuMi.Value < 0)
            {
                if (JeOuHe.Value > 0)
                {
                    JeOuMi.Value = 55;
                    JeOuHe.Value -= 1;
                }
                else
                {
                    JeOuMi.Value = 0;
                }
            }
            else
            {
                if (JeOuMi.Value > 55)
                {
                    if (JeOuHe.Value < 23)
                    {
                        JeOuMi.Value = 0;
                        JeOuHe.Value += 1;
                    }
                    else
                    {
                        JeOuMi.Value = 55;
                    }
                }
            }
        }

        private void JeFeMi_ValueChanged(object sender, EventArgs e)
        {
            if (JeFeMi.Value < 0)
            {
                if (JeFeHe.Value > 0)
                {
                    JeFeMi.Value = 55;
                    JeFeHe.Value -= 1;
                }
                else
                {
                    JeFeMi.Value = 0;
                }
            }
            else
            {
                if (JeFeMi.Value > 55)
                {
                    if (JeFeHe.Value < 23)
                    {
                        JeFeMi.Value = 0;
                        JeFeHe.Value += 1;
                    }
                    else
                    {
                        JeFeMi.Value = 55;
                    }
                }
            }
        }

        private void VeOuMi_ValueChanged(object sender, EventArgs e)
        {
            if (VeOuMi.Value < 0)
            {
                if (VeOuHe.Value > 0)
                {
                    VeOuMi.Value = 55;
                    VeOuHe.Value -= 1;
                }
                else
                {
                    VeOuMi.Value = 0;
                }
            }
            else
            {
                if (VeOuMi.Value > 55)
                {
                    if (VeOuHe.Value < 23)
                    {
                        VeOuMi.Value = 0;
                        VeOuHe.Value += 1;
                    }
                    else
                    {
                        VeOuMi.Value = 55;
                    }
                }
            }
        }

        private void VeFeMi_ValueChanged(object sender, EventArgs e)
        {
            if (VeFeMi.Value < 0)
            {
                if (VeFeHe.Value > 0)
                {
                    VeFeMi.Value = 55;
                    VeFeHe.Value -= 1;
                }
                else
                {
                    VeFeMi.Value = 0;
                }
            }
            else
            {
                if (VeFeMi.Value > 55)
                {
                    if (VeFeHe.Value < 23)
                    {
                        VeFeMi.Value = 0;
                        VeFeHe.Value += 1;
                    }
                    else
                    {
                        VeFeMi.Value = 55;
                    }
                }
            }
        }

        private void SaOuMi_ValueChanged(object sender, EventArgs e)
        {
            if (SaOuMi.Value < 0)
            {
                if (SaOuHe.Value > 0)
                {
                    SaOuMi.Value = 55;
                    SaOuHe.Value -= 1;
                }
                else
                {
                    SaOuMi.Value = 0;
                }
            }
            else
            {
                if (SaOuMi.Value > 55)
                {
                    if (SaOuHe.Value < 23)
                    {
                        SaOuMi.Value = 0;
                        SaOuHe.Value += 1;
                    }
                    else
                    {
                        SaOuMi.Value = 55;
                    }
                }
            }
        }

        private void SaFeMi_ValueChanged(object sender, EventArgs e)
        {
            if (SaFeMi.Value < 0)
            {
                if (SaFeHe.Value > 0)
                {
                    SaFeMi.Value = 55;
                    SaFeHe.Value -= 1;
                }
                else
                {
                    SaFeMi.Value = 0;
                }
            }
            else
            {
                if (SaFeMi.Value > 55)
                {
                    if (SaFeHe.Value < 23)
                    {
                        SaFeMi.Value = 0;
                        SaFeHe.Value += 1;
                    }
                    else
                    {
                        SaFeMi.Value = 55;
                    }
                }
            }
        }

        private void DiOuMi_ValueChanged(object sender, EventArgs e)
        {
            if (DiOuMi.Value < 0)
            {
                if (DiOuHe.Value > 0)
                {
                    DiOuMi.Value = 55;
                    DiOuHe.Value -= 1;
                }
                else
                {
                    DiOuMi.Value = 0;
                }
            }
            else
            {
                if (DiOuMi.Value > 55)
                {
                    if (DiOuHe.Value < 23)
                    {
                        DiOuMi.Value = 0;
                        DiOuHe.Value += 1;
                    }
                    else
                    {
                        DiOuMi.Value = 55;
                    }
                }
            }
        }

        private void DiFeMi_ValueChanged(object sender, EventArgs e)
        {
            if (DiFeMi.Value < 0)
            {
                if (DiFeHe.Value > 0)
                {
                    DiFeMi.Value = 55;
                    DiFeHe.Value -= 1;
                }
                else
                {
                    DiFeMi.Value = 0;
                }
            }
            else
            {
                if (DiFeMi.Value > 55)
                {
                    if (DiFeHe.Value < 23)
                    {
                        DiFeMi.Value = 0;
                        DiFeHe.Value += 1;
                    }
                    else
                    {
                        DiFeMi.Value = 55;
                    }
                }
            }
        }
        #endregion

        #region clique sur checkbox
        private void ckboxLu_CheckedChanged(object sender, EventArgs e)
        {
            LuOuHe.Enabled = !LuOuHe.Enabled;
            LuOuMi.Enabled = !LuOuMi.Enabled;
            LuFeHe.Enabled = !LuFeHe.Enabled;
            LuFeMi.Enabled = !LuFeMi.Enabled;
        }

        private void ckboxMa_CheckedChanged(object sender, EventArgs e)
        {
            MaOuHe.Enabled = !MaOuHe.Enabled;
            MaOuMi.Enabled = !MaOuMi.Enabled;
            MaFeHe.Enabled = !MaFeHe.Enabled;
            MaFeMi.Enabled = !MaFeMi.Enabled;
        }

        private void ckboxMe_CheckedChanged(object sender, EventArgs e)
        {
            MeOuHe.Enabled = !MeOuHe.Enabled;
            MeOuMi.Enabled = !MeOuMi.Enabled;
            MeFeHe.Enabled = !MeFeHe.Enabled;
            MeFeMi.Enabled = !MeFeMi.Enabled;
        }

        private void ckboxJe_CheckedChanged(object sender, EventArgs e)
        {
            JeOuHe.Enabled = !JeOuHe.Enabled;
            JeOuMi.Enabled = !JeOuMi.Enabled;
            JeFeHe.Enabled = !JeFeHe.Enabled;
            JeFeMi.Enabled = !JeFeMi.Enabled;
        }

        private void ckboxVe_CheckedChanged(object sender, EventArgs e)
        {
            VeOuHe.Enabled = !VeOuHe.Enabled;
            VeOuMi.Enabled = !VeOuMi.Enabled;
            VeFeHe.Enabled = !VeFeHe.Enabled;
            VeFeMi.Enabled = !VeFeMi.Enabled;
        }

        private void ckboxSa_CheckedChanged(object sender, EventArgs e)
        {
            SaOuHe.Enabled = !SaOuHe.Enabled;
            SaOuMi.Enabled = !SaOuMi.Enabled;
            SaFeHe.Enabled = !SaFeHe.Enabled;
            SaFeMi.Enabled = !SaFeMi.Enabled;
        }

        private void ckboxDi_CheckedChanged(object sender, EventArgs e)
        {
            DiOuHe.Enabled = !DiOuHe.Enabled;
            DiOuMi.Enabled = !DiOuMi.Enabled;
            DiFeHe.Enabled = !DiFeHe.Enabled;
            DiFeMi.Enabled = !DiFeMi.Enabled;
        }
        #endregion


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
    }
}