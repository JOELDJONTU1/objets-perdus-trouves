using ObjetsPerdus.Modeles;

namespace ObjetsPerdus.Services;

// Contrat des opérations rechercher(d) et rechercher(o) du MoteurCorrespondance
// (cas inclus « Rechercher des correspondances », séquences S1 et S2).
// Les pages l'utilisent sans dépendre du code du moteur : chacun code sa partie en parallèle.
// Responsable : Joel – SCRUM-10 (structure commune) ; implémentation : Oriole

/// <summary>Recherche des correspondances entre déclarations et objets trouvés.</summary>
public interface IRechercheCorrespondances
{
    /// <summary>+rechercher(d : DeclarationPerte) : List – message 6 de la séquence S1.</summary>
    /// <param name="d">La nouvelle déclaration.</param>
    /// <returns>Les correspondances créées (listeCorrespondances).</returns>
    List<Correspondance> Rechercher(DeclarationPerte d);

    /// <summary>+rechercher(o : ObjetTrouve) : List – message 8 de la séquence S2.</summary>
    /// <param name="o">Le nouvel objet trouvé.</param>
    /// <returns>Les correspondances créées.</returns>
    List<Correspondance> Rechercher(ObjetTrouve o);
}
