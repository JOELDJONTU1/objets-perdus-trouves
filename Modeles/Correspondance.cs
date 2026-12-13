namespace ObjetsPerdus.Modeles;

// Classe Correspondance du diagramme de classes.
// Responsable : Joel – SCRUM-10 (structure commune)

/// <summary>
/// Correspondance : rapprochement proposé par le MoteurCorrespondance entre une
/// déclaration et un objet trouvé. Classe à part entière : score, date et statut.
/// </summary>
public class Correspondance
{
    /// <summary>-score : int (de 0 à 5)</summary>
    public int Score { get; }
    /// <summary>-dateProposition : Date</summary>
    public DateTime DateProposition { get; } = DateTime.Today;
    /// <summary>-statut : StatutCorrespondance</summary>
    public StatutCorrespondance Statut { get; private set; } = StatutCorrespondance.Proposee;

    /// <summary>Association « concerne » vers DeclarationPerte (multiplicité 1).</summary>
    public DeclarationPerte Declaration { get; }
    /// <summary>Association « concerne » vers ObjetTrouve (multiplicité 1).</summary>
    public ObjetTrouve Objet { get; }

    /// <summary>Message «create» créer(d, o, score) de la séquence S2.</summary>
    /// <param name="d">La déclaration.</param>
    /// <param name="o">L'objet trouvé.</param>
    /// <param name="score">Le score de ressemblance.</param>
    public Correspondance(DeclarationPerte d, ObjetTrouve o, int score)
    {
        Declaration = d;
        Objet = o;
        Score = score;
    }

    /// <summary>+valider() – message 6 de la séquence S3.</summary>
    public void Valider() => Statut = StatutCorrespondance.Validee;

    /// <summary>+rejeter() – message 11 de la séquence S3.</summary>
    public void Rejeter() => Statut = StatutCorrespondance.Rejetee;

    /// <summary>+getDeclarant() : Etudiant – message 2 de la séquence S4.</summary>
    /// <returns>L'étudiant qui a déclaré la perte.</returns>
    public Etudiant GetDeclarant() => Declaration.Etudiant;

    /// <inheritdoc />
    public override string ToString() =>
        $"{Declaration.Numero} ↔ {Objet.Numero} (score {Score}/5, {Statut})";
}
