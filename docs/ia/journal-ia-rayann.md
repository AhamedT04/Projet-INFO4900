# Journal d'utilisation de l'IA — Rayann (Ny)

Rôle dans le projet : tests, builds et performance (`_Project/Systems/`, tâche 008 « Premier déploiement »).
Période couverte : du 30 octobre au 5 décembre 2026. Mis à jour jusqu'à la remise du 7 décembre.

## Outils utilisés

| Outil | Version | Usage |
| :--- | :--- | :--- |
| Claude (Anthropic), application Claude | Claude Opus 5.5 (`claude-opus-5-5`) | Explications, génération de code C#, guidage pas à pas dans Unity, Git et la configuration du casque, rédaction de textes (README, descriptions de PR) |
| Claude Code (Anthropic), en ligne de commande | Version installée le 16 novembre 2026 | Un commit dans le dépôt (voir tâche 9) |

Méthode générale : l'IA proposait le code, les commandes ou les étapes ; je les appliquais moi-même dans Unity, dans le terminal ou dans le casque, puis je lui renvoyais des captures d'écran (Console Unity, `git status`, `git diff`, sorties `adb`) pour vérifier le résultat avant de continuer.

---

## 1. Comprendre mon rôle et mettre en place ma sandbox

- **Objectif** : comprendre mes responsabilités à partir du README et créer `Sandbox_Ny.unity`.
- **Ce que l'IA a produit** : un résumé du rôle « Tests, builds et performance » ; une copie exacte de `Sandbox_Template.unity` renommée `Sandbox_Ny.unity`.
- **Vérification** : ouverture de la scène dans Unity (rig XR, sol, lumière présents) ; comparaison de fichiers (`diff`) identique au template.
- **Modifié / rejeté** : rien.

## 2. ArrowPool (PR #4)

- **Objectif** : réutiliser les flèches au lieu de les créer et détruire à chaque tir, pour éviter les saccades sur le Quest 3.
- **Ce que l'IA a produit** : les scripts `ArrowPool.cs`, `PooledArrow.cs`, `IPoolable.cs` et un script de test `Testing/ArrowPoolTester.cs` (tir à la touche Espace, rafale à la touche B).
- **Vérification** :
  - compilation sans erreur dans Unity 6.6 ;
  - test dans `Sandbox_Ny` avec le prefab `Arrow` d'Ahamed : le pool crée 20 flèches au démarrage, plafonne à 30 en jeu, puis recycle les plus anciennes (125 recyclages observés pendant une rafale, aucune nouvelle instanciation) ; retour automatique dans le pool après 20 s ;
  - plus tard, dans `main`, l'arc d'Ahamed utilise le pool (« 3 en jeu | 17 dispo | 20 créées »).
- **Modifié / rejeté** : rien dans le code. La flèche de test proposée par l'IA n'a pas été créée, puisque le prefab d'Ahamed existait déjà.

## 3. DebugOverlay (PR #4)

- **Objectif** : afficher en VR les FPS, le temps par frame, la mémoire et l'état du pool.
- **Ce que l'IA a produit** : `DebugOverlay.cs`, qui construit lui-même un panneau en World Space qui suit la tête ; affichage/masquage avec le bouton Menu de la manette gauche ou F1.
- **Vérification** : le panneau s'affiche en Play Mode avec le XR Device Simulator, et les compteurs du pool évoluent pendant les tirs.
- **Modifié / rejeté** :
  - la première version utilisait `XRDevice.refreshRate`, une API obsolète dans Unity 6.6 (deux avertissements CS0618 dans la Console). L'IA l'a remplacée par `XRDisplaySubsystem.TryGetDisplayRefreshRate` ;
  - j'ai changé `Height Offset` à 0.2, parce que le panneau était caché derrière la manette gauche.

## 4. Git et pull requests

- **Objectif** : committer uniquement mes fichiers et ouvrir les PR.
- **Ce que l'IA a produit** : les commandes Git, le tri des fichiers à inclure ou non, et les descriptions des PR #4, #5 et #38.
- **Vérification** : relecture de chaque `git status` et `git diff` avant `git add`.
- **Modifié / rejeté** : sur recommandation de l'IA, je n'ai pas committé les `.mat` de XR Interaction Toolkit, `DefaultVolumeProfile`, `UniversalRenderPipelineGlobalSettings`, `UnityConnectSettings`, les lignes `preloadedAssets` ajoutées par les builds, ni le `m_CurrentDeploymentTargetId` du profil de build (modifications automatiques de Unity ou propres à mon PC).

## 5. Configuration Android et premier APK (PR #5, tâche 008 partie A)

- **Objectif** : passer le projet en Android, configurer OpenXR et générer un APK de `Main.unity`.
- **Ce que l'IA a produit** : les étapes (modules Unity, Build Profiles, IL2CPP/ARM64, OpenXR, Project Validation) et la vérification de mes captures.
- **Vérification** : Project Validation à 0 problème ; build réussi (`INFO4900_Archery_v0.1.apk`).
- **Modifié / rejeté** : les premières instructions de l'IA décrivaient l'ancienne fenêtre Build Settings ; dans Unity 6.6, il a fallu d'abord créer un profil de build Android. L'IA a corrigé ses instructions à partir de ma capture.

## 6. Section « Compiler pour le Quest 3 » du README (PR #5)

- **Objectif** : documenter le build pour que n'importe quel membre puisse générer l'APK.
- **Ce que l'IA a produit** : la section en anglais et en français, et un script Python (`ajout_readme_quest3.py`) pour l'insérer avant les deux `## Backlog`.
- **Vérification** : `grep` sur le README, relecture sur GitHub.
- **Modifié / rejeté** :
  - le premier script de l'IA utilisait la syntaxe bash `<<'EOF'`, qui ne fonctionne pas dans mon terminal fish ; elle l'a remplacé par un fichier `.py` ;
  - pour ajouter la ligne des profils de manettes OpenXR, les commandes `sed` de l'IA ont mis la ligne anglaise dans les deux tableaux ; corrigé par une seconde commande qui traduit la ligne dans la partie française.

## 7. Correction du `.gitignore` (PR #5)

- **Objectif** : ignorer le dossier temporaire `.utmp/` de Unity.
- **Ce que l'IA a produit** : la commande `echo ".utmp/" >> .gitignore`.
- **Vérification** : signalée par l'équipe ; la commande avait collé `.utmp/` à la fin de la ligne précédente (`projet_de_cours_info_4900.pdf.utmp/`), car le fichier ne se terminait pas par un retour à la ligne.
- **Modifié / rejeté** : erreur de l'IA, corrigée avec une commande `sed` qui sépare les deux lignes, vérifiée avec `tail`.

## 8. Résolution du conflit sur `Sandbox_Ny.unity`

- **Objectif** : résoudre les 7 conflits entre ma branche `build/premier-deploiement` et `main`.
- **Ce que l'IA a produit** : l'analyse du fichier en conflit (la version de `main` contenait déjà tout le contenu de ma branche, plus l'arc, `BowKeyboardTester` et `TeleportPad_01`) et les commandes (`git stash`, `git merge origin/main`, `git checkout --theirs`).
- **Vérification** : ouverture de `Sandbox_Ny` dans Unity après la fusion, test en Play Mode.
- **Modifié / rejeté** : rien.

## 9. Commit réalisé avec Claude Code

- **Objectif** : ajouter `Sandbox_Ny` et retirer de `ProjectSettings.asset` les `preloadedAssets` XR ajoutés temporairement par les builds.
- **Ce que l'IA a produit** : le commit `d2ea1b0` (« Ajout de Sandbox_Ny et nettoyage des preloadedAssets XR »), préparé par Claude Code dans mon dépôt.
- **Vérification** : relecture du message et du contenu du commit (`git log`, `git show`).
- **Modifié / rejeté** : j'ai réécrit le message du commit avant de le pousser (`git commit --amend`).

## 10. Test sur le casque (tâche 008 partie B) et correctif Meta Quest Support (PR #38)

- **Objectif** : installer et tester l'APK sur le Meta Quest 3.
- **Ce que l'IA a produit** : les étapes de configuration du casque (mode développeur, association, manettes, réinitialisation), la règle udev pour Linux, les commandes `adb` (`install`, `pm list packages`, `monkey`, `logcat`, `dumpsys`), puis le diagnostic.
- **Vérification** :
  - au premier test, l'appli s'ouvrait dans une petite fenêtre 2D noire. L'IA a analysé le `logcat` (session OpenXR active, mais surface Android 1280×800) et proposé de vérifier le manifeste avec `dumpsys` : la catégorie `com.oculus.intent.category.VR` était absente ;
  - après activation de **Meta Quest Support** dans OpenXR (onglet Android), la catégorie est présente et l'appli se lance en VR. Tête, manettes, sol et fonctionnalités de `Main` testés dans le casque.
- **Modifié / rejeté** : le correctif ne contient qu'un fichier (`OpenXR Package Settings.asset`) ; les autres fichiers modifiés par le build ont été exclus après lecture du `git diff`.

## 11. Renommage de l'application (« Archery Range »)

- **Objectif** : remplacer l'identifiant par défaut du modèle Unity (`com.UnityTechnologies.com.unity.template.urpblank`).
- **Ce que l'IA a produit** : des propositions de noms, les champs à modifier (Company Name, Product Name, Package Name) et la méthode `git add -p` pour ne committer que ces lignes.
- **Vérification** : `grep` dans `ProjectSettings.asset` ; un premier build gardait l'ancien identifiant, car l'APK n'avait pas été regénéré après la modification ; vérifié ensuite avec `adb shell pm list packages`.
- **Modifié / rejeté** : nom choisi par l'équipe parmi les propositions (« Archery Range », `com.INFO4900.ArcheryRange`). Lignes `preloadedAssets` refusées lors du `git add -p`.

## 12. Affichage du jeu sur l'écran du PC

- **Objectif** : montrer ce que voit le joueur pendant les tests et la démonstration.
- **Ce que l'IA a produit** : deux méthodes, la diffusion Meta (oculus.com/casting) et `scrcpy` par USB, avec un recadrage sur un seul œil (`--crop`).
- **Vérification** : à compléter.
- **Modifié / rejeté** : les valeurs de recadrage proposées par l'IA sont approximatives et doivent être ajustées selon `adb shell wm size`.

---

## Bilan

- **Produit principalement par l'IA** : le code des systèmes `ArrowPool` et `DebugOverlay`, les sections du README, les descriptions de PR.
- **Fait par moi** : toutes les manipulations dans Unity, le terminal et le casque, les tests et la validation de chaque étape à partir des résultats réels.
- **Erreurs de l'IA repérées et corrigées** : API obsolète dans `DebugOverlay`, commande qui a cassé le `.gitignore`, syntaxe bash incompatible avec fish, `sed` qui a mis la mauvaise langue dans un tableau du README, instructions de build ne correspondant pas à Unity 6.6.
