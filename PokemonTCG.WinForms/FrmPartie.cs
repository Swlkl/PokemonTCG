using PokemonTCG.Core;

namespace PokemonTCG.WinForms;

/// <summary>
/// Interface uniquement : AUCUNE règle de gestion ici. Tout est délégué à Joueur ;
/// les erreurs du modèle sont attrapées puis affichées dans lblMessage (pas de MessageBox : il bloquerait les tests).
/// </summary>
public partial class FrmPartie : Form
{
    private readonly Joueur _joueur;
    private readonly Joueur _adversaire;

    public FrmPartie(Joueur joueur, Joueur adversaire)
    {
        InitializeComponent();

        // 1. mémoriser les joueurs
        _joueur = joueur;
        _adversaire = adversaire;

        // 2. nom du joueur dans le texte du GroupBox
        grpJoueur.Text = _joueur.Nom;

        // 3. propriété affichée pour chaque objet
        lstMain.DisplayMember = "Nom";
        lstBanc.DisplayMember = "Nom";
        cmbAttaques.DisplayMember = "Nom";

        // 4. premier affichage
        ActualiserAffichage();
    }

    private void ActualiserAffichage()
    {
        // 1. deck
        lblDeck.Text = $"Deck : {_joueur.NbCartesDeck} carte(s)";

        // 2. main
        lstMain.Items.Clear();
        lstMain.Items.AddRange(_joueur.Main.ToArray());

        // 3. banc
        lstBanc.Items.Clear();
        lstBanc.Items.AddRange(_joueur.Banc.ToArray());

        // 4. Pokémon actif
        CartePokemon? actif = _joueur.PokemonActif;
        lblActif.Text = actif != null ? actif.Decrire() : "Aucun Pokémon actif";

        // 5. énergies
        lblEnergies.Text = $"Énergies : {(actif != null ? actif.NbEnergies : 0)}";

        // 6. attaques du Pokémon actif
        cmbAttaques.Items.Clear();
        if (actif != null)
            cmbAttaques.Items.AddRange(actif.Attaques.ToArray());

        // 7. adversaire
        CartePokemon? actifAdverse = _adversaire.PokemonActif;
        lblActifAdversaire.Text = actifAdverse != null ? actifAdverse.Decrire() : "Aucun Pokémon actif";

        // Bonus : on ne peut plus attaquer quand le Pokémon adverse est K.O.
        btnAttaquer.Enabled = !(actifAdverse?.EstKO ?? false);
    }

    private void AfficherMessage(string texte, bool erreur)
    {
        lblMessage.Text = texte;
        lblMessage.ForeColor = erreur ? Color.Red : Color.Green;
    }

    private void btnPiocher_Click(object? sender, EventArgs e)
    {
        try
        {
            Carte carte = _joueur.Piocher();
            AfficherMessage($"Vous avez pioché : {carte.Nom}.", false);
        }
        catch (InvalidOperationException ex)
        {
            AfficherMessage(ex.Message, true);
        }
        ActualiserAffichage();
    }

    private void btnJouerCarte_Click(object? sender, EventArgs e)
    {
        if (lstMain.SelectedItem == null)
        {
            AfficherMessage("Sélectionnez une carte.", true);
            return;
        }

        Carte carte = (Carte)lstMain.SelectedItem;
        try
        {
            _joueur.JouerCarte(carte);
            AfficherMessage($"Carte jouée : {carte.Nom}.", false);
        }
        catch (InvalidOperationException ex)
        {
            AfficherMessage(ex.Message, true);
        }
        ActualiserAffichage();
    }

    private void btnAttaquer_Click(object? sender, EventArgs e)
    {
        if (cmbAttaques.SelectedItem == null)
        {
            AfficherMessage("Sélectionnez une attaque.", true);
            return;
        }

        Attaque attaque = (Attaque)cmbAttaques.SelectedItem;
        try
        {
            int degats = _joueur.Attaquer(attaque, _adversaire);
            string message = $"{attaque.Nom} inflige {degats} dégâts.";
            if (_adversaire.PokemonActif != null && _adversaire.PokemonActif.EstKO)
                message += $" {_adversaire.PokemonActif.Nom} est K.O. !";
            AfficherMessage(message, false);
        }
        catch (InvalidOperationException ex)
        {
            AfficherMessage(ex.Message, true);
        }
        catch (ArgumentException ex)
        {
            AfficherMessage(ex.Message, true);
        }
        ActualiserAffichage();
    }

    private void btnPasserTour_Click(object? sender, EventArgs e)
    {
        _joueur.PasserSonTour();
        AfficherMessage("Tour terminé.", false);
        ActualiserAffichage();
    }
}
