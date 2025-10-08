namespace DriveU
{
    partial class Form5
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form5));
            this.grpboxNumeroCommande = new System.Windows.Forms.GroupBox();
            this.btnNumeroCommande = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lblNumeroCommande = new System.Windows.Forms.Label();
            this.txtboxNumeroCommande = new System.Windows.Forms.TextBox();
            this.grdProduits = new System.Windows.Forms.DataGridView();
            this.Quantite = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Image = new System.Windows.Forms.DataGridViewImageColumn();
            this.Nom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Prix = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Famille = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Rayon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpClient = new System.Windows.Forms.GroupBox();
            this.lblAdresse2 = new System.Windows.Forms.Label();
            this.lblAdresse = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.lblCommandes = new System.Windows.Forms.Label();
            this.lblMagasin = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.linkClient = new System.Windows.Forms.LinkLabel();
            this.lblCodePostal = new System.Windows.Forms.Label();
            this.lblTelephone = new System.Windows.Forms.Label();
            this.lblVille = new System.Windows.Forms.Label();
            this.lblNom = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.grpboxCommande = new System.Windows.Forms.GroupBox();
            this.btnChangerCommande = new System.Windows.Forms.Button();
            this.lblNbArticles = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.checkboxLivree = new System.Windows.Forms.CheckBox();
            this.checkboxPrepare = new System.Windows.Forms.CheckBox();
            this.lblPrix = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.lblDateRetrait = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.lblDateCommande = new System.Windows.Forms.Label();
            this.lblNumero = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.grpboxNumeroCommande.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdProduits)).BeginInit();
            this.grpClient.SuspendLayout();
            this.grpboxCommande.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpboxNumeroCommande
            // 
            this.grpboxNumeroCommande.Controls.Add(this.btnNumeroCommande);
            this.grpboxNumeroCommande.Controls.Add(this.label1);
            this.grpboxNumeroCommande.Controls.Add(this.lblNumeroCommande);
            this.grpboxNumeroCommande.Controls.Add(this.txtboxNumeroCommande);
            this.grpboxNumeroCommande.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpboxNumeroCommande.Location = new System.Drawing.Point(0, 0);
            this.grpboxNumeroCommande.Name = "grpboxNumeroCommande";
            this.grpboxNumeroCommande.Size = new System.Drawing.Size(816, 489);
            this.grpboxNumeroCommande.TabIndex = 211;
            this.grpboxNumeroCommande.TabStop = false;
            // 
            // btnNumeroCommande
            // 
            this.btnNumeroCommande.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnNumeroCommande.BackColor = System.Drawing.Color.SteelBlue;
            this.btnNumeroCommande.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNumeroCommande.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNumeroCommande.ForeColor = System.Drawing.Color.White;
            this.btnNumeroCommande.Location = new System.Drawing.Point(350, 280);
            this.btnNumeroCommande.Name = "btnNumeroCommande";
            this.btnNumeroCommande.Size = new System.Drawing.Size(128, 23);
            this.btnNumeroCommande.TabIndex = 3;
            this.btnNumeroCommande.Text = "Voir la commande";
            this.btnNumeroCommande.UseVisualStyleBackColor = false;
            this.btnNumeroCommande.Click += new System.EventHandler(this.btnNumeroCommande_Click);
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label1.Location = new System.Drawing.Point(235, 253);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(324, 14);
            this.label1.TabIndex = 2;
            this.label1.Text = "Entrez le numéro d\'une commande pour afficher son contenu";
            // 
            // lblNumeroCommande
            // 
            this.lblNumeroCommande.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblNumeroCommande.AutoSize = true;
            this.lblNumeroCommande.Font = new System.Drawing.Font("Gadugi", 12F, System.Drawing.FontStyle.Bold);
            this.lblNumeroCommande.Location = new System.Drawing.Point(234, 208);
            this.lblNumeroCommande.Name = "lblNumeroCommande";
            this.lblNumeroCommande.Size = new System.Drawing.Size(185, 19);
            this.lblNumeroCommande.TabIndex = 1;
            this.lblNumeroCommande.Text = "Numéro de commande";
            // 
            // txtboxNumeroCommande
            // 
            this.txtboxNumeroCommande.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtboxNumeroCommande.Location = new System.Drawing.Point(238, 230);
            this.txtboxNumeroCommande.Name = "txtboxNumeroCommande";
            this.txtboxNumeroCommande.Size = new System.Drawing.Size(321, 20);
            this.txtboxNumeroCommande.TabIndex = 0;
            this.txtboxNumeroCommande.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtboxNumeroCommande_KeyDown);
            // 
            // grdProduits
            // 
            this.grdProduits.AllowUserToAddRows = false;
            this.grdProduits.AllowUserToDeleteRows = false;
            this.grdProduits.AllowUserToResizeColumns = false;
            this.grdProduits.AllowUserToResizeRows = false;
            this.grdProduits.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grdProduits.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.grdProduits.BackgroundColor = System.Drawing.Color.White;
            this.grdProduits.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.grdProduits.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdProduits.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Quantite,
            this.Image,
            this.Nom,
            this.Prix,
            this.Famille,
            this.Rayon});
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Gadugi", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grdProduits.DefaultCellStyle = dataGridViewCellStyle1;
            this.grdProduits.GridColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.grdProduits.Location = new System.Drawing.Point(6, 110);
            this.grdProduits.Name = "grdProduits";
            this.grdProduits.ReadOnly = true;
            this.grdProduits.RowHeadersVisible = false;
            this.grdProduits.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.grdProduits.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.grdProduits.Size = new System.Drawing.Size(621, 349);
            this.grdProduits.StandardTab = true;
            this.grdProduits.TabIndex = 4;
            // 
            // Quantite
            // 
            this.Quantite.FillWeight = 20F;
            this.Quantite.HeaderText = "Quantité";
            this.Quantite.Name = "Quantite";
            this.Quantite.ReadOnly = true;
            this.Quantite.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Quantite.Width = 70;
            // 
            // Image
            // 
            this.Image.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Image.HeaderText = "Image";
            this.Image.Name = "Image";
            this.Image.ReadOnly = true;
            this.Image.Width = 110;
            // 
            // Nom
            // 
            this.Nom.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Nom.HeaderText = "Nom";
            this.Nom.Name = "Nom";
            this.Nom.ReadOnly = true;
            this.Nom.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // Prix
            // 
            this.Prix.HeaderText = "Prix";
            this.Prix.Name = "Prix";
            this.Prix.ReadOnly = true;
            this.Prix.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Prix.Width = 50;
            // 
            // Famille
            // 
            this.Famille.HeaderText = "Famille";
            this.Famille.Name = "Famille";
            this.Famille.ReadOnly = true;
            this.Famille.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Famille.Width = 75;
            // 
            // Rayon
            // 
            this.Rayon.HeaderText = "Rayon";
            this.Rayon.Name = "Rayon";
            this.Rayon.ReadOnly = true;
            this.Rayon.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Rayon.Width = 75;
            // 
            // grpClient
            // 
            this.grpClient.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.grpClient.BackColor = System.Drawing.SystemColors.Control;
            this.grpClient.Controls.Add(this.lblAdresse2);
            this.grpClient.Controls.Add(this.lblAdresse);
            this.grpClient.Controls.Add(this.label10);
            this.grpClient.Controls.Add(this.label11);
            this.grpClient.Controls.Add(this.lblCommandes);
            this.grpClient.Controls.Add(this.lblMagasin);
            this.grpClient.Controls.Add(this.label7);
            this.grpClient.Controls.Add(this.label8);
            this.grpClient.Controls.Add(this.linkClient);
            this.grpClient.Controls.Add(this.lblCodePostal);
            this.grpClient.Controls.Add(this.lblTelephone);
            this.grpClient.Controls.Add(this.lblVille);
            this.grpClient.Controls.Add(this.lblNom);
            this.grpClient.Controls.Add(this.label4);
            this.grpClient.Controls.Add(this.label3);
            this.grpClient.Controls.Add(this.label2);
            this.grpClient.Controls.Add(this.label5);
            this.grpClient.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpClient.Location = new System.Drawing.Point(12, 12);
            this.grpClient.Name = "grpClient";
            this.grpClient.Size = new System.Drawing.Size(147, 465);
            this.grpClient.TabIndex = 5;
            this.grpClient.TabStop = false;
            this.grpClient.Text = "Client";
            // 
            // lblAdresse2
            // 
            this.lblAdresse2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblAdresse2.AutoSize = true;
            this.lblAdresse2.Font = new System.Drawing.Font("Microsoft YaHei", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdresse2.Location = new System.Drawing.Point(13, 360);
            this.lblAdresse2.Name = "lblAdresse2";
            this.lblAdresse2.Size = new System.Drawing.Size(52, 16);
            this.lblAdresse2.TabIndex = 16;
            this.lblAdresse2.Text = "lblAdrs2";
            // 
            // lblAdresse
            // 
            this.lblAdresse.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblAdresse.AutoSize = true;
            this.lblAdresse.Font = new System.Drawing.Font("Microsoft YaHei", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdresse.Location = new System.Drawing.Point(12, 153);
            this.lblAdresse.Name = "lblAdresse";
            this.lblAdresse.Size = new System.Drawing.Size(45, 16);
            this.lblAdresse.TabIndex = 15;
            this.lblAdresse.Text = "lblAdrs";
            // 
            // label10
            // 
            this.label10.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(12, 344);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(108, 16);
            this.label10.TabIndex = 14;
            this.label10.Text = "Adresse secondaire";
            // 
            // label11
            // 
            this.label11.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(13, 137);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(48, 16);
            this.label11.TabIndex = 13;
            this.label11.Text = "Adresse";
            // 
            // lblCommandes
            // 
            this.lblCommandes.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblCommandes.AutoSize = true;
            this.lblCommandes.Font = new System.Drawing.Font("Microsoft YaHei", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCommandes.Location = new System.Drawing.Point(12, 318);
            this.lblCommandes.Name = "lblCommandes";
            this.lblCommandes.Size = new System.Drawing.Size(87, 16);
            this.lblCommandes.TabIndex = 12;
            this.lblCommandes.Text = "lblCommandes";
            // 
            // lblMagasin
            // 
            this.lblMagasin.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblMagasin.AutoSize = true;
            this.lblMagasin.Font = new System.Drawing.Font("Microsoft YaHei", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMagasin.Location = new System.Drawing.Point(12, 276);
            this.lblMagasin.Name = "lblMagasin";
            this.lblMagasin.Size = new System.Drawing.Size(65, 16);
            this.lblMagasin.TabIndex = 11;
            this.lblMagasin.Text = "lblMagasin";
            // 
            // label7
            // 
            this.label7.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(12, 302);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(115, 16);
            this.label7.TabIndex = 10;
            this.label7.Text = "Commandes passées";
            // 
            // label8
            // 
            this.label8.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(12, 260);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(52, 16);
            this.label8.TabIndex = 9;
            this.label8.Text = "Magasin";
            // 
            // linkClient
            // 
            this.linkClient.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.linkClient.LinkColor = System.Drawing.Color.SteelBlue;
            this.linkClient.Location = new System.Drawing.Point(54, 416);
            this.linkClient.Name = "linkClient";
            this.linkClient.Size = new System.Drawing.Size(87, 19);
            this.linkClient.TabIndex = 6;
            this.linkClient.TabStop = true;
            this.linkClient.Text = "Afficher plus";
            this.linkClient.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkClient_LinkClicked);
            // 
            // lblCodePostal
            // 
            this.lblCodePostal.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblCodePostal.AutoSize = true;
            this.lblCodePostal.Font = new System.Drawing.Font("Microsoft YaHei", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCodePostal.Location = new System.Drawing.Point(13, 234);
            this.lblCodePostal.Name = "lblCodePostal";
            this.lblCodePostal.Size = new System.Drawing.Size(34, 16);
            this.lblCodePostal.TabIndex = 7;
            this.lblCodePostal.Text = "lblCP";
            // 
            // lblTelephone
            // 
            this.lblTelephone.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblTelephone.AutoSize = true;
            this.lblTelephone.Font = new System.Drawing.Font("Microsoft YaHei", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTelephone.Location = new System.Drawing.Point(13, 111);
            this.lblTelephone.Name = "lblTelephone";
            this.lblTelephone.Size = new System.Drawing.Size(36, 16);
            this.lblTelephone.TabIndex = 6;
            this.lblTelephone.Text = "lblTel";
            // 
            // lblVille
            // 
            this.lblVille.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblVille.AutoSize = true;
            this.lblVille.Font = new System.Drawing.Font("Microsoft YaHei", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVille.Location = new System.Drawing.Point(12, 196);
            this.lblVille.Name = "lblVille";
            this.lblVille.Size = new System.Drawing.Size(34, 16);
            this.lblVille.TabIndex = 5;
            this.lblVille.Text = "lblVil";
            // 
            // lblNom
            // 
            this.lblNom.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblNom.AutoSize = true;
            this.lblNom.Font = new System.Drawing.Font("Microsoft YaHei", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNom.Location = new System.Drawing.Point(13, 73);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(47, 16);
            this.lblNom.TabIndex = 4;
            this.lblNom.Text = "lblNom";
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(13, 95);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Téléphone";
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(13, 218);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Code postal";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 180);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(29, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Ville";
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(13, 57);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(33, 16);
            this.label5.TabIndex = 0;
            this.label5.Text = "Nom";
            // 
            // grpboxCommande
            // 
            this.grpboxCommande.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpboxCommande.BackColor = System.Drawing.SystemColors.Control;
            this.grpboxCommande.Controls.Add(this.btnChangerCommande);
            this.grpboxCommande.Controls.Add(this.lblNbArticles);
            this.grpboxCommande.Controls.Add(this.label9);
            this.grpboxCommande.Controls.Add(this.checkboxLivree);
            this.grpboxCommande.Controls.Add(this.checkboxPrepare);
            this.grpboxCommande.Controls.Add(this.lblPrix);
            this.grpboxCommande.Controls.Add(this.grdProduits);
            this.grpboxCommande.Controls.Add(this.label12);
            this.grpboxCommande.Controls.Add(this.lblDateRetrait);
            this.grpboxCommande.Controls.Add(this.label16);
            this.grpboxCommande.Controls.Add(this.label17);
            this.grpboxCommande.Controls.Add(this.lblDateCommande);
            this.grpboxCommande.Controls.Add(this.lblNumero);
            this.grpboxCommande.Controls.Add(this.label22);
            this.grpboxCommande.Controls.Add(this.label25);
            this.grpboxCommande.Font = new System.Drawing.Font("Gadugi", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpboxCommande.Location = new System.Drawing.Point(171, 12);
            this.grpboxCommande.Name = "grpboxCommande";
            this.grpboxCommande.Size = new System.Drawing.Size(633, 465);
            this.grpboxCommande.TabIndex = 0;
            this.grpboxCommande.TabStop = false;
            this.grpboxCommande.Text = "Commande";
            // 
            // btnChangerCommande
            // 
            this.btnChangerCommande.BackColor = System.Drawing.Color.SteelBlue;
            this.btnChangerCommande.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChangerCommande.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChangerCommande.ForeColor = System.Drawing.Color.White;
            this.btnChangerCommande.Location = new System.Drawing.Point(93, 40);
            this.btnChangerCommande.Name = "btnChangerCommande";
            this.btnChangerCommande.Size = new System.Drawing.Size(70, 24);
            this.btnChangerCommande.TabIndex = 1;
            this.btnChangerCommande.Text = "Changer";
            this.btnChangerCommande.UseVisualStyleBackColor = false;
            this.btnChangerCommande.Click += new System.EventHandler(this.btnChangerCommande_Click);
            // 
            // lblNbArticles
            // 
            this.lblNbArticles.AutoSize = true;
            this.lblNbArticles.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNbArticles.Location = new System.Drawing.Point(460, 45);
            this.lblNbArticles.Name = "lblNbArticles";
            this.lblNbArticles.Size = new System.Drawing.Size(74, 14);
            this.lblNbArticles.TabIndex = 19;
            this.lblNbArticles.Text = "lblNbArticles";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(460, 29);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(97, 14);
            this.label9.TabIndex = 18;
            this.label9.Text = "Nombre d\'articles";
            // 
            // checkboxLivree
            // 
            this.checkboxLivree.AutoSize = true;
            this.checkboxLivree.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkboxLivree.Location = new System.Drawing.Point(105, 86);
            this.checkboxLivree.Name = "checkboxLivree";
            this.checkboxLivree.Size = new System.Drawing.Size(57, 18);
            this.checkboxLivree.TabIndex = 3;
            this.checkboxLivree.Text = "Livrée";
            this.checkboxLivree.UseVisualStyleBackColor = true;
            this.checkboxLivree.CheckedChanged += new System.EventHandler(this.checkboxLivree_CheckedChanged);
            // 
            // checkboxPrepare
            // 
            this.checkboxPrepare.AutoSize = true;
            this.checkboxPrepare.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkboxPrepare.Location = new System.Drawing.Point(25, 86);
            this.checkboxPrepare.Name = "checkboxPrepare";
            this.checkboxPrepare.Size = new System.Drawing.Size(72, 18);
            this.checkboxPrepare.TabIndex = 2;
            this.checkboxPrepare.Text = "Préparée";
            this.checkboxPrepare.UseVisualStyleBackColor = true;
            this.checkboxPrepare.CheckedChanged += new System.EventHandler(this.checkboxPrepare_CheckedChanged);
            // 
            // lblPrix
            // 
            this.lblPrix.AutoSize = true;
            this.lblPrix.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrix.Location = new System.Drawing.Point(263, 45);
            this.lblPrix.Name = "lblPrix";
            this.lblPrix.Size = new System.Drawing.Size(40, 14);
            this.lblPrix.TabIndex = 15;
            this.lblPrix.Text = "lblPrix";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(263, 29);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(52, 14);
            this.label12.TabIndex = 14;
            this.label12.Text = "Prix total";
            // 
            // lblDateRetrait
            // 
            this.lblDateRetrait.AutoSize = true;
            this.lblDateRetrait.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateRetrait.Location = new System.Drawing.Point(460, 83);
            this.lblDateRetrait.Name = "lblDateRetrait";
            this.lblDateRetrait.Size = new System.Drawing.Size(78, 14);
            this.lblDateRetrait.TabIndex = 11;
            this.lblDateRetrait.Text = "lblDateRetrait";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(23, 67);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(121, 14);
            this.label16.TabIndex = 10;
            this.label16.Text = "Étapes de préparation";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(460, 67);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(81, 14);
            this.label17.TabIndex = 9;
            this.label17.Text = "Date de retrait";
            // 
            // lblDateCommande
            // 
            this.lblDateCommande.AutoSize = true;
            this.lblDateCommande.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateCommande.Location = new System.Drawing.Point(263, 83);
            this.lblDateCommande.Name = "lblDateCommande";
            this.lblDateCommande.Size = new System.Drawing.Size(104, 14);
            this.lblDateCommande.TabIndex = 6;
            this.lblDateCommande.Text = "lblDateCommande";
            // 
            // lblNumero
            // 
            this.lblNumero.AutoSize = true;
            this.lblNumero.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumero.Location = new System.Drawing.Point(22, 45);
            this.lblNumero.Name = "lblNumero";
            this.lblNumero.Size = new System.Drawing.Size(63, 14);
            this.lblNumero.TabIndex = 4;
            this.lblNumero.Text = "lblNumero";
            this.lblNumero.Click += new System.EventHandler(this.lblNumero_Click);
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.Location = new System.Drawing.Point(263, 67);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(118, 14);
            this.label22.TabIndex = 3;
            this.label22.Text = "Date de la commande";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label25.Location = new System.Drawing.Point(23, 29);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(48, 14);
            this.label25.TabIndex = 0;
            this.label25.Text = "Numéro";
            // 
            // Form5
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(816, 489);
            this.Controls.Add(this.grpboxCommande);
            this.Controls.Add(this.grpClient);
            this.Controls.Add(this.grpboxNumeroCommande);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(816, 489);
            this.Name = "Form5";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Visualiser une commande par numéro";
            this.Load += new System.EventHandler(this.Form5_Load);
            this.grpboxNumeroCommande.ResumeLayout(false);
            this.grpboxNumeroCommande.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdProduits)).EndInit();
            this.grpClient.ResumeLayout(false);
            this.grpClient.PerformLayout();
            this.grpboxCommande.ResumeLayout(false);
            this.grpboxCommande.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox grpboxNumeroCommande;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblNumeroCommande;
        private System.Windows.Forms.TextBox txtboxNumeroCommande;
        private System.Windows.Forms.DataGridView grdProduits;
        private System.Windows.Forms.GroupBox grpClient;
        private System.Windows.Forms.Label lblCommandes;
        private System.Windows.Forms.Label lblMagasin;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.LinkLabel linkClient;
        private System.Windows.Forms.Label lblCodePostal;
        private System.Windows.Forms.Label lblTelephone;
        private System.Windows.Forms.Label lblVille;
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblAdresse2;
        private System.Windows.Forms.Label lblAdresse;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.GroupBox grpboxCommande;
        private System.Windows.Forms.Label lblDateRetrait;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label lblDateCommande;
        private System.Windows.Forms.Label lblNumero;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label lblPrix;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.CheckBox checkboxLivree;
        private System.Windows.Forms.CheckBox checkboxPrepare;
        private System.Windows.Forms.Label lblNbArticles;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnChangerCommande;
        private System.Windows.Forms.DataGridViewTextBoxColumn Quantite;
        private System.Windows.Forms.DataGridViewImageColumn Image;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nom;
        private System.Windows.Forms.DataGridViewTextBoxColumn Prix;
        private System.Windows.Forms.DataGridViewTextBoxColumn Famille;
        private System.Windows.Forms.DataGridViewTextBoxColumn Rayon;
        private System.Windows.Forms.Button btnNumeroCommande;
    }
}