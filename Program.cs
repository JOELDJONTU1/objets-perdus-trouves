using ObjetsPerdus.Donnees;
using ObjetsPerdus.Ecrans;
using ObjetsPerdus.Modeles;
using ObjetsPerdus.Services;

namespace ObjetsPerdus;

// Démonstration : déroule les user stories Jira et les 5 diagrammes de séquence de l'UA2
// (docs/uml/), avec le fil rouge d'Awa et de son téléphone. Exécution : dotnet run
// Responsable : Joel

/// <summary>Point d'entrée du programme.</summary>
public static class Program
{
    /// <summary>Lance la démonstration complète.</summary>
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Mise en place : base de données, moteur, service de courriel, listes de référence et comptes
        var bd = new BaseDeDonnees();
        var moteur = new MoteurCorrespondance(bd);
        var courriel = new ServiceCourriel();
        var electronique = new Categorie(1, "Électronique");
        var vetements = new Categorie(2, "Vêtements");
        var cafeteria = new Lieu(1, "Cafétéria", "Pavillon A");
        var gymnase = new Lieu(2, "Gymnase", "Pavillon C");
        bd.Utilisateurs.Add(new Etudiant(1, "Awa", "awa@collegelacite.ca", "secret", "2750001"));
        bd.Utilisateurs.Add(new AgentSecurite(2, "Marc", "marc@collegelacite.ca", "agent", "AG-12"));
        var lundi = new DateTime(2026, 11, 3);

        Titre("SCRUM-10 et SCRUM-42 – Connexion (DCU 1)");
        Console.WriteLine(new ConnexionAgent(bd).Connecter("marc@collegelacite.ca", "mauvais", out _));
        Console.WriteLine(new ConnexionAgent(bd).Connecter("marc@collegelacite.ca", "agent", out var marc));
        Console.WriteLine(new ConnexionEtudiant(bd).Connecter("awa@gmail.com", "secret", out _));
        Console.WriteLine(new ConnexionEtudiant(bd).Connecter("awa@collegelacite.ca", "secret", out var awa));

        Titre("S1 (SCRUM-29) – Awa déclare la perte de son téléphone");
        var pageDeclaration = new PageDeclaration(bd, moteur, awa!);
        Console.WriteLine(pageDeclaration.Declarer(electronique, cafeteria, lundi, ""));
        Console.WriteLine(pageDeclaration.Declarer(electronique, cafeteria, lundi,
                                                   "téléphone avec coque rouge", "Noir"));

        Titre("S2 (SCRUM-20) – Marc enregistre le téléphone trouvé");
        var pageObjet = new PageObjetTrouve(bd, moteur, marc!);
        Console.WriteLine(pageObjet.EnregistrerObjet(electronique, null, lundi, "téléphone"));
        Console.WriteLine(pageObjet.EnregistrerObjet(electronique, cafeteria, lundi.AddDays(1),
                                                     "téléphone, coque rouge", "Noir", "telephone.jpg"));

        Titre("SCRUM-19 – Marc filtre le catalogue");
        foreach (var o in new CatalogueObjets(bd).Rechercher(categorie: electronique, lieu: cafeteria))
            Console.WriteLine("   " + o);

        Titre("SCRUM-18 – Awa consulte ses déclarations");
        var espace = new EspaceEtudiant(bd, awa!);
        var declaration = espace.MesDeclarations()[0];
        Console.WriteLine($"   {declaration.Numero} : {espace.EtatAffiche(declaration)}");

        Titre("S3 (SCRUM-47) – Marc valide la correspondance");
        var pageCorr = new PageCorrespondances(bd, courriel, marc!);
        var c = pageCorr.ListerEnAttente()[0];
        Console.WriteLine("   " + c);
        Console.WriteLine("   " + pageCorr.Selectionner(c));
        Console.WriteLine(pageCorr.Valider(c));
        Console.WriteLine($"   État vu par Awa : {espace.EtatAffiche(declaration)}");

        Titre("S4 (SCRUM-48) – Awa récupère son téléphone");
        var ecranRemise = new EcranRemise(bd, marc!);
        Console.WriteLine(ecranRemise.Rechercher(declaration.Numero));
        Console.WriteLine(ecranRemise.VerifierCarte("9999999"));
        Console.WriteLine(ecranRemise.VerifierCarte("2750001"));
        Console.WriteLine($"   État vu par Awa : {espace.EtatAffiche(declaration)}");

        Titre("S5 (SCRUM-49) – Archivage des objets non réclamés");
        pageObjet.EnregistrerObjet(vetements, gymnase, new DateTime(2026, 9, 1), "chandail à capuchon", "Bleu");
        Console.WriteLine(new PageStock(bd).ArchiverNonReclames(60, new DateTime(2026, 12, 1)));
    }

    /// <summary>Affiche un titre de section.</summary>
    /// <param name="texte">Texte du titre.</param>
    private static void Titre(string texte) => Console.WriteLine($"\n=== {texte} ===");
}
