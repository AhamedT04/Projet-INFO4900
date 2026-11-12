# Journal de conception et d'utilisation de l'IA — Interactions VR (rôle 2, Ahamed)

Ce journal répond à l'exigence de traçabilité du projet (usage de l'IA, décisions, tests, problèmes et solutions).

## 2026-10-13 — Base d'interaction XR

- **Objectif :** scène de test avec rig XR, simulateur et objet saisissable.
- **Réalisé :** scène `Assets/Interactions/Scenes/Test_Interactions.unity` avec XR Origin (Starter Assets XRI 3.6.1), XR Device Simulator, sol et cube avec `XRGrabInteractable` + `Rigidbody`.
- **Problèmes / solutions :**
  - Le prefab `Cube` des Starter Assets utilise `XRSimpleInteractable` (non saisissable) → remplacé par un cube avec `XRGrabInteractable`.
  - Project Validation : Run In Background, Interaction Layer 31 « Teleport » et TMP Essentials corrigés.
- **IA :** Claude (Anthropic, modèle claude-opus-5-5) — guidage pas à pas pour la configuration de l'éditeur.

## 2026-10-13 — Prototype de l'arc (v1)

- **Objectif :** saisir l'arc d'une main, tirer la corde de l'autre, décocher une flèche (gravité + résistance de l'air fixe), retour haptique progressif.
- **Fichiers :** `Assets/Interactions/Scripts/BowString.cs`, `ArrowLauncher.cs`, `Arrow.cs`, `Editor/BowSetupTool.cs`.
- **Décisions de conception :**
  - Tension = projection scalaire de la main sur l'axe repos → tension max, bornée à [0, 1].
  - Vitesse de la flèche = direction × vitesse max × tension.
  - Résistance de l'air fixe = `Rigidbody.linearDamping`; gravité Unity standard.
  - Détection de collision continue pendant le vol pour éviter qu'une flèche rapide traverse une cible.
  - Le collider de la corde est exclu de la liste de colliders de l'arc (sinon l'arc capte la saisie de la corde).
  - v1 : la flèche est créée au relâchement; l'encochage depuis le carquois viendra dans une version suivante.
- **IA :** code initial généré par Claude (claude-opus-5-5) à partir des exigences du README.
- **Tests (éditeur, XR Device Simulator) :**
  - Saisie de l'arc à une main : OK.
  - Tension de la corde à deux mains au simulateur : trop difficile à manipuler au clavier → ajout de `BowKeyboardTester` (maintenir F = tendre, relâcher = tirer), outil de test à retirer de la version finale.
  - Problème : la flèche restait immobile au tir. Cause : elle se plantait dès sa création dans un collider proche (cube de test sur la ligne de tir, CharacterController du joueur). Solution : `ArrowLauncher` ignore les collisions flèche/arc et flèche/joueur; `Arrow` journalise l'objet touché pour faciliter le débogage.
  - Après correction : la flèche part, suit une trajectoire et atteint le cube. OK.
  - À tester sur Meta Quest 3 : geste réel à deux mains, intensité des vibrations.

## 2026-10-16 — Tâche 006 : mise en ordre du prototype de l'arc

- **Objectif :** intégrer le prototype à l'organisation du projet (tâche 009 de Riley) sans changer son fonctionnement.
- **Récupération de `main` :** `git pull -X theirs origin main`. Seuls des fichiers des Samples XRI (importés des deux côtés) différaient; la version de `main` a été conservée. Aucun conflit sur les fichiers de l'arc.
- **Déplacements (faits dans Unity pour conserver les références) :**
  - `Assets/Interactions/{Materials,Prefabs,Scripts}` → `Assets/_Project/Interactions/`;
  - `Test_Interactions.unity` → `Assets/Scenes/Sandbox/Sandbox_Ahamed.unity`;
  - ancien dossier `Assets/Interactions/` et `.gitkeep` supprimés; journal déplacé de `Docs/` vers `docs/`.
  - `BowSetupTool.cs` : chemin racine mis à jour vers `Assets/_Project/Interactions`.
- **Nouveau prefab `Bow`** (`Assets/_Project/Interactions/Prefabs/Bow.prefab`) : poignée, branches, corde (`BowString`, `LineRenderer`), `XRGrabInteractable` (saisie par la poignée seulement), `ArrowLauncher` relié au prefab `Arrow`.
- **Outil de test séparé :** `BowKeyboardTester` retiré de l'arc et placé sur un objet `BowTester` de la sandbox, qui pointe vers `StringHandle`. L'outil n'est donc pas inclus dans le prefab ni dans `Main.unity`.
- **Problème rencontré :** `git rm` du `.gitkeep` a supprimé le dossier `_Project/Interactions` devenu vide, en laissant son `.meta` orphelin. Le dossier a été recréé avant d'ouvrir Unity pour conserver son GUID.
- **Tests (éditeur, simulateur) :** saisie de l'arc OK; tir avec F OK; la flèche suit une trajectoire et se plante dans le cube (Console : `[Arrow] Plantée dans « Cube »`); aucune référence manquante.
- **IA :** Claude (claude-opus-5-5) — guidage pour la fusion git, le déplacement des fichiers et la création du prefab.

## 2026-10-26 — Alignement sur le simulateur choisi par l'équipe

- **Constat :** ma sandbox utilisait l'ancien sample « XR Device Simulator » (ajouté à la main dans la scène), alors que la tâche 009 utilise le « XR Interaction Simulator », ajouté automatiquement en mode Play. Ce sample représentait 103 des 136 fichiers de la PR #2, et les deux simulateurs pouvaient se lancer en même temps dans ma sandbox.
- **Modification :** objet XR Device Simulator retiré de `Sandbox_Ahamed`, dossier du sample supprimé. Il n'était référencé nulle part ailleurs.
- **Vérification :** la touche F de `BowKeyboardTester` n'est pas utilisée par le XR Interaction Simulator (vérifié dans ses fichiers d'actions).
- **Tests (éditeur) :** le XR Interaction Simulator apparaît automatiquement en mode Play; saisie de l'arc OK; tir avec F OK, la flèche part et se plante. Les contrôles du simulateur sont un peu différents de l'ancien.


## 2026-11-11 — Test d'intégration avec l'ArrowPool (Ny) et la téléportation (Rokiatou)

- **Contexte :** la PR #4 (Ny) a ajouté l'`ArrowPool` et le `DebugOverlay` dans `_Project/Systems/`. Riley a branché l'arc dessus en modifiant `ArrowLauncher.cs` (nouvelle méthode `SpawnArrow()` : la flèche est prise dans le pool s'il y en a un dans la scène, sinon elle est instanciée comme avant) et `Arrow.cs` (une flèche du pool n'est plus détruite après `lifetime`, c'est le pool qui la récupère).
- **Test dans `Sandbox_Ny`** (rig XR, arc, ArrowPool, DebugOverlay, TeleportPad) avec le XR Interaction Simulator : tir avec F OK, la flèche part du pool et se plante; DebugOverlay affiché avec F1; téléportation sur le pad (joystick avant, touche I) puis tir OK. Aucune erreur dans la Console.
- **Test dans `Sandbox_Ahamed`** (sans ArrowPool) : l'arc instancie toujours ses flèches comme avant, tir OK.
- **Correction :** *Throw On Detach* désactivé sur le `XRGrabInteractable` du prefab `Bow`. Le Rigidbody de l'arc est cinématique, Unity ne pouvait pas le « lancer » au relâchement et affichait l'avertissement « Cannot throw a kinematic Rigidbody… ». Un arc n'a pas besoin d'être lancé.
