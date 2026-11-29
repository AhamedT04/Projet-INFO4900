using System;
using System.Collections.Generic;
using Archery.Environment;
using UnityEngine;

/// <summary>
/// Journal de la manche en cours, pour les écrans géants, le public et la fête de fin.
/// Il ne compte pas les points (c'est le GameManager) : il garde le détail de chaque flèche
/// (points, position sur le blason, distance de la cible) et le record de la session.
/// Classe statique, branchée toute seule au lancement : rien à mettre dans la scène.
///
/// Une flèche tirée est « en attente » ; elle devient un score si une cible annonce une touche,
/// ou un « M » (manquée) quand la flèche suivante part ou que la manche se termine.
/// </summary>
public static class RoundLog
{
    public struct Shot
    {
        public int Points;          // -1 = en vol, 0 = manquée, 1 à 10 = points
        public Vector2 FacePosition; // position sur le blason, de -1 à 1 (bord du blason = 1)
        public int Distance;        // distance de la cible touchée (m), 0 si manquée
        public bool Pending => Points < 0;
    }

    public enum Change { Reset, Fired, Hit, Miss, RoundEnded }

    /// <summary>Quelque chose a changé ; l'argument dit quoi.</summary>
    public static event Action<Change> Changed;

    static readonly List<Shot> shots = new List<Shot>();
    public static IReadOnlyList<Shot> Shots => shots;

    public static int Total { get; private set; }
    public static int ArrowsPerRound => GameManager.Instance != null ? GameManager.Instance.ArrowsPerRound : 6;
    public static GameState State { get; private set; } = GameState.Accueil;
    /// <summary>Meilleur total de manche, gardé entre deux lancements (PlayerPrefs).</summary>
    public static int Best { get; private set; }
    /// <summary>Vrai si la dernière manche terminée a battu le record.</summary>
    public static bool NewRecord { get; private set; }
    public static Shot LastShot => shots.Count > 0 ? shots[shots.Count - 1] : default;
    /// <summary>Points de la dernière flèche qui a touché une cible.</summary>
    public static int LastHitPoints { get; private set; }

    const string BestKey = "Archery.BestRound";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init()
    {
        // Le rechargement de domaine est désactivé : on repart de zéro à chaque Play.
        Changed = null;
        shots.Clear();
        Total = 0;
        LastHitPoints = 0;
        State = GameState.Accueil;
        NewRecord = false;
        Best = PlayerPrefs.GetInt(BestKey, 0);

        // Les autres scripts vident leurs événements plus tôt (SubsystemRegistration) : on s'abonne après.
        ArrowLauncher.Fired += OnFired;
        Arrow.Landed += OnLanded;
        ScoreEvents.TargetHit += OnHit;
        GameManager.StateChanged += OnState;
        GameManager.ScoreChanged += OnScore;
    }

    static void OnFired(Arrow arrow, float pull)
    {
        // Premier tir après « Rejouer » : nouvelle manche (le GameManager passe en Partie juste après).
        bool newRound = GameManager.Instance != null ? State != GameState.Partie : shots.Count >= ArrowsPerRound;
        if (newRound)
        {
            shots.Clear();
            Total = 0;
            NewRecord = false;
        }
        CloseMisses();
        shots.Add(new Shot { Points = -1 });
        Changed?.Invoke(Change.Fired);
    }

    // Flèche plantée ailleurs que dans une cible (sol, mur, support...) : manquée tout de suite.
    // Dans une cible, on laisse la cible annoncer les points (elle reçoit la même collision).
    static void OnLanded(Arrow arrow, Collider where)
    {
        if (where != null && where.GetComponentInParent<TargetFace>() != null)
            return;
        CloseMisses();
    }

    static void OnHit(int points, Vector3 hitPoint)
    {
        int index = shots.FindLastIndex(s => s.Pending);
        if (index < 0)
            return; // touche hors manche (sandbox) : rien à noter
        var shot = shots[index];
        shot.Points = points;
        var face = NearestFace(hitPoint);
        if (face != null)
        {
            shot.FacePosition = face.FacePosition(hitPoint);
            shot.Distance = DistanceOf(face.transform.position);
        }
        shots[index] = shot;
        LastHitPoints = points;
        if (GameManager.Instance != null)
            return; // l'annonce part dans OnScore, une fois que le GameManager a mis le total à jour
        Total += points; // sans GameManager (sandbox)
        Changed?.Invoke(Change.Hit);
    }

    // Le GameManager reçoit la touche après nous : on attend son nouveau total pour annoncer la touche.
    static void OnScore(int total, int last)
    {
        Total = total;
        if (last > 0)
            Changed?.Invoke(Change.Hit);
    }

    static void OnState(GameState state)
    {
        State = state;
        if (state == GameState.Accueil)
        {
            shots.Clear();
            Total = 0;
            NewRecord = false;
            Changed?.Invoke(Change.Reset);
        }
        else if (state == GameState.FinDeManche)
        {
            CloseMisses();
            if (GameManager.Instance != null)
                Total = GameManager.Instance.Score;
            NewRecord = Total > Best && Total > 0;
            if (NewRecord)
            {
                Best = Total;
                PlayerPrefs.SetInt(BestKey, Best);
                PlayerPrefs.Save();
            }
            Changed?.Invoke(Change.RoundEnded);
        }
    }

    // Les flèches encore « en vol » n'ont rien touché : manquées.
    static void CloseMisses()
    {
        bool any = false;
        for (int i = 0; i < shots.Count; i++)
        {
            if (!shots[i].Pending)
                continue;
            var s = shots[i];
            s.Points = 0;
            shots[i] = s;
            any = true;
        }
        if (any)
            Changed?.Invoke(Change.Miss);
    }

    static TargetFace NearestFace(Vector3 point)
    {
        TargetFace best = null;
        float bestDistance = float.MaxValue;
        foreach (var face in TargetFace.All)
        {
            float d = (face.transform.position - point).sqrMagnitude;
            if (d < bestDistance)
            {
                bestDistance = d;
                best = face;
            }
        }
        return best;
    }

    // Distance horizontale entre le joueur et la cible, arrondie à 5 m (10, 20, 30 m).
    static int DistanceOf(Vector3 target)
    {
        var cam = Camera.main;
        if (cam == null)
            return 0;
        Vector3 d = target - cam.transform.position;
        float meters = new Vector2(d.x, d.z).magnitude;
        return Mathf.RoundToInt(meters / 5f) * 5;
    }

    /// <summary>Efface le record (pour la démo).</summary>
    public static void ClearBest()
    {
        Best = 0;
        PlayerPrefs.DeleteKey(BestKey);
        Changed?.Invoke(Change.Reset);
    }
}
