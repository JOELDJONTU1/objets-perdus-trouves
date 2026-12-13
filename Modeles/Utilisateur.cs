using System.Security.Cryptography;
using System.Text;

namespace ObjetsPerdus.Modeles;

// Hiérarchie des utilisateurs du diagramme de classes : Utilisateur (abstraite)
// et ses sous-classes Etudiant, AgentSecurite, Administrateur.
// C'est aussi la généralisation entre acteurs du DCU 1 (docs/uml/01_DCU1...).
// Responsable : Joel – SCRUM-10 (structure commune)

/// <summary>Classe abstraite Utilisateur : données et opérations communes à tous les rôles.</summary>
public abstract class Utilisateur
{
    private string _motDePasseHash; // -motDePasseHash : String (le mot de passe n'est jamais gardé en clair)

    /// <summary>-id : int</summary>
    public int Id { get; }
    /// <summary>-nom : String</summary>
    public string Nom { get; }
    /// <summary>-courriel : String</summary>
    public string Courriel { get; }
    /// <summary>Vrai tant que l'utilisateur est connecté.</summary>
    public bool EstConnecte { get; private set; }
    /// <summary>Faux si un administrateur a désactivé le compte.</summary>
    public bool EstActif { get; internal set; } = true;

    /// <summary>Crée un utilisateur.</summary>
    /// <param name="id">Identifiant unique.</param>
    /// <param name="nom">Nom affiché.</param>
    /// <param name="courriel">Courriel de connexion.</param>
    /// <param name="motDePasse">Mot de passe, transformé en empreinte (hash).</param>
    protected Utilisateur(int id, string nom, string courriel, string motDePasse)
    {
        Id = id;
        Nom = nom;
        Courriel = courriel;
        _motDePasseHash = Hacher(motDePasse);
    }

    /// <summary>+seConnecter(courriel : String, motDePasse : String) : Boolean – cas « S'authentifier ».</summary>
    /// <param name="courriel">Courriel saisi.</param>
    /// <param name="motDePasse">Mot de passe saisi.</param>
    /// <returns><c>true</c> si le courriel et le mot de passe sont corrects et le compte actif.</returns>
    public bool SeConnecter(string courriel, string motDePasse)
    {
        EstConnecte = EstActif
                      && courriel.Equals(Courriel, StringComparison.OrdinalIgnoreCase)
                      && Hacher(motDePasse) == _motDePasseHash;
        return EstConnecte;
    }

    /// <summary>+seDeconnecter() – cas « Se déconnecter ».</summary>
    public void SeDeconnecter() => EstConnecte = false;

    /// <summary>+reinitialiserMotDePasse(courriel : String) – extend « Réinitialiser son mot de passe ».</summary>
    /// <param name="courriel">Courriel du compte.</param>
    /// <returns>Le mot de passe temporaire, ou <c>null</c> si le courriel ne correspond pas.</returns>
    public string? ReinitialiserMotDePasse(string courriel)
    {
        if (!courriel.Equals(Courriel, StringComparison.OrdinalIgnoreCase)) return null;
        var temporaire = "Tmp-" + Random.Shared.Next(1000, 9999);
        _motDePasseHash = Hacher(temporaire);
        return temporaire;
    }

    private static string Hacher(string texte) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(texte)));

    /// <inheritdoc />
    public override string ToString() => Nom;
}

/// <summary>Etudiant : déclare ses pertes et récupère ses objets.</summary>
public class Etudiant : Utilisateur
{
    private readonly List<DeclarationPerte> _declarations = new(); // association « déclare » (1 – 0..*)

    /// <summary>-numeroEtudiant : String (c'est le numéro inscrit sur la carte étudiante).</summary>
    public string NumeroEtudiant { get; }

    /// <summary>Crée un étudiant.</summary>
    /// <param name="id">Identifiant unique.</param>
    /// <param name="nom">Nom affiché.</param>
    /// <param name="courriel">Courriel du collège.</param>
    /// <param name="motDePasse">Mot de passe.</param>
    /// <param name="numeroEtudiant">Numéro étudiant (carte).</param>
    public Etudiant(int id, string nom, string courriel, string motDePasse, string numeroEtudiant)
        : base(id, nom, courriel, motDePasse) => NumeroEtudiant = numeroEtudiant;

    /// <summary>+consulterDeclarations() : List – déclarations faites par l'étudiant.</summary>
    /// <returns>Ses déclarations, de la plus récente à la plus ancienne.</returns>
    public List<DeclarationPerte> ConsulterDeclarations() =>
        _declarations.OrderByDescending(d => d.DateDeclaration).ToList();

    /// <summary>Relie une nouvelle déclaration à son auteur (appelé à sa création).</summary>
    /// <param name="declaration">La déclaration créée.</param>
    internal void AjouterDeclaration(DeclarationPerte declaration) => _declarations.Add(declaration);

    /// <summary>+correspondA(numCarte : String) : Boolean – message 5 de la séquence S4.</summary>
    /// <param name="numCarte">Numéro lu sur la carte présentée.</param>
    /// <returns><c>true</c> si la carte est celle de l'étudiant.</returns>
    public bool CorrespondA(string numCarte) => numCarte == NumeroEtudiant;
}

/// <summary>AgentSecurite : catalogue, valide et remet les objets.</summary>
public class AgentSecurite : Utilisateur
{
    /// <summary>-matricule : String</summary>
    public string Matricule { get; }

    /// <summary>Crée un agent de sécurité.</summary>
    /// <param name="id">Identifiant unique.</param>
    /// <param name="nom">Nom affiché.</param>
    /// <param name="courriel">Courriel professionnel.</param>
    /// <param name="motDePasse">Mot de passe.</param>
    /// <param name="matricule">Matricule de l'agent.</param>
    public AgentSecurite(int id, string nom, string courriel, string motDePasse, string matricule)
        : base(id, nom, courriel, motDePasse) => Matricule = matricule;

    /// <summary>+consulterCorrespondancesEnAttente() : List</summary>
    /// <param name="toutes">Les correspondances connues du système.</param>
    /// <returns>Celles qui attendent encore la décision d'un agent.</returns>
    public List<Correspondance> ConsulterCorrespondancesEnAttente(IEnumerable<Correspondance> toutes) =>
        toutes.Where(c => c.Statut == StatutCorrespondance.Proposee).ToList();
}

/// <summary>Administrateur : gère les comptes (DCU 4).</summary>
public class Administrateur : Utilisateur
{
    /// <summary>-niveauAcces : int</summary>
    public int NiveauAcces { get; }

    /// <summary>Crée un administrateur.</summary>
    /// <param name="id">Identifiant unique.</param>
    /// <param name="nom">Nom affiché.</param>
    /// <param name="courriel">Courriel.</param>
    /// <param name="motDePasse">Mot de passe.</param>
    /// <param name="niveauAcces">Niveau d'accès.</param>
    public Administrateur(int id, string nom, string courriel, string motDePasse, int niveauAcces = 1)
        : base(id, nom, courriel, motDePasse) => NiveauAcces = niveauAcces;

    /// <summary>+creerCompteAgent(nom : String, courriel : String) : AgentSecurite – « Gérer les comptes des agents ».</summary>
    /// <param name="nom">Nom de l'agent.</param>
    /// <param name="courriel">Courriel de l'agent.</param>
    /// <returns>Le nouveau compte, avec un mot de passe à réinitialiser.</returns>
    public AgentSecurite CreerCompteAgent(string nom, string courriel) =>
        new(Random.Shared.Next(100, 999), nom, courriel, Guid.NewGuid().ToString(), "AG-" + Random.Shared.Next(10, 99));

    /// <summary>+desactiverCompte(u : Utilisateur)</summary>
    /// <param name="u">Le compte à désactiver.</param>
    public void DesactiverCompte(Utilisateur u) => u.EstActif = false;
}
