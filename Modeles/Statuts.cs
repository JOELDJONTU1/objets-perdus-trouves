namespace ObjetsPerdus.Modeles;

// Les 3 énumérations du diagramme de classes (docs/uml/05_Diagramme_de_classes.png).
// Responsable : Joel – SCRUM-10 (structure commune)

/// <summary>«enumeration» StatutDeclaration du diagramme de classes.</summary>
public enum StatutDeclaration
{
    /// <summary>En attente d'une correspondance.</summary>
    Ouverte,
    /// <summary>Une correspondance a été trouvée : un agent vérifie.</summary>
    EnVerification,
    /// <summary>L'objet a été remis à l'étudiant.</summary>
    Fermee,
    /// <summary>Annulée par l'étudiant.</summary>
    Annulee
}

/// <summary>«enumeration» StatutObjet du diagramme de classes.</summary>
public enum StatutObjet
{
    /// <summary>Au bureau de la sécurité.</summary>
    EnStock,
    /// <summary>Une correspondance a été validée.</summary>
    Reserve,
    /// <summary>Rendu à son propriétaire.</summary>
    Remis,
    /// <summary>Non réclamé après 60 jours.</summary>
    Archive
}

/// <summary>«enumeration» StatutCorrespondance du diagramme de classes.</summary>
public enum StatutCorrespondance
{
    /// <summary>Créée par le moteur, en attente d'un agent.</summary>
    Proposee,
    /// <summary>Confirmée par un agent.</summary>
    Validee,
    /// <summary>Refusée par un agent.</summary>
    Rejetee
}
