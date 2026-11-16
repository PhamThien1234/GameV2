using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    [Header("Mục tiêu theo dõi (Player)")]
    public Transform target;

    [Header("Cài đặt Camera")]
    [Tooltip("Thời gian làm mượt (càng nhỏ càng nhanh)")]
    public float smoothTime = 0.25f;
    
    [Tooltip("Khoảng cách Camera so với Player (Z phải luôn âm để nhìn thấy màn hình)")]
    public Vector3 offset = new Vector3(0f, 2f, -10f);

    [Header("Giới hạn góc quay theo Background")]
    [Tooltip("Kéo thả Background (SpriteRenderer hoặc Collider2D) vào đây để camera tự tính giới hạn")]
    public SpriteRenderer backgroundRenderer;
    public Collider2D backgroundCollider;
    
    [Tooltip("Bật/tắt giới hạn camera theo Background")]
    public bool useBounds = true;

    private Vector2 minBounds;
    private Vector2 maxBounds;
    private Camera cam;

    private Vector3 velocity = Vector3.zero;

    private void Start()
    {
        cam = GetComponent<Camera>();

        if (target == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                target = playerObj.transform;
            }
        }

        CalculateBounds();
    }

    public void CalculateBounds()
    {
        Bounds b = new Bounds();
        bool hasBounds = false;

        if (backgroundCollider != null)
        {
            b = backgroundCollider.bounds;
            hasBounds = true;
        }
        else if (backgroundRenderer != null)
        {
            b = backgroundRenderer.bounds;
            hasBounds = true;
        }

        if (hasBounds && cam != null)
        {
            float camHeight = cam.orthographicSize;
            float camWidth = camHeight * cam.aspect;

            minBounds = new Vector2(b.min.x + camWidth, b.min.y + camHeight);
            maxBounds = new Vector2(b.max.x - camWidth, b.max.y - camHeight);
        }
        else
        {
            useBounds = false;
        }
    }

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;

        if (useBounds)
        {
            desiredPosition.x = Mathf.Clamp(desiredPosition.x, minBounds.x, maxBounds.x);
            desiredPosition.y = Mathf.Clamp(desiredPosition.y, minBounds.y, maxBounds.y);
        }

        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, smoothTime);
    }
}
