namespace DriveU
{
    partial class Form0
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form0));
            this.txtboxIdMag = new System.Windows.Forms.TextBox();
            this.txtboxMdpMag = new System.Windows.Forms.TextBox();
            this.lblId = new System.Windows.Forms.Label();
            this.lblmdp = new System.Windows.Forms.Label();
            this.grpboxConnexion = new System.Windows.Forms.GroupBox();
            this.btnConnexion = new System.Windows.Forms.Button();
            this.imageLogo = new System.Windows.Forms.PictureBox();
            this.grpboxConnexion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imageLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // txtboxIdMag
            // 
            this.txtboxIdMag.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtboxIdMag.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtboxIdMag.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtboxIdMag.Location = new System.Drawing.Point(90, 91);
            this.txtboxIdMag.Name = "txtboxIdMag";
            this.txtboxIdMag.Size = new System.Drawing.Size(308, 22);
            this.txtboxIdMag.TabIndex = 0;
            this.txtboxIdMag.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtboxIdMag_KeyDown);
            // 
            // txtboxMdpMag
            // 
            this.txtboxMdpMag.AcceptsReturn = true;
            this.txtboxMdpMag.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtboxMdpMag.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtboxMdpMag.Font = new System.Drawing.Font("Gadugi", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtboxMdpMag.Location = new System.Drawing.Point(90, 157);
            this.txtboxMdpMag.Name = "txtboxMdpMag";
            this.txtboxMdpMag.Size = new System.Drawing.Size(308, 22);
            this.txtboxMdpMag.TabIndex = 1;
            this.txtboxMdpMag.UseSystemPasswordChar = true;
            this.txtboxMdpMag.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtboxMdpMag_KeyDown);
            // 
            // lblId
            // 
            this.lblId.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblId.Font = new System.Drawing.Font("Gadugi", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblId.Location = new System.Drawing.Point(90, 61);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(247, 27);
            this.lblId.TabIndex = 3;
            this.lblId.Text = "Identifiant du magasin:";
            // 
            // lblmdp
            // 
            this.lblmdp.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblmdp.Font = new System.Drawing.Font("Gadugi", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblmdp.Location = new System.Drawing.Point(90, 127);
            this.lblmdp.Name = "lblmdp";
            this.lblmdp.Size = new System.Drawing.Size(247, 29);
            this.lblmdp.TabIndex = 4;
            this.lblmdp.Text = "Mot de passe:";
            // 
            // grpboxConnexion
            // 
            this.grpboxConnexion.Controls.Add(this.btnConnexion);
            this.grpboxConnexion.Controls.Add(this.lblId);
            this.grpboxConnexion.Controls.Add(this.lblmdp);
            this.grpboxConnexion.Controls.Add(this.txtboxIdMag);
            this.grpboxConnexion.Controls.Add(this.txtboxMdpMag);
            this.grpboxConnexion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpboxConnexion.Location = new System.Drawing.Point(0, 107);
            this.grpboxConnexion.Name = "grpboxConnexion";
            this.grpboxConnexion.Size = new System.Drawing.Size(467, 309);
            this.grpboxConnexion.TabIndex = 5;
            this.grpboxConnexion.TabStop = false;
            // 
            // btnConnexion
            // 
            this.btnConnexion.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnConnexion.AutoSize = true;
            this.btnConnexion.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnConnexion.BackColor = System.Drawing.Color.SteelBlue;
            this.btnConnexion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConnexion.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConnexion.ForeColor = System.Drawing.Color.White;
            this.btnConnexion.Location = new System.Drawing.Point(175, 203);
            this.btnConnexion.Name = "btnConnexion";
            this.btnConnexion.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.btnConnexion.Size = new System.Drawing.Size(112, 41);
            this.btnConnexion.TabIndex = 2;
            this.btnConnexion.Text = "Connexion";
            this.btnConnexion.UseVisualStyleBackColor = false;
            this.btnConnexion.Click += new System.EventHandler(this.btnConnexion_Click);
            // 
            // imageLogo
            // 
            this.imageLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.imageLogo.Image = global::DriveU.Properties.Resources.udrive;
            this.imageLogo.Location = new System.Drawing.Point(0, 0);
            this.imageLogo.Name = "imageLogo";
            this.imageLogo.Size = new System.Drawing.Size(467, 107);
            this.imageLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.imageLogo.TabIndex = 0;
            this.imageLogo.TabStop = false;
            // 
            // Form0
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(467, 416);
            this.Controls.Add(this.grpboxConnexion);
            this.Controls.Add(this.imageLogo);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form0";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Drive U | Connexion";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grpboxConnexion.ResumeLayout(false);
            this.grpboxConnexion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imageLogo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox imageLogo;
        private System.Windows.Forms.TextBox txtboxIdMag;
        private System.Windows.Forms.TextBox txtboxMdpMag;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.Label lblmdp;
        private System.Windows.Forms.GroupBox grpboxConnexion;
        private System.Windows.Forms.Button btnConnexion;
    }
}

