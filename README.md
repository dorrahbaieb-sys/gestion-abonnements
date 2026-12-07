# Gestion des Abonnements — Application Desktop WinForms (.NET)

## 1. Présentation de l'application

**Gestion des Abonnements** est une application de bureau développée en **C# (.NET Windows Forms)** permettant à un utilisateur de centraliser, suivre et maîtriser ses dépenses récurrentes (streaming, téléphonie, cloud, salle de sport, logiciels, etc.).

### Fonctionnalités principales
* **Tableau de bord analytique :** Visualisation en temps réel du nombre d'abonnements actifs, du coût total engagé (en DT), du montant cumulé des paiements déjà réglés et de la liste triée des prochains renouvellements.
* **Gestion des catégories (CRUD) :** Création, modification et suppression des catégories de services, avec contrôle d'intégrité référentielle empêchant la suppression d'une catégorie liée à des abonnements existants.
* **Gestion des abonnements (CRUD) :** Enregistrement complet de chaque service (nom, montant, périodicité, date de début, date de prochain renouvellement, statut `Actif` / `Suspendu` / `Résilié` et catégorie associée).
* **Suivi des paiements (CRUD) :** Historisation des règlements effectués par abonnement avec pré-remplissage automatique du montant, suivi du statut (`Payé` / `En attente`) et mise à jour dynamique des indicateurs financiers.

### Architecture & Technologies
* **Interface graphique :** Windows Forms (.NET / C#) avec ergonomie structurée par onglets (`TabControl`) et grilles de données dynamiques (`DataGridView`).
* **Accès aux données (ORM) :** Entity Framework Core (`Microsoft.EntityFrameworkCore.Sqlite`).
* **Base de données :** SQLite embarquée (`abonnements.db`) garantissant une portabilité totale sans serveur externe requis.

---

## 2. Conception UML

### 2.1 Diagramme de classes

```mermaid
classDiagram
    class Categorie {
        +int Id
        +string Nom
        +ICollection~Abonnement~ Abonnements
    }

    class Abonnement {
        +int Id
        +string NomService
        +decimal Montant
        +string Periodicite
        +DateTime DateDebut
        +DateTime DateProchainRenouvellement
        +string Statut
        +int CategorieId
        +Categorie Categorie
        +ICollection~Paiement~ Paiements
    }

    class Paiement {
        +int Id
        +DateTime DatePaiement
        +decimal MontantPaye
        +bool EstPaye
        +int AbonnementId
        +Abonnement Abonnement
    }

    Categorie "1" --> "0..*" Abonnement : catégorise
    Abonnement "1" --> "0..*" Paiement : génère
```

### 2.2 Diagramme de cas d'utilisation

```mermaid
flowchart LR
    Utilisateur(["👤 Utilisateur"])

    subgraph Application ["Système de Gestion des Abonnements"]
        UC1(["Consulter le tableau de bord\n(KPIs & prochains renouvellements)"])
        UC2(["Gérer les catégories\n(Ajouter, Modifier, Supprimer)"])
        UC3(["Gérer les abonnements\n(Ajouter, Modifier, Supprimer)"])
        UC4(["Gérer les paiements\n(Enregistrer, Modifier, Supprimer)"])
        UC5(["Associer un abonnement\nà une catégorie"])
        UC6(["Marquer un paiement\ncomme réglé"])
    end

    Utilisateur --> UC1
    Utilisateur --> UC2
    Utilisateur --> UC3
    Utilisateur --> UC4
    UC3 -.->|« include »| UC5
    UC4 -.->|« extend »| UC6
```

