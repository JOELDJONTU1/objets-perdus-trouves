using ObjetsPerdus.Donnees;
using ObjetsPerdus.Modeles;

namespace ObjetsPerdus.Services;

// Jira SCRUM-10 : « En tant qu'agent de sécurité, je veux me connecter avec mes
// identifiants afin que seul le personnel autorisé puisse gérer le catalogue. »
// Sous-tâche SCRUM-13 : gérer les erreurs (identifiants invalides, accès refusé).
// DCU 1 : cas « S'authentifier » ; classe Utilisateur : seConnecter(courriel, motDePasse).
// Responsable : Joel

/// <summary>Connexion des agents de sécurité.</summary>
public class ConnexionAgent
{
    private readonly BaseDeDonnees _bd;

    /// <summary>Crée le service de connexion.</summary>
    /// <param name="bd">Base contenant les comptes.</param>
    public ConnexionAgent(BaseDeDonnees bd) => _bd = bd;

    /// <summary>Connecte un agent avec <see cref="Utilisateur.SeConnecter"/>.</summary>
    /// <param name="courriel">Courriel saisi.</param>
    /// <param name="motDePasse">Mot de passe saisi.</param>
    /// <param name="agent">L'agent connecté, ou <c>null</c> en cas d'échec.</param>
    /// <returns>Le message à afficher.</returns>
    public string Connecter(string courriel, string motDePasse, out AgentSecurite? agent)
    {
        agent = null;
        var compte = _bd.Utilisateurs.FirstOrDefault(u => u.Courriel == courriel);

        // SCRUM-13 : identifiants invalides
        if (compte == null || !compte.SeConnecter(courriel, motDePasse))
            return "Identifiants invalides.";

        // SCRUM-13 : accès refusé si le compte n'est pas celui d'un agent
        if (compte is not AgentSecurite trouve)
            return "Accès refusé : réservé au personnel de sécurité.";

        agent = trouve;
        return $"Bienvenue {agent.Nom} : accès au catalogue autorisé.";
    }
}
