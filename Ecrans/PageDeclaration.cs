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

    /// <summary>SCRUM-40 – message 1 : declarer(categorie, lieu, date, description).</summary>
    /// <param name="categorie">Catégorie de l'objet.</param>
    /// <param name="lieu">Lieu présumé, ou <c>null</c> s'il est inconnu.</param>
    /// <param name="date">Date approximative de la perte.</param>
    /// <param name="description">Description libre.</param>
    /// <param name="couleur">Couleur de l'objet (facultative).</param>
    /// <returns>Le message affiché à l'étudiant.</returns>
    public string Declarer(Categorie? categorie, Lieu? lieu, DateTime? date, string? description,
                           string couleur = "")
    {
        var manquants = ValiderChamps(categorie, date, description);               // 2 : validerChamps

        // Fragment alt – [champ obligatoire manquant] : rien n'est créé ni enregistré
        if (manquants.Count > 0)
            return "Champ manquant : " + string.Join(", ", manquants);              // 10

        // Fragment alt – [champs valides]
        var d = new DeclarationPerte(_etudiant, categorie!, lieu, date!.Value,
                                     description!, couleur);                       // 3 : «create»
        var numeroDeclaration = _bd.EnregistrerDeclaration(d);                     // 4 et 5
        var listeCorrespondances = _moteur.Rechercher(d);                          // 6 et 7

        var message = $"Déclaration enregistrée : numéro {numeroDeclaration}.";    // 9
        // Fragment opt [correspondance trouvée]
        if (listeCorrespondances.Count > 0)
        {
            d.Statut = StatutDeclaration.EnVerification;
            message += " Vérification en cours : un objet semblable a été trouvé."; // 8
        }
        return message;
    }
}
