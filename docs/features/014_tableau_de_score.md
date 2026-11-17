# 014 – Tableau de score physique

**Responsable :** Rokiatou

**Objectif :** Afficher le score dans le champ de tir, sur un tableau qui fait partie du décor (comme un vrai panneau de score), et non sur l'écran du casque.

**Avant de commencer :** `Assets/_Project/Core/Scripts/ScoreEvents.cs` doit être dans `main`. Les cibles de Ghita (012) ne sont **pas** nécessaires pour commencer.

---

## Récupérer la dernière version et créer une branche

Continuer sur `feature/ui-rokiatou` (même branche que 013), ou en créer une nouvelle à partir de `main` à jour.

## Créer le tableau

1. Un support simple (cube aplati) avec un **Canvas en World Space** devant.
2. Deux textes TextMeshPro : le **total** de la manche et le **dernier tir** (par exemple « +8 »).
3. Taille et position : lisible depuis les postes de tir, sans gêner la vue sur les cibles. Le placer sur le côté, entre les postes et la cible de 10 m.

## Écouter le score

Ajouter un script `ScoreBoard.cs` sur le tableau :

```csharp
void OnEnable()  => ScoreEvents.TargetHit += OnTargetHit;
void OnDisable() => ScoreEvents.TargetHit -= OnTargetHit;

void OnTargetHit(int points, Vector3 hitPoint)
{
    // ajouter les points au total et mettre les textes à jour
}
```

> **Point important :** toujours se désabonner dans `OnDisable`. Sinon, après un changement de scène, l'événement appelle un objet détruit et la Console affiche des erreurs.

La remise à zéro du total sera branchée sur le GameManager (011) quand il sera prêt.

## Tester sans les cibles

Créer un petit script de test dans la sandbox (pas dans le prefab) qui appelle `ScoreEvents.ReportHit(10, Vector3.zero)` quand on appuie sur une touche. Le tableau doit passer à 10, puis 20, etc.

## Vérifier

Dans `Sandbox_Rokiatou` : le score s'additionne avec le script de test, les textes sont lisibles depuis le poste de tir avec le simulateur. Aucune erreur rouge dans la Console.

## Sauvegarder et partager

Committer avec les `.meta`, pousser, ouvrir une PR vers `main` avec `Closes #22`.

## Structure de fichiers recommandée

```
Assets/_Project/UI/
├── Prefabs/ScoreBoard.prefab
└── Scripts/ScoreBoard.cs
```
