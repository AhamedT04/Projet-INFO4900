using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// <summary>
/// Outil d'éditeur (n'existe pas dans le jeu final) : construit un arc de test en formes simples
/// et le prefab de flèche, puis branche tous les scripts entre eux.
/// Menu : Tools > Interactions > Créer un arc de test
/// </summary>
public static class BowSetupTool
{
    const string Root = "Assets/_Project/Interactions";
    const string MaterialsFolder = Root + "/Materials";
    const string ArrowPrefabPath = Root + "/Prefabs/Arrow.prefab";

    // Géométrie de l'arc (en mètres, repère local de l'arc : +Z = direction de tir, +Y = haut)
    static readonly Vector3 TopTipPos    = new Vector3(0f,  0.6f, -0.12f);
    static readonly Vector3 BottomTipPos = new Vector3(0f, -0.6f, -0.12f);
    static readonly Vector3 RestPos      = new Vector3(0f,  0f,   -0.12f);
    static readonly Vector3 FullDrawPos  = new Vector3(0f,  0f,   -0.70f);

    [MenuItem("Tools/Interactions/Créer un arc de test")]
    public static void CreateTestBow()
    {
        EnsureFolder(Root, "Materials");
        EnsureFolder(Root, "Prefabs");

        var wood   = GetOrCreateMaterial("Bow_Wood",   "Universal Render Pipeline/Lit",   new Color(0.45f, 0.28f, 0.12f));
        var shaft  = GetOrCreateMaterial("Arrow_Shaft", "Universal Render Pipeline/Lit",  new Color(0.85f, 0.75f, 0.55f));
        var tip    = GetOrCreateMaterial("Arrow_Tip",  "Universal Render Pipeline/Lit",   new Color(0.3f, 0.3f, 0.35f));
        var nock   = GetOrCreateMaterial("Bow_Nock",   "Universal Render Pipeline/Lit",   new Color(0.9f, 0.2f, 0.2f));
        var strMat = GetOrCreateMaterial("Bow_String", "Universal Render Pipeline/Unlit", Color.white);

        Arrow arrowPrefab = CreateArrowPrefab(shaft, tip);
        GameObject bow = CreateBow(wood, nock, strMat, arrowPrefab);

        Undo.RegisterCreatedObjectUndo(bow, "Créer un arc de test");
        Selection.activeGameObject = bow;
        EditorSceneManager.MarkSceneDirty(bow.scene);
        Debug.Log("[BowSetupTool] Arc de test créé. Prefab de flèche : " + ArrowPrefabPath);
    }

    static Arrow CreateArrowPrefab(Material shaftMat, Material tipMat)
    {
        var root = new GameObject("Arrow");
        var body = root.AddComponent<Rigidbody>();
        body.mass = 0.05f;
        root.AddComponent<Arrow>();

        // Le cylindre Unity est orienté selon Y : on le couche (rotation X = 90°) pour que la flèche pointe vers +Z.
        var shaft = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        shaft.name = "Shaft";
        shaft.transform.SetParent(root.transform, false);
        shaft.transform.localPosition = new Vector3(0f, 0f, 0.35f);
        shaft.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        shaft.transform.localScale = new Vector3(0.015f, 0.35f, 0.015f);
        shaft.GetComponent<Renderer>().sharedMaterial = shaftMat;

        var tip = GameObject.CreatePrimitive(PrimitiveType.Cube);
        tip.name = "Tip";
        tip.transform.SetParent(root.transform, false);
        tip.transform.localPosition = new Vector3(0f, 0f, 0.72f);
        tip.transform.localScale = new Vector3(0.03f, 0.03f, 0.06f);
        tip.GetComponent<Renderer>().sharedMaterial = tipMat;
        Object.DestroyImmediate(tip.GetComponent<Collider>());

        var prefab = PrefabUtility.SaveAsPrefabAsset(root, ArrowPrefabPath);
        Object.DestroyImmediate(root);
        return prefab.GetComponent<Arrow>();
    }

    static GameObject CreateBow(Material woodMat, Material nockMat, Material stringMat, Arrow arrowPrefab)
    {
        var bow = new GameObject("Bow");
        bow.transform.position = new Vector3(0f, 1.1f, 0.4f);

        // Cinématique au départ : l'arc flotte dans les airs et on peut le reprendre facilement pendant les tests.
        var body = bow.AddComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;

        // Poignée (seul collider que l'arc utilise pour être saisi)
        var grip = GameObject.CreatePrimitive(PrimitiveType.Cube);
        grip.name = "Grip";
        grip.transform.SetParent(bow.transform, false);
        grip.transform.localScale = new Vector3(0.04f, 0.15f, 0.04f);
        grip.GetComponent<Renderer>().sharedMaterial = woodMat;

        CreateLimb("LimbTop",    bow.transform, new Vector3(0f,  0.075f, 0f), TopTipPos,    woodMat);
        CreateLimb("LimbBottom", bow.transform, new Vector3(0f, -0.075f, 0f), BottomTipPos, woodMat);

        var topTip    = CreateEmpty("TopTip",    bow.transform, TopTipPos);
        var bottomTip = CreateEmpty("BottomTip", bow.transform, BottomTipPos);
        var rest      = CreateEmpty("StringRest",     bow.transform, RestPos);
        var fullDraw  = CreateEmpty("StringFullDraw", bow.transform, FullDrawPos);

        // Corde (ligne dessinée en coordonnées monde)
        var lineObj = new GameObject("StringLine");
        lineObj.transform.SetParent(bow.transform, false);
        var line = lineObj.AddComponent<LineRenderer>();
        line.useWorldSpace = true;
        line.widthMultiplier = 0.005f;
        line.positionCount = 3;
        line.sharedMaterial = stringMat;
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        // Encoche = poignée de la corde que la 2e main attrape (petite sphère rouge)
        var handle = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        handle.name = "StringHandle";
        handle.transform.SetParent(bow.transform, false);
        handle.transform.localPosition = RestPos;
        handle.transform.localScale = Vector3.one * 0.06f;
        handle.GetComponent<Renderer>().sharedMaterial = nockMat;
        var bowString = handle.AddComponent<BowString>();

        var so = new SerializedObject(bowString);
        so.FindProperty("restPoint").objectReferenceValue = rest;
        so.FindProperty("fullDrawPoint").objectReferenceValue = fullDraw;
        so.FindProperty("topTip").objectReferenceValue = topTip;
        so.FindProperty("bottomTip").objectReferenceValue = bottomTip;
        so.FindProperty("stringLine").objectReferenceValue = line;
        so.ApplyModifiedPropertiesWithoutUndo();

        // L'arc se saisit uniquement par la poignée (sinon il "volerait" le collider de la corde)
        var grab = bow.AddComponent<XRGrabInteractable>();
        var grabSo = new SerializedObject(grab);
        var colliders = grabSo.FindProperty("m_Colliders");
        colliders.arraySize = 1;
        colliders.GetArrayElementAtIndex(0).objectReferenceValue = grip.GetComponent<Collider>();
        grabSo.ApplyModifiedPropertiesWithoutUndo();

        var launcher = bow.AddComponent<ArrowLauncher>();
        var launcherSo = new SerializedObject(launcher);
        launcherSo.FindProperty("bowString").objectReferenceValue = bowString;
        launcherSo.FindProperty("arrowPrefab").objectReferenceValue = arrowPrefab;
        launcherSo.ApplyModifiedPropertiesWithoutUndo();

        return bow;
    }

    static void CreateLimb(string name, Transform parent, Vector3 from, Vector3 to, Material mat)
    {
        var limb = GameObject.CreatePrimitive(PrimitiveType.Cube);
        limb.name = name;
        limb.transform.SetParent(parent, false);
        limb.transform.localPosition = (from + to) * 0.5f;
        limb.transform.localRotation = Quaternion.FromToRotation(Vector3.up, to - from);
        limb.transform.localScale = new Vector3(0.025f, Vector3.Distance(from, to), 0.025f);
        limb.GetComponent<Renderer>().sharedMaterial = mat;
        Object.DestroyImmediate(limb.GetComponent<Collider>()); // visuel seulement
    }

    static Transform CreateEmpty(string name, Transform parent, Vector3 localPos)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        return go.transform;
    }

    static Material GetOrCreateMaterial(string name, string shaderName, Color color)
    {
        string path = MaterialsFolder + "/" + name + ".mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat != null)
            return mat;

        var shader = Shader.Find(shaderName) ?? Shader.Find("Universal Render Pipeline/Lit");
        mat = new Material(shader);
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        else mat.color = color;
        AssetDatabase.CreateAsset(mat, path);
        return mat;
    }

    static void EnsureFolder(string parent, string name)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + name))
            AssetDatabase.CreateFolder(parent, name);
    }
}
