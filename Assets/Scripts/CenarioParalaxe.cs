using UnityEngine.Serialization;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(SpriteRenderer))]
[DefaultExecutionOrder(100)]
public sealed class CenarioParalaxe : MonoBehaviour
{
    [FormerlySerializedAs("targetCamera")]
    [SerializeField] private Camera cameraAlvo;
    [FormerlySerializedAs("horizontalParallax")]
    [SerializeField, Range(0f, 1f)] private float paralaxeHorizontal = 0.2f;
    [FormerlySerializedAs("horizontalCameraBounds")]
    [SerializeField] private Vector2 limitesHorizontaisCamera = new Vector2(-9f, 51f);

    private Vector2 tamanhoSprite;

    private void Awake()
    {
        Sprite sprite = GetComponent<SpriteRenderer>().sprite;
        if (cameraAlvo == null || !cameraAlvo.orthographic || sprite == null)
        {
            Debug.LogError("O fundo da floresta precisa de um sprite e de uma câmera ortográfica.", this);
            enabled = false;
            return;
        }

        tamanhoSprite = sprite.bounds.size;
        AjustarACamera();
    }

    private void LateUpdate()
    {
        AjustarACamera();
    }

    private void AjustarACamera()
    {
        float alturaVisivel = 2f * cameraAlvo.orthographicSize;
        float larguraVisivel = alturaVisivel * cameraAlvo.aspect;
        float cursoCamera = Mathf.Max(0f, limitesHorizontaisCamera.y - limitesHorizontaisCamera.x - larguraVisivel);
        float centroCamera = (limitesHorizontaisCamera.x + limitesHorizontaisCamera.y) * 0.5f;
        Vector3 posicaoCamera = cameraAlvo.transform.position;
        float deslocamento = Mathf.Clamp(posicaoCamera.x - centroCamera, -cursoCamera * 0.5f, cursoCamera * 0.5f);

        // O primeiro plano percorre uma unidade na tela para cada unidade de movimento da câmera.
        // O fundo percorre apenas a fração selecionada e cobre todo o deslocamento.
        const float margemBorda = 0.04f;
        float escalaLargura = (larguraVisivel + cursoCamera * paralaxeHorizontal + margemBorda) / tamanhoSprite.x;
        float escalaAltura = (alturaVisivel + margemBorda) / tamanhoSprite.y;
        float escala = Mathf.Max(escalaLargura, escalaAltura);
        transform.localScale = new Vector3(escala, escala, 1f);
        transform.position = new Vector3(posicaoCamera.x - deslocamento * paralaxeHorizontal, posicaoCamera.y, transform.position.z);
    }
}
