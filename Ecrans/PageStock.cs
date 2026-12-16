using ObjetsPerdus.Donnees;

namespace ObjetsPerdus.Ecrans;

// Jira SCRUM-49 : « En tant qu'agent de sécurité, je veux archiver les objets non réclamés
// depuis 60 jours afin de libérer le stock. »
// DCU 3 : « Archiver les objets non réclamés ».
// Diagramme de séquence S5 – docs/uml/10_Sequence_S5_Archiver_objets.png (ligne de vie : PageStock).
// Responsable : Joel

/// <summary>PageStock : archivage des objets restés trop longtemps en stock (séquence S5).</summary>
public class PageStock
{
    /// <summary>Délai avant archivage, en jours (règle à confirmer avec la sécurité du campus).</summary>
    public const int DelaiArchivage = 60;

    private readonly BaseDeDonnees _bd;   // ligne de vie : BaseDeDonnees

    /// <summary>Crée la page du stock.</summary>
    /// <param name="bd">La base de données.</param>
    public PageStock(BaseDeDonnees bd) => _bd = bd;

    /// <summary>Message 1 : archiverNonReclames(jours = 60).</summary>
    /// <param name="jours">Délai sans réclamation.</param>
    /// <param name="aujourdHui">Date de référence (permet de simuler une date).</param>
    /// <returns>Le message affiché à l'agent.</returns>
    public string ArchiverNonReclames(int jours = DelaiArchivage, DateTime? aujourdHui = null)
    {
        var listeObjets = _bd.ListerNonReclames(jours, aujourdHui);   // 2 : listerNonReclames, 3 : listeObjets

        // Fragment loop [pour chaque objet de la liste]
        foreach (var o in listeObjets)
            o.Archiver();                                             // 4 : archiver, 5 : ok

        // Fragment opt [au moins un objet archivé]
        if (listeObjets.Count > 0)
            return $"{listeObjets.Count} objet(s) archivé(s).";       // 6
        return "Aucun objet à archiver.";
    }
}
