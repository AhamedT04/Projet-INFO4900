using UnityEngine;

namespace Archery.Environment
{
    /// <summary>
    /// Vent du décor : une direction et une force qui changent lentement (bruit de Perlin).
    /// Sert seulement à l'animation (drapeaux, manches à air, fanions) : il ne pousse pas les flèches.
    /// Classe statique : rien à mettre dans la scène.
    /// </summary>
    public static class Wind
    {
        static int frame = -1;
        static Vector3 direction = Vector3.right;
        static float strength = 0.5f;

        /// <summary>Direction horizontale du vent (vers où il souffle), normalisée.</summary>
        public static Vector3 Direction { get { Update(); return direction; } }

        /// <summary>Force du vent, de 0 (calme) à 1 (fort).</summary>
        public static float Strength { get { Update(); return strength; } }

        static void Update()
        {
            if (frame == Time.frameCount)
                return;
            frame = Time.frameCount;
            float t = Time.time;
            // Vent dominant de gauche à droite, qui tourne de ±35° et forcit par moments.
            float angle = 90f + (Mathf.PerlinNoise(t * 0.03f, 0.37f) - 0.5f) * 70f;
            direction = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
            strength = Mathf.Clamp01(0.25f + 0.6f * Mathf.PerlinNoise(0.81f, t * 0.12f) + 0.15f * Mathf.PerlinNoise(t * 0.9f, 2.1f));
        }
    }
}
