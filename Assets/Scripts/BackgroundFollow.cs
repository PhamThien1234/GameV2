using UnityEngine;

public class BackgroundFollow : MonoBehaviour
{
    [Header("Cài đặt đi theo Camera")]
    public Camera mainCamera;

    [Tooltip("1 = Đi theo Camera hoàn toàn (Đứng yên so với màn hình)\n0 = Không đi theo (Như vật thể bình thường)\n0.5 = Hiệu ứng Parallax (Chuyển động chậm hơn Camera)")]
    [Range(0f, 1f)]
    public float parallaxEffect = 1f;

    [Tooltip("Có cho phép lặp lại (Loop) Background vô tận hay không? (Yêu cầu Sprite Draw Mode = Tiled)")]
    public bool infiniteLoop = false;

    private Vector2 startPosition;
    private Vector2 cameraStartPosition;
    private float length;

    private void Start()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        startPosition = transform.position;
        if (mainCamera != null)
        {
            cameraStartPosition = mainCamera.transform.position;
        }

        if (infiniteLoop)
        {
            SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                length = spriteRenderer.bounds.size.x;
            }
        }
    }

    private void LateUpdate()
    {
        if (mainCamera == null) return;

        float distance = ((mainCamera.transform.position.x - cameraStartPosition.x) * parallaxEffect);
        float distanceY = ((mainCamera.transform.position.y - cameraStartPosition.y) * parallaxEffect);

        transform.position = new Vector3(startPosition.x + distance, startPosition.y + distanceY, transform.position.z);

        if (infiniteLoop && length > 0)
        {
            float temp = (mainCamera.transform.position.x * (1 - parallaxEffect));
            if (temp > startPosition.x + length)
            {
                startPosition.x += length;
            }
            else if (temp < startPosition.x - length)
            {
                startPosition.x -= length;
            }
        }
    }
}
