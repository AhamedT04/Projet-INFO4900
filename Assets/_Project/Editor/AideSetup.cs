using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Installe dans la scène ouverte le panneau « Comment jouer » (à côté du poste de départ, tourné vers le joueur)
/// et la commande « Recommencer » (maintenir A ou X). Relancer le menu les remplace. Annulable avec Ctrl+Z.
/// Menu : Archery > Installer « Comment jouer » et « Recommencer ».
/// </summary>
public static class AideSetup
{
    [MenuItem("Archery/Installer « Comment jouer » et « Recommencer »")]
    static void Install()
    {
        Undo.SetCurrentGroupName("Aide au joueur");
        int group = Undo.GetCurrentGroup();
        foreach (var name in new[] { "Comment_Jouer", "Recommencer" })
        {
            var old = GameObject.Find(name);
            if (old != null)
                Undo.DestroyObjectImmediate(old);
        }

        // À gauche du poste 1 et derrière la ligne de tir (côté joueur) : rien ne le masque
        // (le pupitre du poste 1 est à x - 1, z + 0,5), et il ne cache ni les cibles ni les tribunes.
        // On tourne la tête à gauche pour le lire. Posé au sol sur ses deux pieds.
        var station = GameObject.Find("Station_1");
        Vector3 basePos = station != null ? station.transform.position : new Vector3(-8f, 0f, 0f);
        var help = new GameObject("Comment_Jouer");
        Undo.RegisterCreatedObjectUndo(help, "Aide au joueur");
        help.transform.position = basePos + new Vector3(-3.4f, 0f, -0.4f);
        var panel = Undo.AddComponent<HowToPlayPanel>(help);
        var so = new SerializedObject(panel);
        so.FindProperty("woodMaterial").objectReferenceValue =
            AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Environment/Materials/Mur_Mat.mat");
        so.ApplyModifiedProperties();

        var restart = new GameObject("Recommencer");
        Undo.RegisterCreatedObjectUndo(restart, "Aide au joueur");
        Undo.AddComponent<RestartControl>(restart);

        Undo.CollapseUndoOperations(group);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Selection.activeGameObject = help;
        Debug.Log("[Aide] Panneau « Comment jouer » et commande « Recommencer » installés. Ctrl+S pour enregistrer.");
    }
}
