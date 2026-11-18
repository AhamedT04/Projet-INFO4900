# 013 – Panneau de choix de la main dominante

**Responsable :** Rokiatou

**Objectif :** Permettre au joueur de dire s'il est droitier ou gaucher, avec un panneau placé dans le monde 3D (pas collé à l'écran). C'est une partie de l'exigence 5 (interface immersive) et de l'ergonomie.

**Avant de commencer :** `ScoreEvents` et ces fiches doivent être fusionnés dans `main`.

---

## Récupérer la dernière version et créer une branche

1. `git checkout main` puis `git pull`.
2. Créer la branche `feature/ui-rokiatou`.
3. Travailler dans `Sandbox_Rokiatou`.

## Créer le panneau

1. Créer un **Canvas** en mode **World Space**, petit (environ 0,6 m × 0,4 m à l'échelle réelle), placé à hauteur de poitrine près du premier poste de tir.
2. Ajouter le composant **Tracked Device Graphic Raycaster** sur le Canvas : c'est lui qui permet aux rayons des manettes de cliquer sur les boutons. Vérifier qu'il y a un **Event System** avec **XR UI Input Module** dans la scène.
3. Deux boutons : « Main droite » et « Main gauche », avec un texte TextMeshPro lisible à 1 m.

> **Point important :** un panneau en World Space doit rester lisible sans fatigue. Pas de texte trop petit, pas de panneau trop proche des yeux (au moins 0,8 m), et pas de panneau qui suit la tête.

## Mémoriser le choix

Le choix doit pouvoir être lu par d'autres scripts (le carquois d'Ahamed, par exemple, pour savoir de quel côté le placer). Le choix passe par une petite classe statique dans `Core/`, sur le modèle de `ScoreEvents`. Rokiatou crée ce fichier dans `Assets/_Project/Core/Scripts/HandPreference.cs` :

```csharp
public enum DominantHand { Right, Left }

public static class HandPreference
{
    public static DominantHand Current { get; private set; } = DominantHand.Right;
    public static event System.Action<DominantHand> Changed;
    public static void Set(DominantHand hand) { Current = hand; Changed?.Invoke(hand); }
}
```

Le panneau appelle `HandPreference.Set(...)` quand on clique sur un bouton. Les autres scripts lisent `HandPreference.Current` ou s'abonnent à `HandPreference.Changed`. Ne pas changer les noms : le carquois (010) s'appuie dessus.

## Vérifier

Dans `Sandbox_Rokiatou`, avec le simulateur XR : viser un bouton avec le rayon, cliquer, vérifier avec un `Debug.Log` que le choix change. Aucune erreur rouge dans la Console.

## Sauvegarder et partager

Committer avec les `.meta`, pousser, ouvrir une PR vers `main` avec `Closes #21`.
