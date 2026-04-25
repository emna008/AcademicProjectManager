# Documentation Complete du Projet

## 1) Vue d'ensemble

Ce projet est une application web académique de **gestion de projets** construite avec:

- **.NET 8**
- **Blazor Server**
- **Entity Framework Core (Code First)**
- **SQL Server / LocalDB**
- **LINQ**
- **Async/Await**
- **Data Annotations**
- **Chart.js**

Objectif principal:

- gérer les **Projects**, **Tasks**, **Members**
- assigner un membre a une tache
- detecter les retards
- fournir un dashboard analytique (KPI + graphiques)

---

## 2) Architecture (Clean Architecture)

La solution suit une separation en 4 couches:

1. **Domain**: modele metier pur (entites, enums)
2. **Application**: contrats (interfaces) + DTOs
3. **Infrastructure**: implementation technique (EF Core, services, seed, DI)
4. **Web (UI)**: presentation Blazor Server (pages, formulaires, navigation, graphiques)

Regle fondamentale:

- La logique metier et calculs KPI sont dans les **services Infrastructure** (via contrats Application).
- La couche UI ne fait que consommer les services.

---

## 3) Structure des dossiers et fichiers

## 3.1 Racine

### `AcademicProjectManager.slnx`

- Fichier solution.
- Regroupe les 4 projets.
- Permet build global et execution multi-projets.

### `README.md`

- Guide d'installation et de lancement rapide.

### `DOCUMENTATION_COMPLETE_PROJET.md`

- Ce document detaille (architecture + fichiers + code + technologies).

---

## 3.2 Projet `AcademicProjectManager.Domain`

Role: modelisation metier pure, sans dependance UI/EF.

### `AcademicProjectManager.Domain.csproj`

- Projet class library `net8.0`.

### `Entities/Project.cs`

- Entite projet.
- Proprietes:
  - `Id`
  - `Name` (Required, max 120)
  - `Description` (optionnel, max 2000)
  - `StartDate`
  - `EndDate` (optionnel)
  - `Tasks` (navigation)

Pourquoi il existe:

- represente l'agregat principal "Project" avec validation de base.

### `Entities/Member.cs`

- Entite membre.
- Propriete importante:
  - `Email` valide + unique cote DB.
- Navigation:
  - `AssignedTasks`

Pourquoi il existe:

- represente la ressource humaine assignable aux taches.

### `Entities/ProjectTask.cs`

- Entite tache.
- Champs:
  - `Title`, `Description`
  - `Status` (`WorkStatus`)
  - `DueDate`
  - `ProjectId` (obligatoire)
  - `MemberId` (optionnel)
- Navigation:
  - `Project`, `Member`

Pourquoi il existe:

- centralise les informations de suivi de travail.

### `Enums/WorkStatus.cs`

- Enum metier:
  - `Todo`
  - `InProgress`
  - `Done`

Pourquoi il existe:

- evite les chaines magic strings et force un statut controle.

### `Class1.cs`

- Placeholder vide/informatif genere initialement par template.
- Peut etre supprime sans impact fonctionnel.

---

## 3.3 Projet `AcademicProjectManager.Application`

Role: contrats de cas d'usage + DTOs.

### `AcademicProjectManager.Application.csproj`

- Class library `net8.0`.
- Reference `Domain`.

### Dossier `Contracts/Dtos`

#### `ProjectDto.cs`

- DTO de transport Projet pour UI/services.
- Porte DataAnnotations pour les formulaires Blazor.

#### `MemberDto.cs`

- DTO membre (Name, Email) avec validation.

#### `TaskDto.cs`

- DTO tache complet pour creation/modification + affichage.
- Ajoute des champs UI utiles:
  - `ProjectName`
  - `MemberName`
  - `IsLate`

#### `TaskFilterDto.cs`

- DTO de filtre recherche:
  - `SearchTitle`
  - `Status`
  - `ProjectId`
  - `MemberId`

#### `DashboardDtos.cs`

- DTOs analytics:
  - `ProjectHealthDto`
  - `MemberPerformanceDto`
  - `StatusChartDto`
  - `DashboardDto` (objet global dashboard)

Pourquoi ces DTOs existent:

- decoupler les entites internes de la forme exposee a l'UI.

### Dossier `Contracts/Services`

#### `IProjectService.cs`
- Contrat CRUD projets async.

#### `IMemberService.cs`
- Contrat CRUD membres async.

#### `ITaskService.cs`
- Contrat CRUD taches + filtres + compteur de retards.

#### `IDashboardService.cs`
- Contrat de calcul des donnees dashboard.

Pourquoi ces interfaces existent:

- inversion de dependance (UI depend d'abstractions, pas d'implementations).

---

## 3.4 Projet `AcademicProjectManager.Infrastructure`

Role: implementation data + logique metier + DI.

### `AcademicProjectManager.Infrastructure.csproj`

- Class library `net8.0`.
- Packages EF Core:
  - `Microsoft.EntityFrameworkCore`
  - `Microsoft.EntityFrameworkCore.SqlServer`
  - `Microsoft.EntityFrameworkCore.Design`

### `Data/AppDbContext.cs`

- DbContext EF Core.
- DbSets:
  - `Projects`
  - `Tasks`
  - `Members`
- Configuration `OnModelCreating`:
  - index unique sur `Member.Email`
  - index `(ProjectId, Status)` sur tasks
  - index `DueDate` sur tasks
  - relation `Task -> Member` avec `SetNull` au delete

Pourquoi il existe:

- mappe les entites vers SQL Server.

### `Data/DbSeeder.cs`

- Cree des donnees initiales si DB vide:
  - membres
  - projets
  - taches

Pourquoi il existe:

- facilite tests/demo immediats sans saisie manuelle.

### `Data/Migrations/20260425141512_InitialCreate.cs`

- Migration initiale auto-generee.
- Cree tables, FK, indexes.

### `Data/Migrations/20260425141512_InitialCreate.Designer.cs`

- Meta EF de la migration initiale.

### `Data/Migrations/AppDbContextModelSnapshot.cs`

- Snapshot du modele EF actuel.
- Utilise par EF pour calculer les migrations futures.

### `Services/ProjectService.cs`

- Implementation `IProjectService`.
- CRUD async.
- Mapping entity <-> DTO.

### `Services/MemberService.cs`

- Implementation `IMemberService`.
- CRUD async.
- normalisation email (`Trim().ToLowerInvariant()`).

### `Services/TaskService.cs`

- Implementation `ITaskService`.
- Filtres LINQ dynamiques:
  - titre
  - status
  - projet
  - membre
- Calcul `IsLate`:
  - `DueDate < Today && Status != Done`

### `Services/DashboardService.cs`

- Implementation `IDashboardService`.
- Calcule:
  - `% completed`
  - `% late`
  - `health score`
  - performance par membre
  - charge (assigned tasks)
  - `PriorityScore` (bonus)

### `DependencyInjection.cs`

- Extension `AddInfrastructure(...)`.
- Enregistre:
  - DbContext SQL Server
  - services metier (`Scoped`)

Pourquoi il existe:

- centraliser toute la config technique Infrastructure.

---

## 3.5 Projet `AcademicProjectManager.Web` (Blazor Server UI)

Role: interface utilisateur.

### `AcademicProjectManager.Web.csproj`

- Projet Blazor web app `net8.0`.
- References vers Application/Infrastructure/Domain.

### `Program.cs`

- Point d'entree application.
- Configure:
  - Razor Components + interactivite server
  - DI Infrastructure
  - static files + antiforgery
- Au startup:
  - applique migrations (`Database.MigrateAsync`)
  - execute seed (`DbSeeder.SeedAsync`)

Pourquoi il existe:

- bootstrap de toute l'application.

### `appsettings.json`

- Configuration globale.
- Contient:
  - `ConnectionStrings:DefaultConnection`
  - logging levels

### `appsettings.Development.json`

- Surcharges configuration pour environnement Development.

### `Components/App.razor`

- "Shell" HTML de l'app.
- Charge CSS + scripts:
  - bootstrap
  - app.css
  - Chart.js CDN
  - `dashboardCharts.js`
- Rend `Routes` en mode `InteractiveServer`.

### `Components/Routes.razor`

- Defini le routeur Blazor.
- RouteView + layout par defaut.

### `Components/_Imports.razor`

- Usings Razor globaux.
- Evite repetition dans chaque composant.

### `Components/Layout/MainLayout.razor`

- Structure de page:
  - sidebar
  - top bar
  - zone contenu

### `Components/Layout/MainLayout.razor.css`

- Styles layout principal (responsive, sticky sidebar, etc.).

### `Components/Layout/NavMenu.razor`

- Menu lateral.
- Liens:
  - Home
  - Projects
  - Tasks
  - Members

### `Components/Layout/NavMenu.razor.css`

- Styles du menu lateral.

### `Components/Pages/Home.razor`

- Dashboard principal.
- Affiche:
  - cards KPI
  - pie chart status
  - bar chart performance membres
  - tableau indicateurs membre
- Consomme `IDashboardService`.
- Utilise JS interop pour dessiner Chart.js.

### `Components/Pages/Projects.razor`

- CRUD projets.
- `EditForm` + DataAnnotations.
- Boutons edit/delete.
- Toast + modal de confirmation.

### `Components/Pages/Members.razor`

- CRUD membres.
- Meme pattern UX:
  - toast auto-dismiss
  - modal confirmation suppression

### `Components/Pages/Tasks.razor`

- CRUD taches.
- Filtres:
  - search title
  - status
  - project
  - member
- Highlight visuel des retards (`table-danger`).
- Toast + modal de confirmation.

### `Components/Common/ToastHost.razor`

- Composant reutilisable notifications.
- Types:
  - success
  - error
  - info
- auto disparition (delay configurable).

### `Components/Common/ConfirmModal.razor`

- Modal Bootstrap reutilisable.
- API:
  - `ShowAsync(...)` retourne `bool`.

### `Components/Pages/Counter.razor` et `Components/Pages/Weather.razor`

- Pages template Blazor par defaut.
- Non critiques pour le metier.
- Peuvent etre supprimees si inutiles.

### `Components/Pages/Error.razor`

- Page de gestion d'erreur generique.

### `wwwroot/app.css`

- Styles globaux application.

### `wwwroot/js/dashboardCharts.js`

- Encapsule creation/destruction des graphiques Chart.js.
- Fonctions exposees:
  - `renderStatusPie(...)`
  - `renderMemberBar(...)`

### `wwwroot/bootstrap/bootstrap.min.css`

- CSS Bootstrap minifie (fourni par template).

---

## 4) Dossiers techniques generes automatiquement

### `bin/`

- sorties compilees (DLL/EXE/configs).
- regenera automatiquement a chaque build.

### `obj/`

- fichiers intermediaires MSBuild/Razor/EF.
- inclut fichiers auto-generes (`*.g.cs`, assets cache, etc.).

Important:

- Ces dossiers ne contiennent pas la logique metier source.
- Ils existent pour compilation et outillage.

---

## 5) Explication du flux CRUD (detail code)

Exemple general (Projects/Members/Tasks):

1. L'utilisateur remplit un `EditForm`.
2. DataAnnotations valident le modele.
3. `OnValidSubmit` appelle `SaveAsync`.
4. La page appelle le service Application (`I...Service`).
5. Service Infrastructure execute requetes EF Core async.
6. `SaveChangesAsync` persiste en base.
7. La page recharge la liste (`LoadAsync` / `LoadTasksAsync`).
8. Un toast informe du resultat.

Suppression:

1. clic `Delete`
2. ouverture `ConfirmModal`
3. si confirme -> appel `DeleteAsync` service
4. reload + toast succes/erreur

---

## 6) Explication Dashboard/KPI (detail code)

Le dashboard utilise `DashboardService`:

1. charge toutes les tasks (avec membres)
2. calcule:
   - `total`
   - `done`
   - `late`
3. derive:
   - `%Completed = done/total*100`
   - `%Late = late/total*100`
   - `HealthScore = %Completed - %Late`
4. groupe par membre pour:
   - assigned count
   - completed count
   - late count
   - completion rate
   - priority score
5. retourne un `DashboardDto` unique a l'UI.

UI:

- `Home.razor` affiche cards + tableau.
- JS interop appelle `dashboardCharts.js` pour rendu graphique.

---

## 7) Technologies et pourquoi elles sont utilisees

- **Blazor Server**: UI C# full stack, binding formulaire simple, rendu interactif server.
- **EF Core Code First**: modele en C#, migrations versionnees, evolution schema.
- **SQL Server/LocalDB**: persistance relationnelle robuste.
- **LINQ**: requetes declaratives lisibles et maintenables.
- **Async/Await**: meilleure scalabilite I/O DB.
- **Data Annotations**: validation declarative et partagee.
- **Chart.js**: visualisation KPI simple et performante.
- **Bootstrap**: UI rapide, responsive, composants standards.

---

## 8) Decisions de conception importantes

- DTOs separes des entites Domain pour eviter couplage UI/persistence.
- Services async partout pour coherence et performance.
- Calculs metier centralises dans services (pas dans pages).
- Modal/Toast transformes en composants reutilisables.
- Seed automatique pour demo immediate.

---

## 9) Ce que tu peux supprimer sans casser le coeur metier

- `Components/Pages/Counter.razor`
- `Components/Pages/Weather.razor`
- placeholder `Domain/Class1.cs`

Ces fichiers sont residus template et non necessaires au besoin fonctionnel.

---

## 10) Points d'extension recommandee

- Authentification + roles (Admin/Manager/Member)
- Historique des changements
- Pagination serveur sur gros volumes
- Notifications automatiques de retard (email/in-app)
- API REST en plus de Blazor UI

