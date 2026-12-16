using ObjetsPerdus.Donnees;
using ObjetsPerdus.Modeles;

namespace ObjetsPerdus.Services;

// Jira SCRUM-42 : « En tant qu'étudiant, je veux me connecter avec mon courriel
// du collège afin d'accéder à mon espace personnel. »
// Sous-tâche SCRUM-44 : valider le courriel du collège.
// DCU 1 : cas « S'authentifier » ; classe Utilisateur : seConnecter(courriel, motDePasse).
// Responsable : Franklin

/// <summary>Connexion des étudiants avec leur courriel du collège.</summary>
public class ConnexionEtudiant
{
    /// <summary>Domaine obligatoire des courriels étudiants.</summary>
    public const string DomaineCollege = "@collegelacite.ca";

    private readonly BaseDeDonnees _bd;

    /// <summary>Crée le service de connexion.</summary>
    /// <param name="bd">Base contenant les comptes.</param>
    public ConnexionEtudiant(BaseDeDonnees bd) => _bd = bd;

    /// <summary>SCRUM-44 : vérifie que le courriel appartient au domaine du collège.</summary>
    /// <param name="courriel">Courriel saisi.</param>
    /// <returns><c>true</c> si le courriel se termine par le domaine du collège.</returns>
    public static bool EstCourrielDuCollege(string courriel) =>
        courriel.EndsWith(DomaineCollege, StringComparison.OrdinalIgnoreCase);

    /// <summary>Connecte un étudiant à son espace personnel avec <see cref="Utilisateur.SeConnecter"/>.</summary>
    /// <param name="courriel">Courriel du collège.</param>
    /// <param name="motDePasse">Mot de passe.</param>
    /// <param name="etudiant">L'étudiant connecté, ou <c>null</c> en cas d'échec.</param>
    /// <returns>Le message à afficher.</returns>
    public string Connecter(string courriel, string motDePasse, out Etudiant? etudiant)
    {
        etudiant = null;

        // Seuls les courriels du collège sont acceptés
        if (!EstCourrielDuCollege(courriel))
            return $"Utilisez votre courriel du collège ({DomaineCollege}).";

        var compte = _bd.Utilisateurs.OfType<Etudiant>().FirstOrDefault(e => e.Courriel == courriel);
        if (compte == null || !compte.SeConnecter(courriel, motDePasse))
            return "Identifiants invalides.";

        etudiant = compte;
        return $"Bienvenue {etudiant.Nom} : accès à votre espace personnel.";
    }
}
