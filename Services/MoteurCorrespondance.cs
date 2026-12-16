using ObjetsPerdus.Donnees;
using ObjetsPerdus.Modeles;

namespace ObjetsPerdus.Services;

// Classe MoteurCorrespondance du diagramme de classes ; cas inclus « Rechercher des
// correspondances » (DCU 2). Séquences S1 – rechercher(d) et S2 – rechercher(o),
// loop + calculerScore(d, o) + opt [score >= seuil] «create» Correspondance.
// Reprend les critères de la story SCRUM-19 (catégorie, date, lieu).
// Responsable : Oriole

/// <summary>MoteurCorrespondance : compare automatiquement déclarations et objets trouvés.</summary>
public class MoteurCorrespondance : IRechercheCorrespondances
{
    private readonly BaseDeDonnees _bd;

    /// <summary>-seuilScore : int – score minimum (sur 5) pour proposer une correspondance.</summary>
    public int SeuilScore { get; }

    /// <summary>Crée le moteur.</summary>
    /// <param name="bd">La base de données.</param>
    /// <param name="seuilScore">Score minimum, 3 par défaut (à confirmer avec la sécurité).</param>
    public MoteurCorrespondance(BaseDeDonnees bd, int seuilScore = 3)
    {
        _bd = bd;
        SeuilScore = seuilScore;
    }

    /// <summary>
    /// +calculerScore(d, o) : int – 1 point pour chaque critère commun : catégorie, couleur,
    /// lieu, date (3 jours d'écart au plus) et un mot de plus de 3 lettres dans la description.
    /// </summary>
    /// <param name="d">La déclaration de perte.</param>
    /// <param name="o">L'objet trouvé.</param>
    /// <returns>Le score, de 0 à 5.</returns>
    public int CalculerScore(DeclarationPerte d, ObjetTrouve o)
    {
        int score = 0;
        if (d.Categorie.Id == o.Categorie.Id) score++;
        if (d.Couleur.Equals(o.Couleur, StringComparison.OrdinalIgnoreCase)) score++;
        if (d.Lieu != null && d.Lieu.Id == o.Lieu.Id) score++;
        if (Math.Abs((o.DateTrouve - d.DatePerte).Days) <= 3) score++;
        if (Mots(d.Description).Overlaps(Mots(o.Description))) score++;
        return score;
    }

    /// <summary>+rechercher(d : DeclarationPerte) : List – séquence S1, compare aux objets en stock.</summary>
    /// <param name="d">La nouvelle déclaration.</param>
    /// <returns>Les correspondances créées (listeCorrespondances).</returns>
    public List<Correspondance> Rechercher(DeclarationPerte d)
    {
        var trouvees = new List<Correspondance>();
        foreach (var o in _bd.ListerObjetsEnStock())               // loop
            Proposer(d, o, trouvees);
        return trouvees;
    }

    /// <summary>+rechercher(o : ObjetTrouve) : List – séquence S2, compare aux déclarations ouvertes.</summary>
    /// <param name="o">Le nouvel objet trouvé.</param>
    /// <returns>Les correspondances créées (11 : correspondances).</returns>
    public List<Correspondance> Rechercher(ObjetTrouve o)
    {
        var trouvees = new List<Correspondance>();
        // loop [pour chaque déclaration ouverte semblable]
        foreach (var d in _bd.ListerDeclarationsOuvertes().Where(d => d.Categorie.Id == o.Categorie.Id))
            Proposer(d, o, trouvees);
        return trouvees;
    }

    // 9 : calculerScore(d, o), puis opt [score >= seuil] 10 : «create» créer(d, o, score)
    private void Proposer(DeclarationPerte d, ObjetTrouve o, List<Correspondance> trouvees)
    {
        var score = CalculerScore(d, o);
        if (score < SeuilScore) return;
        var c = new Correspondance(d, o, score);
        _bd.Correspondances.Add(c);
        trouvees.Add(c);
    }

    private static HashSet<string> Mots(string texte) =>
        texte.ToLowerInvariant()
             .Split(new[] { ' ', ',', '.', ';', '\'' }, StringSplitOptions.RemoveEmptyEntries)
             .Where(m => m.Length > 3)
             .ToHashSet();
}
