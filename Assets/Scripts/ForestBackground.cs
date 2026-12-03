using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(SpriteRenderer))]
[DefaultExecutionOrder(100)]
public sealed class ForestBackground : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;
    [SerializeField, Range(0f, 1f)] private float horizontalParallax = 0.2f;
    [SerializeField] private Vector2 horizontalCameraBounds = new Vector2(-9f, 51f);

    private Vector2 spriteSize;

    private void Awake()
    {
        Sprite sprite = GetComponent<SpriteRenderer>().sprite;
        if (targetCamera == null || !targetCamera.orthographic || sprite == null)
        {
            Debug.LogError("O fundo da floresta precisa de um sprite e de uma câmera ortográfica.", this);
            enabled = false;
            return;
        }

        spriteSize = sprite.bounds.size;
        FitToCamera();
    }

    private void LateUpdate()
    {
        FitToCamera();
    }

    private void FitToCamera()
    {
        float viewHeight = 2f * targetCamera.orthographicSize;
        float viewWidth = viewHeight * targetCamera.aspect;
        float cameraTravel = Mathf.Max(0f, horizontalCameraBounds.y - horizontalCameraBounds.x - viewWidth);
        float cameraCenter = (horizontalCameraBounds.x + horizontalCameraBounds.y) * 0.5f;
        Vector3 cameraPosition = targetCamera.transform.position;
        float offset = Mathf.Clamp(cameraPosition.x - cameraCenter, -cameraTravel * 0.5f, cameraTravel * 0.5f);

        // The foreground travels one world unit on screen for each unit of camera motion.
        // The background visibly travels only the selected fraction, with room for the entire scroll.
        const float edgePadding = 0.04f;
        float widthScale = (viewWidth + cameraTravel * horizontalParallax + edgePadding) / spriteSize.x;
        float heightScale = (viewHeight + edgePadding) / spriteSize.y;
        float scale = Mathf.Max(widthScale, heightScale);
        transform.localScale = new Vector3(scale, scale, 1f);
        transform.position = new Vector3(cameraPosition.x - offset * horizontalParallax, cameraPosition.y, transform.position.z);
    }
}
