namespace DriveU
{
    partial class Fenetre
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Fenetre));
            this.barreMenu = new System.Windows.Forms.MenuStrip();
            this.logo = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuMagasin = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuBtnProduits = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuBtnClients = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuCommandes = new System.Windows.Forms.ToolStripMenuItem();
            this.voirUnCommandeClientToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.voirLesCommandesDuneJournéeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuBtnDeconnecter = new System.Windows.Forms.ToolStripMenuItem();
            this.fermerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.barreMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // barreMenu
            // 
            this.barreMenu.BackColor = System.Drawing.Color.SteelBlue;
            this.barreMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.logo,
            this.MenuMagasin,
            this.MenuBtnProduits,
            this.MenuBtnClients,
            this.MenuCommandes,
            this.MenuBtnDeconnecter,
            this.fermerToolStripMenuItem});
            this.barreMenu.Location = new System.Drawing.Point(0, 0);
            this.barreMenu.Name = "barreMenu";
            this.barreMenu.ShowItemToolTips = true;
            this.barreMenu.Size = new System.Drawing.Size(816, 24);
            this.barreMenu.TabIndex = 1;
            this.barreMenu.Text = "Menu";
            // 
            // logo
            // 
            this.logo.BackgroundImage = global::DriveU.Properties.Resources.udrive;
            this.logo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(82, 20);
            this.logo.Text = "                     ";
            this.logo.Click += new System.EventHandler(this.logo_Click);
            // 
            // MenuMagasin
            // 
            this.MenuMagasin.BackColor = System.Drawing.Color.SteelBlue;
            this.MenuMagasin.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MenuMagasin.ForeColor = System.Drawing.Color.White;
            this.MenuMagasin.Name = "MenuMagasin";
            this.MenuMagasin.Size = new System.Drawing.Size(69, 20);
            this.MenuMagasin.Text = "Magasins";
            this.MenuMagasin.Click += new System.EventHandler(this.MenuMagasin_Click);
            // 
            // MenuBtnProduits
            // 
            this.MenuBtnProduits.BackColor = System.Drawing.Color.SteelBlue;
            this.MenuBtnProduits.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MenuBtnProduits.ForeColor = System.Drawing.Color.White;
            this.MenuBtnProduits.Name = "MenuBtnProduits";
            this.MenuBtnProduits.Size = new System.Drawing.Size(63, 20);
            this.MenuBtnProduits.Text = "Produits";
            this.MenuBtnProduits.Click += new System.EventHandler(this.MenuBtnProduits_Click);
            // 
            // MenuBtnClients
            // 
            this.MenuBtnClients.BackColor = System.Drawing.Color.SteelBlue;
            this.MenuBtnClients.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MenuBtnClients.ForeColor = System.Drawing.Color.White;
            this.MenuBtnClients.Name = "MenuBtnClients";
            this.MenuBtnClients.Size = new System.Drawing.Size(54, 20);
            this.MenuBtnClients.Text = "Clients";
            this.MenuBtnClients.Click += new System.EventHandler(this.MenuBtnClients_Click);
            // 
            // MenuCommandes
            // 
            this.MenuCommandes.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.voirUnCommandeClientToolStripMenuItem,
            this.voirLesCommandesDuneJournéeToolStripMenuItem});
            this.MenuCommandes.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Bold);
            this.MenuCommandes.ForeColor = System.Drawing.Color.White;
            this.MenuCommandes.Name = "MenuCommandes";
            this.MenuCommandes.Size = new System.Drawing.Size(84, 20);
            this.MenuCommandes.Text = "Commandes";
            this.MenuCommandes.DropDownClosed += new System.EventHandler(this.MenuCommandes_DropDownClosed_1);
            this.MenuCommandes.DropDownOpened += new System.EventHandler(this.MenuCommandes_DropDownOpened_1);
            // 
            // voirUnCommandeClientToolStripMenuItem
            // 
            this.voirUnCommandeClientToolStripMenuItem.BackColor = System.Drawing.Color.SteelBlue;
            this.voirUnCommandeClientToolStripMenuItem.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Bold);
            this.voirUnCommandeClientToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.voirUnCommandeClientToolStripMenuItem.Name = "voirUnCommandeClientToolStripMenuItem";
            this.voirUnCommandeClientToolStripMenuItem.Size = new System.Drawing.Size(236, 22);
            this.voirUnCommandeClientToolStripMenuItem.Text = "Voir par numéro de commande";
            this.voirUnCommandeClientToolStripMenuItem.Click += new System.EventHandler(this.voirUnCommandeClientToolStripMenuItem_Click);
            // 
            // voirLesCommandesDuneJournéeToolStripMenuItem
            // 
            this.voirLesCommandesDuneJournéeToolStripMenuItem.BackColor = System.Drawing.Color.SteelBlue;
            this.voirLesCommandesDuneJournéeToolStripMenuItem.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Bold);
            this.voirLesCommandesDuneJournéeToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.voirLesCommandesDuneJournéeToolStripMenuItem.Name = "voirLesCommandesDuneJournéeToolStripMenuItem";
            this.voirLesCommandesDuneJournéeToolStripMenuItem.Size = new System.Drawing.Size(236, 22);
            this.voirLesCommandesDuneJournéeToolStripMenuItem.Text = "Voir par date";
            this.voirLesCommandesDuneJournéeToolStripMenuItem.Click += new System.EventHandler(this.voirLesCommandesDuneJournéeToolStripMenuItem_Click);
            // 
            // MenuBtnDeconnecter
            // 
            this.MenuBtnDeconnecter.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.MenuBtnDeconnecter.BackColor = System.Drawing.Color.SteelBlue;
            this.MenuBtnDeconnecter.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Bold);
            this.MenuBtnDeconnecter.ForeColor = System.Drawing.Color.White;
            this.MenuBtnDeconnecter.Name = "MenuBtnDeconnecter";
            this.MenuBtnDeconnecter.Size = new System.Drawing.Size(98, 20);
            this.MenuBtnDeconnecter.Text = "Se déconnecter";
            this.MenuBtnDeconnecter.Click += new System.EventHandler(this.MenuBtnDeconnecter_Click);
            // 
            // fermerToolStripMenuItem
            // 
            this.fermerToolStripMenuItem.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.fermerToolStripMenuItem.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Bold);
            this.fermerToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.fermerToolStripMenuItem.Name = "fermerToolStripMenuItem";
            this.fermerToolStripMenuItem.Size = new System.Drawing.Size(55, 20);
            this.fermerToolStripMenuItem.Text = "Fermer";
            this.fermerToolStripMenuItem.Click += new System.EventHandler(this.fermerToolStripMenuItem_Click);
            // 
            // Fenetre
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(816, 482);
            this.Controls.Add(this.barreMenu);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.MinimumSize = new System.Drawing.Size(832, 521);
            this.Name = "Fenetre";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "U Drive";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Fenetre_FormClosing);
            this.Load += new System.EventHandler(this.Fenetre_Load);
            this.barreMenu.ResumeLayout(false);
            this.barreMenu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.MenuStrip barreMenu;
        private System.Windows.Forms.ToolStripMenuItem logo;
        private System.Windows.Forms.ToolStripMenuItem MenuMagasin;
        private System.Windows.Forms.ToolStripMenuItem MenuBtnProduits;
        private System.Windows.Forms.ToolStripMenuItem MenuBtnClients;
        private System.Windows.Forms.ToolStripMenuItem MenuCommandes;
        private System.Windows.Forms.ToolStripMenuItem voirUnCommandeClientToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem voirLesCommandesDuneJournéeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MenuBtnDeconnecter;
        private System.Windows.Forms.ToolStripMenuItem fermerToolStripMenuItem;
    }
}