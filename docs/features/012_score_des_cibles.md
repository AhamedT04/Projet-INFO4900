# 012 – Score des cibles, son et effet d'impact

**Responsable :** Ghita

**Objectif :** Quand une flèche touche une cible, calculer les points selon la zone touchée, jouer un son, afficher un petit effet, et annoncer le résultat au reste du jeu par `ScoreEvents`.

**Avant de commencer :** le prefab `Range` (fiche 007) et `Assets/_Project/Core/Scripts/ScoreEvents.cs` sont déjà dans `main`.

> **Mise à jour du 24 nov. :** le script va sur **`Target_Disc`** (l'objet qui a le collider), pas sur la racine `Target`, et le score suit les **10 zones** du tir à l'arc officiel au lieu de 5 anneaux. Voir « Où mettre le script » et « Calculer les points ».

---

## Récupérer la dernière version et créer une branche

1. `git checkout main` puis `git pull`.
2. Créer la branche `feature/score-ghita`.
3. Travailler dans `Sandbox_Ghita`.

## Le contrat à respecter

Le score passe par une seule classe, déjà écrite dans `Core/` :

```csharp
ScoreEvents.ReportHit(points, pointImpact);
```

La cible appelle cette méthode, et c'est tout. Elle n'a pas besoin de savoir qui affiche le score (Rokiatou, 014) ni qui le compte (Ahamed, 011). Ne pas modifier `ScoreEvents.cs` : si le contrat ne suffit pas, poser la question à Ahamed.

## Où mettre le script

Le prefab `Target` contient deux enfants : `Target_Disc` (la face, avec un Mesh Collider) et `Target_Support` (le pied, avec un Box Collider). La racine `Target` n'a **aucun** collider.

Dans Unity, `OnCollisionEnter` est envoyé à l'objet qui porte le collider touché. Un script posé sur la racine `Target` ne serait donc **jamais appelé**. Il faut créer le script `TargetFace.cs` et le mettre sur **`Target_Disc`**.

> **Astuce :** comme le script n'est que sur la face, une flèche qui touche le support ne rapporte rien, sans code en plus.

## Calculer les points

On suit le blason officiel : **10 zones de même largeur**, 10 points au centre, 1 point sur le bord extérieur, 0 en dehors. Une flèche qui touche une ligne compte pour la zone **supérieure**.

Dans `OnCollisionEnter` :

1. Vérifier que l'objet qui touche est bien une flèche : `collision.collider.GetComponentInParent<Arrow>() != null`. Ignorer le reste.
2. Récupérer le point d'impact : `collision.GetContact(0).point`.
3. Le ramener dans le repère du disque : `transform.InverseTransformPoint(point)`. Le disque est un cylindre Unity tourné de 90° : sa face est le plan **X-Z local**, de rayon local **0,5**.
4. Calculer la distance au centre en mètres, en tenant compte de l'échelle du disque, puis la zone :

```csharp
const float ShaftRadius = 0.0075f; // rayon de la flèche : la ligne touchée compte pour la zone supérieure

Vector3 local = transform.InverseTransformPoint(point);
float r = new Vector2(local.x * transform.lossyScale.x, local.z * transform.lossyScale.z).magnitude;
float R = 0.5f * transform.lossyScale.x;   // rayon réel du blason
float d = Mathf.Max(0f, r - ShaftRadius);
if (d >= R) return;                         // hors du blason : manqué, pas de ReportHit
int points = 10 - Mathf.FloorToInt(d / (R / 10f));
ScoreEvents.ReportHit(points, point);
```

> **Point important :** la flèche se plante et devient kinematic au premier contact (`Arrow.cs`). La cible reçoit donc un seul `OnCollisionEnter` par flèche, il n'y a pas de double comptage à gérer.

## Dessiner le blason

Les anneaux **visibles** doivent tomber exactement sur les zones du calcul, sinon le joueur verra des points qui ne correspondent pas à ce qu'il voit.

- La méthode la plus sûre : un **Quad** avec une texture de blason (10 zones, couleurs officielles : or, rouge, bleu, noir, blanc), posé 1 cm devant la face de `Target_Disc`, **sans collider**, avec un matériau URP *Unlit*.
- À éviter : empiler 5 ou 10 disques très proches les uns des autres. À 30 m, ils scintillent.
- Si la texture vient d'Internet ou d'un pack, noter sa source et sa licence.

## Son et effet

- **Son d'impact :** une Audio Source sur la cible, en 3D (*Spatial Blend* = 1), avec **Min Distance = 10 m**. Sinon, on ne l'entend presque pas à 30 m.
- **Effet visuel :** un seul Particle System par cible, déplacé au point d'impact puis rejoué (`Play()`). Pas d'`Instantiate` à chaque tir : on vise 72 Hz sur le Quest 3.
- Noter la source et la licence de chaque son ou effet importé.

## Vérifier

Dans `Sandbox_Ghita`, placer le prefab `Bow` de l'arc (sans sauvegarder la scène si on ne veut pas le garder) et tirer avec la touche F (`BowKeyboardTester`). Ajouter temporairement un `Debug.Log` des points pour vérifier : centre = 10, bord = 1, support = rien, à côté = rien. Aucune erreur rouge dans la Console.

## Sauvegarder et partager

Committer avec les `.meta`, pousser, ouvrir une PR vers `main` avec `Closes #19`.

## Structure de fichiers recommandée

```
Assets/_Project/Environment/
├── Prefabs/Target.prefab      (TargetFace sur Target_Disc, Quad du blason)
├── Scripts/TargetFace.cs
├── Textures/Blason.png
└── Audio/                     (son d'impact)
```
