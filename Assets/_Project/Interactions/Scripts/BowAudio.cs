using UnityEngine;

/// <summary>
/// Sons de l'arc (issue #18). À mettre sur l'arc, à côté de l'ArrowLauncher.
/// - Tension : le craquement joue tant que la corde recule, et s'arrête quand on la tient immobile.
///   Son volume suit la vitesse à laquelle on tend.
/// - Décoche : joué quand une flèche part vraiment (ArrowLauncher.Fired), plus fort si la tension est grande.
/// Les sources audio sont créées par le script (son 3D, porté par l'arc).
/// </summary>
public class BowAudio : MonoBehaviour
{
    [SerializeField] BowString bowString;
    [SerializeField] AudioClip drawClip;
    [SerializeField] AudioClip releaseClip;
    [SerializeField, Range(0f, 1f)] float drawVolume = 0.6f;
    [SerializeField, Range(0f, 1f)] float releaseVolume = 1f;

    AudioSource drawSource;
    AudioSource releaseSource;
    float lastPull;

    void Awake()
    {
        if (bowString == null)
            bowString = GetComponentInChildren<BowString>();
        drawSource = CreateSource(drawClip, true);
        releaseSource = CreateSource(releaseClip, false);
    }

    AudioSource CreateSource(AudioClip clip, bool loop)
    {
        var source = gameObject.AddComponent<AudioSource>();
        source.clip = clip;
        source.loop = loop;
        source.volume = loop ? 0f : 1f; // la tension part silencieuse (sinon elle craque une fraction de seconde au lancement)
        source.playOnAwake = false;
        source.spatialBlend = 1f;   // 3D : le son vient de l'arc
        source.minDistance = 1f;
        source.maxDistance = 20f;
        return source;
    }

    void OnEnable()  => ArrowLauncher.Fired += OnFired;
    void OnDisable() => ArrowLauncher.Fired -= OnFired;

    void Update()
    {
        if (bowString == null || drawClip == null)
            return;

        float pull = bowString.PullAmount;
        float speed = (pull - lastPull) / Mathf.Max(Time.deltaTime, 0.0001f); // tension par seconde
        lastPull = pull;

        // On entend le craquement seulement quand la corde recule.
        float target = speed > 0.05f ? Mathf.Clamp01(speed / 1.5f) * drawVolume : 0f;
        drawSource.volume = Mathf.MoveTowards(drawSource.volume, target, Time.deltaTime * 4f);
        drawSource.pitch = 0.9f + pull * 0.3f; // le bois « monte » un peu quand la tension augmente

        if (drawSource.volume > 0.01f && !drawSource.isPlaying)
            drawSource.Play();
        else if (drawSource.volume <= 0.01f && drawSource.isPlaying)
            drawSource.Stop();
    }

    void OnFired(Arrow arrow, float pull)
    {
        if (releaseClip == null)
            return;
        drawSource.Stop();
        releaseSource.pitch = Random.Range(0.95f, 1.05f);
        releaseSource.PlayOneShot(releaseClip, releaseVolume * (0.4f + 0.6f * pull));
    }
}
