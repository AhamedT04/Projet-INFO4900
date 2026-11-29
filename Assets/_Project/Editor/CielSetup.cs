using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Règle en un clic l'éclairage de la scène ouverte : ciel de fin d'après-midi (Ciel_Mat), lumière d'ambiance
/// fixée par trois couleurs (même rendu dans l'éditeur et sur le casque), soleil chaud dans le dos du joueur.
/// Pas de brume (coûteuse sur le Quest). Menu : Archery > Appliquer le ciel. Annulable avec Ctrl+Z.
/// </summary>
public static class CielSetup
{
    const string SkyPath = "Assets/_Project/Environment/Materials/Ciel_Mat.mat";

    [MenuItem("Archery/Appliquer le ciel")]
    static void Apply()
    {
        var sky = AssetDatabase.LoadAssetAtPath<Material>(SkyPath);
        if (sky == null)
        {
            Debug.LogWarning("[Ciel] Introuvable : " + SkyPath);
            return;
        }

        var settings = Unsupported.GetRenderSettings();
        Undo.RecordObject(settings, "Appliquer le ciel");
        RenderSettings.skybox = sky;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.56f, 0.65f, 0.80f);
        RenderSettings.ambientEquatorColor = new Color(0.50f, 0.53f, 0.52f);
        RenderSettings.ambientGroundColor = new Color(0.26f, 0.28f, 0.22f);
        RenderSettings.fog = false;

        foreach (var light in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
        {
            if (light.type != LightType.Directional)
                continue;
            Undo.RecordObject(light, "Appliquer le ciel");
            Undo.RecordObject(light.transform, "Appliquer le ciel");
            light.transform.rotation = Quaternion.Euler(32f, 25f, 0f); // le soleil éclaire les cibles, pas les yeux du joueur
            light.color = new Color(1f, 0.93f, 0.82f);
            light.intensity = 1.2f;
            RenderSettings.sun = light;
            break;
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("[Ciel] Ciel de fin d'après-midi appliqué. Ctrl+S pour enregistrer, Ctrl+Z pour annuler.");
    }
}
