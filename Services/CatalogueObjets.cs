using ObjetsPerdus.Donnees;
using ObjetsPerdus.Modeles;

namespace ObjetsPerdus.Services;

// Jira SCRUM-19 : « En tant qu'agent de sécurité, je veux rechercher et filtrer
// les objets trouvés par catégorie, date et lieu afin de retrouver rapidement un objet. »
// Sous-tâches : SCRUM-27 (filtres et mot-clé), SCRUM-28 (recherche avec filtres).
// DCU 3 : « Consulter le catalogue » et ses cas spécialisés « Rechercher par
// catégorie » et « Rechercher par lieu et date » (généralisation entre cas).
// Responsable : Oriole

/// <summary>Recherche et filtrage du catalogue des objets trouvés (réservé aux agents).</summary>
public class CatalogueObjets
{
    private readonly BaseDeDonnees _bd;

    /// <summary>Crée le catalogue.</summary>
    /// <param name="bd">La base de données.</param>
    public CatalogueObjets(BaseDeDonnees bd) => _bd = bd;

    /// <summary>Filtre les objets en stock. Un filtre laissé à <c>null</c> est ignoré.</summary>
    /// <param name="categorie">Catégorie recherchée.</param>
    /// <param name="lieu">Lieu de découverte recherché.</param>
    /// <param name="depuis">Date minimale de découverte.</param>
    /// <param name="motCle">Mot recherché dans la description.</param>
    /// <returns>Les objets qui respectent tous les filtres donnés.</returns>
    public List<ObjetTrouve> Rechercher(Categorie? categorie = null, Lieu? lieu = null,
                                        DateTime? depuis = null, string? motCle = null)
    {
        IEnumerable<ObjetTrouve> resultat = _bd.ListerObjetsEnStock();

        if (categorie != null) resultat = resultat.Where(o => o.Categorie.Id == categorie.Id);
        if (lieu != null) resultat = resultat.Where(o => o.Lieu.Id == lieu.Id);
        if (depuis != null) resultat = resultat.Where(o => o.DateTrouve >= depuis);
        if (motCle != null)
            resultat = resultat.Where(o => o.Description.Contains(motCle, StringComparison.OrdinalIgnoreCase));

        return resultat.ToList();
    }
}
