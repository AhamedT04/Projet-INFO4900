# 012 – Score des cibles, son et effet d'impact

**Responsable :** Ghita

**Objectif :** Quand une flèche touche une cible, calculer les points selon l'anneau touché, jouer un son, afficher un petit effet, et annoncer le résultat au reste du jeu par `ScoreEvents`.

**Avant de commencer :** le prefab `Range` (fiche 007) doit être fusionné dans `main`, ainsi que `Assets/_Project/Core/Scripts/ScoreEvents.cs`.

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

## Calculer les points

Ajouter un script `Target.cs` sur le prefab `Target` :

1. Dans `OnCollisionEnter`, vérifier que l'objet qui touche est bien une flèche (`collision.collider.GetComponentInParent<Arrow>() != null`). Ignorer le reste.
2. Récupérer le point d'impact : `collision.GetContact(0).point`.
3. Mesurer la distance entre ce point et le centre de la cible, **dans le plan de la face** (on ignore l'épaisseur).
4. Convertir cette distance en points. Par exemple, avec 5 anneaux de même largeur : centre = 10, puis 8, 6, 4, 2. Hors des anneaux (support, bord) = 0, et on n'appelle pas `ReportHit`.

> **Astuce :** `transform.InverseTransformPoint(point)` donne le point dans le repère de la cible, ce qui rend le calcul indépendant de sa rotation et de sa position.

> **Point important :** la flèche se plante et devient kinematic au premier contact (`Arrow.cs`). La cible reçoit donc un seul `OnCollisionEnter` par flèche, il n'y a pas de double comptage à gérer.

## Son et effet

- Un son d'impact (Audio Source sur la cible, en 3D pour qu'on l'entende venir de la cible).
- Un petit effet visuel au point d'impact (Particle System léger, peu de particules : on vise 72 Hz sur le Quest 3).
- Noter la source et la licence de chaque son ou effet importé dans la liste des licences.

## Vérifier

Dans `Sandbox_Ghita`, placer l'arc d'Ahamed (prefab `Bow`, sans sauvegarder la scène si on ne veut pas le garder) ou tirer avec `BowKeyboardTester`. Ajouter temporairement un `Debug.Log` des points pour vérifier : centre = 10, bord = 2, support = rien. Aucune erreur rouge dans la Console.

## Sauvegarder et partager

Committer avec les `.meta`, pousser, ouvrir une PR vers `main` avec `Closes #19`.

## Structure de fichiers recommandée

```
Assets/_Project/Environment/
├── Prefabs/Target.prefab      (script Target ajouté)
├── Scripts/Target.cs
└── Audio/                     (son d'impact)
```
