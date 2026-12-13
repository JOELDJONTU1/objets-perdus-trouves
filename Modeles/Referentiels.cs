namespace ObjetsPerdus.Modeles;

// Listes de référence du diagramme de classes : Categorie et Lieu
// (gérées par l'administrateur, DCU 4 « Gérer les catégories » et « Gérer les lieux »).
// Responsable : Joel – SCRUM-10 (structure commune)

/// <summary>Categorie : catégorie d'objet (Électronique, Vêtements…).</summary>
public class Categorie
{
    /// <summary>-id : int</summary>
    public int Id { get; }
    /// <summary>-libelle : String</summary>
    public string Libelle { get; private set; }

    /// <summary>Crée une catégorie.</summary>
    /// <param name="id">Identifiant.</param>
    /// <param name="libelle">Libellé affiché.</param>
    public Categorie(int id, string libelle)
    {
        Id = id;
        Libelle = libelle;
    }

    /// <summary>+renommer(libelle : String)</summary>
    /// <param name="libelle">Nouveau libellé.</param>
    public void Renommer(string libelle) => Libelle = libelle;

    /// <inheritdoc />
    public override string ToString() => Libelle;
}

/// <summary>Lieu : endroit du campus.</summary>
public class Lieu
{
    /// <summary>-id : int</summary>
    public int Id { get; }
    /// <summary>-nom : String</summary>
    public string Nom { get; }
    /// <summary>-batiment : String</summary>
    public string Batiment { get; }

    /// <summary>Crée un lieu.</summary>
    /// <param name="id">Identifiant.</param>
    /// <param name="nom">Nom du lieu (Cafétéria…).</param>
    /// <param name="batiment">Bâtiment.</param>
    public Lieu(int id, string nom, string batiment)
    {
        Id = id;
        Nom = nom;
        Batiment = batiment;
    }

    /// <summary>+getDescription() : String</summary>
    /// <returns>Le lieu et son bâtiment, par exemple « Cafétéria (Pavillon A) ».</returns>
    public string GetDescription() => $"{Nom} ({Batiment})";

    /// <inheritdoc />
    public override string ToString() => Nom;
}
