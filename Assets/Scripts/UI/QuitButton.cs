using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class QuitButton : MonoBehaviour, IPointerClickHandler, IPointerDownHandler
{
    [Header("Tham chiếu MainMenu")]
    public MainMenu mainMenu;

    private bool isQuitting = false;

    private void Awake()
    {
        if (mainMenu == null)
        {
            mainMenu = Object.FindFirstObjectByType<MainMenu>();
        }

        Button btn = GetComponent<Button>();
        if (btn != null)
        {
            btn.onClick.RemoveListener(OnQuitClicked);
            btn.onClick.AddListener(OnQuitClicked);
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        ExecuteQuit();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        ExecuteQuit();
    }

    private void OnQuitClicked()
    {
        ExecuteQuit();
    }

    private void ExecuteQuit()
    {
        if (isQuitting) return;
        isQuitting = true;

        if (mainMenu != null)
        {
            mainMenu.QuitGame();
        }
        else
        {
            Debug.Log("Thoát Game!");
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#elif UNITY_ANDROID
            try
            {
                using (AndroidJavaClass process = new AndroidJavaClass("android.os.Process"))
                {
                    process.CallStatic("killProcess", process.CallStatic<int>("myPid"));
                }
            }
            catch
            {
                Application.Quit();
            }
#else
            Application.Quit();
#endif
        }
    }
}
