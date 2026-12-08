using TMPro;
using UnityEngine;

namespace Archery.Environment
{
    /// <summary>
    /// Affiche « +8 » au point d'impact pendant 1,5 s, tourné vers le joueur.
    /// Le texte grossit avec la distance pour rester lisible à 30 m (le casque voit ~2,4 fois moins de détails que l'œil).
    /// Un seul texte par scène, réutilisé à chaque touche : pas d'Instantiate.
    /// À mettre sur un objet vide de Main : il crée lui-même son texte au démarrage.
    /// </summary>
    public class HitPopup : MonoBehaviour
    {
        [Tooltip("Durée d'affichage (s).")]
        [SerializeField] float duration = 1.5f;

        [Tooltip("Montée du texte pendant l'affichage (m).")]
        [SerializeField] float rise = 0.4f;

        [Tooltip("Hauteur du texte par mètre de distance (0,026 = environ 1,5° d'angle, lisible au casque).")]
        [SerializeField] float sizePerMeter = 0.026f;

        [Tooltip("Couleur du texte.")]
        [SerializeField] Color color = new Color(1f, 0.85f, 0.1f);

        TextMeshPro label;
        Transform view;
        Vector3 startPosition;
        float timer = -1f;

        void Awake()
        {
            var go = new GameObject("HitPopup_Text");
            go.transform.SetParent(transform, false);
            label = go.AddComponent<TextMeshPro>();
            label.alignment = TextAlignmentOptions.Center;
            label.fontStyle = FontStyles.Bold;
            label.fontSize = 10f;        // taille de base, ajustée par l'échelle selon la distance
            label.color = color;
            label.outlineWidth = 0.2f;   // contour sombre : lisible sur le ciel comme sur la cible
            label.outlineColor = new Color32(0, 0, 0, 200);
            label.rectTransform.sizeDelta = new Vector2(6f, 2f);
            go.SetActive(false);
        }

        void OnEnable()  => ScoreEvents.TargetHit += Show;
        void OnDisable() => ScoreEvents.TargetHit -= Show;

        void Show(int points, Vector3 hitPoint)
        {
            if (view == null && Camera.main != null)
                view = Camera.main.transform;

            label.text = "+" + points;
            startPosition = hitPoint;
            timer = 0f;
            label.gameObject.SetActive(true);
            Place(0f);
        }

        void LateUpdate()
        {
            if (timer < 0f)
                return;

            timer += Time.deltaTime;
            float t = timer / duration;
            if (t >= 1f)
            {
                label.gameObject.SetActive(false);
                timer = -1f;
                return;
            }
            Place(t);
            label.alpha = t < 0.7f ? 1f : 1f - (t - 0.7f) / 0.3f; // s'efface sur la fin
        }

        void Place(float t)
        {
            Vector3 position = startPosition + Vector3.up * (0.25f + rise * t);
            label.transform.position = position;

            if (view == null)
                return;
            // Tourné vers le joueur, et taille proportionnelle à la distance.
            Vector3 toLabel = position - view.position;
            float distance = toLabel.magnitude;
            label.transform.rotation = Quaternion.LookRotation(toLabel.normalized, Vector3.up);
            // Un TextMeshPro de taille 10 fait environ 1 m de haut à l'échelle 1 : l'échelle = la hauteur voulue en mètres.
            float height = sizePerMeter * distance;
            label.transform.localScale = Vector3.one * height;
        }
    }
}
