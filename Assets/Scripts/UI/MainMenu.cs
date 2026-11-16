using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Quản lý Main Menu: Chuyển scene vào game và Thoát game (hỗ trợ cả PC, Android/iOS, Editor và phím Back điện thoại).
/// </summary>
public class MainMenu : MonoBehaviour
{
    private void Update()
    {
        // Hỗ trợ nút Back trên điện thoại Android / phím Escape
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            QuitGame();
        }
    }

    public void PlayGame()
    {
        SceneManager.LoadScene("MainScene"); 
    }

    public void QuitGame()
    {
        Debug.Log("Thoát Game!");

#if UNITY_EDITOR
        // Thoát Play Mode trong Unity Editor để test trực tiếp
        UnityEditor.EditorApplication.isPlaying = false;
#elif UNITY_ANDROID
        // Thoát triệt để ứng dụng trên hệ điều hành Android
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
        // Các nền tảng khác (iOS, Standalone Windows/Mac)
        Application.Quit();
#endif
    }
}

