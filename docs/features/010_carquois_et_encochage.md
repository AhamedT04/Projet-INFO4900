# 010 – Carquois et encochage

**Responsable :** Ahamed

**Objectif :** Rendre le tir réaliste et en faire la 3e interaction significative du projet : le joueur prend une flèche dans un carquois, l'encoche sur la corde, puis tire. Sans flèche encochée, la corde peut être tendue mais rien ne part.

**Avant de commencer :** `ScoreEvents` et ces fiches doivent être fusionnés dans `main`, ainsi que l'ArrowPool de Rayann (déjà fait, PR #4). Le diagnostic de portée (issue #10) doit être terminé, pour ne pas mélanger deux problèmes.

---

## Récupérer la dernière version et créer une branche

1. `git checkout main` puis `git pull`.
2. Créer la branche `ahamed/carquois`.
3. Travailler uniquement dans `Sandbox_Ahamed`.

## Rendre la flèche saisissable

Ajouter au prefab `Arrow` un **XR Grab Interactable** pour qu'on puisse la tenir en main. Tant qu'elle est tenue, son Rigidbody reste kinematic : c'est `Arrow.Launch()` qui l'active au tir, comme aujourd'hui.

> **Point important :** les flèches viennent de l'ArrowPool. Une flèche rendue au pool doit redevenir saisissable et non plantée. Si un état reste « collé » d'un tir à l'autre, implémenter `IPoolable` sur `Arrow` pour le remettre à zéro dans `OnTakenFromPool()`.

## Créer le carquois

Créer un objet `Quiver` (un cylindre suffit en version grise) avec un **collider en trigger**. Quand la main du joueur est dans le trigger et qu'il appuie sur le bouton de saisie, le carquois prend une flèche dans l'ArrowPool (`ArrowPool.Instance.Get(...)`) et la met directement dans la main (sélection forcée avec l'`XRInteractionManager`).

Placer le carquois là où le joueur le retrouve facilement : à côté du poste de tir, ou attaché au rig (dans le dos ou à la hanche). Commencer par le poste de tir, c'est plus simple à tester.

## Ajouter l'encoche sur la corde

Ajouter sur la corde un **XR Socket Interactor** (l'encoche). Quand la flèche tenue arrive près de la corde, elle s'y accroche et suit la corde quand on la tend.

## Modifier le tir

Aujourd'hui, `ArrowLauncher` crée une flèche neuve au relâchement. Avec l'encochage :

- au relâchement, si une flèche est encochée, c'est **cette flèche** qui est décochée (on la libère du socket, puis `Launch(direction * maxSpeed * tension)`) ;
- si aucune flèche n'est encochée, il ne se passe rien ;
- garder l'ancien comportement disponible pour `BowKeyboardTester` dans la sandbox (case à cocher dans l'inspecteur), pour pouvoir continuer à tester au clavier.

## Vérifier

Dans `Sandbox_Ahamed`, avec le simulateur XR :

1. prendre une flèche au carquois ;
2. l'encocher, tendre, relâcher : elle part ;
3. tendre et relâcher sans flèche : rien ne part ;
4. tirer plus de 30 flèches : le pool recycle sans erreur.

La Console ne doit afficher aucune erreur rouge.

## Mettre à jour le journal

Ajouter une entrée dans `docs/journal-interactions.md` : choix du socket, place du carquois, problèmes rencontrés, usage de l'IA.

## Sauvegarder et partager

Committer tous les fichiers avec leurs `.meta`, pousser la branche et ouvrir une PR vers `main` avec `Closes #16`.

## Structure de fichiers recommandée

```
Assets/_Project/Interactions/
├── Prefabs/
│   ├── Arrow.prefab        (XR Grab Interactable ajouté)
│   ├── Bow.prefab          (socket d'encoche ajouté)
│   └── Quiver.prefab
└── Scripts/
    ├── ArrowLauncher.cs    (tire la flèche encochée)
    └── Quiver.cs
```
