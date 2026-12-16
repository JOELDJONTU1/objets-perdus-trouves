using ObjetsPerdus.Donnees;
using ObjetsPerdus.Modeles;
using ObjetsPerdus.Services;

namespace ObjetsPerdus.Ecrans;

// Jira SCRUM-47 : « En tant qu'agent de sécurité, je veux valider une correspondance
// proposée par le système afin d'aviser l'étudiant que son objet a été retrouvé. »
// DCU 3 : « Valider une correspondance », associé à l'acteur Service de courriel.
// Diagramme de séquence S3 – docs/uml/08_Sequence_S3_Valider_correspondance.png
// (ligne de vie : PageCorrespondances).
// Responsable : Franklin

/// <summary>PageCorrespondances : l'agent traite les correspondances proposées (séquence S3).</summary>
public class PageCorrespondances
{
    private readonly BaseDeDonnees _bd;
    private readonly ServiceCourriel _courriel;   // ligne de vie : Service de courriel
    private readonly AgentSecurite _agent;        // acteur : Agent de sécurité (connecté)

    /// <summary>Crée la page des correspondances.</summary>
    /// <param name="bd">La base de données.</param>
    /// <param name="courriel">Le service de courriel (acteur secondaire).</param>
    /// <param name="agent">L'agent connecté.</param>
    public PageCorrespondances(BaseDeDonnees bd, ServiceCourriel courriel, AgentSecurite agent)
    {
        _bd = bd;
        _courriel = courriel;
        _agent = agent;
    }

    /// <summary>Message 1 : listerEnAttente – appelle consulterCorrespondancesEnAttente() de l'agent.</summary>
    /// <returns>Les correspondances au statut « Proposee ».</returns>
    public List<Correspondance> ListerEnAttente() =>
        _agent.ConsulterCorrespondancesEnAttente(_bd.Correspondances);

    /// <summary>Message 3 : selectionner(c) – affiche la photo et la description à comparer.</summary>
    /// <param name="c">La correspondance choisie.</param>
    /// <returns>Le texte affiché (4 : photo et description).</returns>
    public string Selectionner(Correspondance c)
    {
        var photo = c.Objet.Photos.Count > 0 ? c.Objet.Photos[0].Afficher() : "[aucune photo]";
        return $"Déclaré : « {c.Declaration.Description} » | Trouvé : « {c.Objet.Description} » {photo}";
    }

    /// <summary>Fragment alt [même objet] – message 5 : valider(c).</summary>
    /// <param name="c">La correspondance confirmée par l'agent.</param>
    /// <returns>Le message affiché à l'agent.</returns>
    public string Valider(Correspondance c)
    {
        c.Valider();                                                         // 6 : valider()
        c.Objet.Reserver();                                                  // 7 : reserver()
        _courriel.EnvoyerAvis(c.GetDeclarant().Courriel, c.Declaration.Numero); // 8 : asynchrone
        return "Correspondance validée.";                                    // 9
    }

    /// <summary>Fragment alt [objet différent] – message 10 : rejeter(c). La déclaration reste ouverte.</summary>
    /// <param name="c">La correspondance refusée par l'agent.</param>
    /// <returns>Le message affiché à l'agent.</returns>
    public string Rejeter(Correspondance c)
    {
        c.Rejeter();                                                         // 11 : rejeter()
        if (c.Declaration.Statut == StatutDeclaration.EnVerification)
            c.Declaration.Statut = StatutDeclaration.Ouverte;
        return "Correspondance rejetée.";                                    // 12
    }
}
