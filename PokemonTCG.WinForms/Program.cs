using PokemonTCG.Core;

namespace PokemonTCG.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        // 1. Deck du joueur : 1 CartePokemon avec une Attaque + 4 CarteEnergie
        var pikachu = new CartePokemon("Pikachu", "Souris électrique", Rarete.Commune, 60, TypePokemon.Electrik);
        pikachu.Attaques.Add(new Attaque("Éclair", 20, 1));

        var deckJoueur = new List<Carte> { pikachu };
        for (int i = 0; i < 4; i++)
            deckJoueur.Add(new CarteEnergie("Énergie Électrik", TypePokemon.Electrik));

        // 2. Deck de l'adversaire : au moins 1 CartePokemon
        var salameche = new CartePokemon("Salamèche", "Lézard de feu", Rarete.Commune, 70, TypePokemon.Feu);
        salameche.Attaques.Add(new Attaque("Griffe", 10, 1));
        var deckAdversaire = new List<Carte> { salameche };

        // 3. Les deux joueurs
        var joueur = new Joueur("Sacha", deckJoueur);
        var adversaire = new Joueur("Régis", deckAdversaire);

        // 4. L'adversaire pioche et joue son Pokémon (il a un Pokémon actif dès le début)
        adversaire.Piocher();
        adversaire.JouerCarte(salameche);

        // 5. Lancement du formulaire
        Application.Run(new FrmPartie(joueur, adversaire));
    }
}
