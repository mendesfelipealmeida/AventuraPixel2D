using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class ForestCoin : MonoBehaviour
{
    private static readonly int SpinState = Animator.StringToHash("Base Layer.Girar");
    private static readonly Vector2[] SparkPaths =
    {
        new Vector2(0f, 0.48f), new Vector2(-0.36f, 0.26f), new Vector2(0.38f, 0.23f),
        new Vector2(-0.22f, -0.14f), new Vector2(0.23f, -0.12f)
    };

    [SerializeField] private Animator rotationAnimator;
    [SerializeField] private Sprite sparkleSprite;

    private void Start()
    {
        if (rotationAnimator != null)
        {
            float offset = Mathf.Repeat(transform.position.x * 0.17f, 1f);
            rotationAnimator.Play(SpinState, 0, offset);
        }
    }

    internal IEnumerator PlayPickup()
    {
        if (sparkleSprite == null)
        {
            yield break;
        }

        // The coin is already inactive. The effect belongs to its active scene group.
        var effect = new GameObject("Brilho da moeda");
        effect.transform.SetParent(transform.parent, true);
        effect.transform.position = transform.position;
        var sparks = new SpriteRenderer[SparkPaths.Length];
        SpriteRenderer coinRenderer = rotationAnimator != null ? rotationAnimator.GetComponent<SpriteRenderer>() : null;
        for (int i = 0; i < sparks.Length; i++)
        {
            var spark = new GameObject("Faísca");
            spark.transform.SetParent(effect.transform, false);
            SpriteRenderer renderer = spark.AddComponent<SpriteRenderer>();
            renderer.sprite = sparkleSprite;
            renderer.sortingOrder = 14;
            if (coinRenderer != null && coinRenderer.sharedMaterial != null)
            {
                renderer.sharedMaterial = coinRenderer.sharedMaterial;
            }

            sparks[i] = renderer;
        }

        const float duration = 0.36f;
        for (float elapsed = 0f; elapsed < duration; elapsed += Time.deltaTime)
        {
            float t = elapsed / duration;
            float spread = 1f - (1f - t) * (1f - t);
            float opacity = 1f - t * t;
            for (int i = 0; i < sparks.Length; i++)
            {
                SpriteRenderer spark = sparks[i];
                spark.transform.localPosition = SparkPaths[i] * (0.32f + 0.68f * spread);
                spark.transform.localScale = Vector3.one * Mathf.Lerp(i == 0 ? 1.2f : 0.82f, 0.22f, t);
                spark.color = new Color(1f, 1f, 1f, opacity);
            }

            yield return null;
        }

        Destroy(effect);
    }
}
