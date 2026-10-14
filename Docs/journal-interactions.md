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
- **IA :** code initial généré par Claude (claude-opus-5-5) à partir des exigences du README; à vérifier, tester et expliquer.
- **Tests (éditeur, XR Device Simulator) :**
  - Saisie de l'arc à une main : OK.
  - Tension de la corde à deux mains au simulateur : trop difficile à manipuler au clavier → ajout de `BowKeyboardTester` (maintenir F = tendre, relâcher = tirer), outil de test à retirer de la version finale.
  - Problème : la flèche restait immobile au tir. Cause : elle se plantait dès sa création dans un collider proche (cube de test sur la ligne de tir, CharacterController du joueur). Solution : `ArrowLauncher` ignore les collisions flèche/arc et flèche/joueur; `Arrow` journalise l'objet touché pour faciliter le débogage.
  - Après correction : la flèche part, suit une trajectoire et atteint le cube. OK.
  - À tester sur Meta Quest 3 : geste réel à deux mains, intensité des vibrations.
