namespace DriveU
{
    partial class Form3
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3));
            this.grpboxRecherche = new System.Windows.Forms.GroupBox();
            this.btnReinitialiserRecherche = new System.Windows.Forms.Button();
            this.btnRechercher = new System.Windows.Forms.Button();
            this.NumeroProduitRecherche = new System.Windows.Forms.NumericUpDown();
            this.cboRayonProduitRecherche = new System.Windows.Forms.ComboBox();
            this.cboFamilleProduitRecherche = new System.Windows.Forms.ComboBox();
            this.lblQuantiteProduits = new System.Windows.Forms.Label();
            this.barreChargement = new System.Windows.Forms.ProgressBar();
            this.label1 = new System.Windows.Forms.Label();
            this.grdRecherche = new System.Windows.Forms.DataGridView();
            this.id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Image = new System.Windows.Forms.DataGridViewImageColumn();
            this.Nom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Prix = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Famille = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Rayon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtboxNomProduitRecherche = new System.Windows.Forms.TextBox();
            this.grpboxAjouter = new System.Windows.Forms.GroupBox();
            this.linklabelNouveauProduit = new System.Windows.Forms.LinkLabel();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.lblTitreRayon = new System.Windows.Forms.Label();
            this.lblRayon = new System.Windows.Forms.Label();
            this.cboFamilleAjouter = new System.Windows.Forms.ComboBox();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.numPrixAjout = new System.Windows.Forms.NumericUpDown();
            this.txtboxAjout = new System.Windows.Forms.TextBox();
            this.grpboxRecherche.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NumeroProduitRecherche)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdRecherche)).BeginInit();
            this.grpboxAjouter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPrixAjout)).BeginInit();
            this.SuspendLayout();
            // 
            // grpboxRecherche
            // 
            this.grpboxRecherche.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpboxRecherche.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.grpboxRecherche.BackColor = System.Drawing.SystemColors.Control;
            this.grpboxRecherche.Controls.Add(this.btnReinitialiserRecherche);
            this.grpboxRecherche.Controls.Add(this.btnRechercher);
            this.grpboxRecherche.Controls.Add(this.NumeroProduitRecherche);
            this.grpboxRecherche.Controls.Add(this.cboRayonProduitRecherche);
            this.grpboxRecherche.Controls.Add(this.cboFamilleProduitRecherche);
            this.grpboxRecherche.Controls.Add(this.lblQuantiteProduits);
            this.grpboxRecherche.Controls.Add(this.barreChargement);
            this.grpboxRecherche.Controls.Add(this.label1);
            this.grpboxRecherche.Controls.Add(this.grdRecherche);
            this.grpboxRecherche.Controls.Add(this.txtboxNomProduitRecherche);
            this.grpboxRecherche.Location = new System.Drawing.Point(18, 22);
            this.grpboxRecherche.MinimumSize = new System.Drawing.Size(200, 250);
            this.grpboxRecherche.Name = "grpboxRecherche";
            this.grpboxRecherche.Size = new System.Drawing.Size(504, 438);
            this.grpboxRecherche.TabIndex = 0;
            this.grpboxRecherche.TabStop = false;
            this.grpboxRecherche.Text = "Rechercher";
            // 
            // btnReinitialiserRecherche
            // 
            this.btnReinitialiserRecherche.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReinitialiserRecherche.Font = new System.Drawing.Font("Microsoft YaHei", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnReinitialiserRecherche.Location = new System.Drawing.Point(307, 10);
            this.btnReinitialiserRecherche.Name = "btnReinitialiserRecherche";
            this.btnReinitialiserRecherche.Size = new System.Drawing.Size(38, 23);
            this.btnReinitialiserRecherche.TabIndex = 4;
            this.btnReinitialiserRecherche.Text = "↩";
            this.btnReinitialiserRecherche.UseVisualStyleBackColor = true;
            this.btnReinitialiserRecherche.Click += new System.EventHandler(this.btnReinitialiserRecherche_Click);
            // 
            // btnRechercher
            // 
            this.btnRechercher.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRechercher.BackColor = System.Drawing.Color.SteelBlue;
            this.btnRechercher.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRechercher.Font = new System.Drawing.Font("Microsoft YaHei", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnRechercher.ForeColor = System.Drawing.Color.White;
            this.btnRechercher.Location = new System.Drawing.Point(351, 10);
            this.btnRechercher.Name = "btnRechercher";
            this.btnRechercher.Size = new System.Drawing.Size(147, 23);
            this.btnRechercher.TabIndex = 4;
            this.btnRechercher.Text = "Rechercher";
            this.btnRechercher.UseVisualStyleBackColor = false;
            this.btnRechercher.Click += new System.EventHandler(this.btnRechercher_Click);
            // 
            // NumeroProduitRecherche
            // 
            this.NumeroProduitRecherche.Location = new System.Drawing.Point(6, 40);
            this.NumeroProduitRecherche.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.NumeroProduitRecherche.Name = "NumeroProduitRecherche";
            this.NumeroProduitRecherche.Size = new System.Drawing.Size(44, 20);
            this.NumeroProduitRecherche.TabIndex = 0;
            this.NumeroProduitRecherche.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // cboRayonProduitRecherche
            // 
            this.cboRayonProduitRecherche.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cboRayonProduitRecherche.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.cboRayonProduitRecherche.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cboRayonProduitRecherche.DropDownWidth = 200;
            this.cboRayonProduitRecherche.FormattingEnabled = true;
            this.cboRayonProduitRecherche.Items.AddRange(new object[] {
            ""});
            this.cboRayonProduitRecherche.Location = new System.Drawing.Point(424, 39);
            this.cboRayonProduitRecherche.MaxDropDownItems = 50;
            this.cboRayonProduitRecherche.Name = "cboRayonProduitRecherche";
            this.cboRayonProduitRecherche.Size = new System.Drawing.Size(74, 21);
            this.cboRayonProduitRecherche.TabIndex = 3;
            this.cboRayonProduitRecherche.SelectedIndexChanged += new System.EventHandler(this.cboRayonProduitRecherche_SelectedIndexChanged);
            // 
            // cboFamilleProduitRecherche
            // 
            this.cboFamilleProduitRecherche.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cboFamilleProduitRecherche.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.cboFamilleProduitRecherche.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cboFamilleProduitRecherche.DropDownWidth = 200;
            this.cboFamilleProduitRecherche.FormattingEnabled = true;
            this.cboFamilleProduitRecherche.Items.AddRange(new object[] {
            ""});
            this.cboFamilleProduitRecherche.Location = new System.Drawing.Point(351, 39);
            this.cboFamilleProduitRecherche.MaxDropDownItems = 50;
            this.cboFamilleProduitRecherche.Name = "cboFamilleProduitRecherche";
            this.cboFamilleProduitRecherche.Size = new System.Drawing.Size(67, 21);
            this.cboFamilleProduitRecherche.TabIndex = 2;
            this.cboFamilleProduitRecherche.SelectedIndexChanged += new System.EventHandler(this.cboFamilleProduitRecherche_SelectedIndexChanged);
            // 
            // lblQuantiteProduits
            // 
            this.lblQuantiteProduits.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblQuantiteProduits.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblQuantiteProduits.Location = new System.Drawing.Point(3, 411);
            this.lblQuantiteProduits.Name = "lblQuantiteProduits";
            this.lblQuantiteProduits.Size = new System.Drawing.Size(501, 22);
            this.lblQuantiteProduits.TabIndex = 8;
            this.lblQuantiteProduits.Text = "lblQuantiteProduits";
            // 
            // barreChargement
            // 
            this.barreChargement.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.barreChargement.Location = new System.Drawing.Point(6, 410);
            this.barreChargement.Name = "barreChargement";
            this.barreChargement.Size = new System.Drawing.Size(492, 23);
            this.barreChargement.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(187, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Filtrez par nom, N°, catégorie ou rayon";
            // 
            // grdRecherche
            // 
            this.grdRecherche.AllowUserToAddRows = false;
            this.grdRecherche.AllowUserToDeleteRows = false;
            this.grdRecherche.AllowUserToResizeColumns = false;
            this.grdRecherche.AllowUserToResizeRows = false;
            this.grdRecherche.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grdRecherche.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.grdRecherche.BackgroundColor = System.Drawing.Color.White;
            this.grdRecherche.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft JhengHei", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grdRecherche.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.grdRecherche.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdRecherche.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.id,
            this.Image,
            this.Nom,
            this.Prix,
            this.Famille,
            this.Rayon});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grdRecherche.DefaultCellStyle = dataGridViewCellStyle2;
            this.grdRecherche.GridColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.grdRecherche.Location = new System.Drawing.Point(6, 66);
            this.grdRecherche.Name = "grdRecherche";
            this.grdRecherche.ReadOnly = true;
            this.grdRecherche.RowHeadersVisible = false;
            this.grdRecherche.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.grdRecherche.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.grdRecherche.Size = new System.Drawing.Size(492, 342);
            this.grdRecherche.TabIndex = 5;
            // 
            // id
            // 
            this.id.HeaderText = "N°";
            this.id.Name = "id";
            this.id.ReadOnly = true;
            this.id.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.id.Width = 45;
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
            // txtboxNomProduitRecherche
            // 
            this.txtboxNomProduitRecherche.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtboxNomProduitRecherche.Location = new System.Drawing.Point(56, 40);
            this.txtboxNomProduitRecherche.Name = "txtboxNomProduitRecherche";
            this.txtboxNomProduitRecherche.Size = new System.Drawing.Size(289, 20);
            this.txtboxNomProduitRecherche.TabIndex = 1;
            this.txtboxNomProduitRecherche.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtboxNomProduitRecherche_KeyDown);
            // 
            // grpboxAjouter
            // 
            this.grpboxAjouter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpboxAjouter.BackColor = System.Drawing.SystemColors.Control;
            this.grpboxAjouter.Controls.Add(this.linklabelNouveauProduit);
            this.grpboxAjouter.Controls.Add(this.label4);
            this.grpboxAjouter.Controls.Add(this.label3);
            this.grpboxAjouter.Controls.Add(this.label25);
            this.grpboxAjouter.Controls.Add(this.lblTitreRayon);
            this.grpboxAjouter.Controls.Add(this.lblRayon);
            this.grpboxAjouter.Controls.Add(this.cboFamilleAjouter);
            this.grpboxAjouter.Controls.Add(this.btnAjouter);
            this.grpboxAjouter.Controls.Add(this.label2);
            this.grpboxAjouter.Controls.Add(this.numPrixAjout);
            this.grpboxAjouter.Controls.Add(this.txtboxAjout);
            this.grpboxAjouter.Location = new System.Drawing.Point(528, 22);
            this.grpboxAjouter.Name = "grpboxAjouter";
            this.grpboxAjouter.Size = new System.Drawing.Size(276, 438);
            this.grpboxAjouter.TabIndex = 6;
            this.grpboxAjouter.TabStop = false;
            this.grpboxAjouter.Text = "Ajouter";
            // 
            // linklabelNouveauProduit
            // 
            this.linklabelNouveauProduit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.linklabelNouveauProduit.AutoSize = true;
            this.linklabelNouveauProduit.LinkColor = System.Drawing.Color.SteelBlue;
            this.linklabelNouveauProduit.Location = new System.Drawing.Point(3, 395);
            this.linklabelNouveauProduit.Name = "linklabelNouveauProduit";
            this.linklabelNouveauProduit.Size = new System.Drawing.Size(217, 13);
            this.linklabelNouveauProduit.TabIndex = 11;
            this.linklabelNouveauProduit.TabStop = true;
            this.linklabelNouveauProduit.Text = "Voir le produit créé dans la base de données";
            this.linklabelNouveauProduit.Visible = false;
            this.linklabelNouveauProduit.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linklabelNouveauProduit_LinkClicked);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(6, 150);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(43, 14);
            this.label4.TabIndex = 22;
            this.label4.Text = "Famille";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(6, 98);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(25, 14);
            this.label3.TabIndex = 21;
            this.label3.Text = "Prix";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label25.Location = new System.Drawing.Point(6, 49);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(31, 14);
            this.label25.TabIndex = 20;
            this.label25.Text = "Nom";
            // 
            // lblTitreRayon
            // 
            this.lblTitreRayon.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitreRayon.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblTitreRayon.Location = new System.Drawing.Point(3, 200);
            this.lblTitreRayon.Name = "lblTitreRayon";
            this.lblTitreRayon.Size = new System.Drawing.Size(106, 13);
            this.lblTitreRayon.TabIndex = 8;
            this.lblTitreRayon.Text = "Rayon";
            // 
            // lblRayon
            // 
            this.lblRayon.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblRayon.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblRayon.Location = new System.Drawing.Point(3, 213);
            this.lblRayon.Name = "lblRayon";
            this.lblRayon.Size = new System.Drawing.Size(245, 21);
            this.lblRayon.TabIndex = 7;
            this.lblRayon.Text = "lblRayon";
            // 
            // cboFamilleAjouter
            // 
            this.cboFamilleAjouter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cboFamilleAjouter.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.cboFamilleAjouter.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cboFamilleAjouter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboFamilleAjouter.FormattingEnabled = true;
            this.cboFamilleAjouter.Location = new System.Drawing.Point(6, 167);
            this.cboFamilleAjouter.MaxDropDownItems = 15;
            this.cboFamilleAjouter.Name = "cboFamilleAjouter";
            this.cboFamilleAjouter.Size = new System.Drawing.Size(261, 21);
            this.cboFamilleAjouter.TabIndex = 9;
            this.cboFamilleAjouter.SelectedIndexChanged += new System.EventHandler(this.cboFamilleAjouter_SelectedIndexChanged);
            this.cboFamilleAjouter.TextChanged += new System.EventHandler(this.cboFamilleAjouter_TextChanged);
            // 
            // btnAjouter
            // 
            this.btnAjouter.BackColor = System.Drawing.Color.SteelBlue;
            this.btnAjouter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnAjouter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAjouter.Font = new System.Drawing.Font("Microsoft YaHei", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnAjouter.ForeColor = System.Drawing.Color.White;
            this.btnAjouter.Location = new System.Drawing.Point(3, 412);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(270, 23);
            this.btnAjouter.TabIndex = 10;
            this.btnAjouter.Text = "Ajouter le produit";
            this.btnAjouter.UseVisualStyleBackColor = false;
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 24);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(196, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Insérez un nom, un prix et une catégorie";
            // 
            // numPrixAjout
            // 
            this.numPrixAjout.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.numPrixAjout.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.numPrixAjout.DecimalPlaces = 2;
            this.numPrixAjout.ImeMode = System.Windows.Forms.ImeMode.On;
            this.numPrixAjout.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.numPrixAjout.Location = new System.Drawing.Point(6, 115);
            this.numPrixAjout.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numPrixAjout.Name = "numPrixAjout";
            this.numPrixAjout.Size = new System.Drawing.Size(261, 16);
            this.numPrixAjout.TabIndex = 8;
            this.numPrixAjout.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.numPrixAjout.ThousandsSeparator = true;
            // 
            // txtboxAjout
            // 
            this.txtboxAjout.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtboxAjout.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtboxAjout.Location = new System.Drawing.Point(6, 66);
            this.txtboxAjout.Name = "txtboxAjout";
            this.txtboxAjout.Size = new System.Drawing.Size(261, 13);
            this.txtboxAjout.TabIndex = 7;
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(816, 489);
            this.Controls.Add(this.grpboxAjouter);
            this.Controls.Add(this.grpboxRecherche);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(816, 489);
            this.Name = "Form3";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Visualiser et ajouter un produit";
            this.Load += new System.EventHandler(this.Form3_Load);
            this.grpboxRecherche.ResumeLayout(false);
            this.grpboxRecherche.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NumeroProduitRecherche)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grdRecherche)).EndInit();
            this.grpboxAjouter.ResumeLayout(false);
            this.grpboxAjouter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPrixAjout)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox grpboxRecherche;
        private System.Windows.Forms.GroupBox grpboxAjouter;
        private System.Windows.Forms.TextBox txtboxNomProduitRecherche;
        private System.Windows.Forms.NumericUpDown numPrixAjout;
        private System.Windows.Forms.TextBox txtboxAjout;
        private System.Windows.Forms.DataGridView grdRecherche;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.ComboBox cboFamilleAjouter;
        private System.Windows.Forms.Label lblRayon;
        private System.Windows.Forms.Label lblTitreRayon;
        private System.Windows.Forms.Label lblQuantiteProduits;
        private System.Windows.Forms.ProgressBar barreChargement;
        private System.Windows.Forms.DataGridViewTextBoxColumn id;
        private System.Windows.Forms.DataGridViewImageColumn Image;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nom;
        private System.Windows.Forms.DataGridViewTextBoxColumn Prix;
        private System.Windows.Forms.DataGridViewTextBoxColumn Famille;
        private System.Windows.Forms.DataGridViewTextBoxColumn Rayon;
        private System.Windows.Forms.ComboBox cboRayonProduitRecherche;
        private System.Windows.Forms.ComboBox cboFamilleProduitRecherche;
        private System.Windows.Forms.NumericUpDown NumeroProduitRecherche;
        private System.Windows.Forms.Button btnRechercher;
        private System.Windows.Forms.Button btnReinitialiserRecherche;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.LinkLabel linklabelNouveauProduit;
    }
}