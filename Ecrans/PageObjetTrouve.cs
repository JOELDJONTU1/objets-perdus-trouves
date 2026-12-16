using ObjetsPerdus.Donnees;
using ObjetsPerdus.Modeles;
using ObjetsPerdus.Services;

namespace ObjetsPerdus.Ecrans;

// Jira SCRUM-20 : « En tant qu'agent de sécurité, je veux enregistrer un objet trouvé. »
// Sous-tâches : SCRUM-35 (enregistrer l'objet), SCRUM-36 (photo), SCRUM-37 (champs obligatoires).
// Diagramme de séquence S2 – docs/uml/07_Sequence_S2_Enregistrer_objet_trouve.png
// (ligne de vie : PageObjetTrouve).
// Responsable : Pharonah

/// <summary>PageObjetTrouve : enregistrement d'un objet trouvé (ligne de vie de la séquence S2).</summary>
public class PageObjetTrouve
{
    private readonly BaseDeDonnees _bd;                    // ligne de vie : BaseDeDonnees
    private readonly IRechercheCorrespondances _moteur;    // ligne de vie : MoteurCorrespondance
    private readonly AgentSecurite _agent;                 // acteur : Agent de sécurité (connecté)

    /// <summary>Le dernier objet enregistré sur cette page (pour joindre une photo).</summary>
    public ObjetTrouve? ObjetCourant { get; private set; }

    /// <summary>Crée la page pour l'agent connecté.</summary>
    /// <param name="bd">La base de données.</param>
    /// <param name="moteur">Le moteur de correspondance.</param>
    /// <param name="agent">L'agent connecté.</param>
    public PageObjetTrouve(BaseDeDonnees bd, IRechercheCorrespondances moteur, AgentSecurite agent)
    {
        _bd = bd;
        _moteur = moteur;
        _agent = agent;
    }

    /// <summary>SCRUM-35 – message 1 : enregistrerObjet(categorie, lieu, date, description).</summary>
    /// <param name="categorie">Catégorie (obligatoire).</param>
    /// <param name="lieu">Lieu de découverte (obligatoire).</param>
    /// <param name="date">Date de découverte.</param>
    /// <param name="description">Description libre.</param>
    /// <param name="couleur">Couleur de l'objet (facultative).</param>
    /// <param name="fichierPhoto">Photo facultative, ou <c>null</c>.</param>
    /// <returns>Le message affiché à l'agent.</returns>
    public string EnregistrerObjet(Categorie? categorie, Lieu? lieu, DateTime date, string description,
                                   string couleur = "", string? fichierPhoto = null)
    {
        // SCRUM-37 : la catégorie et le lieu sont obligatoires
        if (categorie == null || lieu == null)
            return "Erreur : la catégorie et le lieu sont obligatoires.";

        var o = new ObjetTrouve(_agent, categorie, lieu, date, description, couleur); // 2 : «create»
        var numeroObjet = _bd.EnregistrerObjet(o);                                 // 3 et 4
        ObjetCourant = o;

        // SCRUM-36 – fragment opt [photo disponible] : extend « Joindre une photo » du DCU 3
        if (fichierPhoto != null)
            JoindrePhoto(fichierPhoto);

        var correspondances = _moteur.Rechercher(o);                               // 8 à 11
        return $"Objet enregistré : numéro {numeroObjet} ({o.Photos.Count} photo). " +   // 12
               $"{correspondances.Count} correspondance(s) à valider.";
    }

    /// <summary>SCRUM-36 – message 5 : joindrePhoto(fichier), puis 6 : ajouterPhoto(fichier) sur l'objet.</summary>
    /// <param name="fichier">Chemin du fichier image.</param>
    /// <returns>Le message affiché à l'agent.</returns>
    public string JoindrePhoto(string fichier)
    {
        if (ObjetCourant == null)
            return "Erreur : enregistrez d'abord l'objet.";
        ObjetCourant.AjouterPhoto(fichier);                                        // 6 et 7 : «create» Photo
        return $"Photo jointe à l'objet {ObjetCourant.Numero}.";
    }
}
