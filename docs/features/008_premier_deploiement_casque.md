# 008 – Premier déploiement sur le casque

**Responsable :** Rayann

**Objectif :** Déployer la scène principale (`Main.unity`) sur le Meta Quest 3, pour apprendre et mettre en place le processus de build qui servira pendant tout le projet.

**Avant de commencer :** la scène principale de Riley (`Main.unity`) doit déjà être poussée sur GitHub, avec les **Starter Assets** de XRI importés. Pour l'instant, elle contient seulement le sol et le rig XR, ce qui suffit pour valider le processus de build.

La tâche se fait en deux parties : la **partie A** ne demande pas de casque, la **partie B** se fait lors de la première séance avec le casque.

---

## Récupérer la dernière version et créer une branche

1. Faire `git pull` sur `main` pour récupérer la dernière version, y compris la scène principale de Riley.
2. Créer une branche personnelle, par exemple `feature/build-ny`. Tout le travail de cette tâche se fait sur cette branche.
3. Ouvrir le projet dans Unity Hub.

---

# Partie A : Préparer le build (sans casque)

## Installer le module Android

Le Quest fonctionne sous Android. Dans **Unity Hub**, ajouter le module **Android Build Support** (avec le SDK, le NDK et OpenJDK) à la version de Unity du projet.

## Passer le projet sur Android

Changer la plateforme du projet pour **Android** dans les **Build Profiles**. La première conversion peut prendre plusieurs minutes.

## Configurer la XR pour Android

Dans **Project Settings → XR Plug-in Management**, onglet **Android** : activer **OpenXR** avec le groupe de fonctionnalités **Meta Quest**, puis ajouter les profils de manettes du Quest dans les réglages OpenXR de l'onglet Android. Corriger ensuite ce que signale **Project Validation** pour Android.

## Vérifier la scène du build

Dans les **Build Profiles**, vérifier que `Main.unity` est la seule scène de la liste des scènes du build.

> **Point important :** ne pas modifier `Main.unity`. Seul Riley modifie cette scène. Si quelque chose manque ou pose problème dans la scène, le signaler à Riley.

## Générer l'APK

Générer un fichier **APK** (le format d'installation des applications Android) à partir des Build Profiles.

## Documenter les étapes

Ajouter au README une section qui explique comment compiler le projet pour le Meta Quest 3 : modules à installer, réglages à vérifier, étapes du build. Un autre membre doit pouvoir générer l'APK en suivant uniquement ces instructions.

---

# Partie B : Installer et tester (avec le casque)

## Préparer le casque

Le **mode développeur** doit être activé sur le Quest (via l'application Meta Horizon sur téléphone, avec un compte développeur Meta). Se renseigner auprès de la professeure ou du laboratoire : le casque du laboratoire l'a peut-être déjà.

Brancher le casque à l'ordinateur et accepter l'autorisation de débogage USB qui apparaît dans le casque.

## Installer l'APK

Installer l'APK sur le casque, par exemple avec **Build And Run** dans Unity (qui génère et installe en une seule étape) ou avec l'outil `adb`.

## Tester dans le casque

Lancer l'application depuis la bibliothèque du Quest (section *Sources inconnues*) et vérifier :

- l'application s'ouvre en VR (et non dans une fenêtre 2D plate);
- le sol apparaît sous ses pieds, à la bonne hauteur;
- les mouvements de la tête sont suivis;
- les deux manettes sont visibles et suivent les mains;
- le rayon de téléportation apparaît avec le joystick.

Noter tout problème rencontré dans les instructions du README, pour que le prochain build se passe sans difficulté.

---

## Sauvegarder et partager

Committer le README et les réglages XR et Android modifiés (avec leurs fichiers `.meta`). Ne pas committer l'APK : c'est un fichier généré, trop volumineux pour le dépôt. Pousser la branche et ouvrir une **pull request** sur GitHub.

## Structure de fichiers recommandée

Cette tâche ne crée pas de nouveaux assets : elle modifie surtout des réglages existants.

```
Projet-INFO4900/
├── README.md               ← section sur la compilation pour le Quest
├── Assets/XR/              ← réglages XR pour Android (modifiés)
├── ProjectSettings/        ← réglages du projet pour Android (modifiés)
└── Builds/                 ← APK générés (ignorés par Git)
```
