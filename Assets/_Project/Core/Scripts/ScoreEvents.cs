using System;
using UnityEngine;

/// <summary>
/// Point de rencontre du score entre les cibles, le tableau de score et le GameManager.
/// La cible appelle ReportHit, les autres s'abonnent à TargetHit.
/// Personne n'a besoin de connaître les autres : chacun ne dépend que de cette classe.
/// </summary>
public static class ScoreEvents
{
    /// Une flèche a touché une cible : points de l'anneau + point d'impact.
    public static event Action<int, Vector3> TargetHit;

    public static void ReportHit(int points, Vector3 hitPoint) => TargetHit?.Invoke(points, hitPoint);

    // Le rechargement de domaine est désactivé dans l'éditeur : on vide l'événement à chaque Play.
    // (Ne change pas le contrat.)
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => TargetHit = null;
}
