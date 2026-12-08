# INFO4900 Project - Bow and arrow simulator

## Project overview

A virtual reality archery simulator for the Meta Quest 3 designed to replicate genuine bow handling. The project focuses on two-handed draw mechanics, realistic arrow trajectories, and a responsive range environment to test accuracy and technique.

### User Scenario & Gameplay Loop 
**Calibration & Spawn**: The user starts at an archery station with their height calibrated and chooses their dominant hand via the in-world user interface.\
**Quiver & Nocking**: The player reaches to their hip to grab an arrow, aligns it with the bowstring, and locks it into the nock point.\
**Drawing & Aiming**: The player pulls the string back using two-handed spatial tracking. As the draw distance increases, string tension, audio feedback, and controller haptics ramp up.\
**Release & Balistics**: Upon release, accompanied by audio feedback, the arrow fires along the draw vector with gravity drop and a fixed air-resistance slowdown. \
**Scoring & Reset**: The arrow penetrates target's triggering audio feedback and updating the range's physical scoreboard. Players switch stations by teleporting, and can also walk with the joystick to step back to the quiver.


### Demo video
One full round in a single take, from the start menu to the final score (1 min 30).

https://github.com/user-attachments/assets/12937718-a581-4398-9320-f611662731da

## Features

- **Two-handed bow**: grab the bow, take an arrow from the quiver, nock it and draw with the other hand. Arrow speed = 60 m/s × draw, so the draw sets the distance.
- **Realistic flight**: gravity, fixed air drag, the arrow tip follows the curve, a short white trail, and the arrow sticks in what it hits.
- **Scoring**: World Archery 10-zone target faces at 10, 20 and 30 m; score on each station's lectern and on a giant screen, with the session record.
- **Game states**: 6-arrow rounds run by a `GameManager` (start at the first shot, end of round, Replay button, or restart any time by holding A or X).
- **Shooting line**: no shot if the player has stepped past their station.
- **Locomotion and comfort**: teleportation between stations, joystick walk and smooth turn with a vignette, floor tracking at the player's real height.
- **Feedback**: string sound and haptics that grow with the draw, hit popup, crowd reactions (applause, disappointment, wave), fireworks at the end of the round.
- **In-world interfaces**: handedness panel, "How to play" board, scoreboard; optional aim assist (B or Y).
- **Nothing falls on the floor**: a released bow returns to its stand, an unnocked arrow returns to the quiver.

### Download

The final APK is attached to the [v1.0 release](https://github.com/AhamedT04/Projet-INFO4900/releases/tag/v1.0).

## Roles

| Role | Member |
| :--- | :--- |
| 1. Project manager and integration | Ahamed |
| 2. VR interactions | Ahamed |
| 3. Locomotion, ergonomics and interfaces | Rokiatou |
| 4. Environments and systems | Ghita |
| 5. Testing, builds and performance | Rayann |

Riley set up the XR configuration, the project structure and feature docs 005 to 009, then left the course in mid-November. Ahamed took over project management and integration on top of VR interactions.

## Technical choices

| Topic | Choice | Why |
| :--- | :--- | :--- |
| Engine | Unity 6000.6.0f1, URP | Version required by the course, URP is lighter on the Quest |
| XR | OpenXR + Meta Quest feature group, XR Interaction Toolkit 3.6.1 | Standard XR stack; XRI gives grab, sockets and teleportation out of the box |
| Target | Meta Quest 3 (Android, IL2CPP, ARM64, Vulkan), 72 Hz | Headset required by the course |
| Testing without headset | XR Interaction Simulator (keyboard and mouse) | Lets everyone test in the editor, Quest Link does not work on Linux |
| Locomotion | Teleportation between stations, plus joystick walk (2 m/s) and smooth turn (60°/s) with a comfort vignette | Teleportation is the most comfortable; walking was added after headset tests to step back to the quiver, and the vignette limits motion sickness |
| Arrows | Physics with gravity and fixed drag, speed = max speed x draw | Realistic trajectory; the draw directly controls the distance |
| Performance | Arrows recycled through an `ArrowPool` | Avoids creating and destroying objects at every shot |
| Score | Static events in `ScoreEvents` | Targets, scoreboard and GameManager don't need to know each other |

## Architecture

```mermaid
flowchart LR
    Player["Player: XR Origin, hands, controllers"] --> Quiver
    subgraph Interactions
        Quiver --> BowString --> ArrowLauncher --> Arrow
    end
    ShootingLine -. allows the shot .-> ArrowLauncher
    ArrowPool -. supplies arrows .-> Quiver
    Arrow -- hit --> TargetFace
    TargetFace -- ScoreEvents --> GameManager
    ArrowLauncher -- Fired --> GameManager
    Arrow -- Landed --> RoundLog
    GameManager -- "StateChanged, ScoreChanged" --> Displays["ScoreBoard, lecterns, giant screen"]
    RoundLog --> Displays
    GameManager --> Show["Crowd, fireworks, How to play board"]
```

Modules talk through static events (`ScoreEvents`, `ArrowLauncher.Fired`, `Arrow.Landed`, `GameManager.StateChanged`): the target announces points without knowing who listens. Each member could build and test their part alone in a sandbox scene; the integrator assembles the prefabs in `Main.unity`.

## Known limitations

- The wind animates flags and windsocks but does not push the arrows.
- Single player, rounds of 6 arrows.
- Spectators hold fixed poses (no Animator) to stay at 72 Hz.
- Quest Link does not work on Linux: editor tests use the XR Interaction Simulator, real tests are done on the headset.

## Credits and licenses

External assets and their licenses are listed in [docs/credits.md](docs/credits.md).

## License

The team's code, scripts, tools and the assets generated by the team are released under the [MIT License](LICENSE). Third-party content keeps its own license and is not covered by the MIT License: Unity packages and samples, Unity Asset Store packs, XR Hands models, Pixabay sounds and fonts. See [docs/credits.md](docs/credits.md).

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
    └── Systems/       → DebugOverlay, ArrowPool    (Rayann)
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

## Building for the Quest 3

### 1. Required Unity modules
In **Unity Hub → Installs → Unity 6000.6.0f1 → ⚙ → Add modules**, install:
- **Android Build Support**
- **OpenJDK**
- **Android SDK & NDK Tools**

Restart Unity after installing them.

### 2. Project settings (already committed, nothing to change)
| Setting | Value |
| :--- | :--- |
| Build profile | `Assets/Settings/Build Profiles/` → **Android** |
| Scripting Backend | IL2CPP |
| Target Architectures | ARM64 only |
| Graphics API | Vulkan |
| XR Plug-in Management (Android) | OpenXR + Meta Quest feature group |
| OpenXR interaction profiles (Android) | Oculus Touch Controller Profile, Meta Quest Touch Plus Controller Profile |
| Scenes in build | `Scenes/Main` only |

Check: **Project Settings → XR Plug-in Management → Project Validation** (Android tab) must show **0 issues**. Otherwise, click **Fix All**.

### 3. Build the APK
1. Get the latest `main` and open the project.
2. **File → Build Profiles** → select **Android** → **Switch Profile** if it is not *Active* (the first switch reimports assets and takes a few minutes).
3. **Scene List**: only `Scenes/Main` is checked.
4. **Development Build**: checked for test builds (Profiler, debug panel), unchecked for the final APK.
5. Click **Build** → choose the `Builds/` folder at the project root (ignored by Git) → name it `INFO4900_Archery_vX.Y.apk`.
6. The first build takes 10 to 20 minutes. The result must be *Build completed with a result of 'Succeeded'*.

The `..._BackUpThisFolder_ButDontShipItWithYourGame` folder created next to the APK is normal: never share it or commit it.

### 4. Install on the headset
**Once per headset:**
1. Enable **Developer Mode**: Meta Horizon app (phone) → Devices → the headset → Headset settings → Developer Mode.
2. Connect the headset with a **USB-C data cable**.
3. Put the headset on and accept **Allow USB debugging** (check *Always allow*).

**Install:**
- Command line:
  ```bash
  adb devices                                   # must show: <serial>  device
  adb install -r Builds/INFO4900_Archery_vX.Y.apk
  ```
- Or **SideQuest** / **Meta Quest Developer Hub**: drag and drop the APK.
- Or directly from Unity: **Build Profiles → Run Device → Refresh** → select the Quest → **Build And Run**.

**Launch:** in the headset, **Library → Unknown Sources → Archery Range**.

**Linux:** if `adb devices` does not see the headset:
```bash
echo 'SUBSYSTEM=="usb", ATTR{idVendor}=="2833", MODE="0666", GROUP="plugdev"' | sudo tee /etc/udev/rules.d/51-android.rules
sudo udevadm control --reload-rules && sudo udevadm trigger
```

### 5. Troubleshooting
| Problem | Fix |
| :--- | :--- |
| No **Build** button, only *Switch Profile* | Activate the Android profile first |
| "No Android module loaded" | Install the modules (step 1) |
| `adb devices` shows `unauthorized` | Put the headset on and accept USB debugging |
| Black screen at launch | Check Project Validation, and that OpenXR is enabled for Android |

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
**Pointage et réinitialisation** : La flèche se plante dans la cible, déclenchant un retour sonore et mettant à jour le tableau de score physique du champ de tir. Les joueurs changent de poste par téléportation, et peuvent aussi marcher au joystick pour revenir au carquois.


### Vidéo de démonstration
Une manche complète en une seule prise, du menu de départ au score final (1 min 30).

https://github.com/user-attachments/assets/12937718-a581-4398-9320-f611662731da

## Fonctionnalités

- **Arc à deux mains** : on saisit l'arc, on prend une flèche dans le carquois, on l'encoche et on tend avec l'autre main. Vitesse de la flèche = 60 m/s × tension : la tension règle la distance.
- **Vol réaliste** : gravité, frottement de l'air fixe, la pointe suit la courbe, une courte traînée blanche, et la flèche se plante là où elle touche.
- **Score** : blasons World Archery à 10 zones à 10, 20 et 30 m ; score sur le pupitre de chaque poste et sur un écran géant, avec le record de la session.
- **Gestion des états** : manches de 6 flèches gérées par un `GameManager` (début au premier tir, fin de manche, bouton Rejouer, ou recommencer à tout moment en maintenant A ou X).
- **Ligne de tir** : pas de tir si le joueur a dépassé son poste.
- **Locomotion et confort** : téléportation entre les postes, marche au joystick et rotation fluide avec vignette, suivi au sol à la vraie taille du joueur.
- **Retours** : son de corde et vibrations qui montent avec la tension, points affichés à l'impact, réactions du public (applaudissements, déception, ola), feu d'artifice en fin de manche.
- **Interfaces dans le monde** : panneau du choix de la main, panneau « Comment jouer », tableau de score ; aide à la visée en option (B ou Y).
- **Rien ne tombe par terre** : l'arc lâché revient sur son support, une flèche lâchée avant l'encoche retourne au carquois.

### Télécharger

L'APK final est joint à la [release v1.0](https://github.com/AhamedT04/Projet-INFO4900/releases/tag/v1.0).

## Rôles

| Rôle | Membre |
| :--- | :--- |
| 1. Gestion de projet et intégration | Ahamed |
| 2. Interactions en RV | Ahamed |
| 3. Locomotion, ergonomie et interfaces | Rokiatou |
| 4. Environnements et systèmes | Ghita |
| 5. Tests, compilations et performance | Rayann |

Riley a mis en place la configuration XR, la structure du projet et les fiches 005 à 009, puis a quitté le cours à la mi-novembre. Ahamed a repris la gestion de projet et l'intégration, en plus des interactions en RV.

## Choix techniques

| Sujet | Choix | Pourquoi |
| :--- | :--- | :--- |
| Moteur | Unity 6000.6.0f1, URP | Version demandée par le cours, URP est plus léger sur le Quest |
| XR | OpenXR + groupe de fonctionnalités Meta Quest, XR Interaction Toolkit 3.6.1 | Pile XR standard ; XRI fournit la saisie, les sockets et la téléportation |
| Cible | Meta Quest 3 (Android, IL2CPP, ARM64, Vulkan), 72 Hz | Casque exigé par le cours |
| Tests sans casque | XR Interaction Simulator (clavier et souris) | Tout le monde peut tester dans l'éditeur, Quest Link ne marche pas sous Linux |
| Locomotion | Téléportation entre les postes, plus marche au joystick (2 m/s) et rotation fluide (60°/s) avec vignette de confort | La téléportation est la plus confortable ; la marche a été ajoutée après les tests au casque pour revenir au carquois, et la vignette limite la nausée |
| Flèches | Physique avec gravité et frottement fixe, vitesse = vitesse max x tension | Trajectoire réaliste ; la tension règle directement la distance |
| Performance | Flèches recyclées par un `ArrowPool` | Évite de créer et détruire des objets à chaque tir |
| Score | Événements statiques dans `ScoreEvents` | Les cibles, le tableau et le GameManager n'ont pas besoin de se connaître |

## Architecture

```mermaid
flowchart LR
    Joueur["Joueur : XR Origin, mains, manettes"] --> Quiver
    subgraph Interactions
        Quiver --> BowString --> ArrowLauncher --> Arrow
    end
    ShootingLine -. autorise le tir .-> ArrowLauncher
    ArrowPool -. fournit les flèches .-> Quiver
    Arrow -- impact --> TargetFace
    TargetFace -- ScoreEvents --> GameManager
    ArrowLauncher -- Fired --> GameManager
    Arrow -- Landed --> RoundLog
    GameManager -- "StateChanged, ScoreChanged" --> Affichage["ScoreBoard, pupitres, écran géant"]
    RoundLog --> Affichage
    GameManager --> Spectacle["Public, feu d'artifice, panneau Comment jouer"]
```

Les modules communiquent par événements statiques (`ScoreEvents`, `ArrowLauncher.Fired`, `Arrow.Landed`, `GameManager.StateChanged`) : la cible annonce les points sans savoir qui écoute. Chaque membre a pu développer et tester sa partie seul dans sa scène sandbox ; l'intégrateur assemble les prefabs dans `Main.unity`.

## Limitations connues

- Le vent anime les drapeaux et les manches à air, mais ne pousse pas les flèches.
- Un seul joueur, manches de 6 flèches.
- Les spectateurs gardent une pose fixe (sans Animator) pour rester à 72 Hz.
- Quest Link ne marche pas sous Linux : les tests dans l'éditeur passent par le XR Interaction Simulator, les vrais tests se font au casque.

## Crédits et licences

Les ressources externes et leurs licences sont listées dans [docs/credits.md](docs/credits.md).

## Licence

Le code, les scripts, les outils et les ressources générées par l'équipe sont publiés sous [licence MIT](LICENSE). Le contenu tiers garde sa propre licence et n'est pas couvert par la licence MIT : packages et exemples Unity, packs de l'Unity Asset Store, modèles XR Hands, sons Pixabay et polices. Voir [docs/credits.md](docs/credits.md).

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
    └── Systems/       → DebugOverlay, ArrowPool    (Rayann)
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

## Compiler pour le Quest 3

### 1. Modules Unity à installer
Dans **Unity Hub → Installs → Unity 6000.6.0f1 → ⚙ → Add modules**, installer :
- **Android Build Support**
- **OpenJDK**
- **Android SDK & NDK Tools**

Redémarrer Unity après l'installation.

### 2. Réglages du projet (déjà committés, rien à changer)
| Réglage | Valeur |
| :--- | :--- |
| Profil de build | `Assets/Settings/Build Profiles/` → **Android** |
| Scripting Backend | IL2CPP |
| Target Architectures | ARM64 uniquement |
| API graphique | Vulkan |
| XR Plug-in Management (Android) | OpenXR + Meta Quest feature group |
| Profils de manettes OpenXR (Android) | Oculus Touch Controller Profile, Meta Quest Touch Plus Controller Profile |
| Scènes du build | `Scenes/Main` uniquement |

Vérification : **Project Settings → XR Plug-in Management → Project Validation** (onglet Android) doit afficher **0 problème**. Sinon, cliquer sur **Fix All**.

### 3. Générer l'APK
1. Récupérer la dernière version de `main` et ouvrir le projet.
2. **File → Build Profiles** → sélectionner **Android** → **Switch Profile** s'il n'est pas *Active* (le premier passage réimporte les assets, quelques minutes).
3. **Scene List** : seule `Scenes/Main` est cochée.
4. **Development Build** : coché pour les builds de test (Profiler, panneau de debug), décoché pour l'APK final.
5. Cliquer sur **Build** → choisir le dossier `Builds/` à la racine du projet (ignoré par Git) → nommer le fichier `INFO4900_Archery_vX.Y.apk`.
6. Le premier build prend 10 à 20 minutes. Le résultat doit être *Build completed with a result of 'Succeeded'*.

Le dossier `..._BackUpThisFolder_ButDontShipItWithYourGame` créé à côté de l'APK est normal : ne jamais le partager ni le committer.

### 4. Installer sur le casque
**Une seule fois par casque :**
1. Activer le **mode développeur** : appli Meta Horizon (téléphone) → Appareils → le casque → Paramètres du casque → Mode développeur.
2. Brancher le casque avec un **câble USB-C data**.
3. Mettre le casque et accepter **Autoriser le débogage USB** (cocher *Toujours autoriser*).

**Installation :**
- En ligne de commande :
  ```bash
  adb devices                                   # doit afficher : <numéro>  device
  adb install -r Builds/INFO4900_Archery_vX.Y.apk
  ```
- Ou avec **SideQuest** / **Meta Quest Developer Hub** : glisser-déposer l'APK.
- Ou directement depuis Unity : **Build Profiles → Run Device → Refresh** → choisir le Quest → **Build And Run**.

**Lancement :** dans le casque, **Bibliothèque → Sources inconnues → Archery Range**.

**Linux :** si `adb devices` ne voit pas le casque :
```bash
echo 'SUBSYSTEM=="usb", ATTR{idVendor}=="2833", MODE="0666", GROUP="plugdev"' | sudo tee /etc/udev/rules.d/51-android.rules
sudo udevadm control --reload-rules && sudo udevadm trigger
```

### 5. Problèmes fréquents
| Problème | Solution |
| :--- | :--- |
| Pas de bouton **Build**, seulement *Switch Profile* | Activer d'abord le profil Android |
| « No Android module loaded » | Installer les modules (étape 1) |
| `adb devices` affiche `unauthorized` | Mettre le casque et accepter le débogage USB |
| Écran noir au lancement | Vérifier la Project Validation et qu'OpenXR est activé pour Android |

## Backlog

Les tâches sont sur le [tableau GitHub](https://github.com/users/AhamedT04/projects/2). L'ancien backlog Google Sheets n'est plus utilisé.

