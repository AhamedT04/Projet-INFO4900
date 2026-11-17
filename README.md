# INFO4900 Project - Bow and arrow simulator

## Project overview

A virtual reality archery simulator for the Meta Quest 3 designed to replicate genuine bow handling. The project focuses on two-handed draw mechanics, realistic arrow trajectories, and a responsive range environment to test accuracy and technique.

### User Scenario & Gameplay Loop 
**Calibration & Spawn**: The user starts at an archery station with their height calibrated and chooses their dominant hand via the in-world user interface.\
**Quiver & Nocking**: The player reaches to their hip to grab an arrow, aligns it with the bowstring, and locks it into the nock point.\
**Drawing & Aiming**: The player pulls the string back using two-handed spatial tracking. As the draw distance increases, string tension, audio feedback, and controller haptics ramp up.\
**Release & Balistics**: Upon release, accompanied by audio feedback, the arrow fires along the draw vector with gravity drop and a fixed air-resistance slowdown. \
**Scoring & Reset**: The arrow penetrates target's triggering audio feedback and updating the range's physical scoreboard. Players can switch shooting stations using teleportation locomotion.


## Roles

| Role | Member |
| :--- | :--- |
| 1. Project manager and integration | Ahamed |
| 2. VR interactions | Ahamed |
| 3. Locomotion, ergonomics and interfaces | Rokiatou |
| 4. Environments and systems | Ghita |
| 5. Testing, builds and performance | Ny |

Riley set up the XR configuration, the project structure and feature docs 005 to 009, then left the course in mid-November. Ahamed took over project management and integration on top of VR interactions.

## Technical choices

| Topic | Choice | Why |
| :--- | :--- | :--- |
| Engine | Unity 6000.6.0f1, URP | Version required by the course, URP is lighter on the Quest |
| XR | OpenXR + Meta Quest feature group, XR Interaction Toolkit 3.6.1 | Standard XR stack; XRI gives grab, sockets and teleportation out of the box |
| Target | Meta Quest 3 (Android, IL2CPP, ARM64, Vulkan), 72 Hz | Headset required by the course |
| Testing without headset | XR Interaction Simulator (keyboard and mouse) | Lets everyone test in the editor, Quest Link does not work on Linux |
| Locomotion | Teleportation between shooting stations | Most comfortable option, no motion sickness |
| Arrows | Physics with gravity and fixed drag, speed = max speed x draw | Realistic trajectory; the draw directly controls the distance |
| Performance | Arrows recycled through an `ArrowPool` | Avoids creating and destroying objects at every shot |
| Score | Static events in `ScoreEvents` | Targets, scoreboard and GameManager don't need to know each other |

## Milestones

| Milestone | Date | Expected result |
| :--- | :--- | :--- |
| 1. Scoping | Nov 17 | Concept, scenario, features, technical choices, roles, repository, task board |
| 2. XR prototype | Nov 22 | Base environment, XR setup, locomotion, first interaction, first test on the Quest 3 |
| 3. Main development | Nov 29 | Core features, complete interactions, integration, regular headset tests (feature freeze) |
| 4. Integration and validation | Dec 3 | Bug fixes, 72 Hz, comfort, stability |
| 5. Final version | Dec 6 | Final build, video, documentation, demo (submission Dec 7) |

Milestones and tasks are tracked on GitHub: [task board](https://github.com/users/AhamedT04/projects/2) and [milestones](https://github.com/AhamedT04/Projet-INFO4900/milestones).

## How we work

Every task has an issue on the GitHub board. When it also has a feature doc in [`docs/features/`](docs/features/), the doc explains how to do the task, and the issue tracks who does it, by when, and where it stands. If in doubt about the content, the feature doc wins. Move your card on the board when you start, and write `Closes #N` in your pull request.

## Project structure

```
Assets/
├── Scenes/
│   ├── Main.unity                 ← the actual game (integrator only)
│   └── Sandbox/
│       ├── Sandbox_Template.unity ← starting point for every sandbox
│       ├── Sandbox_Riley.unity
│       ├── Sandbox_Ahamed.unity
│       ├── Sandbox_Rokiatou.unity
│       ├── Sandbox_Ghita.unity
│       └── Sandbox_Ny.unity
└── _Project/
    ├── Core/          → GameManager, ScoreEvents   (Ahamed)
    ├── Interactions/  → Bow, Arrow                 (Ahamed)
    ├── Locomotion/    → TeleportPad                (Rokiatou)
    ├── UI/            → HandednessPanel, Scoreboard (Rokiatou)
    ├── Environment/   → Range, Target              (Ghita)
    └── Systems/       → DebugOverlay, ArrowPool    (Ny)
```

Inside each `_Project/` folder, files are grouped by type: `Prefabs/`, `Scripts/`, `Materials/`, and `Models/`, `Audio/` or `Textures/` as needed. Each feature document in [`docs/features/`](docs/features/) includes a recommended file structure for that feature.

### Sandbox scenes

Each member builds and tests their features in their own sandbox scene, then shares the result as **prefabs** in their `_Project/` folder. Only the integrator assembles those prefabs in `Main.unity`, which is the only scene included in the build. This prevents merge conflicts on scene files.

**Workflow:** build in your sandbox → turn it into a prefab → open a pull request → the integrator adds the prefab to `Main.unity`. Later changes to a prefab update `Main.unity` automatically.

### Team rules

1. Only edit your own sandbox scene. Only the integrator edits `Main.unity`.
2. Share your work as prefabs in your `_Project/` folder.
3. Don't edit someone else's prefab: use it, ask its owner, or create a Prefab Variant.
4. Always commit `.meta` files together with their asset.
5. One branch per task, merged into `main` through a pull request.

## Backlog

Tasks are on the [GitHub board](https://github.com/users/AhamedT04/projects/2). The old Google Sheets backlog is no longer used.

---

# Projet INFO4900 - Simulateur d'arc et de flèches

## Aperçu du projet

Un simulateur de tir à l'arc en réalité virtuelle pour le Meta Quest 3, conçu pour reproduire fidèlement le maniement d'un véritable arc. Le projet se concentre sur une mécanique de tension à deux mains, des trajectoires de flèches réalistes et un environnement de tir réactif permettant de tester la précision et la technique.

### Scénario utilisateur et boucle de jeu
**Calibration et apparition** : L'utilisateur commence à un poste de tir, avec sa taille calibrée, et choisit sa main dominante via l'interface utilisateur intégrée au monde virtuel.\
**Carquois et encochage** : Le joueur porte la main à sa hanche pour saisir une flèche, l'aligne avec la corde et l'enclenche au point d'encochage.\
**Tension et visée** : Le joueur tire la corde vers l'arrière grâce au suivi spatial des deux mains. À mesure que la distance de tension augmente, la tension de la corde, le retour sonore et les vibrations des manettes s'intensifient.\
**Décoche et balistique** : Au relâchement, accompagné d'un retour sonore, la flèche est tirée selon le vecteur de tension, avec une chute due à la gravité et un ralentissement fixe dû à la résistance de l'air.\
**Pointage et réinitialisation** : La flèche se plante dans la cible, déclenchant un retour sonore et mettant à jour le tableau de score physique du champ de tir. Les joueurs peuvent changer de poste de tir grâce à la locomotion par téléportation.


## Rôles

| Rôle | Membre |
| :--- | :--- |
| 1. Gestion de projet et intégration | Ahamed |
| 2. Interactions en RV | Ahamed |
| 3. Locomotion, ergonomie et interfaces | Rokiatou |
| 4. Environnements et systèmes | Ghita |
| 5. Tests, compilations et performance | Ny |

Riley a mis en place la configuration XR, la structure du projet et les fiches 005 à 009, puis a quitté le cours à la mi-novembre. Ahamed a repris la gestion de projet et l'intégration, en plus des interactions en RV.

## Choix techniques

| Sujet | Choix | Pourquoi |
| :--- | :--- | :--- |
| Moteur | Unity 6000.6.0f1, URP | Version demandée par le cours, URP est plus léger sur le Quest |
| XR | OpenXR + groupe de fonctionnalités Meta Quest, XR Interaction Toolkit 3.6.1 | Pile XR standard ; XRI fournit la saisie, les sockets et la téléportation |
| Cible | Meta Quest 3 (Android, IL2CPP, ARM64, Vulkan), 72 Hz | Casque exigé par le cours |
| Tests sans casque | XR Interaction Simulator (clavier et souris) | Tout le monde peut tester dans l'éditeur, Quest Link ne marche pas sous Linux |
| Locomotion | Téléportation entre les postes de tir | Le plus confortable, pas de nausée |
| Flèches | Physique avec gravité et frottement fixe, vitesse = vitesse max x tension | Trajectoire réaliste ; la tension règle directement la distance |
| Performance | Flèches recyclées par un `ArrowPool` | Évite de créer et détruire des objets à chaque tir |
| Score | Événements statiques dans `ScoreEvents` | Les cibles, le tableau et le GameManager n'ont pas besoin de se connaître |

## Jalons

| Jalon | Date | Résultat attendu |
| :--- | :--- | :--- |
| 1. Cadrage | 17 nov. | Concept, scénario, fonctionnalités, choix techniques, rôles, dépôt, tableau de tâches |
| 2. Prototype XR | 22 nov. | Environnement de base, configuration XR, locomotion, première interaction, premier test sur le Quest 3 |
| 3. Développement principal | 29 nov. | Fonctionnalités centrales, interactions complètes, intégration, tests réguliers sur le casque (gel des fonctionnalités) |
| 4. Intégration et validation | 3 déc. | Correction des bogues, 72 Hz, confort, stabilité |
| 5. Version finale | 6 déc. | Build final, vidéo, documentation, démo (remise le 7 déc.) |

Les jalons et les tâches sont suivis sur GitHub : [tableau des tâches](https://github.com/users/AhamedT04/projects/2) et [jalons](https://github.com/AhamedT04/Projet-INFO4900/milestones).

## Comment on travaille

Chaque tâche a une issue sur le tableau GitHub. Quand elle a aussi une fiche dans [`docs/features/`](docs/features/), c'est la fiche qui explique comment faire la tâche ; l'issue sert à suivre qui s'en occupe, pour quand et où on en est. En cas de doute sur le contenu, c'est la fiche qui compte. On déplace sa carte sur le tableau quand on commence, et on écrit `Closes #N` dans sa pull request.

## Structure du projet

```
Assets/
├── Scenes/
│   ├── Main.unity                 ← le jeu final (intégrateur seulement)
│   └── Sandbox/
│       ├── Sandbox_Template.unity ← point de départ de chaque sandbox
│       ├── Sandbox_Riley.unity
│       ├── Sandbox_Ahamed.unity
│       ├── Sandbox_Rokiatou.unity
│       ├── Sandbox_Ghita.unity
│       └── Sandbox_Ny.unity
└── _Project/
    ├── Core/          → GameManager, ScoreEvents   (Ahamed)
    ├── Interactions/  → Bow, Arrow                 (Ahamed)
    ├── Locomotion/    → TeleportPad                (Rokiatou)
    ├── UI/            → HandednessPanel, Scoreboard (Rokiatou)
    ├── Environment/   → Range, Target              (Ghita)
    └── Systems/       → DebugOverlay, ArrowPool    (Ny)
```

Dans chaque dossier de `_Project/`, les fichiers sont regroupés par type : `Prefabs/`, `Scripts/`, `Materials/`, et au besoin `Models/`, `Audio/` ou `Textures/`. Chaque document de fonctionnalité dans [`docs/features/`](docs/features/) propose une structure de fichiers recommandée pour cette fonctionnalité.

### Scènes sandbox

Chaque membre développe et teste ses fonctionnalités dans sa propre scène sandbox, puis partage le résultat sous forme de **prefabs** dans son dossier `_Project/`. Seul l'intégrateur assemble ces prefabs dans `Main.unity`, la seule scène incluse dans le build. Cela évite les conflits de fusion sur les fichiers de scène.

**Flux de travail :** développer dans sa sandbox → en faire un prefab → ouvrir une pull request → l'intégrateur ajoute le prefab à `Main.unity`. Les modifications ultérieures d'un prefab se répercutent automatiquement dans `Main.unity`.

### Règles d'équipe

1. Ne modifier que sa propre scène sandbox. Seul l'intégrateur modifie `Main.unity`.
2. Partager son travail sous forme de prefabs dans son dossier `_Project/`.
3. Ne pas modifier le prefab d'un autre membre : l'utiliser, demander à son responsable ou créer une Prefab Variant.
4. Toujours committer les fichiers `.meta` avec leur asset.
5. Une branche par tâche, fusionnée dans `main` au moyen d'une pull request.

## Backlog

Les tâches sont sur le [tableau GitHub](https://github.com/users/AhamedT04/projects/2). L'ancien backlog Google Sheets n'est plus utilisé.

