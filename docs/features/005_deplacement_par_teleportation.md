# 005 – Déplacement par téléportation

**Responsable :** Rokiatou

**Objectif :** Se déplacer entre deux postes de tir par téléportation.

**Avant de commencer :** la scène modèle de Riley (`Sandbox_Template`) doit déjà être poussée sur GitHub, avec les **Starter Assets** de XRI importés.

---

## Récupérer la dernière version et créer une branche

1. Faire `git pull` sur `main` pour récupérer la dernière version, y compris la scène modèle de Riley.
2. Créer une branche personnelle, par exemple `feature/teleport-rokiatou`. Tout le travail de cette tâche se fait sur cette branche.
3. Ouvrir le projet dans Unity Hub.

## Créer sa scène sandbox

1. Dans la fenêtre **Project** (en bas), aller dans `Assets/Scenes/Sandbox/`.
2. Cliquer sur `Sandbox_Template`, appuyer sur **Ctrl+D** pour la dupliquer, puis renommer la copie `Sandbox_Rokiatou`.
3. Double-cliquer dessus pour l'ouvrir. Son nom apparaît maintenant en haut de la **Hierarchy** (à gauche).

## Créer la première plateforme

Ajouter à la scène un objet simple (un cube aplati, par exemple) qui servira de plateforme de téléportation. Le placer au sol, à quelques mètres devant le joueur, avec une taille réaliste : dans Unity, 1 unité = 1 mètre.

> **Astuce :** la téléportation détecte l'objet grâce à son **collider** (sa forme invisible). Le collider doit bien correspondre à la forme visible de la plateforme. Un cube convient bien. Le collider d'un cylindre aplati, lui, dépasse au-dessus de l'objet.

## Lui donner une couleur

Créer un matériau et l'appliquer à la plateforme pour qu'elle soit bien visible dans la scène.

## En faire une cible de téléportation

Ajouter à la plateforme le composant **Teleportation Anchor** du XR Interaction Toolkit. C'est lui qui indique au rig XR qu'on peut s'y téléporter. Explorer ses réglages, en particulier **Match Orientation**, qui détermine dans quelle direction le joueur regarde après la téléportation.

> **Point important :** le rayon de téléportation des Starter Assets ne détecte que les objets dont l'**Interaction Layer Mask** est réglé sur la couche *Teleport*. Si ce réglage est oublié, le rayon reste rouge sur la plateforme.

## En faire un prefab

Transformer la plateforme en **prefab** et le ranger dans `Assets/_Project/Locomotion/`. Le prefab est ce qui sera partagé avec l'équipe et ajouté à la scène principale. Toute modification du prefab se répercute ensuite sur toutes les plateformes de toutes les scènes.

## Ajouter la deuxième plateforme

Placer une deuxième plateforme, à partir du prefab, à quelques mètres de la première. Les deux plateformes représentent deux postes de tir.

## Vérifier le rig

S'assurer que le **XR Origin** de la scène contient bien un **Teleportation Provider**. Il est déjà inclus dans le rig des Starter Assets, mais c'est lui qui effectue réellement la téléportation : sans lui, rien ne se passe.

## Tester avec le simulateur

Lancer le mode Play et utiliser le simulateur XR (son panneau d'aide affiche les commandes) pour faire apparaître le rayon de téléportation. Vérifier qu'on peut se téléporter d'une plateforme à l'autre, et que le rayon reste invalide sur le sol.

> **Rappel :** les modifications faites en mode Play sont perdues à l'arrêt. Il faut faire ses modifications quand le mode Play est arrêté.

## Sauvegarder et partager

Committer **tous** les nouveaux fichiers : la scène, le prefab, le matériau **et leurs fichiers `.meta`**. Pousser la branche et ouvrir une **pull request** sur GitHub.

## Structure de fichiers recommandée

```
Assets/
├── Scenes/Sandbox/
│   └── Sandbox_Rokiatou.unity
└── _Project/Locomotion/
    ├── Prefabs/
    │   └── TeleportPad.prefab
    └── Materials/
        └── TeleportPad_Mat.mat
```

Chaque fichier est accompagné de son fichier `.meta`.
