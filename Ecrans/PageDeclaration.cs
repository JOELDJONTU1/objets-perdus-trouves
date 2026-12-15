using ObjetsPerdus.Donnees;
using ObjetsPerdus.Modeles;
using ObjetsPerdus.Services;

namespace ObjetsPerdus.Ecrans;

// Jira SCRUM-29 : « En tant qu'étudiant, je veux déclarer la perte d'un objet
// (catégorie, description, couleur, lieu et date approximatifs) afin que la
// sécurité puisse le retrouver. »
// Sous-tâches : SCRUM-41 (valider les champs), SCRUM-40 (enregistrer la déclaration).
// Diagramme de séquence S1 – docs/uml/06_Sequence_S1_Declarer_une_perte.png
// (ligne de vie : PageDeclaration).
// Responsable : Cedric

/// <summary>PageDeclaration : formulaire de déclaration de perte (ligne de vie de la séquence S1).</summary>
public class PageDeclaration
{
    private readonly BaseDeDonnees _bd;                    // ligne de vie : BaseDeDonnees
    private readonly IRechercheCorrespondances _moteur;    // ligne de vie : MoteurCorrespondance
    private readonly Etudiant _etudiant;                   // acteur : Étudiant (connecté)

    /// <summary>Crée la page de déclaration pour l'étudiant connecté.</summary>
    /// <param name="bd">La base de données.</param>
    /// <param name="moteur">Le moteur de correspondance.</param>
    /// <param name="etudiant">L'étudiant connecté.</param>
    public PageDeclaration(BaseDeDonnees bd, IRechercheCorrespondances moteur, Etudiant etudiant)
    {
        _bd = bd;
        _moteur = moteur;
        _etudiant = etudiant;
    }

    /// <summary>
    /// SCRUM-41 – message 2 : validerChamps. Le lieu est facultatif (multiplicité 0..1).
    /// </summary>
    /// <param name="categorie">Catégorie choisie.</param>
    /// <param name="date">Date de la perte.</param>
    /// <param name="description">Description saisie.</param>
    /// <returns>Les champs obligatoires manquants (liste vide si tout est rempli).</returns>
    public List<string> ValiderChamps(Categorie? categorie, DateTime? date, string? description)
    {
        var manquants = new List<string>();
        if (categorie == null) manquants.Add("catégorie");
        if (date == null) manquants.Add("date");
        if (string.IsNullOrWhiteSpace(description)) manquants.Add("description");
        return manquants;
    }
}
