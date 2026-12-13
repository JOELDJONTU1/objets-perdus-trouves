namespace ObjetsPerdus.Modeles;

// Classe Remise du diagramme de classes.
// Responsable : Joel – SCRUM-10 (structure commune)

/// <summary>Remise : trace de la remise d'un objet à son propriétaire.</summary>
public class Remise
{
    /// <summary>-dateRemise : Date</summary>
    public DateTime DateRemise { get; } = DateTime.Today;
    /// <summary>-pieceVerifiee : String</summary>
    public string PieceVerifiee { get; }

    /// <summary>Association « effectuée par » vers AgentSecurite (multiplicité 1).</summary>
    public AgentSecurite Agent { get; }
    /// <summary>Association « bénéficiaire » vers Etudiant (multiplicité 1).</summary>
    public Etudiant Etudiant { get; }
    /// <summary>Association vers ObjetTrouve (un objet est remis au plus une fois : 0..1).</summary>
    public ObjetTrouve Objet { get; }

    /// <summary>Message «create» créer(agent, e, o) de la séquence S4.</summary>
    /// <param name="agent">L'agent qui remet l'objet.</param>
    /// <param name="e">L'étudiant qui le reçoit.</param>
    /// <param name="o">L'objet rendu.</param>
    /// <param name="pieceVerifiee">La pièce d'identité vérifiée.</param>
    public Remise(AgentSecurite agent, Etudiant e, ObjetTrouve o, string pieceVerifiee)
    {
        Agent = agent;
        Etudiant = e;
        Objet = o;
        PieceVerifiee = pieceVerifiee;
    }

    /// <summary>+getResume() : String</summary>
    /// <returns>Un résumé de la remise.</returns>
    public string GetResume() =>
        $"{Objet.Numero} remis à {Etudiant.Nom} par {Agent.Nom} le {DateRemise:yyyy-MM-dd} ({PieceVerifiee})";
}
