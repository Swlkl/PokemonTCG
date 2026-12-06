namespace PokemonTCG.WinForms
{
    partial class FrmPartie
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        private void InitializeComponent()
        {
            grpJoueur = new GroupBox();
            lblDeck = new Label();
            lstMain = new ListBox();
            lstBanc = new ListBox();
            lblActif = new Label();
            lblEnergies = new Label();
            cmbAttaques = new ComboBox();
            btnAttaquer = new Button();
            btnPiocher = new Button();
            btnJouerCarte = new Button();
            btnPasserTour = new Button();
            grpAdversaire = new GroupBox();
            lblActifAdversaire = new Label();
            lblMessage = new Label();
            grpJoueur.SuspendLayout();
            grpAdversaire.SuspendLayout();
            SuspendLayout();
            //
            // grpJoueur
            //
            grpJoueur.Controls.Add(lblDeck);
            grpJoueur.Controls.Add(lstMain);
            grpJoueur.Controls.Add(lstBanc);
            grpJoueur.Controls.Add(lblActif);
            grpJoueur.Controls.Add(lblEnergies);
            grpJoueur.Controls.Add(cmbAttaques);
            grpJoueur.Controls.Add(btnAttaquer);
            grpJoueur.Controls.Add(btnPiocher);
            grpJoueur.Controls.Add(btnJouerCarte);
            grpJoueur.Controls.Add(btnPasserTour);
            grpJoueur.ForeColor = Color.SteelBlue;
            grpJoueur.Location = new Point(12, 12);
            grpJoueur.Name = "grpJoueur";
            grpJoueur.Size = new Size(520, 330);
            grpJoueur.TabIndex = 0;
            grpJoueur.TabStop = false;
            grpJoueur.Text = "Joueur";
            //
            // lblDeck
            //
            lblDeck.AutoSize = true;
            lblDeck.ForeColor = SystemColors.ControlText;
            lblDeck.Location = new Point(12, 28);
            lblDeck.Name = "lblDeck";
            lblDeck.Size = new Size(100, 15);
            lblDeck.TabIndex = 0;
            lblDeck.Text = "Deck : 0 carte(s)";
            //
            // lstMain
            //
            lstMain.FormattingEnabled = true;
            lstMain.ItemHeight = 15;
            lstMain.Location = new Point(12, 52);
            lstMain.Name = "lstMain";
            lstMain.Size = new Size(240, 109);
            lstMain.TabIndex = 1;
            //
            // lstBanc
            //
            lstBanc.FormattingEnabled = true;
            lstBanc.ItemHeight = 15;
            lstBanc.Location = new Point(268, 52);
            lstBanc.Name = "lstBanc";
            lstBanc.Size = new Size(240, 109);
            lstBanc.TabIndex = 2;
            //
            // lblActif
            //
            lblActif.BackColor = Color.FromArgb(255, 243, 205);
            lblActif.BorderStyle = BorderStyle.FixedSingle;
            lblActif.ForeColor = SystemColors.ControlText;
            lblActif.Location = new Point(12, 176);
            lblActif.Name = "lblActif";
            lblActif.Size = new Size(300, 40);
            lblActif.TabIndex = 3;
            lblActif.Text = "Aucun Pokémon actif";
            lblActif.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblEnergies
            //
            lblEnergies.BackColor = Color.FromArgb(255, 243, 205);
            lblEnergies.BorderStyle = BorderStyle.FixedSingle;
            lblEnergies.ForeColor = SystemColors.ControlText;
            lblEnergies.Location = new Point(328, 176);
            lblEnergies.Name = "lblEnergies";
            lblEnergies.Size = new Size(180, 40);
            lblEnergies.TabIndex = 4;
            lblEnergies.Text = "Énergies : 0";
            lblEnergies.TextAlign = ContentAlignment.MiddleCenter;
            //
            // cmbAttaques
            //
            cmbAttaques.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAttaques.FormattingEnabled = true;
            cmbAttaques.Location = new Point(12, 232);
            cmbAttaques.Name = "cmbAttaques";
            cmbAttaques.Size = new Size(300, 23);
            cmbAttaques.TabIndex = 5;
            //
            // btnAttaquer
            //
            btnAttaquer.ForeColor = SystemColors.ControlText;
            btnAttaquer.Location = new Point(328, 228);
            btnAttaquer.Name = "btnAttaquer";
            btnAttaquer.Size = new Size(180, 30);
            btnAttaquer.TabIndex = 6;
            btnAttaquer.Text = "Attaquer";
            btnAttaquer.UseVisualStyleBackColor = true;
            btnAttaquer.Click += btnAttaquer_Click;
            //
            // btnPiocher
            //
            btnPiocher.ForeColor = SystemColors.ControlText;
            btnPiocher.Location = new Point(12, 280);
            btnPiocher.Name = "btnPiocher";
            btnPiocher.Size = new Size(110, 32);
            btnPiocher.TabIndex = 7;
            btnPiocher.Text = "Piocher";
            btnPiocher.UseVisualStyleBackColor = true;
            btnPiocher.Click += btnPiocher_Click;
            //
            // btnJouerCarte
            //
            btnJouerCarte.ForeColor = SystemColors.ControlText;
            btnJouerCarte.Location = new Point(136, 280);
            btnJouerCarte.Name = "btnJouerCarte";
            btnJouerCarte.Size = new Size(110, 32);
            btnJouerCarte.TabIndex = 8;
            btnJouerCarte.Text = "Jouer la carte";
            btnJouerCarte.UseVisualStyleBackColor = true;
            btnJouerCarte.Click += btnJouerCarte_Click;
            //
            // btnPasserTour
            //
            btnPasserTour.ForeColor = SystemColors.ControlText;
            btnPasserTour.Location = new Point(260, 280);
            btnPasserTour.Name = "btnPasserTour";
            btnPasserTour.Size = new Size(110, 32);
            btnPasserTour.TabIndex = 9;
            btnPasserTour.Text = "Passer le tour";
            btnPasserTour.UseVisualStyleBackColor = true;
            btnPasserTour.Click += btnPasserTour_Click;
            //
            // grpAdversaire
            //
            grpAdversaire.Controls.Add(lblActifAdversaire);
            grpAdversaire.ForeColor = Color.Chocolate;
            grpAdversaire.Location = new Point(548, 12);
            grpAdversaire.Name = "grpAdversaire";
            grpAdversaire.Size = new Size(220, 330);
            grpAdversaire.TabIndex = 1;
            grpAdversaire.TabStop = false;
            grpAdversaire.Text = "Adversaire";
            //
            // lblActifAdversaire
            //
            lblActifAdversaire.BackColor = Color.FromArgb(255, 243, 205);
            lblActifAdversaire.BorderStyle = BorderStyle.FixedSingle;
            lblActifAdversaire.ForeColor = SystemColors.ControlText;
            lblActifAdversaire.Location = new Point(16, 52);
            lblActifAdversaire.Name = "lblActifAdversaire";
            lblActifAdversaire.Size = new Size(188, 110);
            lblActifAdversaire.TabIndex = 0;
            lblActifAdversaire.Text = "Aucun Pokémon actif";
            lblActifAdversaire.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblMessage
            //
            lblMessage.BorderStyle = BorderStyle.FixedSingle;
            lblMessage.Location = new Point(12, 358);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(756, 40);
            lblMessage.TabIndex = 2;
            lblMessage.TextAlign = ContentAlignment.MiddleCenter;
            //
            // FrmPartie
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(780, 412);
            Controls.Add(grpJoueur);
            Controls.Add(grpAdversaire);
            Controls.Add(lblMessage);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmPartie";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Pokémon TCG";
            grpJoueur.ResumeLayout(false);
            grpJoueur.PerformLayout();
            grpAdversaire.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpJoueur = null!;
        private Label lblDeck = null!;
        private ListBox lstMain = null!;
        private ListBox lstBanc = null!;
        private Label lblActif = null!;
        private Label lblEnergies = null!;
        private ComboBox cmbAttaques = null!;
        private Button btnPiocher = null!;
        private Button btnJouerCarte = null!;
        private Button btnAttaquer = null!;
        private Button btnPasserTour = null!;
        private GroupBox grpAdversaire = null!;
        private Label lblActifAdversaire = null!;
        private Label lblMessage = null!;
    }
}
