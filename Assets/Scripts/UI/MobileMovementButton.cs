using UnityEngine;
using UnityEngine.EventSystems;

public class MobileMovementButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    public enum Direction { Left = -1, Right = 1 }

    [Header("Cấu hình Hướng di chuyển")]
    public Direction moveDirection = Direction.Right;

    [Header("Cấu hình Chạy nhanh")]
    [Tooltip("Thời gian nhấn giữ (tính bằng giây) để chuyển từ Walk sang Run")]
    public float runHoldDuration = 0.5f;

    [Header("Tham chiếu PlayerController")]
    public PlayerController playerController;

    private bool isPressed = false;
    private float pressTimer = 0f;
    private bool isRunning = false;
    private RectTransform rectTransform;
    private Vector3 originalScale;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            originalScale = rectTransform.localScale;
        }
    }

    private void Start()
    {
        FindPlayerControllerIfNeeded();
    }

    private void Update()
    {
        if (isPressed)
        {
            pressTimer += Time.deltaTime;

            if (pressTimer >= runHoldDuration)
            {
                isRunning = true;
            }

            if (playerController != null)
            {
                float dirX = (float)moveDirection;
                playerController.SetMobileMoveInput(dirX, isRunning);
            }
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        FindPlayerControllerIfNeeded();

        isPressed = true;
        pressTimer = 0f;
        isRunning = false;

        if (playerController != null)
        {
            playerController.SetMobileMoveInput((float)moveDirection, false);
        }

        if (rectTransform != null)
        {
            rectTransform.localScale = originalScale * 0.9f;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        ReleaseButton();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ReleaseButton();
    }

    private void ReleaseButton()
    {
        if (isPressed)
        {
            isPressed = false;
            pressTimer = 0f;
            isRunning = false;

            if (playerController != null)
            {
                playerController.SetMobileMoveInput(0f, false);
            }

            if (rectTransform != null)
            {
                rectTransform.localScale = originalScale;
            }
        }
    }

    private void FindPlayerControllerIfNeeded()
    {
        if (playerController == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerController = player.GetComponent<PlayerController>();
            }
        }
    }

    private void OnDisable()
    {
        ReleaseButton();
    }
}
