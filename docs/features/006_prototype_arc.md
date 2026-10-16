# 006 – Mise en ordre du prototype de l'arc

**Responsable :** Ahamed

**Objectif :** Intégrer le prototype de l'arc (branche `ahamed/interactions`) à l'organisation du projet : structure des dossiers, prefabs et documentation, sans changer son fonctionnement.

**Avant de commencer :** la tâche 009 de Riley (configuration XR et scènes de base) doit déjà être fusionnée dans `main`. Le prototype v1 est déjà fonctionnel (tension de la corde, tir, balistique, retour haptique, outil de test au clavier). Ahamed est responsable de l'arc **et** de la flèche.

---

## Continuer sur sa branche

Travailler sur la branche existante `ahamed/interactions`. Avant de commencer, récupérer les dernières modifications de `main` dans cette branche, pour partir de la version à jour du projet.

## Déplacer les fichiers dans la structure du projet

Le dossier `Assets/_Project/Interactions/` existe déjà (créé par la tâche 009). Y déplacer le **contenu** de `Assets/Interactions/` (les sous-dossiers `Prefabs/`, `Scripts/`, `Materials/`), en respectant la structure décrite dans le README. Supprimer ensuite l'ancien dossier `Assets/Interactions/`, devenu vide, ainsi que le fichier `.gitkeep` du nouveau dossier, qui n'est plus nécessaire.

> **Attention :** ne pas glisser le dossier `Interactions` entier dans `_Project/`. Comme un dossier du même nom existe déjà, Unity le renommerait en `Interactions 1` au lieu de fusionner les deux.

> **Point important :** faire le déplacement **dans Unity** (glisser-déposer dans la fenêtre Project), et non dans l'explorateur de fichiers. Unity met alors à jour toutes les références entre les scènes, les prefabs et les scripts.

> **Astuce :** `BowSetupTool.cs` contient le chemin `Assets/Interactions` écrit en dur. Le mettre à jour, sinon l'outil recréera l'ancien dossier.

## Renommer la scène de test

Déplacer et renommer `Test_Interactions.unity` en `Assets/Scenes/Sandbox/Sandbox_Ahamed.unity`, pour suivre la convention des scènes sandbox.

## Faire de l'arc un prefab

L'arc n'existe pour l'instant que dans la scène de test. Le transformer en **prefab** `Bow` dans `Assets/_Project/Interactions/Prefabs/`, avec tout ce dont il a besoin pour fonctionner (corde, `BowString`, `ArrowLauncher` relié au prefab `Arrow`). C'est ce prefab qui sera ajouté à la scène principale.

> **Astuce :** laisser `BowKeyboardTester` **en dehors** du prefab, sur un objet séparé de la scène sandbox qui pointe vers la corde de l'arc. L'outil de test reste ainsi disponible dans la sandbox, mais n'arrivera jamais dans la scène principale ni dans le jeu final.

## Vérifier que tout fonctionne encore

Lancer le mode Play dans `Sandbox_Ahamed` et refaire les tests du journal : saisir l'arc, tirer avec la touche F, vérifier que la flèche part, suit une trajectoire et se plante dans le cube. Vérifier aussi que la **Console** n'affiche aucune erreur ni référence manquante.

> **Rappel :** les modifications faites en mode Play sont perdues à l'arrêt. Il faut faire ses modifications quand le mode Play est arrêté.

## Préparer une explication du code

Le code a été généré en partie avec l'IA. Lors de la démonstration, la professeure peut demander à n'importe quel membre d'expliquer un script. Être prêt à expliquer, en particulier :

- le calcul de la tension dans `BowString` (projection de la main sur l'axe de tir);
- le lien entre `BowString` et `ArrowLauncher` (l'événement `Released`);
- pourquoi les collisions entre la flèche, l'arc et le joueur sont ignorées.

Présenter brièvement le prototype à l'équipe lors de la prochaine réunion.

## Mettre à jour le journal

Ajouter une entrée au journal de conception pour cette mise en ordre : ce qui a été déplacé, le nouveau prefab `Bow`, et les éventuels problèmes rencontrés.

## Sauvegarder et partager

Committer **tous** les fichiers déplacés et nouveaux, **avec leurs fichiers `.meta`**. Pousser la branche et ouvrir une **pull request** sur GitHub vers `main`.

## Structure de fichiers recommandée

```
Assets/
├── Scenes/Sandbox/
│   └── Sandbox_Ahamed.unity
└── _Project/Interactions/
    ├── Prefabs/
    │   ├── Bow.prefab
    │   └── Arrow.prefab
    ├── Scripts/
    │   ├── Arrow.cs
    │   ├── ArrowLauncher.cs
    │   ├── BowString.cs
    │   ├── BowKeyboardTester.cs
    │   └── Editor/
    │       └── BowSetupTool.cs
    └── Materials/
        ├── Arrow_Shaft.mat
        ├── Arrow_Tip.mat
        ├── Bow_Nock.mat
        ├── Bow_String.mat
        └── Bow_Wood.mat
docs/
└── journal-interactions.md
```

Chaque fichier et dossier est accompagné de son fichier `.meta` (sauf dans `docs/`, qui est en dehors de Unity).
