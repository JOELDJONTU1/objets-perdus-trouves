using ObjetsPerdus.Donnees;
using ObjetsPerdus.Modeles;

namespace ObjetsPerdus.Ecrans;

// Jira SCRUM-48 : « En tant qu'agent de sécurité, je veux remettre un objet après avoir
// vérifié la carte étudiante afin de le rendre à son vrai propriétaire. »
// DCU 3 : « Remettre un objet ».
// Diagramme de séquence S4 – docs/uml/09_Sequence_S4_Remettre_objet.png (ligne de vie : EcranRemise).
// Responsable : Franklin

/// <summary>EcranRemise : l'agent rend un objet à son propriétaire (séquence S4).</summary>
public class EcranRemise
{
    private readonly BaseDeDonnees _bd;
    private readonly AgentSecurite _agent;   // acteur : Agent de sécurité (connecté)
    private Correspondance? _c;              // ligne de vie c : Correspondance
    private Etudiant? _e;                    // ligne de vie e : Etudiant

    /// <summary>Crée l'écran de remise pour l'agent connecté.</summary>
    /// <param name="bd">La base de données.</param>
    /// <param name="agent">L'agent qui remet l'objet.</param>
    public EcranRemise(BaseDeDonnees bd, AgentSecurite agent)
    {
        _bd = bd;
        _agent = agent;
    }

    /// <summary>Message 1 : rechercher(numeroDeclaration) – retrouve la correspondance validée.</summary>
    /// <param name="numeroDeclaration">Numéro donné par l'étudiant, par exemple « D-0001 ».</param>
    /// <returns>Le message affiché à l'agent.</returns>
    public string Rechercher(string numeroDeclaration)
    {
        _c = _bd.Correspondances.FirstOrDefault(c => c.Declaration.Numero == numeroDeclaration
                                                  && c.Statut == StatutCorrespondance.Validee);
        if (_c == null)
            return "Aucune correspondance validée pour ce numéro.";
        _e = _c.GetDeclarant();                                             // 2 : getDeclarant, 3 : e
        return $"Déclarant : {_e.Nom}. Demandez sa carte étudiante.";
    }

    /// <summary>Message 4 : verifierCarte(numCarte), puis fragment alt sur le résultat.</summary>
    /// <param name="numCarte">Numéro lu sur la carte présentée.</param>
    /// <returns>Le message affiché à l'agent.</returns>
    public string VerifierCarte(string numCarte)
    {
        if (_c == null || _e == null)
            return "Recherchez d'abord la déclaration.";

        bool valide = _e.CorrespondA(numCarte);                             // 5 : correspondA, 6 : valide

        // Fragment alt – [valide = faux] : rien n'est enregistré
        if (!valide)
            return "Remise refusée : la carte ne correspond pas au déclarant."; // 10

        // Fragment alt – [valide = vrai]
        var remise = new Remise(_agent, _e, _c.Objet, $"carte étudiante {numCarte}"); // 7 : «create»
        _bd.Remises.Add(remise);
        _c.Objet.MarquerRemis();                                            // 8 : marquerRemis
        _c.Declaration.Fermer();
        return "Remise enregistrée : " + remise.GetResume();                // 9
    }
}
