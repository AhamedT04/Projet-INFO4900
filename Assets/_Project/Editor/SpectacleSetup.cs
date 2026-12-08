using Archery.Environment;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Installe en un clic dans la scène ouverte l'ambiance de stade :
/// - deux tribunes (gauche et droite des cibles) avec un public assis, qui réagit (CrowdReactions) ;
/// - un petit écran de score derrière chaque tribune ;
/// - les feux d'artifice et confettis de fin de manche (Celebration) ;
/// - quelques oiseaux de décor (BirdFlock, sans effet sur les tirs) ;
/// - le « +points » au point d'impact (HitPopup) ;
/// - une brume légère au loin.
/// Écarte aussi les arbres du décor pour laisser la place aux tribunes.
/// Menu : Archery > Installer le spectacle. Relancer le menu remplace l'installation. Annulable avec Ctrl+Z.
/// </summary>
public static class SpectacleSetup
{
    const string RootName = "Spectacle";
    const string Env = "Assets/_Project/Environment/";
    const string Pack = "Assets/CharacterPack Lowpoly (FREE)/Prefabs/";

    static readonly string[] Spectators =
    {
        "character1.prefab", "character1 (1).prefab", "character1 (2).prefab",
        "character2.prefab", "character2 (1).prefab", "character2 (1) 1.prefab", "character2 (2).prefab"
    };

    [MenuItem("Archery/Installer le spectacle (tribunes, public, fête, oiseaux, brume)")]
    static void Install()
    {
        var scene = EditorSceneManager.GetActiveScene();
        Undo.SetCurrentGroupName("Spectacle");
        int group = Undo.GetCurrentGroup();

        var old = GameObject.Find(RootName);
        if (old != null)
            Undo.DestroyObjectImmediate(old);
        var root = new GameObject(RootName);
        Undo.RegisterCreatedObjectUndo(root, "Spectacle");

        var decorMat = Load<Material>(Env + "Materials/Decor_Mat.mat");
        var stepMat = Load<Material>(Env + "Materials/Floor_Mat.mat");
        var particles = Load<Material>("Assets/_Project/Interactions/Materials/Trail_Mat.mat");

        // 1. Tribunes à gauche et à droite des cibles, tournées vers le terrain.
        for (int side = -1; side <= 1; side += 2)
        {
            bool right = side > 0;
            var stand = Child(root, right ? "Tribune_Droite" : "Tribune_Gauche",
                              new Vector3(side * 24f, 0f, 16f), Quaternion.Euler(0f, right ? -90f : 90f, 0f));
            var grand = Undo.AddComponent<Grandstand>(stand);
            Configure(grand, so =>
            {
                so.FindProperty("rows").intValue = 4;
                so.FindProperty("width").floatValue = 24f;
                so.FindProperty("rowDepth").floatValue = 0.9f;
                so.FindProperty("rowHeight").floatValue = 0.45f;
                so.FindProperty("stepMaterial").objectReferenceValue = stepMat;
                var list = so.FindProperty("spectatorPrefabs");
                list.arraySize = Spectators.Length;
                for (int i = 0; i < Spectators.Length; i++)
                    list.GetArrayElementAtIndex(i).objectReferenceValue = Load<GameObject>(Pack + Spectators[i]);
                so.FindProperty("spacing").floatValue = 1f;
                so.FindProperty("fill").floatValue = 0.5f;
                so.FindProperty("seated").boolValue = true;
                so.FindProperty("cheering").floatValue = 0.2f;
                so.FindProperty("seed").intValue = right ? 4901 : 4900;
                so.FindProperty("maxSpectators").intValue = 60;
            });
            Configure(Undo.AddComponent<CrowdReactions>(stand), so =>
            {
                so.FindProperty("murmurLoop").objectReferenceValue = Clip("Foule_Murmure");
                so.FindProperty("applauseClip").objectReferenceValue = Clip("Foule_Applaudissements");
                so.FindProperty("cheerClip").objectReferenceValue = Clip("Foule_Acclamation");
                so.FindProperty("disappointedClip").objectReferenceValue = Clip("Foule_Deception");
                so.FindProperty("olaDelay").floatValue = right ? 0.6f : 0f;
            });

            // Petit écran derrière la tribune, tourné vers les postes.
            Vector3 p = stand.transform.TransformPoint(new Vector3(0f, 4 * 0.45f + 1.8f, -4 * 0.9f + 0.2f));
            var screen = Child(root, right ? "Ecran_Tribune_Droite" : "Ecran_Tribune_Gauche", p, Quaternion.identity);
            Configure(Undo.AddComponent<StadiumScreen>(screen), so =>
            {
                so.FindProperty("layout").enumValueIndex = 1;
                so.FindProperty("widthMeters").floatValue = 8f;
                so.FindProperty("frameMaterial").objectReferenceValue = decorMat;
                so.FindProperty("facePoint").boolValue = true;
                so.FindProperty("facePointPosition").vector3Value = new Vector3(0f, 1.6f, 2f);
            });
        }

        // 2. Fête de fin de manche.
        var party = Child(root, "Fete_Fin_De_Manche", Vector3.zero, Quaternion.identity);
        Configure(Undo.AddComponent<Celebration>(party), so =>
        {
            so.FindProperty("particleMaterial").objectReferenceValue = particles;
            so.FindProperty("fireworkClip").objectReferenceValue = Clip("Feu_Artifice");
        });

        // 3. Oiseaux de décor (option « obstacles » décochée).
        var birds = Child(root, "Oiseaux", Vector3.zero, Quaternion.identity);
        Configure(Undo.AddComponent<BirdFlock>(birds), so =>
        {
            so.FindProperty("material").objectReferenceValue = decorMat;
            so.FindProperty("featherMaterial").objectReferenceValue = particles;
            so.FindProperty("chirpClip").objectReferenceValue = Clip("Oiseau_Chant");
            so.FindProperty("scaredClip").objectReferenceValue = Clip("Oiseau_Effraye");
            so.FindProperty("obstacles").boolValue = false;
        });

        // 4. « +points » au point d'impact.
        var popupGo = Child(root, "HitPopup", Vector3.zero, Quaternion.identity);
        Undo.AddComponent<HitPopup>(popupGo);

        // 5. Les arbres s'écartent pour laisser la place aux tribunes (|x| < 32 m gardé libre).
        foreach (var scatter in Object.FindObjectsByType<DecorScatter>(FindObjectsSortMode.None))
            Configure(scatter, so => so.FindProperty("clearHalfWidth").floatValue = 32f);

        // 6. Brume légère au loin (les cibles et les tribunes restent nettes).
        var settings = Unsupported.GetRenderSettings();
        Undo.RecordObject(settings, "Spectacle");
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogStartDistance = 55f;
        RenderSettings.fogEndDistance = 220f;
        RenderSettings.fogColor = new Color(0.72f, 0.80f, 0.90f);

        Undo.CollapseUndoOperations(group);
        EditorSceneManager.MarkSceneDirty(scene);
        Selection.activeGameObject = root;
        Debug.Log("[Spectacle] Tribunes, public, écrans de tribune, fête, oiseaux, +points et brume installés. Ctrl+S pour enregistrer, Ctrl+Z pour annuler.");
    }

    [MenuItem("Archery/Retirer la brume")]
    static void RemoveFog()
    {
        var settings = Unsupported.GetRenderSettings();
        Undo.RecordObject(settings, "Retirer la brume");
        RenderSettings.fog = false;
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("[Spectacle] Brume retirée. Ctrl+S pour enregistrer.");
    }

    static GameObject Child(GameObject parent, string name, Vector3 position, Quaternion rotation)
    {
        var go = new GameObject(name);
        Undo.RegisterCreatedObjectUndo(go, "Spectacle");
        go.transform.SetParent(parent.transform, false);
        go.transform.SetPositionAndRotation(position, rotation);
        return go;
    }

    static void Configure(Object component, System.Action<SerializedObject> edit)
    {
        var so = new SerializedObject(component);
        edit(so);
        so.ApplyModifiedProperties();
    }

    static T Load<T>(string path) where T : Object
    {
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset == null)
            Debug.LogWarning("[Spectacle] Introuvable : " + path);
        return asset;
    }

    static AudioClip Clip(string name) => Load<AudioClip>(Env + "Audio/" + name + ".wav");
}
