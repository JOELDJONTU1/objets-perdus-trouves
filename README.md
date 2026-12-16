# Système centralisé des objets perdus et trouvés

> Application console C# qui gère les objets perdus et trouvés du campus : déclarations de perte, catalogue des objets trouvés, correspondances automatiques et remise sécurisée.

Projet d'équipe du cours **IFM30742 – Analyse et conception de systèmes** (Collège La Cité), **sujet 8**.

## Description

Sur le campus, les objets trouvés sont rapportés au bureau de la sécurité, mais les étudiants qui les ont perdus ne savent pas toujours où s'adresser. Ce projet propose un système centralisé :

- les **agents de sécurité** enregistrent les objets trouvés, avec une photo et une catégorie ;
- les **étudiants** déclarent leurs pertes et suivent l'état de leurs déclarations ;
- le **système** compare automatiquement les déclarations et les objets, et propose des correspondances ;
- un **agent** valide la correspondance, avise l'étudiant et lui remet l'objet après avoir vérifié sa carte étudiante.

Le projet traverse les trois unités du cours :

| Unité | Travail réalisé | Outil |
|---|---|---|
| UA1 | Planification Scrum : epics, user stories, sous-tâches, sprints | Jira (projet SCRUM) |
| UA2 | Modélisation : 4 DCU, diagramme de classes, 5 diagrammes de séquence | StarUML |
| UA3 | Implémentation, travail collaboratif et documentation | C#, Git, GitHub |

## Problématique

Comment permettre à un étudiant de **retrouver rapidement un objet perdu sur le campus**, tout en garantissant que **l'objet est rendu à son vrai propriétaire** et sans exposer le catalogue des objets trouvés aux fausses réclamations ?

## Objectifs et fonctionnalités

| Fonctionnalité | Acteur |
|---|---|
| Connexion des agents (accès au catalogue réservé au personnel) | Agent de sécurité |
| Connexion des étudiants avec le courriel du collège | Étudiant |
| Déclaration d'une perte, avec vérification des champs obligatoires | Étudiant |
| Consultation de l'état de ses déclarations, modification et annulation | Étudiant |
| Enregistrement d'un objet trouvé, avec photo facultative | Agent de sécurité |
| Recherche et filtres du catalogue (catégorie, lieu, date, mot-clé) | Agent de sécurité |
| Recherche automatique des correspondances, avec un score de 0 à 5 | Système |
| Validation d'une correspondance et avis par courriel | Agent, Service de courriel |
| Remise de l'objet après vérification de la carte étudiante | Agent de sécurité |
| Archivage des objets non réclamés après 60 jours | Agent de sécurité |

**Règles retenues lors de la conception** : les étudiants ne voient pas le catalogue ; le système propose les correspondances, mais seul un agent les valide.

## Architecture et composants

Le code reprend la structure des diagrammes de l'UA2 :

| Dossier | Rôle | Lien avec la conception |
|---|---|---|
| `Modeles/` | Classes métier : `Utilisateur` (abstraite), `Etudiant`, `AgentSecurite`, `Administrateur`, `DeclarationPerte`, `ObjetTrouve`, `Photo`, `Correspondance`, `Remise`, `Categorie`, `Lieu`, les énumérations de statuts | **Diagramme de classes** : héritage, composition `ObjetTrouve ◆ Photo`, associations |
| `Ecrans/` | Objets d'interface : `PageDeclaration` (S1), `PageObjetTrouve` (S2), `PageCorrespondances` (S3), `EcranRemise` (S4), `PageStock` (S5), `EspaceEtudiant` | **Lignes de vie** des diagrammes de séquence |
| `Services/` | Connexion, catalogue, `MoteurCorrespondance`, `ServiceCourriel` | Cas inclus « Rechercher des correspondances », acteur secondaire « Service de courriel » |
| `Donnees/` | `BaseDeDonnees` simulée en mémoire | Classe `BaseDeDonnees` (associations « conserve ») et ligne de vie `:BaseDeDonnees` des séquences S1, S2 et S5 |

Les diagrammes de l'UA2 (cas d'utilisation, classes, séquences S1 à S5) sont dans le dossier [`docs/uml/`](docs/uml/). Le diagramme de classes et les séquences S1 et S2 ont été mis à jour à l'UA3 pour ajouter la `BaseDeDonnees` (enregistrement de la déclaration et de l'objet), comme demandé lors de la revue de l'UA2.

## Technologies utilisées

- **C# 12** et **.NET 8** (application console, aucune bibliothèque externe)
- **Git** et **GitHub** : branches, commits, pull requests, revues de code
- **Visual Studio Code** (extension C# Dev Kit) ou **Visual Studio 2022**
- Conception : **Jira** (UA1) et **StarUML** (UA2)

## Méthodologie Agile / Scrum

Le projet a été planifié avec Scrum dans Jira (UA1) : 2 epics (*Gestion des déclarations de perte*, *Gestion des objets trouvés*), des user stories avec priorités et story points, et 2 sprints. À l'UA3, les stories SCRUM-47, SCRUM-48 et SCRUM-49 ont été ajoutées pour couvrir les séquences S3, S4 et S5 modélisées à l'UA2. À l'UA3, **chaque user story est développée sur sa propre branche Git**, dont le nom commence par la clé Jira (par exemple `feature/SCRUM-29-declarer-perte`). Chaque commit et chaque pull request reprennent aussi cette clé, puis la pull request est relue par un autre membre avant d'être fusionnée dans `main`.

## Traçabilité Jira → UML → code → GitHub

| Story Jira | Diagramme (UA2) | Code (UA3) | Branche | Responsable |
|---|---|---|---|---|
| SCRUM-10 Connexion des agents | DCU 1 « S'authentifier », diagramme de classes | `Modeles/*`, `Utilisateur.SeConnecter()`, `ConnexionAgent`, `BaseDeDonnees` | `feature/SCRUM-10-structure` | Joel |
| SCRUM-29 Déclarer une perte | **Séquence S1** | `PageDeclaration.ValiderChamps()`, `Declarer()` ; `BaseDeDonnees.EnregistrerDeclaration()` | `feature/SCRUM-29-declarer-perte` | Cedric |
| SCRUM-20 Enregistrer un objet trouvé | **Séquence S2** | `PageObjetTrouve.EnregistrerObjet()`, `JoindrePhoto()` ; `ObjetTrouve.AjouterPhoto()` | `feature/SCRUM-20-enregistrer-objet` | Pharonah |
| SCRUM-19 Rechercher et filtrer les objets | DCU 3 « Consulter le catalogue » ; `rechercher(d)`, `rechercher(o)` et `calculerScore(d, o)` des séquences S1 et S2 | `CatalogueObjets.Rechercher()`, `MoteurCorrespondance` | `feature/SCRUM-19-recherche-objets` | Oriole |
| SCRUM-18 Consulter mes déclarations | DCU 2 « Consulter ses déclarations » + extend « Modifier » et « Annuler » | `EspaceEtudiant` ; `Etudiant.ConsulterDeclarations()` | `feature/SCRUM-18-mes-declarations` | Dan Florentino |
| SCRUM-42 Connexion des étudiants | DCU 1 « S'authentifier » | `ConnexionEtudiant` | `feature/SCRUM-42-connexion-etudiant` | Franklin |
| SCRUM-47 Valider une correspondance | **Séquence S3** | `PageCorrespondances.ListerEnAttente()`, `Selectionner()`, `Valider()`, `Rejeter()` ; `ServiceCourriel.EnvoyerAvis()` | `feature/SCRUM-47-valider-remettre` | Franklin |
| SCRUM-48 Remettre un objet | **Séquence S4** | `EcranRemise.Rechercher()`, `VerifierCarte()` ; `Etudiant.CorrespondA()` | (même branche) | Franklin |
| SCRUM-49 Archiver les objets non réclamés | **Séquence S5** | `PageStock.ArchiverNonReclames()` ; `BaseDeDonnees.ListerNonReclames()` | `feature/SCRUM-49-archivage-documentation` | Joel |

Les fragments des diagrammes de séquence sont repérés en commentaire dans le code, au bon endroit : `alt`, `opt`, `loop`, `«create»` et le message asynchrone. Les messages des diagrammes portent le même nom que les méthodes : `rechercher(d)` et `rechercher(o)` sont deux surcharges de `Rechercher()`, `correspondA()` devient `CorrespondA()`, `listerNonReclames(60)` devient `ListerNonReclames(60)`, etc. Les numéros des messages (1, 2, 3…) sont repris en commentaire à côté de la ligne qui les réalise.

## Structure du projet

```text
objets-perdus-trouves/
├── Modeles/                 # classes du diagramme de classes
├── Ecrans/                  # objets d'interface des diagrammes de séquence
├── Services/                # connexion, catalogue, moteur de correspondance, courriel
├── Donnees/                 # base de données simulée
├── docs/uml/                # les 10 diagrammes de l'UA2 (DCU 1 à 4, classes, séquences S1 à S5)
├── Program.cs               # démonstration de toutes les stories et des scénarios S1 à S5
├── ObjetsPerdus.csproj      # projet .NET 8
├── .gitignore               # exclut bin/ et obj/
└── README.md
```

## Installation

1. Installer le **SDK .NET 8** : <https://dotnet.microsoft.com/download/dotnet/8.0>
2. Vérifier l'installation : `dotnet --version`
3. Cloner le dépôt :
   ```bash
   git clone https://github.com/<utilisateur>/objets-perdus-trouves.git
   cd objets-perdus-trouves
   ```

## Exécution

```bash
dotnet run
```

Le programme déroule les stories dans l'ordre du fil rouge de la conception : Awa perd son téléphone à la cafétéria, l'agent Marc le retrouve, valide la correspondance et le lui remet, puis un objet non réclamé est archivé.

### Démonstration (extrait de la sortie)

```text
=== SCRUM-10 et SCRUM-42 – Connexion (DCU 1) ===
Identifiants invalides.
Bienvenue Marc : accès au catalogue autorisé.
Utilisez votre courriel du collège (@collegelacite.ca).
Bienvenue Awa : accès à votre espace personnel.

=== S1 (SCRUM-29) – Awa déclare la perte de son téléphone ===
Champ manquant : description
Déclaration enregistrée : numéro D-0001.

=== S2 (SCRUM-20) – Marc enregistre le téléphone trouvé ===
Erreur : la catégorie et le lieu sont obligatoires.
Objet enregistré : numéro O-0001 (1 photo). 1 correspondance(s) à valider.

=== S3 (SCRUM-47) – Marc valide la correspondance ===
   [courriel → awa@collegelacite.ca] Votre objet (D-0001) a été retrouvé. ...
Correspondance validée.
   État vu par Awa : Correspondance trouvée

=== S4 (SCRUM-48) – Awa récupère son téléphone ===
Déclarant : Awa. Demandez sa carte étudiante.
Remise refusée : la carte ne correspond pas au déclarant.
Remise enregistrée : O-0001 remis à Awa par Marc le 2026-12-12 (carte étudiante 2750001)
   État vu par Awa : Remis
```

## Documentation du code

Chaque classe, propriété et méthode publique porte des **commentaires XML** (`/// <summary>`, `<param>`, `<returns>`). Le projet génère automatiquement le fichier de documentation `ObjetsPerdus.xml` à la compilation (`GenerateDocumentationFile`). Ce fichier peut ensuite servir à produire un site de documentation avec **DocFX**. Chaque fichier commence aussi par un commentaire qui le relie à sa story Jira et à son diagramme.

## Méthode de travail avec Git et GitHub

- `main` reste stable : **une branche par story**, et aucun travail directement sur `main`.
- **Au moins deux commits** par membre, avec la clé Jira et un message explicite.
- **Une pull request par branche**, relue par un autre membre (revue de code, commentaires, approbation), puis fusionnée et supprimée.
- L'historique est visible dans **Insights → Network**, **Insights → Contributors** et l'onglet **Pull requests**.

## Limites et suites possibles

- Les données sont en mémoire : une vraie base de données (SQLite) est la prochaine étape.
- L'application est en mode console : les maquettes d'écrans de l'UA1 (SCRUM-21) restent à réaliser.
- Le délai d'archivage (60 jours) et le seuil du score (3 sur 5) sont à confirmer avec le service de sécurité.

## Équipe et contributions

| Membre | Contribution |
|---|---|
| Joel Djontu | Responsable du dépôt ; structure et classes métier (SCRUM-10) ; archivage (SCRUM-49, S5) ; démonstration ; README |
| Cedric | Déclarer une perte (SCRUM-29, séquence S1) |
| Pharonah | Enregistrer un objet trouvé (SCRUM-20, séquence S2) |
| Oriole | Recherche du catalogue et moteur de correspondance (SCRUM-19) |
| Dan Florentino | Consultation, modification et annulation des déclarations (SCRUM-18) |
| Franklin | Connexion étudiante (SCRUM-42) ; validation et remise (SCRUM-47 et SCRUM-48, séquences S3 et S4) |

Enseignante : Naouel Zemmal · Collège La Cité · Automne 2026
