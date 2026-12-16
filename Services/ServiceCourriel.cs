namespace ObjetsPerdus.Services;

// Acteur secondaire « Service de courriel » du DCU 3 : système externe qui avise
// l'étudiant. Ligne de vie : Service de courriel de la séquence S3 (message asynchrone 8).
// Responsable : Franklin

/// <summary>Système externe d'envoi de courriels (simulé à la console).</summary>
public class ServiceCourriel
{
    /// <summary>Historique des avis envoyés (destinataire, numéro de déclaration).</summary>
    public List<(string Courriel, string NumeroDeclaration)> Envoyes { get; } = new();

    /// <summary>
    /// envoyerAvis(courriel, numeroDeclaration) – message asynchrone de la séquence S3 :
    /// la page n'attend pas de réponse.
    /// </summary>
    /// <param name="courriel">Courriel de l'étudiant.</param>
    /// <param name="numeroDeclaration">Numéro de sa déclaration.</param>
    public void EnvoyerAvis(string courriel, string numeroDeclaration)
    {
        Envoyes.Add((courriel, numeroDeclaration));
        Console.WriteLine($"   [courriel → {courriel}] Votre objet ({numeroDeclaration}) a été retrouvé. " +
                          "Passez au bureau de la sécurité avec votre carte étudiante.");
    }
}
