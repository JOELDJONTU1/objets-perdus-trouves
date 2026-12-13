namespace ObjetsPerdus.Modeles;

// Classe DeclarationPerte du diagramme de classes (docs/uml/05_Diagramme_de_classes.png).
// Responsable : Joel – SCRUM-10 (structure commune)

/// <summary>DeclarationPerte : une perte déclarée par un étudiant.</summary>
public class DeclarationPerte
{
    /// <summary>-numero : String (attribué par la BaseDeDonnees, ex. D-0001).</summary>
    public string Numero { get; internal set; } = "";
    /// <summary>-dateDeclaration : Date</summary>
    public DateTime DateDeclaration { get; } = DateTime.Today;
    /// <summary>-datePerte : Date</summary>
    public DateTime DatePerte { get; }
    /// <summary>-description : String</summary>
    public string Description { get; private set; }
    /// <summary>-couleur : String</summary>
    public string Couleur { get; }
    /// <summary>-statut : StatutDeclaration (toute déclaration commence « Ouverte »).</summary>
    public StatutDeclaration Statut { get; internal set; } = StatutDeclaration.Ouverte;

    /// <summary>Association « déclare » : l'étudiant auteur (multiplicité 1).</summary>
    public Etudiant Etudiant { get; }
    /// <summary>Association vers Categorie (multiplicité 1).</summary>
    public Categorie Categorie { get; }
    /// <summary>Association « lieu présumé » vers Lieu (multiplicité 0..1 : peut être inconnu).</summary>
    public Lieu? Lieu { get; }

    /// <summary>Crée une déclaration (message «create» créer(etudiant, infos) de la séquence S1).</summary>
    /// <param name="etudiant">L'étudiant qui déclare.</param>
    /// <param name="categorie">Catégorie de l'objet.</param>
    /// <param name="lieu">Lieu présumé, ou <c>null</c>.</param>
    /// <param name="datePerte">Date approximative de la perte.</param>
    /// <param name="description">Description libre.</param>
    /// <param name="couleur">Couleur de l'objet.</param>
    public DeclarationPerte(Etudiant etudiant, Categorie categorie, Lieu? lieu,
                            DateTime datePerte, string description, string couleur)
    {
        Etudiant = etudiant;
        Categorie = categorie;
        Lieu = lieu;
        DatePerte = datePerte;
        Description = description;
        Couleur = couleur;
        etudiant.AjouterDeclaration(this);
    }

    /// <summary>+modifier(description : String) – extend « Modifier une déclaration ».</summary>
    /// <param name="description">Nouvelle description.</param>
    public void Modifier(string description) => Description = description;

    /// <summary>+annuler() – extend « Annuler une déclaration ».</summary>
    public void Annuler() => Statut = StatutDeclaration.Annulee;

    /// <summary>+fermer() – l'objet a été remis (séquence S4).</summary>
    public void Fermer() => Statut = StatutDeclaration.Fermee;

    /// <inheritdoc />
    public override string ToString() => $"{Numero} – {Categorie}, {Couleur} ({Statut})";
}
