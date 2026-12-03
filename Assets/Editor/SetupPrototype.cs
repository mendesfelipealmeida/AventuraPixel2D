using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SetupPrototype
{
    private const string MenuPath = "Tools/AventuraPixel2D/Criar Protótipo";
    private const string ScenePath = "Assets/Scenes/SampleScene.unity";
    private const string SpritePath = "Assets/Sprites/PrototypeSquare.png";
    private const string RootName = "AventuraPixel2D Prototype";

    [MenuItem(MenuPath)]
    public static void CreatePrototype()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null)
        {
            Debug.LogError($"Cena do protótipo ausente em {ScenePath}.");
            return;
        }

        Scene scene = SceneManager.GetSceneByPath(ScenePath);
        if (!scene.isLoaded)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        }

        Sprite square = LoadOrCreateSprite();
        if (square == null)
        {
            Debug.LogError($"Não foi possível carregar o sprite do protótipo em {SpritePath}.");
            return;
        }

        Undo.IncrementCurrentGroup();
        int undoGroup = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Criar Protótipo");

        GameObject root = scene.GetRootGameObjects().FirstOrDefault(obj => obj.name == RootName);
        if (root == null)
        {
            root = CreateObject(RootName, scene);
        }

        GameObject ground = GetOrCreateChild(root, "Ground");
        ConfigureBox(ground, square, new Color32(56, 116, 105, 255),
            new Vector3(0f, -2.5f, 0f), new Vector3(16f, 1f, 1f));

        GameObject player = GetOrCreateChild(root, "Player");
        ConfigureBox(player, square, new Color32(255, 188, 93, 255),
            new Vector3(-4f, -1.35f, 0f), new Vector3(0.8f, 1.2f, 1f));
        Rigidbody2D body = GetOrAdd<Rigidbody2D>(player);
        Undo.RecordObject(body, "Configurar física do personagem");
        body.bodyType = RigidbodyType2D.Dynamic;
        body.gravityScale = 2.5f;
        body.constraints = RigidbodyConstraints2D.FreezeRotation;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        GetOrAdd<PlayerController>(player);

        ConfigureCamera(scene);

        Undo.CollapseUndoOperations(undoGroup);
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene))
        {
            Debug.LogError($"Não foi possível salvar {ScenePath}.");
            return;
        }

        Selection.activeGameObject = player;
        Debug.Log("Protótipo configurado. Use A/D ou as setas para andar e Espaço para pular.", player);
    }

    [MenuItem(MenuPath, true)]
    private static bool CanCreatePrototype()
    {
        return !EditorApplication.isPlayingOrWillChangePlaymode;
    }

    private static void ConfigureCamera(Scene scene)
    {
        Camera camera = scene.GetRootGameObjects()
            .SelectMany(obj => obj.GetComponentsInChildren<Camera>(true))
            .FirstOrDefault(candidate => candidate.CompareTag("MainCamera"));

        if (camera == null)
        {
            GameObject cameraObject = CreateObject("Main Camera", scene);
            cameraObject.tag = "MainCamera";
            camera = GetOrAdd<Camera>(cameraObject);
            GetOrAdd<AudioListener>(cameraObject);
        }

        Undo.RecordObject(camera, "Configurar câmera 2D");
        Undo.RecordObject(camera.transform, "Posicionar câmera 2D");
        camera.transform.SetPositionAndRotation(new Vector3(0f, 0.75f, -10f), Quaternion.identity);
        camera.orthographic = true;
        camera.orthographicSize = 5f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color32(29, 39, 58, 255);
    }

    private static void ConfigureBox(GameObject obj, Sprite sprite, Color color, Vector3 position, Vector3 scale)
    {
        Undo.RecordObject(obj.transform, "Posicionar objeto do protótipo");
        obj.transform.localPosition = position;
        obj.transform.localRotation = Quaternion.identity;
        obj.transform.localScale = scale;

        SpriteRenderer renderer = GetOrAdd<SpriteRenderer>(obj);
        Undo.RecordObject(renderer, "Configurar sprite do protótipo");
        renderer.sprite = sprite;
        renderer.color = color;

        BoxCollider2D collider = GetOrAdd<BoxCollider2D>(obj);
        Undo.RecordObject(collider, "Configurar colisão do protótipo");
        collider.offset = Vector2.zero;
        collider.size = Vector2.one;
        collider.isTrigger = false;
    }

    private static GameObject GetOrCreateChild(GameObject parent, string name)
    {
        Transform existing = parent.transform.Find(name);
        if (existing != null)
        {
            return existing.gameObject;
        }

        GameObject child = CreateObject(name, parent.scene);
        Undo.SetTransformParent(child.transform, parent.transform, "Agrupar objetos do protótipo");
        return child;
    }

    private static GameObject CreateObject(string name, Scene scene)
    {
        var obj = new GameObject(name);
        SceneManager.MoveGameObjectToScene(obj, scene);
        Undo.RegisterCreatedObjectUndo(obj, "Criar objeto do protótipo");
        return obj;
    }

    private static T GetOrAdd<T>(GameObject obj) where T : Component
    {
        return obj.TryGetComponent(out T component) ? component : Undo.AddComponent<T>(obj);
    }

    private static Sprite LoadOrCreateSprite()
    {
        Sprite existing = AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath);
        if (existing != null || File.Exists(SpritePath))
        {
            return existing;
        }

        if (!AssetDatabase.IsValidFolder("Assets/Sprites"))
        {
            AssetDatabase.CreateFolder("Assets", "Sprites");
        }

        var texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        try
        {
            texture.SetPixel(0, 0, Color.white);
            texture.Apply();
            File.WriteAllBytes(SpritePath, texture.EncodeToPNG());
        }
        finally
        {
            Object.DestroyImmediate(texture);
        }

        AssetDatabase.ImportAsset(SpritePath, ImportAssetOptions.ForceSynchronousImport);
        var importer = (TextureImporter)AssetImporter.GetAtPath(SpritePath);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 1f;
        importer.mipmapEnabled = false;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(SpritePath);
    }
}
