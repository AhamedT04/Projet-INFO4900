# 007 – Champ de tir en version grise

**Responsable :** Ghita

**Objectif :** Construire la structure du champ de tir avec des formes simples, à l'échelle réelle, pour pouvoir y tester la locomotion et le tir.

**Avant de commencer :** la scène modèle de Riley (`Sandbox_Template`) doit déjà être poussée sur GitHub, avec les **Starter Assets** de XRI importés.

---

## Récupérer la dernière version et créer une branche

1. Faire `git pull` sur `main` pour récupérer la dernière version, y compris la scène modèle de Riley.
2. Créer une branche personnelle, par exemple `feature/range-ghita`. Tout le travail de cette tâche se fait sur cette branche.
3. Ouvrir le projet dans Unity Hub.

## Créer sa scène sandbox

1. Dans la fenêtre **Project** (en bas), aller dans `Assets/Scenes/Sandbox/`.
2. Cliquer sur `Sandbox_Template`, appuyer sur **Ctrl+D** pour la dupliquer, puis renommer la copie `Sandbox_Ghita`.
3. Double-cliquer dessus pour l'ouvrir. Son nom apparaît maintenant en haut de la **Hierarchy** (à gauche).

## Agrandir le terrain

Agrandir le sol pour qu'il puisse contenir tout le champ de tir : au moins une quarantaine de mètres de long. Dans Unity, 1 unité = 1 mètre.

> **Astuce :** une « version grise » (*grey-box*) utilise uniquement des formes simples (cubes, cylindres) sans détails. Le but est de valider les distances et l'échelle avant d'investir du temps dans les modèles 3D.

## Créer une cible

Créer une cible simple (par exemple un cylindre aplati et redressé, posé sur un support) avec une taille réaliste : une vraie cible de tir à l'arc mesure environ 80 cm à 1,2 m de diamètre. En faire un **prefab** `Target`, puisque cette cible sera réutilisée plusieurs fois et recevra plus tard la logique de pointage.

## Placer les cibles

Placer au moins trois cibles, à partir du prefab, à des distances différentes du côté des tireurs (par exemple 10 m, 20 m et 30 m), pour offrir plusieurs niveaux de difficulté.

## Placer les postes de tir

Marquer au moins trois postes de tir, d'où le joueur visera les cibles, avec des **objets vides** (`Station_1`, `Station_2`, `Station_3`). Un objet vide n'a pas d'apparence : il sert uniquement de repère de position et de direction. Orienter chaque repère vers les cibles (son axe Z, la flèche bleue dans la vue Scene).

> **Note :** l'objet visible du poste de tir est la plateforme de téléportation de Rokiatou (`TeleportPad`). Riley la placera sur ces repères dans la scène principale. Ghita décide donc **où** sont les postes, et Rokiatou fournit **ce qui s'y trouve**.

## En faire un prefab

Regrouper tous les éléments sous un objet parent `Range`, puis le transformer en **prefab** et le ranger dans `Assets/_Project/Environment/`. C'est ce prefab qui sera ajouté à la scène principale.

> **Note :** le prefab `Target` peut rester à l'intérieur du prefab `Range` (on parle de prefab imbriqué). Une modification de `Target` se répercutera sur toutes les cibles du terrain.

## Vérifier l'échelle avec le simulateur

Placer le **XR Origin** sur l'un des repères de poste de tir, puis lancer le mode Play et regarder les cibles avec le simulateur XR. Vérifier que les tailles et les distances semblent crédibles du point de vue du joueur. Ajuster si quelque chose paraît trop grand, trop petit ou trop proche.

> **Rappel :** les modifications faites en mode Play sont perdues à l'arrêt. Il faut faire ses modifications quand le mode Play est arrêté.

## Sauvegarder et partager

Committer **tous** les nouveaux fichiers : la scène, les prefabs, les matériaux **et leurs fichiers `.meta`**. Pousser la branche et ouvrir une **pull request** sur GitHub.

## Structure de fichiers recommandée

```
Assets/
├── Scenes/Sandbox/
│   └── Sandbox_Ghita.unity
└── _Project/Environment/
    ├── Prefabs/
    │   ├── Range.prefab
    │   └── Target.prefab
    └── Materials/
        └── (matériaux du terrain et des cibles)
```

Chaque fichier est accompagné de son fichier `.meta`.
