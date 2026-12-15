using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class ConfiguradorPrototipo
{
    private const string CaminhoMenu = "Tools/AventuraPixel2D/Criar Protótipo";
    private const string CaminhoCena = "Assets/Scenes/SampleScene.unity";
    private const string CaminhoSprite = "Assets/Sprites/PrototypeSquare.png";
    private const string NomeRaiz = "AventuraPixel2D Prototype";

    [MenuItem(CaminhoMenu)]
    public static void CriarPrototipo()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(CaminhoCena) == null)
        {
            Debug.LogError($"Cena do protótipo ausente em {CaminhoCena}.");
            return;
        }

        Scene cena = SceneManager.GetSceneByPath(CaminhoCena);
        if (!cena.isLoaded)
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            cena = EditorSceneManager.OpenScene(CaminhoCena, OpenSceneMode.Single);
        }

        Sprite quadrado = CarregarOuCriarSprite();
        if (quadrado == null)
        {
            Debug.LogError($"Não foi possível carregar o sprite do protótipo em {CaminhoSprite}.");
            return;
        }

        Undo.IncrementCurrentGroup();
        int grupoDesfazer = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Criar Protótipo");

        GameObject raiz = cena.GetRootGameObjects().FirstOrDefault(objeto => objeto.name == NomeRaiz);
        if (raiz == null)
        {
            raiz = CriarObjeto(NomeRaiz, cena);
        }

        GameObject chao = ObterOuCriarFilho(raiz, "Ground");
        ConfigurarCaixa(chao, quadrado, new Color32(56, 116, 105, 255),
            new Vector3(0f, -2.5f, 0f), new Vector3(16f, 1f, 1f));

        GameObject jogador = ObterOuCriarFilho(raiz, "Player");
        ConfigurarCaixa(jogador, quadrado, new Color32(255, 188, 93, 255),
            new Vector3(-4f, -1.35f, 0f), new Vector3(0.8f, 1.2f, 1f));
        Rigidbody2D corpo = ObterOuAdicionar<Rigidbody2D>(jogador);
        Undo.RecordObject(corpo, "Configurar física do personagem");
        corpo.bodyType = RigidbodyType2D.Dynamic;
        corpo.gravityScale = 2.5f;
        corpo.constraints = RigidbodyConstraints2D.FreezeRotation;
        corpo.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        corpo.interpolation = RigidbodyInterpolation2D.Interpolate;
        ObterOuAdicionar<ControladorPersonagem>(jogador);

        ConfigurarCamera(cena);

        Undo.CollapseUndoOperations(grupoDesfazer);
        EditorSceneManager.MarkSceneDirty(cena);
        if (!EditorSceneManager.SaveScene(cena))
        {
            Debug.LogError($"Não foi possível salvar {CaminhoCena}.");
            return;
        }

        Selection.activeGameObject = jogador;
        Debug.Log("Protótipo configurado. Use A/D ou as setas para andar e Espaço para pular.", jogador);
    }

    [MenuItem(CaminhoMenu, true)]
    private static bool PodeCriarPrototipo()
    {
        return !EditorApplication.isPlayingOrWillChangePlaymode;
    }

    private static void ConfigurarCamera(Scene cena)
    {
        Camera camera = cena.GetRootGameObjects()
            .SelectMany(objeto => objeto.GetComponentsInChildren<Camera>(true))
            .FirstOrDefault(candidato => candidato.CompareTag("MainCamera"));

        if (camera == null)
        {
            GameObject objetoCamera = CriarObjeto("Main Camera", cena);
            objetoCamera.tag = "MainCamera";
            camera = ObterOuAdicionar<Camera>(objetoCamera);
            ObterOuAdicionar<AudioListener>(objetoCamera);
        }

        Undo.RecordObject(camera, "Configurar câmera 2D");
        Undo.RecordObject(camera.transform, "Posicionar câmera 2D");
        camera.transform.SetPositionAndRotation(new Vector3(0f, 0.75f, -10f), Quaternion.identity);
        camera.orthographic = true;
        camera.orthographicSize = 5f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color32(29, 39, 58, 255);
    }

    private static void ConfigurarCaixa(GameObject objeto, Sprite sprite, Color cor, Vector3 posicao, Vector3 escala)
    {
        Undo.RecordObject(objeto.transform, "Posicionar objeto do protótipo");
        objeto.transform.localPosition = posicao;
        objeto.transform.localRotation = Quaternion.identity;
        objeto.transform.localScale = escala;

        SpriteRenderer renderizador = ObterOuAdicionar<SpriteRenderer>(objeto);
        Undo.RecordObject(renderizador, "Configurar sprite do protótipo");
        renderizador.sprite = sprite;
        renderizador.color = cor;

        BoxCollider2D colisor = ObterOuAdicionar<BoxCollider2D>(objeto);
        Undo.RecordObject(colisor, "Configurar colisão do protótipo");
        colisor.offset = Vector2.zero;
        colisor.size = Vector2.one;
        colisor.isTrigger = false;
    }

    private static GameObject ObterOuCriarFilho(GameObject pai, string nome)
    {
        Transform existente = pai.transform.Find(nome);
        if (existente != null)
        {
            return existente.gameObject;
        }

        GameObject filho = CriarObjeto(nome, pai.scene);
        Undo.SetTransformParent(filho.transform, pai.transform, "Agrupar objetos do protótipo");
        return filho;
    }

    private static GameObject CriarObjeto(string nome, Scene cena)
    {
        var objeto = new GameObject(nome);
        SceneManager.MoveGameObjectToScene(objeto, cena);
        Undo.RegisterCreatedObjectUndo(objeto, "Criar objeto do protótipo");
        return objeto;
    }

    private static TComponente ObterOuAdicionar<TComponente>(GameObject objeto) where TComponente : Component
    {
        return objeto.TryGetComponent(out TComponente componente) ? componente : Undo.AddComponent<TComponente>(objeto);
    }

    private static Sprite CarregarOuCriarSprite()
    {
        Sprite existente = AssetDatabase.LoadAssetAtPath<Sprite>(CaminhoSprite);
        if (existente != null || File.Exists(CaminhoSprite))
        {
            return existente;
        }

        if (!AssetDatabase.IsValidFolder("Assets/Sprites"))
        {
            AssetDatabase.CreateFolder("Assets", "Sprites");
        }

        var textura = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        try
        {
            textura.SetPixel(0, 0, Color.white);
            textura.Apply();
            File.WriteAllBytes(CaminhoSprite, textura.EncodeToPNG());
        }
        finally
        {
            Object.DestroyImmediate(textura);
        }

        AssetDatabase.ImportAsset(CaminhoSprite, ImportAssetOptions.ForceSynchronousImport);
        var importador = (TextureImporter)AssetImporter.GetAtPath(CaminhoSprite);
        importador.textureType = TextureImporterType.Sprite;
        importador.spriteImportMode = SpriteImportMode.Single;
        importador.spritePixelsPerUnit = 1f;
        importador.mipmapEnabled = false;
        importador.filterMode = FilterMode.Point;
        importador.textureCompression = TextureImporterCompression.Uncompressed;
        importador.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(CaminhoSprite);
    }
}
