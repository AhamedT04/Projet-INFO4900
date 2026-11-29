using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Installe en un clic dans la scène ouverte :
/// - l'écran géant au-dessus du mur pare-flèches (StadiumScreen, format Large) ;
/// - un pupitre à gauche de chaque poste : le tableau de score de Rokiatou (son prefab, non modifié),
///   réduit et incliné, pour garder le bouton « Rejouer » à portée de main.
/// L'ancien tableau entre les postes devient le pupitre du poste 1. Relancer le menu remet tout en place.
/// Menu : Archery > Installer l'écran géant et les pupitres. Annulable avec Ctrl+Z.
/// </summary>
public static class EcranSetup
{
    const string BoardPrefab = "Assets/_Project/UI/Prefabs/ScoreBoard.prefab";
    const string Env = "Assets/_Project/Environment/";

    [MenuItem("Archery/Installer l'écran géant et les pupitres")]
    static void Install()
    {
        var scene = EditorSceneManager.GetActiveScene();
        Undo.SetCurrentGroupName("Écran géant et pupitres");
        int group = Undo.GetCurrentGroup();

        // 1. Écran géant : 16 m de large, bas de l'écran à 4,6 m (le mur fait 4 m), juste derrière le mur (z = 38).
        var old = GameObject.Find("Ecran_Geant");
        if (old != null)
            Undo.DestroyObjectImmediate(old);
        var screenGo = new GameObject("Ecran_Geant");
        Undo.RegisterCreatedObjectUndo(screenGo, "Écran géant");
        screenGo.transform.SetPositionAndRotation(new Vector3(0f, 4.6f, 39f), Quaternion.identity);
        var screen = Undo.AddComponent<StadiumScreen>(screenGo);
        var so = new SerializedObject(screen);
        so.FindProperty("layout").enumValueIndex = 0;
        so.FindProperty("widthMeters").floatValue = 16f;
        so.FindProperty("blasonTexture").objectReferenceValue = Load<Texture>(Env + "Textures/Blason.png");
        so.FindProperty("frameMaterial").objectReferenceValue = Load<Material>(Env + "Materials/Decor_Mat.mat");
        so.FindProperty("tenClip").objectReferenceValue = Load<AudioClip>(Env + "Audio/Ecran_Dix.wav");
        so.FindProperty("endClip").objectReferenceValue = Load<AudioClip>(Env + "Audio/Ecran_Fin.wav");
        so.ApplyModifiedProperties();

        // 2. Pupitres : le tableau existant devient celui du poste 1, deux copies du prefab pour les postes 2 et 3.
        var prefab = Load<GameObject>(BoardPrefab);
        var boards = Object.FindObjectsByType<ScoreBoard>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        var wood = Load<Material>(Env + "Materials/Mur_Mat.mat");
        for (int i = 1; i <= 3; i++)
        {
            var station = GameObject.Find("Station_" + i);
            if (station == null)
            {
                Debug.LogWarning("[Écran] Station_" + i + " introuvable.");
                continue;
            }
            GameObject board = null;
            foreach (var b in boards)
                if (b.gameObject.name == "Pupitre_" + i)
                    board = b.gameObject;
            if (board == null && i == 1)
                foreach (var b in boards)
                    if (b.gameObject.name == "ScoreBoard")
                        board = b.gameObject;
            if (board == null && prefab != null)
            {
                board = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
                Undo.RegisterCreatedObjectUndo(board, "Pupitre");
            }
            if (board == null)
                continue;

            Undo.RecordObject(board, "Pupitre");
            Undo.RecordObject(board.transform, "Pupitre");
            board.name = "Pupitre_" + i;
            board.SetActive(true);
            // À gauche du poste, à hauteur de main, tourné vers le joueur et incliné comme un pupitre.
            Vector3 s = station.transform.position;
            Vector3 pos = s + new Vector3(-1.0f, 1.05f, 0.45f);
            Vector3 away = pos - (s + Vector3.up * 1.6f);
            away.y = 0f;
            board.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(away.normalized, Vector3.up) * Quaternion.Euler(25f, 0f, 0f));
            board.transform.localScale = Vector3.one * 0.3f;

            // Pied du pupitre (simple cube, sans collider).
            string footName = "Pied_Pupitre_" + i;
            var oldFoot = GameObject.Find(footName);
            if (oldFoot != null)
                Undo.DestroyObjectImmediate(oldFoot);
            var foot = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Undo.RegisterCreatedObjectUndo(foot, "Pupitre");
            foot.name = footName;
            Object.DestroyImmediate(foot.GetComponent<Collider>());
            foot.transform.position = new Vector3(pos.x, 0.45f, pos.z + 0.05f);
            foot.transform.localScale = new Vector3(0.08f, 0.9f, 0.08f);
            if (wood != null)
                foot.GetComponent<Renderer>().sharedMaterial = wood;
        }

        Undo.CollapseUndoOperations(group);
        EditorSceneManager.MarkSceneDirty(scene);
        Selection.activeGameObject = screenGo;
        Debug.Log("[Écran] Écran géant et 3 pupitres installés. Ctrl+S pour enregistrer, Ctrl+Z pour annuler.");
    }

    static T Load<T>(string path) where T : Object
    {
        var asset = AssetDatabase.LoadAssetAtPath<T>(path);
        if (asset == null)
            Debug.LogWarning("[Écran] Introuvable : " + path);
        return asset;
    }
}
