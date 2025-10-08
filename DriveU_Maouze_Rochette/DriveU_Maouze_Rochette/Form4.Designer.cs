namespace DriveU
{
    partial class Form4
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form4));
            this.grdClients = new System.Windows.Forms.DataGridView();
            this.grpClient = new System.Windows.Forms.GroupBox();
            this.txtboxMotDePasse = new System.Windows.Forms.TextBox();
            this.lblMotDePasse = new System.Windows.Forms.Label();
            this.btnModifier = new System.Windows.Forms.Button();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.btnVider = new System.Windows.Forms.Button();
            this.btnEnregistrer = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.cboMagasin = new System.Windows.Forms.ComboBox();
            this.txtboxAdresse2 = new System.Windows.Forms.TextBox();
            this.txtboxCodePostal = new System.Windows.Forms.TextBox();
            this.txtboxMail = new System.Windows.Forms.TextBox();
            this.txtboxPrenom = new System.Windows.Forms.TextBox();
            this.txtboxAdresse = new System.Windows.Forms.TextBox();
            this.txtboxVille = new System.Windows.Forms.TextBox();
            this.txtboxTelephone = new System.Windows.Forms.TextBox();
            this.txtboxNom = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.Numero = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Nom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Prenom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Adresse = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Adresse2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CP = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Ville = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Telephone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Mail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NomMagasin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.grdClients)).BeginInit();
            this.grpClient.SuspendLayout();
            this.SuspendLayout();
            // 
            // grdClients
            // 
            this.grdClients.AllowUserToAddRows = false;
            this.grdClients.AllowUserToDeleteRows = false;
            this.grdClients.AllowUserToResizeColumns = false;
            this.grdClients.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.WhiteSmoke;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Gadugi", 7F);
            this.grdClients.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.grdClients.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)));
            this.grdClients.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.grdClients.BackgroundColor = System.Drawing.SystemColors.Control;
            this.grdClients.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.ControlDark;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Gadugi", 7F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grdClients.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.grdClients.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdClients.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Numero,
            this.Nom,
            this.Prenom,
            this.Adresse,
            this.Adresse2,
            this.CP,
            this.Ville,
            this.Telephone,
            this.Mail,
            this.NomMagasin});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Gadugi", 7F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grdClients.DefaultCellStyle = dataGridViewCellStyle3;
            this.grdClients.GridColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.grdClients.Location = new System.Drawing.Point(55, 20);
            this.grdClients.MultiSelect = false;
            this.grdClients.Name = "grdClients";
            this.grdClients.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Gadugi", 7F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grdClients.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.grdClients.RowHeadersVisible = false;
            this.grdClients.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.grdClients.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.grdClients.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grdClients.ShowCellErrors = false;
            this.grdClients.ShowCellToolTips = false;
            this.grdClients.ShowRowErrors = false;
            this.grdClients.Size = new System.Drawing.Size(724, 265);
            this.grdClients.StandardTab = true;
            this.grdClients.TabIndex = 0;
            this.grdClients.CurrentCellChanged += new System.EventHandler(this.grdClients_CurrentCellChanged);
            // 
            // grpClient
            // 
            this.grpClient.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.grpClient.BackColor = System.Drawing.SystemColors.Control;
            this.grpClient.Controls.Add(this.txtboxMotDePasse);
            this.grpClient.Controls.Add(this.lblMotDePasse);
            this.grpClient.Controls.Add(this.btnModifier);
            this.grpClient.Controls.Add(this.btnAjouter);
            this.grpClient.Controls.Add(this.btnVider);
            this.grpClient.Controls.Add(this.btnEnregistrer);
            this.grpClient.Controls.Add(this.label6);
            this.grpClient.Controls.Add(this.cboMagasin);
            this.grpClient.Controls.Add(this.txtboxAdresse2);
            this.grpClient.Controls.Add(this.txtboxCodePostal);
            this.grpClient.Controls.Add(this.txtboxMail);
            this.grpClient.Controls.Add(this.txtboxPrenom);
            this.grpClient.Controls.Add(this.txtboxAdresse);
            this.grpClient.Controls.Add(this.txtboxVille);
            this.grpClient.Controls.Add(this.txtboxTelephone);
            this.grpClient.Controls.Add(this.txtboxNom);
            this.grpClient.Controls.Add(this.label4);
            this.grpClient.Controls.Add(this.label5);
            this.grpClient.Controls.Add(this.label1);
            this.grpClient.Controls.Add(this.label2);
            this.grpClient.Controls.Add(this.label3);
            this.grpClient.Controls.Add(this.label9);
            this.grpClient.Controls.Add(this.label12);
            this.grpClient.Controls.Add(this.label25);
            this.grpClient.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpClient.Location = new System.Drawing.Point(55, 291);
            this.grpClient.Name = "grpClient";
            this.grpClient.Size = new System.Drawing.Size(724, 175);
            this.grpClient.TabIndex = 1;
            this.grpClient.TabStop = false;
            this.grpClient.Text = "Ajouter / modifier";
            // 
            // txtboxMotDePasse
            // 
            this.txtboxMotDePasse.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtboxMotDePasse.Location = new System.Drawing.Point(41, 139);
            this.txtboxMotDePasse.Name = "txtboxMotDePasse";
            this.txtboxMotDePasse.Size = new System.Drawing.Size(117, 15);
            this.txtboxMotDePasse.TabIndex = 6;
            this.txtboxMotDePasse.UseSystemPasswordChar = true;
            // 
            // lblMotDePasse
            // 
            this.lblMotDePasse.AutoSize = true;
            this.lblMotDePasse.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMotDePasse.Location = new System.Drawing.Point(38, 122);
            this.lblMotDePasse.Name = "lblMotDePasse";
            this.lblMotDePasse.Size = new System.Drawing.Size(76, 14);
            this.lblMotDePasse.TabIndex = 40;
            this.lblMotDePasse.Text = "Mot de passe";
            // 
            // btnModifier
            // 
            this.btnModifier.BackColor = System.Drawing.Color.LightGray;
            this.btnModifier.FlatAppearance.BorderSize = 0;
            this.btnModifier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModifier.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnModifier.ForeColor = System.Drawing.Color.DimGray;
            this.btnModifier.Location = new System.Drawing.Point(356, 0);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.Size = new System.Drawing.Size(158, 23);
            this.btnModifier.TabIndex = 3;
            this.btnModifier.Text = "Modifier le client";
            this.btnModifier.UseVisualStyleBackColor = false;
            this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click);
            // 
            // btnAjouter
            // 
            this.btnAjouter.BackColor = System.Drawing.Color.SteelBlue;
            this.btnAjouter.FlatAppearance.BorderSize = 0;
            this.btnAjouter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAjouter.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAjouter.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnAjouter.Location = new System.Drawing.Point(201, 0);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(158, 23);
            this.btnAjouter.TabIndex = 2;
            this.btnAjouter.Text = "Ajouter un client";
            this.btnAjouter.UseVisualStyleBackColor = false;
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);
            // 
            // btnVider
            // 
            this.btnVider.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btnVider.FlatAppearance.BorderSize = 0;
            this.btnVider.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnVider.Location = new System.Drawing.Point(563, 136);
            this.btnVider.Name = "btnVider";
            this.btnVider.Size = new System.Drawing.Size(117, 26);
            this.btnVider.TabIndex = 14;
            this.btnVider.Text = "Vider les champs";
            this.btnVider.UseVisualStyleBackColor = false;
            this.btnVider.Click += new System.EventHandler(this.btnVider_Click);
            // 
            // btnEnregistrer
            // 
            this.btnEnregistrer.BackColor = System.Drawing.Color.SteelBlue;
            this.btnEnregistrer.FlatAppearance.BorderSize = 0;
            this.btnEnregistrer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnregistrer.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEnregistrer.ForeColor = System.Drawing.Color.White;
            this.btnEnregistrer.Location = new System.Drawing.Point(387, 136);
            this.btnEnregistrer.Name = "btnEnregistrer";
            this.btnEnregistrer.Size = new System.Drawing.Size(117, 26);
            this.btnEnregistrer.TabIndex = 15;
            this.btnEnregistrer.Text = "Enregistrer";
            this.btnEnregistrer.UseVisualStyleBackColor = false;
            this.btnEnregistrer.Click += new System.EventHandler(this.btnEnregistrer_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(210, 122);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(91, 14);
            this.label6.TabIndex = 35;
            this.label6.Text = "Magasin préféré";
            // 
            // cboMagasin
            // 
            this.cboMagasin.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cboMagasin.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cboMagasin.FormattingEnabled = true;
            this.cboMagasin.Location = new System.Drawing.Point(213, 139);
            this.cboMagasin.Name = "cboMagasin";
            this.cboMagasin.Size = new System.Drawing.Size(117, 22);
            this.cboMagasin.TabIndex = 9;
            // 
            // txtboxAdresse2
            // 
            this.txtboxAdresse2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtboxAdresse2.Location = new System.Drawing.Point(563, 93);
            this.txtboxAdresse2.Name = "txtboxAdresse2";
            this.txtboxAdresse2.Size = new System.Drawing.Size(117, 15);
            this.txtboxAdresse2.TabIndex = 13;
            // 
            // txtboxCodePostal
            // 
            this.txtboxCodePostal.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtboxCodePostal.Location = new System.Drawing.Point(387, 93);
            this.txtboxCodePostal.Name = "txtboxCodePostal";
            this.txtboxCodePostal.Size = new System.Drawing.Size(117, 15);
            this.txtboxCodePostal.TabIndex = 11;
            // 
            // txtboxMail
            // 
            this.txtboxMail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtboxMail.Location = new System.Drawing.Point(213, 94);
            this.txtboxMail.Name = "txtboxMail";
            this.txtboxMail.Size = new System.Drawing.Size(117, 15);
            this.txtboxMail.TabIndex = 8;
            // 
            // txtboxPrenom
            // 
            this.txtboxPrenom.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtboxPrenom.Location = new System.Drawing.Point(41, 94);
            this.txtboxPrenom.Name = "txtboxPrenom";
            this.txtboxPrenom.Size = new System.Drawing.Size(117, 15);
            this.txtboxPrenom.TabIndex = 5;
            // 
            // txtboxAdresse
            // 
            this.txtboxAdresse.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtboxAdresse.Location = new System.Drawing.Point(563, 43);
            this.txtboxAdresse.Name = "txtboxAdresse";
            this.txtboxAdresse.Size = new System.Drawing.Size(117, 15);
            this.txtboxAdresse.TabIndex = 12;
            // 
            // txtboxVille
            // 
            this.txtboxVille.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtboxVille.Location = new System.Drawing.Point(387, 43);
            this.txtboxVille.Name = "txtboxVille";
            this.txtboxVille.Size = new System.Drawing.Size(117, 15);
            this.txtboxVille.TabIndex = 10;
            // 
            // txtboxTelephone
            // 
            this.txtboxTelephone.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtboxTelephone.Location = new System.Drawing.Point(213, 44);
            this.txtboxTelephone.Name = "txtboxTelephone";
            this.txtboxTelephone.Size = new System.Drawing.Size(117, 15);
            this.txtboxTelephone.TabIndex = 7;
            // 
            // txtboxNom
            // 
            this.txtboxNom.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtboxNom.Location = new System.Drawing.Point(41, 44);
            this.txtboxNom.Name = "txtboxNom";
            this.txtboxNom.Size = new System.Drawing.Size(117, 15);
            this.txtboxNom.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(560, 76);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(56, 14);
            this.label4.TabIndex = 26;
            this.label4.Text = "Adresse 2";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(560, 26);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(47, 14);
            this.label5.TabIndex = 25;
            this.label5.Text = "Adresse";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(210, 77);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 14);
            this.label1.TabIndex = 24;
            this.label1.Text = "Mail";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(384, 76);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 14);
            this.label2.TabIndex = 23;
            this.label2.Text = "Code postal";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(38, 77);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 14);
            this.label3.TabIndex = 22;
            this.label3.Text = "Prénom";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(210, 27);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(61, 14);
            this.label9.TabIndex = 21;
            this.label9.Text = "Téléphone";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(384, 26);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(29, 14);
            this.label12.TabIndex = 20;
            this.label12.Text = "Ville";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label25.Location = new System.Drawing.Point(38, 27);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(31, 14);
            this.label25.TabIndex = 19;
            this.label25.Text = "Nom";
            // 
            // Numero
            // 
            this.Numero.FillWeight = 5.377936F;
            this.Numero.HeaderText = "N°";
            this.Numero.Name = "Numero";
            this.Numero.ReadOnly = true;
            this.Numero.Width = 35;
            // 
            // Nom
            // 
            this.Nom.FillWeight = 13.86755F;
            this.Nom.HeaderText = "Nom";
            this.Nom.Name = "Nom";
            this.Nom.ReadOnly = true;
            this.Nom.Width = 55;
            // 
            // Prenom
            // 
            this.Prenom.FillWeight = 384.9378F;
            this.Prenom.HeaderText = "Prénom";
            this.Prenom.Name = "Prenom";
            this.Prenom.ReadOnly = true;
            this.Prenom.Width = 55;
            // 
            // Adresse
            // 
            this.Adresse.FillWeight = 24.32544F;
            this.Adresse.HeaderText = "Adresse";
            this.Adresse.Name = "Adresse";
            this.Adresse.ReadOnly = true;
            // 
            // Adresse2
            // 
            this.Adresse2.FillWeight = 19.64767F;
            this.Adresse2.HeaderText = "Adresse2";
            this.Adresse2.Name = "Adresse2";
            this.Adresse2.ReadOnly = true;
            this.Adresse2.Width = 70;
            // 
            // CP
            // 
            this.CP.FillWeight = 25.6036F;
            this.CP.HeaderText = "Code postal";
            this.CP.Name = "CP";
            this.CP.ReadOnly = true;
            this.CP.Width = 60;
            // 
            // Ville
            // 
            this.Ville.FillWeight = 33.58537F;
            this.Ville.HeaderText = "Ville";
            this.Ville.Name = "Ville";
            this.Ville.ReadOnly = true;
            this.Ville.Width = 60;
            // 
            // Telephone
            // 
            this.Telephone.FillWeight = 44.28201F;
            this.Telephone.HeaderText = "Téléphone";
            this.Telephone.Name = "Telephone";
            this.Telephone.ReadOnly = true;
            this.Telephone.Width = 70;
            // 
            // Mail
            // 
            this.Mail.FillWeight = 94.98717F;
            this.Mail.HeaderText = "Mail";
            this.Mail.Name = "Mail";
            this.Mail.ReadOnly = true;
            // 
            // NomMagasin
            // 
            this.NomMagasin.FillWeight = 273.3854F;
            this.NomMagasin.HeaderText = "Nom magasin";
            this.NomMagasin.Name = "NomMagasin";
            this.NomMagasin.ReadOnly = true;
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(816, 489);
            this.Controls.Add(this.grpClient);
            this.Controls.Add(this.grdClients);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(816, 489);
            this.Name = "Form4";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Clients";
            this.Load += new System.EventHandler(this.Form4_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grdClients)).EndInit();
            this.grpClient.ResumeLayout(false);
            this.grpClient.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataGridView grdClients;
        private System.Windows.Forms.GroupBox grpClient;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cboMagasin;
        private System.Windows.Forms.TextBox txtboxAdresse2;
        private System.Windows.Forms.TextBox txtboxCodePostal;
        private System.Windows.Forms.TextBox txtboxMail;
        private System.Windows.Forms.TextBox txtboxPrenom;
        private System.Windows.Forms.TextBox txtboxAdresse;
        private System.Windows.Forms.TextBox txtboxVille;
        private System.Windows.Forms.TextBox txtboxTelephone;
        private System.Windows.Forms.TextBox txtboxNom;
        private System.Windows.Forms.Button btnEnregistrer;
        private System.Windows.Forms.Button btnVider;
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.TextBox txtboxMotDePasse;
        private System.Windows.Forms.Label lblMotDePasse;
        private System.Windows.Forms.DataGridViewTextBoxColumn Numero;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nom;
        private System.Windows.Forms.DataGridViewTextBoxColumn Prenom;
        private System.Windows.Forms.DataGridViewTextBoxColumn Adresse;
        private System.Windows.Forms.DataGridViewTextBoxColumn Adresse2;
        private System.Windows.Forms.DataGridViewTextBoxColumn CP;
        private System.Windows.Forms.DataGridViewTextBoxColumn Ville;
        private System.Windows.Forms.DataGridViewTextBoxColumn Telephone;
        private System.Windows.Forms.DataGridViewTextBoxColumn Mail;
        private System.Windows.Forms.DataGridViewTextBoxColumn NomMagasin;
    }
}