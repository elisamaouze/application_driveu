namespace DriveU
{
    partial class Form6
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form6));
            this.dateSelection = new System.Windows.Forms.DateTimePicker();
            this.grpSelection = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cboCommandesSelection = new System.Windows.Forms.ComboBox();
            this.grpFiltres = new System.Windows.Forms.GroupBox();
            this.checkboxLivreeSelection = new System.Windows.Forms.CheckBox();
            this.checkboxPrepareSelection = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.grpCommande = new System.Windows.Forms.GroupBox();
            this.lblNbArticles = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.checkboxLivreeCommande = new System.Windows.Forms.CheckBox();
            this.checkboxPrepareCommande = new System.Windows.Forms.CheckBox();
            this.lblPrix = new System.Windows.Forms.Label();
            this.grdProduits = new System.Windows.Forms.DataGridView();
            this.Quantite = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Image = new System.Windows.Forms.DataGridViewImageColumn();
            this.Nom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Prix = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Famille = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Rayon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label2 = new System.Windows.Forms.Label();
            this.lblDateRetrait = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.lblDateCommande = new System.Windows.Forms.Label();
            this.lblNumero = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.grpSelection.SuspendLayout();
            this.grpFiltres.SuspendLayout();
            this.grpCommande.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdProduits)).BeginInit();
            this.SuspendLayout();
            // 
            // dateSelection
            // 
            this.dateSelection.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.dateSelection.Location = new System.Drawing.Point(9, 46);
            this.dateSelection.Name = "dateSelection";
            this.dateSelection.Size = new System.Drawing.Size(132, 20);
            this.dateSelection.TabIndex = 1;
            this.dateSelection.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // grpSelection
            // 
            this.grpSelection.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.grpSelection.BackColor = System.Drawing.SystemColors.Control;
            this.grpSelection.Controls.Add(this.label3);
            this.grpSelection.Controls.Add(this.cboCommandesSelection);
            this.grpSelection.Controls.Add(this.grpFiltres);
            this.grpSelection.Controls.Add(this.label1);
            this.grpSelection.Controls.Add(this.label12);
            this.grpSelection.Controls.Add(this.dateSelection);
            this.grpSelection.Location = new System.Drawing.Point(12, 12);
            this.grpSelection.Name = "grpSelection";
            this.grpSelection.Size = new System.Drawing.Size(147, 426);
            this.grpSelection.TabIndex = 0;
            this.grpSelection.TabStop = false;
            this.grpSelection.Text = "Séléction";
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(6, 263);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(120, 14);
            this.label3.TabIndex = 218;
            this.label3.Text = "Commandes trouvée.s";
            // 
            // cboCommandesSelection
            // 
            this.cboCommandesSelection.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.cboCommandesSelection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.Simple;
            this.cboCommandesSelection.FormattingEnabled = true;
            this.cboCommandesSelection.Location = new System.Drawing.Point(9, 280);
            this.cboCommandesSelection.Name = "cboCommandesSelection";
            this.cboCommandesSelection.Size = new System.Drawing.Size(132, 140);
            this.cboCommandesSelection.TabIndex = 5;
            this.cboCommandesSelection.SelectedIndexChanged += new System.EventHandler(this.cboCommandesSelection_SelectedIndexChanged);
            // 
            // grpFiltres
            // 
            this.grpFiltres.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.grpFiltres.Controls.Add(this.checkboxLivreeSelection);
            this.grpFiltres.Controls.Add(this.checkboxPrepareSelection);
            this.grpFiltres.Location = new System.Drawing.Point(9, 72);
            this.grpFiltres.Name = "grpFiltres";
            this.grpFiltres.Size = new System.Drawing.Size(132, 203);
            this.grpFiltres.TabIndex = 2;
            this.grpFiltres.TabStop = false;
            this.grpFiltres.Text = "Filtres";
            // 
            // checkboxLivreeSelection
            // 
            this.checkboxLivreeSelection.AutoSize = true;
            this.checkboxLivreeSelection.Location = new System.Drawing.Point(6, 39);
            this.checkboxLivreeSelection.Name = "checkboxLivreeSelection";
            this.checkboxLivreeSelection.Size = new System.Drawing.Size(55, 17);
            this.checkboxLivreeSelection.TabIndex = 4;
            this.checkboxLivreeSelection.Text = "Livrée";
            this.checkboxLivreeSelection.UseVisualStyleBackColor = true;
            this.checkboxLivreeSelection.CheckedChanged += new System.EventHandler(this.checkboxLivreeSelection_CheckedChanged);
            // 
            // checkboxPrepareSelection
            // 
            this.checkboxPrepareSelection.AutoSize = true;
            this.checkboxPrepareSelection.Location = new System.Drawing.Point(6, 16);
            this.checkboxPrepareSelection.Name = "checkboxPrepareSelection";
            this.checkboxPrepareSelection.Size = new System.Drawing.Size(69, 17);
            this.checkboxPrepareSelection.TabIndex = 3;
            this.checkboxPrepareSelection.Text = "Préparée";
            this.checkboxPrepareSelection.UseVisualStyleBackColor = true;
            this.checkboxPrepareSelection.CheckedChanged += new System.EventHandler(this.checkboxPrepareSelection_CheckedChanged);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(6, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(93, 14);
            this.label1.TabIndex = 215;
            this.label1.Text = "Date de livraison";
            // 
            // label12
            // 
            this.label12.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(44, 187);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(0, 14);
            this.label12.TabIndex = 213;
            // 
            // grpCommande
            // 
            this.grpCommande.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpCommande.BackColor = System.Drawing.SystemColors.Control;
            this.grpCommande.Controls.Add(this.lblNbArticles);
            this.grpCommande.Controls.Add(this.label9);
            this.grpCommande.Controls.Add(this.checkboxLivreeCommande);
            this.grpCommande.Controls.Add(this.checkboxPrepareCommande);
            this.grpCommande.Controls.Add(this.lblPrix);
            this.grpCommande.Controls.Add(this.grdProduits);
            this.grpCommande.Controls.Add(this.label2);
            this.grpCommande.Controls.Add(this.lblDateRetrait);
            this.grpCommande.Controls.Add(this.label16);
            this.grpCommande.Controls.Add(this.label17);
            this.grpCommande.Controls.Add(this.lblDateCommande);
            this.grpCommande.Controls.Add(this.lblNumero);
            this.grpCommande.Controls.Add(this.label22);
            this.grpCommande.Controls.Add(this.label25);
            this.grpCommande.Font = new System.Drawing.Font("Gadugi", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpCommande.Location = new System.Drawing.Point(165, 13);
            this.grpCommande.Name = "grpCommande";
            this.grpCommande.Size = new System.Drawing.Size(623, 425);
            this.grpCommande.TabIndex = 6;
            this.grpCommande.TabStop = false;
            this.grpCommande.Text = "Commande";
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
            // checkboxLivreeCommande
            // 
            this.checkboxLivreeCommande.AutoSize = true;
            this.checkboxLivreeCommande.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkboxLivreeCommande.Location = new System.Drawing.Point(105, 86);
            this.checkboxLivreeCommande.Name = "checkboxLivreeCommande";
            this.checkboxLivreeCommande.Size = new System.Drawing.Size(57, 18);
            this.checkboxLivreeCommande.TabIndex = 8;
            this.checkboxLivreeCommande.Text = "Livrée";
            this.checkboxLivreeCommande.UseVisualStyleBackColor = true;
            this.checkboxLivreeCommande.CheckedChanged += new System.EventHandler(this.checkboxLivreeCommande_CheckedChanged);
            // 
            // checkboxPrepareCommande
            // 
            this.checkboxPrepareCommande.AutoSize = true;
            this.checkboxPrepareCommande.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkboxPrepareCommande.Location = new System.Drawing.Point(25, 86);
            this.checkboxPrepareCommande.Name = "checkboxPrepareCommande";
            this.checkboxPrepareCommande.Size = new System.Drawing.Size(72, 18);
            this.checkboxPrepareCommande.TabIndex = 7;
            this.checkboxPrepareCommande.Text = "Préparée";
            this.checkboxPrepareCommande.UseVisualStyleBackColor = true;
            this.checkboxPrepareCommande.CheckedChanged += new System.EventHandler(this.checkboxPrepareCommande_CheckedChanged);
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
            this.grdProduits.Size = new System.Drawing.Size(611, 309);
            this.grdProduits.StandardTab = true;
            this.grdProduits.TabIndex = 9;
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
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(263, 29);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 14);
            this.label2.TabIndex = 14;
            this.label2.Text = "Prix total";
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
            // Form6
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.grpCommande);
            this.Controls.Add(this.grpSelection);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form6";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Visualiser une commande par date";
            this.Load += new System.EventHandler(this.Form6_Load);
            this.grpSelection.ResumeLayout(false);
            this.grpSelection.PerformLayout();
            this.grpFiltres.ResumeLayout(false);
            this.grpFiltres.PerformLayout();
            this.grpCommande.ResumeLayout(false);
            this.grpCommande.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdProduits)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DateTimePicker dateSelection;
        private System.Windows.Forms.GroupBox grpSelection;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.GroupBox grpFiltres;
        private System.Windows.Forms.GroupBox grpCommande;
        private System.Windows.Forms.Label lblNbArticles;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.CheckBox checkboxLivreeCommande;
        private System.Windows.Forms.CheckBox checkboxPrepareCommande;
        private System.Windows.Forms.Label lblPrix;
        private System.Windows.Forms.DataGridView grdProduits;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblDateRetrait;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label lblDateCommande;
        private System.Windows.Forms.Label lblNumero;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.ComboBox cboCommandesSelection;
        private System.Windows.Forms.CheckBox checkboxPrepareSelection;
        private System.Windows.Forms.CheckBox checkboxLivreeSelection;
        private System.Windows.Forms.DataGridViewTextBoxColumn Quantite;
        private System.Windows.Forms.DataGridViewImageColumn Image;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nom;
        private System.Windows.Forms.DataGridViewTextBoxColumn Prix;
        private System.Windows.Forms.DataGridViewTextBoxColumn Famille;
        private System.Windows.Forms.DataGridViewTextBoxColumn Rayon;
        private System.Windows.Forms.Label label3;
    }
}