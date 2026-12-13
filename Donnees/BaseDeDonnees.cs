using ObjetsPerdus.Modeles;

namespace ObjetsPerdus.Donnees;

// Classe BaseDeDonnees du diagramme de classes : ligne de vie : BaseDeDonnees
// des séquences S1 (enregistrerDeclaration), S2 (enregistrerObjet) et S5 (listerNonReclames).
// Base simulée en mémoire : les données disparaissent à la fin du programme.
// Responsable : Joel – SCRUM-10 (structure commune)

/// <summary>BaseDeDonnees : conserve les déclarations et les objets trouvés (associations « conserve »).</summary>
public class BaseDeDonnees
{
    private readonly List<DeclarationPerte> _declarations = new(); // conserve 0..*
    private readonly List<ObjetTrouve> _objets = new();            // conserve 0..*

    /// <summary>Comptes des utilisateurs.</summary>
    public List<Utilisateur> Utilisateurs { get; } = new();
    /// <summary>Correspondances proposées par le moteur.</summary>
    public List<Correspondance> Correspondances { get; } = new();
    /// <summary>Remises effectuées.</summary>
    public List<Remise> Remises { get; } = new();
    /// <summary>Toutes les déclarations, en lecture seule.</summary>
    public IReadOnlyList<DeclarationPerte> Declarations => _declarations;
    /// <summary>Tous les objets trouvés, en lecture seule.</summary>
    public IReadOnlyList<ObjetTrouve> Objets => _objets;

    /// <summary>+enregistrerDeclaration(d : DeclarationPerte) : String – message 4 de la séquence S1.</summary>
    /// <param name="d">La déclaration à enregistrer.</param>
    /// <returns>Le numéro attribué (5 : numeroDeclaration), par exemple « D-0001 ».</returns>
    public string EnregistrerDeclaration(DeclarationPerte d)
    {
        _declarations.Add(d);
        d.Numero = $"D-{_declarations.Count:D4}";
        return d.Numero;
    }

    /// <summary>+enregistrerObjet(o : ObjetTrouve) : String – message 3 de la séquence S2.</summary>
    /// <param name="o">L'objet à enregistrer.</param>
    /// <returns>Le numéro attribué (4 : numeroObjet), par exemple « O-0001 ».</returns>
    public string EnregistrerObjet(ObjetTrouve o)
    {
        _objets.Add(o);
        o.Numero = $"O-{_objets.Count:D4}";
        return o.Numero;
    }

    /// <summary>+listerDeclarationsOuvertes() : List</summary>
    /// <returns>Les déclarations qui attendent encore leur objet (Ouverte ou EnVerification).</returns>
    public List<DeclarationPerte> ListerDeclarationsOuvertes() =>
        _declarations.Where(d => d.Statut is StatutDeclaration.Ouverte or StatutDeclaration.EnVerification).ToList();

    /// <summary>+listerObjetsEnStock() : List</summary>
    /// <returns>Les objets encore au bureau de la sécurité.</returns>
    public List<ObjetTrouve> ListerObjetsEnStock() =>
        _objets.Where(o => o.Statut == StatutObjet.EnStock).ToList();

    /// <summary>+listerNonReclames(jours : int) : List – message 2 de la séquence S5.</summary>
    /// <param name="jours">Délai sans réclamation.</param>
    /// <param name="aujourdHui">Date de référence (permet de simuler une date).</param>
    /// <returns>Les objets non réclamés (3 : listeObjets).</returns>
    public List<ObjetTrouve> ListerNonReclames(int jours, DateTime? aujourdHui = null) =>
        _objets.Where(o => o.EstNonReclame(jours, aujourdHui)).ToList();
}
