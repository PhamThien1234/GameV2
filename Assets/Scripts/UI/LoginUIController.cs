using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class LoginUIController : MonoBehaviour
{
    [Header("Panel Đăng Nhập")]
    [SerializeField] private GameObject loginPanel;
    [SerializeField] private TMP_InputField loginUsernameInput;
    [SerializeField] private TMP_InputField loginPasswordInput;
    [SerializeField] private Button loginButton;
    [SerializeField] private Button switchToRegisterButton;
    [SerializeField] private TextMeshProUGUI loginErrorText;

    [Header("Panel Đăng Ký")]
    [SerializeField] private GameObject registerPanel;
    [SerializeField] private TMP_InputField registerUsernameInput;
    [SerializeField] private TMP_InputField registerEmailInput;
    [SerializeField] private TMP_InputField registerPasswordInput;
    [SerializeField] private TMP_InputField registerCharNameInput;
    [SerializeField] private Button registerButton;
    [SerializeField] private Button switchToLoginButton;
    [SerializeField] private TextMeshProUGUI registerErrorText;

    [Header("Loading Indicator (tùy chọn, có thể để trống)")]
    [SerializeField] private GameObject loadingPanel;
    [SerializeField] private TextMeshProUGUI loadingStatusText;

    [Header("Scene Settings")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private void Start()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        Debug.Log("[LoginUI] Android offline mode — bỏ qua login, vào MainMenu.");
        UnityEngine.SceneManagement.SceneManager.LoadScene(mainMenuSceneName);
        return;
#endif
        ShowLoginPanel();

        if (loadingPanel) loadingPanel.SetActive(false);
        if (loadingStatusText) loadingStatusText.gameObject.SetActive(false);

        SetError(loginErrorText, "");
        SetError(registerErrorText, "");

        if (loginButton)            loginButton.onClick.AddListener(OnLoginClick);
        else                        Debug.LogError("[LoginUI] ❌ loginButton chưa gán trong Inspector!");

        if (registerButton)         registerButton.onClick.AddListener(OnRegisterClick);
        else                        Debug.LogError("[LoginUI] ❌ registerButton chưa gán trong Inspector!");

        if (switchToRegisterButton) switchToRegisterButton.onClick.AddListener(ShowRegisterPanel);
        if (switchToLoginButton)    switchToLoginButton.onClick.AddListener(ShowLoginPanel);
    }

    private void ShowLoginPanel()
    {
        loginPanel.SetActive(true);
        registerPanel.SetActive(false);
        SetError(loginErrorText, "");
    }

    private void ShowRegisterPanel()
    {
        loginPanel.SetActive(false);
        registerPanel.SetActive(true);
        SetError(registerErrorText, "");
    }

    private void OnLoginClick()
    {
        string username = loginUsernameInput.text.Trim();
        string password = loginPasswordInput.text;

        if (string.IsNullOrEmpty(username))
        {
            SetError(loginErrorText, "Vui lòng nhập tên người dùng.");
            return;
        }
        if (string.IsNullOrEmpty(password))
        {
            SetError(loginErrorText, "Vui lòng nhập mật khẩu.");
            return;
        }

        StartCoroutine(DoLogin(username, password));
    }

    private IEnumerator DoLogin(string username, string password)
    {
        SetLoading(true);
        SetError(loginErrorText, "");

        bool done = false;
        string errorMsg = null;

        yield return AuthNetworkService.Login(
            username:  username,
            password:  password,
            onSuccess: () => { done = true; },
            onError:   (err) => { errorMsg = err; done = true; }
        );

        SetLoading(false);

        if (errorMsg != null)
        {
            SetError(loginErrorText, errorMsg);
        }
        else
        {
            yield return GameNetworkService.FetchStats();
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }

    private void OnRegisterClick()
    {
        string username = registerUsernameInput != null ? registerUsernameInput.text.Trim() : "";
        string email    = registerEmailInput    != null ? registerEmailInput.text.Trim()    : "";
        string password = registerPasswordInput != null ? registerPasswordInput.text         : "";
        string charName = registerCharNameInput != null ? registerCharNameInput.text.Trim()  : "";

        if (string.IsNullOrEmpty(username))
        { ShowRegisterError("Vui lòng nhập tên người dùng."); return; }
        if (username.Length < 3)
        { ShowRegisterError("Tên người dùng phải ít nhất 3 ký tự."); return; }
        if (string.IsNullOrEmpty(email) || !email.Contains("@"))
        { ShowRegisterError("Email không hợp lệ."); return; }
        if (password.Length < 6)
        { ShowRegisterError("Mật khẩu phải ít nhất 6 ký tự."); return; }

        StartCoroutine(DoRegister(username, email, password, charName));
    }

    private void ShowRegisterError(string msg)
    {
        if (registerErrorText != null)
            SetError(registerErrorText, msg);
        else
            Debug.LogError($"[LoginUI] Lỗi đăng ký (registerErrorText chưa gán): {msg}");
    }

    private IEnumerator DoRegister(string username, string email, string password, string charName)
    {
        SetLoading(true);
        SetError(registerErrorText, "");

        bool done = false;
        string errorMsg = null;

        yield return AuthNetworkService.Register(
            username:      username,
            email:         email,
            password:      password,
            characterName: charName,
            onSuccess:     () => { done = true; },
            onError:       (err) => { errorMsg = err; done = true; }
        );

        SetLoading(false);

        if (errorMsg != null)
        {
            SetError(registerErrorText, errorMsg);
        }
        else
        {
            SetError(registerErrorText, "");
            ShowLoginPanel();
            loginUsernameInput.text = username;
            SetError(loginErrorText, "✅ Đăng ký thành công! Hãy đăng nhập.");
        }
    }

    private void SetLoading(bool isLoading)
    {
        if (loadingPanel) loadingPanel.SetActive(isLoading);

        if (loadingStatusText)
        {
            loadingStatusText.gameObject.SetActive(isLoading);
            loadingStatusText.text = isLoading ? "Đang xử lý..." : "";
        }

        if (loginButton)    loginButton.interactable    = !isLoading;
        if (registerButton) registerButton.interactable = !isLoading;
    }

    private void SetError(TextMeshProUGUI label, string message)
    {
        if (label == null) return;
        label.text = message;
        label.gameObject.SetActive(!string.IsNullOrEmpty(message));
    }
}
