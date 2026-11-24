# 009 – Configuration XR et scènes de base

**Responsable :** Riley

**Objectif :** Préparer le projet pour toute l'équipe : configuration XR pour l'éditeur, structure des dossiers, scène modèle (`Sandbox_Template`) et scène principale (`Main.unity`).

**Avant de commencer :** les packages XR Interaction Toolkit et OpenXR sont déjà installés.

> **Point important :** toutes les autres tâches de départ (005 à 008) dépendent de celle-ci. Elle doit être terminée et fusionnée dans `main` avant la séance de lancement.

---

## Récupérer la dernière version et créer une branche

1. Faire `git pull` sur `main` pour récupérer la dernière version.
2. Créer une branche, par exemple `feature/setup-riley`. Tout le travail de cette tâche se fait sur cette branche.
3. Ouvrir le projet dans Unity Hub.

## Préparer le dépôt

Compléter le `.gitignore` pour exclure les builds (`*.apk`, `*.aab`), peu importe le dossier où ils sont enregistrés. Ajouter un fichier `.gitattributes` avec `* text=auto` pour uniformiser les fins de ligne entre Windows, macOS et Linux.

> **Note :** Git LFS (pour les gros fichiers audio, modèles et textures) peut être ajouté au même endroit. Il demande toutefois que chaque membre installe Git LFS sur son ordinateur : à décider avec l'équipe selon la quantité d'assets prévue.

## Importer les exemples XRI

Dans le **Package Manager**, importer les exemples **Starter Assets** et **XR Interaction Simulator** du XR Interaction Toolkit. Accepter l'ajout de la couche d'interaction **Teleport** si Unity le propose.

> **Astuce :** les Starter Assets contiennent le rig XR prêt à l'emploi (caméra, manettes, rayons de saisie et de téléportation, déplacement). C'est la base de toutes les scènes du projet.

## Configurer la XR pour l'éditeur

Dans **Project Settings → XR Plug-in Management**, onglet **PC** : activer **OpenXR** et ajouter les profils de manettes du Quest (Oculus Touch et Meta Quest Touch Plus). Activer ensuite l'option qui ajoute automatiquement le simulateur XR en mode Play dans l'éditeur seulement, dans les réglages du XR Interaction Toolkit. Corriger ce que signale **Project Validation** pour le PC.

> **Point important :** ne pas toucher à l'onglet **Android**. Cette configuration est confiée à Rayann (tâche 008), qui commencera après que cette tâche aura été fusionnée.

## Créer la structure des dossiers

Créer les dossiers décrits dans la section « Structure du projet » du README : `Assets/Scenes/Sandbox/` et `Assets/_Project/` avec un sous-dossier par domaine (`Core`, `Interactions`, `Locomotion`, `UI`, `Environment`, `Systems`).

> **Point important :** Git ne conserve pas les dossiers vides, même avec leur fichier `.meta`. Chez les autres membres, Unity trouverait alors un `.meta` sans dossier et le supprimerait. Placer un fichier vide **`.gitkeep`** dans chaque dossier vide : Git conserve ainsi le dossier, et Unity ignore les fichiers dont le nom commence par un point. Le `.gitkeep` peut être supprimé dès que le dossier contient d'autres fichiers.

## Créer la scène modèle

Créer `Sandbox_Template` dans `Assets/Scenes/Sandbox/`. Elle contient uniquement ce dont toutes les scènes ont besoin :

- une lumière directionnelle;
- un sol (environ 10 × 10 m) avec son collider;
- le **XR Origin (XR Rig)** des Starter Assets;
- un **XR Interaction Manager**;
- un **EventSystem** avec un **XR UI Input Module**, pour interagir avec les interfaces dans le monde.

Retirer la caméra par défaut (le rig XR a sa propre caméra) et le volume de post-traitement s'il y en a un (coûteux sur le Quest).

> **Note :** ne rien ajouter de propre à une fonctionnalité (plateformes, arc, cibles, interface) : c'est le travail de chacun dans sa propre sandbox.

## Créer la scène principale

Dupliquer `Sandbox_Template` pour créer `Main.unity` dans `Assets/Scenes/`. Dans les **Build Profiles**, en faire la **seule** scène de la liste des scènes du build, et retirer `SampleScene`. Supprimer ensuite `SampleScene`, qui n'est plus utile.

## Tester avec le simulateur

Lancer le mode Play dans les deux scènes et vérifier :

- le simulateur apparaît et permet de bouger la tête et les deux manettes;
- le rayon de téléportation apparaît avec le joystick et reste rouge sur le sol (le sol n'est pas une cible de téléportation);
- la **Console** n'affiche aucune erreur.

## Sauvegarder et partager

Faire **File → Save Project**, puis committer tous les nouveaux fichiers et réglages **avec leurs fichiers `.meta`**. Pousser la branche, ouvrir une **pull request** et la fusionner dans `main`. Prévenir ensuite l'équipe que les tâches 005 à 008 peuvent commencer.

## Structure de fichiers recommandée

```
Projet-INFO4900/
├── .gitignore                       ← modifié
├── .gitattributes                   ← nouveau
├── Assets/
│   ├── Samples/XR Interaction Toolkit/   ← exemples importés
│   ├── XR/ et XRI/                       ← réglages XR (PC)
│   ├── Scenes/
│   │   ├── Main.unity
│   │   └── Sandbox/
│   │       └── Sandbox_Template.unity
│   └── _Project/
│       ├── Core/
│       ├── Interactions/
│       ├── Locomotion/
│       ├── UI/
│       ├── Environment/
│       └── Systems/
└── ProjectSettings/                 ← réglages modifiés
```

Chaque fichier et dossier est accompagné de son fichier `.meta`. Les dossiers vides de `_Project/` contiennent un fichier `.gitkeep`.

---

# 009 – XR configuration and base scenes

**Owner:** Riley

**Goal:** Prepare the project for the whole team: XR configuration for the editor, folder structure, template scene (`Sandbox_Template`) and main scene (`Main.unity`).

**Before starting:** the XR Interaction Toolkit and OpenXR packages are already installed.

> **Important:** all the other starter tasks (005 to 008) depend on this one. It must be finished and merged into `main` before the kickoff session.

---

## Get the latest version and create a branch

1. Run `git pull` on `main` to get the latest version.
2. Create a branch, for example `feature/setup-riley`. All the work for this task happens on this branch.
3. Open the project in Unity Hub.

## Prepare the repository

Extend the `.gitignore` to exclude builds (`*.apk`, `*.aab`), wherever they are saved. Add a `.gitattributes` file with `* text=auto` to keep line endings consistent across Windows, macOS and Linux.

> **Note:** Git LFS (for large audio, model and texture files) can be added in the same place. However, it requires every member to install Git LFS on their computer: decide with the team based on the expected amount of assets.

## Import the XRI samples

In the **Package Manager**, import the **Starter Assets** and **XR Interaction Simulator** samples from the XR Interaction Toolkit. Accept adding the **Teleport** interaction layer if Unity offers it.

> **Tip:** the Starter Assets contain a ready-to-use XR rig (camera, controllers, grab and teleport rays, movement). It is the base of every scene in the project.

## Configure XR for the editor

In **Project Settings → XR Plug-in Management**, **PC** tab: enable **OpenXR** and add the Quest controller profiles (Oculus Touch and Meta Quest Touch Plus). Then, in the XR Interaction Toolkit settings, enable the option that automatically adds the XR simulator in Play mode, in the editor only. Fix whatever **Project Validation** reports for PC.

> **Important:** don't touch the **Android** tab. That configuration is assigned to Rayann (task 008), who will start once this task is merged.

## Create the folder structure

Create the folders described in the README's "Project structure" section: `Assets/Scenes/Sandbox/` and `Assets/_Project/` with one subfolder per area (`Core`, `Interactions`, `Locomotion`, `UI`, `Environment`, `Systems`).

> **Important:** Git doesn't keep empty folders, even with their `.meta` file. On other members' machines, Unity would then find a `.meta` file without its folder and delete it. Put an empty **`.gitkeep`** file in each empty folder: Git then keeps the folder, and Unity ignores files whose names start with a dot. The `.gitkeep` can be deleted as soon as the folder contains other files.

## Create the template scene

Create `Sandbox_Template` in `Assets/Scenes/Sandbox/`. It contains only what every scene needs:

- a directional light;
- a floor (about 10 × 10 m) with its collider;
- the **XR Origin (XR Rig)** from the Starter Assets;
- an **XR Interaction Manager**;
- an **EventSystem** with an **XR UI Input Module**, to interact with in-world interfaces.

Remove the default camera (the XR rig has its own camera) and the post-processing volume if there is one (expensive on the Quest).

> **Note:** don't add anything specific to a feature (platforms, bow, targets, UI): that's each person's job in their own sandbox.

## Create the main scene

Duplicate `Sandbox_Template` to create `Main.unity` in `Assets/Scenes/`. In the **Build Profiles**, make it the **only** scene in the build's scene list, and remove `SampleScene`. Then delete `SampleScene`, which is no longer needed.

## Test with the simulator

Enter Play mode in both scenes and check that:

- the simulator appears and lets you move the head and both controllers;
- the teleport ray appears with the joystick and stays red on the floor (the floor isn't a teleport target);
- the **Console** shows no errors.

## Save and share

Use **File → Save Project**, then commit all new files and settings **with their `.meta` files**. Push the branch, open a **pull request** and merge it into `main`. Then let the team know that tasks 005 to 008 can start.

## Recommended file structure

```
Projet-INFO4900/
├── .gitignore                       ← modified
├── .gitattributes                   ← new
├── Assets/
│   ├── Samples/XR Interaction Toolkit/   ← imported samples
│   ├── XR/ and XRI/                      ← XR settings (PC)
│   ├── Scenes/
│   │   ├── Main.unity
│   │   └── Sandbox/
│   │       └── Sandbox_Template.unity
│   └── _Project/
│       ├── Core/
│       ├── Interactions/
│       ├── Locomotion/
│       ├── UI/
│       ├── Environment/
│       └── Systems/
└── ProjectSettings/                 ← modified settings
```

Each file and folder comes with its `.meta` file. Empty folders in `_Project/` contain a `.gitkeep` file.
