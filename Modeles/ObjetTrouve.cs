namespace ObjetsPerdus.Modeles;

// Classes ObjetTrouve et Photo du diagramme de classes : composition ObjetTrouve ◆ Photo.
// Responsable : Joel – SCRUM-10 (structure commune)

/// <summary>Photo : image d'un objet trouvé. Elle n'existe pas sans son objet (composition).</summary>
public class Photo
{
    /// <summary>-chemin : String</summary>
    public string Chemin { get; }
    /// <summary>-dateAjout : Date</summary>
    public DateTime DateAjout { get; } = DateTime.Today;

    /// <summary>Message «create» créer(chemin) de la séquence S2 : seul un ObjetTrouve crée ses photos.</summary>
    /// <param name="chemin">Chemin du fichier image.</param>
    internal Photo(string chemin) => Chemin = chemin;

    /// <summary>+afficher()</summary>
    /// <returns>Le texte décrivant la photo.</returns>
    public string Afficher() => $"[photo {Chemin}, ajoutée le {DateAjout:yyyy-MM-dd}]";
}

/// <summary>ObjetTrouve : un objet trouvé sur le campus et enregistré par un agent.</summary>
public class ObjetTrouve
{
    private readonly List<Photo> _photos = new(); // composition : 0..* photos

    /// <summary>-numero : String (attribué par la BaseDeDonnees, ex. O-0001).</summary>
    public string Numero { get; internal set; } = "";
    /// <summary>-dateTrouve : Date</summary>
    public DateTime DateTrouve { get; }
    /// <summary>-description : String</summary>
    public string Description { get; }
    /// <summary>-couleur : String</summary>
    public string Couleur { get; }
    /// <summary>-statut : StatutObjet (tout objet arrive « EnStock »).</summary>
    public StatutObjet Statut { get; private set; } = StatutObjet.EnStock;

    /// <summary>Association « enregistre » : l'agent (multiplicité 1).</summary>
    public AgentSecurite Agent { get; }
    /// <summary>Association vers Categorie (multiplicité 1).</summary>
    public Categorie Categorie { get; }
    /// <summary>Association « trouvé à » vers Lieu (multiplicité 1).</summary>
    public Lieu Lieu { get; }
    /// <summary>Les photos de l'objet, en lecture seule.</summary>
    public IReadOnlyList<Photo> Photos => _photos;

    /// <summary>Crée un objet trouvé (message «create» créer(infos, agent) de la séquence S2).</summary>
    /// <param name="agent">L'agent qui enregistre l'objet.</param>
    /// <param name="categorie">Catégorie.</param>
    /// <param name="lieu">Lieu de découverte.</param>
    /// <param name="dateTrouve">Date de découverte.</param>
    /// <param name="description">Description libre.</param>
    /// <param name="couleur">Couleur.</param>
    public ObjetTrouve(AgentSecurite agent, Categorie categorie, Lieu lieu,
                       DateTime dateTrouve, string description, string couleur)
    {
        Agent = agent;
        Categorie = categorie;
        Lieu = lieu;
        DateTrouve = dateTrouve;
        Description = description;
        Couleur = couleur;
    }

    /// <summary>+ajouterPhoto(fichier : String) – message 6 de S2 : l'objet crée lui-même sa photo (composition).</summary>
    /// <param name="fichier">Chemin du fichier image.</param>
    /// <returns>La photo créée.</returns>
    public Photo AjouterPhoto(string fichier)
    {
        var photo = new Photo(fichier); // 7 : «create» créer(chemin)
        _photos.Add(photo);
        return photo;
    }

    /// <summary>+reserver() – message 7 de la séquence S3.</summary>
    public void Reserver() => Statut = StatutObjet.Reserve;

    /// <summary>+marquerRemis() – message 8 de la séquence S4.</summary>
    public void MarquerRemis() => Statut = StatutObjet.Remis;

    /// <summary>+archiver() – message 4 de la séquence S5.</summary>
    public void Archiver() => Statut = StatutObjet.Archive;

    /// <summary>+estNonReclame(jours : int) : Boolean</summary>
    /// <param name="jours">Délai sans réclamation.</param>
    /// <param name="aujourdHui">Date de référence (par défaut : aujourd'hui).</param>
    /// <returns><c>true</c> si l'objet est en stock depuis plus de <paramref name="jours"/> jours.</returns>
    public bool EstNonReclame(int jours, DateTime? aujourdHui = null) =>
        Statut == StatutObjet.EnStock && ((aujourdHui ?? DateTime.Today) - DateTrouve).Days > jours;

    /// <inheritdoc />
    public override string ToString() => $"{Numero} – {Categorie}, {Couleur}, {Lieu} ({Statut})";
}
