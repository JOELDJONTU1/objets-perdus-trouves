using ObjetsPerdus.Donnees;
using ObjetsPerdus.Modeles;

namespace ObjetsPerdus.Ecrans;

// Jira SCRUM-18 : « En tant qu'étudiant, je veux consulter la liste et l'état de
// mes déclarations afin de savoir si mon objet a été retrouvé. »
// Sous-tâches : SCRUM-26 (mes déclarations), SCRUM-31 (afficher l'état).
// DCU 2 : « Consulter ses déclarations ».
// Classe Etudiant : consulterDeclarations().
// Responsable : Dan Florentino

/// <summary>Espace personnel de l'étudiant : suivi de ses déclarations.</summary>
public class EspaceEtudiant
{
    private readonly BaseDeDonnees _bd;
    private readonly Etudiant _etudiant;   // acteur : Étudiant (connecté)

    /// <summary>Crée l'espace de l'étudiant connecté.</summary>
    /// <param name="bd">La base de données.</param>
    /// <param name="etudiant">L'étudiant connecté.</param>
    public EspaceEtudiant(BaseDeDonnees bd, Etudiant etudiant)
    {
        _bd = bd;
        _etudiant = etudiant;
    }

    /// <summary>SCRUM-26 : liste les déclarations de l'étudiant avec consulterDeclarations().</summary>
    /// <returns>Ses déclarations, de la plus récente à la plus ancienne.</returns>
    public List<DeclarationPerte> MesDeclarations() =>
        _etudiant.ConsulterDeclarations().OrderByDescending(d => d.DatePerte).ToList();

    /// <summary>
    /// SCRUM-31 : état affiché, « En recherche », « Correspondance trouvée », « Remis »
    /// ou « Annulée ». L'étudiant ne voit pas le catalogue, seulement cet état.
    /// </summary>
    /// <param name="d">La déclaration à afficher.</param>
    /// <returns>Le libellé de l'état.</returns>
    public string EtatAffiche(DeclarationPerte d)
    {
        if (d.Statut == StatutDeclaration.Fermee) return "Remis";
        if (d.Statut == StatutDeclaration.Annulee) return "Annulée";

        bool validee = _bd.Correspondances.Any(c => c.Declaration == d
                                                 && c.Statut == StatutCorrespondance.Validee);
        return validee ? "Correspondance trouvée" : "En recherche";
    }
}
