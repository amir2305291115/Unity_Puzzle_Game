#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// Builds the whole Neon Vault Lite level automatically (runs once), or via menu: Neon Vault > Build Scene
public static class BuildNeonVault
{
    // # wall   P player start   G gem   T trap   X goal   . floor
    static readonly string[] Map =
    {
        "###############",
        "#P.T..#..T....#",
        "#.###.#.#####.#",
        "#.#G.T#.#G..#.#",
        "#.#.###.#.#.#.#",
        "#.#.......#..T#",
        "#.###.###.#.###",
        "#...#...#.#...#",
        "###.###.#.###.#",
        "#G......#.T.GX#",
        "###############",
    };
    const float Cell = 2f;
    const string Folder = "Assets/NeonVaultMaterials";

    [InitializeOnLoadMethod]
    static void AutoBuild()
    {
        EditorApplication.delayCall += () =>
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling) return;
            string key = "NeonVaultBuilt_" + Application.dataPath;
            if (EditorPrefs.GetBool(key, false)) return;
            if (Object.FindFirstObjectByType<GameManager>() != null) { EditorPrefs.SetBool(key, true); return; }
            Build();
            EditorPrefs.SetBool(key, true);
        };
    }

    [MenuItem("Neon Vault/Build Scene")]
    public static void Build()
    {
        var old = GameObject.Find("NeonVault");
        if (old != null) Object.DestroyImmediate(old);
        var oldGm = Object.FindFirstObjectByType<GameManager>();
        if (oldGm != null) Object.DestroyImmediate(oldGm.gameObject);

        if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets", "NeonVaultMaterials");

        Material floorM = Mat("Floor", new Color(0.05f, 0.06f, 0.12f), Color.black);
        Material wallM = Mat("Wall", new Color(0.0f, 0.55f, 0.65f), new Color(0.0f, 0.6f, 0.75f) * 0.8f);
        Material playerM = Mat("Player", new Color(1f, 0.5f, 0.05f), new Color(1f, 0.4f, 0f) * 0.6f);
        Material gemM = Mat("Gem", new Color(1f, 0.85f, 0.1f), new Color(1f, 0.8f, 0f) * 1.2f);
        Material trapM = Mat("Trap", new Color(0.9f, 0.05f, 0.1f), new Color(1f, 0f, 0.1f) * 1.0f);
        Material goalM = Mat("Goal", new Color(0.1f, 0.9f, 0.3f), new Color(0f, 1f, 0.3f) * 1.0f);

        int rows = Map.Length, cols = Map[0].Length;
        var root = new GameObject("NeonVault");

        // floor
        var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.name = "Floor";
        floor.transform.SetParent(root.transform);
        floor.transform.position = new Vector3(0, -0.25f, 0);
        floor.transform.localScale = new Vector3(cols * Cell, 0.5f, rows * Cell);
        floor.GetComponent<Renderer>().sharedMaterial = floorM;

        var walls = new GameObject("Walls"); walls.transform.SetParent(root.transform);
        var items = new GameObject("Items"); items.transform.SetParent(root.transform);

        for (int r = 0; r < rows; r++)
        for (int c = 0; c < cols; c++)
        {
            char ch = Map[r][c];
            Vector3 p = new Vector3((c - (cols - 1) / 2f) * Cell, 0, ((rows - 1) / 2f - r) * Cell);
            switch (ch)
            {
                case '#':
                {
                    var w = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    w.name = "Wall"; w.transform.SetParent(walls.transform);
                    w.transform.position = p + Vector3.up * 1f;
                    w.transform.localScale = new Vector3(Cell, 2f, Cell);
                    w.GetComponent<Renderer>().sharedMaterial = wallM;
                    break;
                }
                case 'P':
                {
                    var pl = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    pl.name = "Player"; pl.transform.SetParent(root.transform);
                    pl.transform.position = p + Vector3.up * 0.65f;
                    pl.transform.localScale = new Vector3(1.2f, 1.2f, 1.2f);
                    pl.GetComponent<Renderer>().sharedMaterial = playerM;
                    var rb = pl.AddComponent<Rigidbody>();
                    rb.constraints = RigidbodyConstraints.FreezeRotation;
                    pl.AddComponent<PlayerMovement>();
                    break;
                }
                case 'G':
                {
                    var g = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    g.name = "Gem"; g.transform.SetParent(items.transform);
                    g.transform.position = p + Vector3.up * 0.8f;
                    g.transform.localScale = new Vector3(0.7f, 0.7f, 0.7f);
                    g.GetComponent<Renderer>().sharedMaterial = gemM;
                    g.GetComponent<Collider>().isTrigger = true;
                    g.AddComponent<Collectible>().kind = Collectible.Kind.Gem;
                    break;
                }
                case 'T':
                {
                    var t = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    t.name = "Trap"; t.transform.SetParent(items.transform);
                    t.transform.position = p + Vector3.up * 0.08f;
                    t.transform.localScale = new Vector3(1.3f, 0.08f, 1.3f);
                    t.GetComponent<Renderer>().sharedMaterial = trapM;
                    t.GetComponent<Collider>().isTrigger = true;
                    t.AddComponent<Collectible>().kind = Collectible.Kind.Trap;
                    break;
                }
                case 'X':
                {
                    var x = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    x.name = "Goal"; x.transform.SetParent(items.transform);
                    x.transform.position = p + Vector3.up * 0.1f;
                    x.transform.localScale = new Vector3(1.8f, 0.2f, 1.8f);
                    x.GetComponent<Renderer>().sharedMaterial = goalM;
                    x.GetComponent<Collider>().isTrigger = true;
                    x.AddComponent<Collectible>().kind = Collectible.Kind.Goal;
                    break;
                }
            }
        }

        // game manager
        var gm = new GameObject("GameManager");
        gm.AddComponent<GameManager>();

        // camera
        var cam = Camera.main;
        if (cam == null)
        {
            var cg = new GameObject("Main Camera"); cg.tag = "MainCamera";
            cam = cg.AddComponent<Camera>();
            cg.AddComponent<AudioListener>();
        }
        cam.transform.position = new Vector3(0, 25, -9);
        cam.transform.rotation = Quaternion.Euler(70f, 0f, 0f);
        cam.fieldOfView = 60f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.02f, 0.02f, 0.06f);

        // light
        var light = Object.FindFirstObjectByType<Light>();
        if (light != null) { light.intensity = 1.1f; light.transform.rotation = Quaternion.Euler(60, -25, 0); }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        AssetDatabase.SaveAssets();
        Debug.Log("Neon Vault built. Press Play!  (WASD / arrows, P = pause)");
    }

    static Material Mat(string name, Color color, Color emission)
    {
        string path = Folder + "/" + name + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m != null) return m;

        Shader sh;
        bool urp = GraphicsSettings.currentRenderPipeline != null;
        sh = urp ? Shader.Find("Universal Render Pipeline/Lit") : Shader.Find("Standard");
        if (sh == null) sh = Shader.Find("Standard");
        m = new Material(sh);
        m.color = color;
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
        if (emission.maxColorComponent > 0.001f)
        {
            m.EnableKeyword("_EMISSION");
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            m.SetColor("_EmissionColor", emission);
        }
        AssetDatabase.CreateAsset(m, path);
        return m;
    }
}
#endif
