# 011 – GameManager : déroulement d'une partie

**Responsable :** Ahamed

**Objectif :** Gérer les états du jeu (exigence 6 de l'énoncé) : accueil, partie, fin de manche, réinitialisation. Le GameManager est le seul à connaître l'état courant ; les autres éléments réagissent à ses changements.

**Avant de commencer :** `ScoreEvents` doit être dans `main`. Les cibles de Ghita (012) ne sont pas nécessaires pour commencer : un script de test qui appelle `ScoreEvents.ReportHit(10, Vector3.zero)` sur une touche suffit.

---

## Récupérer la dernière version et créer une branche

1. `git checkout main` puis `git pull`.
2. Créer la branche `ahamed/gamemanager`.

## Les états

| État | Ce qui se passe | On en sort quand… |
| --- | --- | --- |
| Accueil | Le joueur choisit sa main (013) et peut prendre l'arc. Le score est à 0. | Il appuie sur « Commencer » (ou tire une première flèche). |
| Partie | Le score s'additionne à chaque `TargetHit`. Les flèches tirées sont comptées. | La manche est finie (nombre de flèches atteint). |
| Fin de manche | Le total est affiché. Le tir est bloqué. | Le joueur appuie sur « Rejouer ». |
| Réinitialisation | Score à 0, `ArrowPool.Instance.ReleaseAll()`, retour à Accueil. | Immédiat. |

La règle de fin de manche (par exemple 6 flèches, comme une volée en compétition) est un réglage dans l'inspecteur.

## Le script

Créer `Assets/_Project/Core/Scripts/GameManager.cs` :

- un `enum GameState { Accueil, Partie, FinDeManche }` et une propriété `State` ;
- un événement `StateChanged` auquel l'interface (013, 014) peut s'abonner ;
- abonnement à `ScoreEvents.TargetHit` dans `OnEnable`, désabonnement dans `OnDisable` ;
- le total de la manche et le nombre de flèches tirées.

Pour compter les flèches tirées, `ArrowLauncher` doit signaler chaque tir. L'arc et le GameManager sont tous les deux dans cette tâche : on ajoute un événement de tir dans `ArrowLauncher`, sans toucher au travail des autres.

> **Point important :** un seul GameManager dans la scène. Il vit dans `Main.unity`, pas dans le prefab de l'arc ni dans le Range.

## Vérifier

Dans `Sandbox_Ahamed` : passer par les trois états avec le script de test, vérifier que le score s'additionne, qu'il revient à 0 et que les flèches disparaissent à la réinitialisation. Aucune erreur rouge dans la Console.

## Sauvegarder et partager

Committer avec les `.meta`, pousser, ouvrir une PR vers `main` avec `Closes #17`.
