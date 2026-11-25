using System;
using System.Collections;
using Archery.Systems;
using UnityEngine;

public enum GameState { Accueil, Partie, FinDeManche }

/// <summary>
/// Déroulement d'une partie (fiche 011, issue #17). C'est le seul script qui connaît l'état du jeu ;
/// les autres (tableau de score, interface) réagissent à ses événements.
///
/// Accueil -> Partie : au premier tir.
/// Partie -> FinDeManche : 6 flèches tirées, puis un court délai pour laisser arriver la dernière.
/// FinDeManche -> Accueil : ResetGame() (bouton « Rejouer », ou automatiquement après un délai si réglé).
/// </summary>
[DefaultExecutionOrder(-50)]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    // Événements statiques, comme ScoreEvents : l'interface peut s'abonner dans son OnEnable
    // sans dépendre de l'ordre d'initialisation des objets.
    /// <summary>L'état du jeu a changé.</summary>
    public static event Action<GameState> StateChanged;
    /// <summary>Le score a changé : (total de la manche, points du dernier tir).</summary>
    public static event Action<int, int> ScoreChanged;
    /// <summary>Le nombre de flèches a changé : (flèches tirées, flèches par manche).</summary>
    public static event Action<int, int> ArrowsChanged;

    [Tooltip("Nombre de flèches d'une manche (une volée = 6 en compétition).")]
    [SerializeField, Min(1)] int arrowsPerRound = 6;

    [Tooltip("Attente après la dernière flèche, pour qu'elle ait le temps d'arriver (30 m à 60 m/s = 0,5 s ; tir en cloche ~1,5 s).")]
    [SerializeField, Min(0f)] float endOfRoundDelay = 2f;

    [Tooltip("Secondes avant de relancer une partie tout seul après la fin de manche. 0 = attendre le bouton « Rejouer ».")]
    [SerializeField, Min(0f)] float autoResetDelay = 0f;

    [Tooltip("Arc de la scène. Vide = le premier trouvé.")]
    [SerializeField] ArrowLauncher bow;

    public GameState State { get; private set; } = GameState.Accueil;
    public int Score { get; private set; }
    public int ArrowsShot { get; private set; }
    public int ArrowsPerRound => arrowsPerRound;

    Coroutine endRoundRoutine;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("[GameManager] Il y a déjà un GameManager dans la scène. Celui-ci est ignoré.", this);
            enabled = false;
            return;
        }
        Instance = this;
        if (bow == null)
            bow = FindAnyObjectByType<ArrowLauncher>();
    }

    void OnEnable()
    {
        ScoreEvents.TargetHit += OnTargetHit;
        ArrowLauncher.Fired += OnArrowFired;
    }

    void OnDisable()
    {
        ScoreEvents.TargetHit -= OnTargetHit;
        ArrowLauncher.Fired -= OnArrowFired;
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    void Start() => ResetGame(); // état propre au lancement

    /// <summary>Accueil -> Partie : score et compteur à zéro, tir et carquois débloqués.</summary>
    public void StartRound()
    {
        Score = 0;
        ArrowsShot = 0;
        foreach (var q in Quiver.All)
        {
            q.AutoRefill = false;
            q.Locked = false;
        }
        if (bow != null)
            bow.CanFire = true;
        ScoreChanged?.Invoke(0, 0);
        ArrowsChanged?.Invoke(0, arrowsPerRound);
        SetState(GameState.Partie);
    }

    /// <summary>
    /// Bouton « Rejouer » : tout remettre en place puis revenir à l'accueil.
    /// L'ordre compte : d'abord les flèches en main et sur la corde, ensuite le pool, enfin les carquois.
    /// </summary>
    public void ResetGame()
    {
        StopAllCoroutines();
        endRoundRoutine = null;

        foreach (var q in Quiver.All)
            q.CancelHold();                                  // 1. flèche dans la main -> carquois
        if (bow != null && bow.String != null)
            bow.String.ClearNock();                          // 2. flèche sur la corde -> pool
        if (ArrowPool.Instance != null)
            ArrowPool.Instance.ReleaseAll();                 // 3. flèches plantées -> pool
        foreach (var q in Quiver.All)                        // 4. carquois pleins, sans remplissage automatique
        {
            q.Refill();
            q.AutoRefill = false;
            q.Locked = false;
        }
        if (bow != null)
            bow.CanFire = true;

        Score = 0;
        ArrowsShot = 0;
        ScoreChanged?.Invoke(0, 0);
        ArrowsChanged?.Invoke(0, arrowsPerRound);
        SetState(GameState.Accueil);
    }

    void OnArrowFired(Arrow arrow, float pull)
    {
        if (State == GameState.FinDeManche)
            return;
        if (State == GameState.Accueil)
            StartRound(); // le premier tir lance la manche

        ArrowsShot++;
        ArrowsChanged?.Invoke(ArrowsShot, arrowsPerRound);

        if (ArrowsShot >= arrowsPerRound && endRoundRoutine == null)
        {
            // Plus de flèche pour cette manche : on bloque tout de suite, mais on attend que la dernière arrive.
            if (bow != null)
                bow.CanFire = false;
            foreach (var q in Quiver.All)
                q.Locked = true;
            endRoundRoutine = StartCoroutine(EndRoundAfterDelay());
        }
    }

    void OnTargetHit(int points, Vector3 hitPoint)
    {
        if (State != GameState.Partie)
            return; // touches hors manche ignorées (accueil, fin de manche)
        Score += points;
        ScoreChanged?.Invoke(Score, points);
    }

    IEnumerator EndRoundAfterDelay()
    {
        yield return new WaitForSeconds(endOfRoundDelay);
        SetState(GameState.FinDeManche);
        endRoundRoutine = null;

        if (autoResetDelay > 0f)
        {
            yield return new WaitForSeconds(autoResetDelay);
            ResetGame();
        }
    }

    void SetState(GameState state)
    {
        State = state;
        StateChanged?.Invoke(state);
    }

    // Le rechargement de domaine est désactivé dans l'éditeur : on remet les statiques à zéro à chaque Play.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        Instance = null;
        StateChanged = null;
        ScoreChanged = null;
        ArrowsChanged = null;
    }
}
