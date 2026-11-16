#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System.IO;

public class BuildAPKWizard : EditorWindow
{
    [MenuItem("Project Saiyan/Xuất File APK (Android Build)")]
    public static void ShowWindow()
    {
        GetWindow<BuildAPKWizard>("Android APK Builder");
    }

    private void OnGUI()
    {
        GUILayout.Space(10);
        GUILayout.Label("CÔNG CỤ HỖ TRỢ XUẤT FILE APK (ANDROID)", EditorStyles.boldLabel);
        GUILayout.Label("Project Saiyan - 2D Platformer Game", EditorStyles.miniBoldLabel);
        GUILayout.Space(10);

        EditorGUILayout.HelpBox(
            "1. Đảm bảo bạn đã cài đặt Android Build Support trong Unity Hub.\n" +
            "2. Nhấn nút bên dưới để Tự Động Cấu Hình Player Settings chuẩn cho game Android Landscape (Màn hình ngang).\n" +
            "3. Nhấn 'Xuất File APK' để bắt đầu build game ra file .apk!",
            MessageType.Info
        );

        GUILayout.Space(15);

        if (GUILayout.Button("1. Tự Động Cấu Hình Player Settings (Android)", GUILayout.Height(35)))
        {
            ConfigurePlayerSettings();
        }

        GUILayout.Space(10);

        if (GUILayout.Button("2. Chuyển Nền Tảng Sang Android (Switch Platform)", GUILayout.Height(35)))
        {
            SwitchToAndroid();
        }

        GUILayout.Space(10);

        GUI.backgroundColor = new Color(0.2f, 0.8f, 0.3f);
        if (GUILayout.Button("3. XUẤT FILE APK NGAY!", GUILayout.Height(45)))
        {
            BuildAPK();
        }
        GUI.backgroundColor = Color.white;

        GUILayout.Space(20);
        EditorGUILayout.LabelField("", GUI.skin.horizontalSlider);
        GUILayout.Label("HƯỚNG DẪN CÀI ĐẶT UNITY HUB (NẾU CHƯA CÓ ANDROID MODULE):", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "• Mở Unity Hub -> Chọn mục 'Installs'.\n" +
            "• Bấm vào biểu tượng Bánh Răng (⚙️) ở phiên bản Unity của bạn -> Chọn 'Add modules'.\n" +
            "• Tích chọn 'Android Build Support' cùng với 'Android SDK & NDK Tools' và 'OpenJDK'.\n" +
            "• Nhấn Continue để cài đặt.",
            MessageType.Warning
        );
    }

    public static void ConfigurePlayerSettings()
    {
        // Tên công ty & game
        PlayerSettings.companyName = "SaiyanStudio";
        PlayerSettings.productName = "Project Saiyan";
        
        // Cấu hình Package Name theo API mới
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.saiyanstudio.platformer2d");

        // Xoay màn hình ngang (Landscape Left/Right)
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;

        // Cấu hình Android Architecture & SDK Minimum Level 25 (Android 7.1)
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel25;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;

        Debug.Log("Đã cài đặt cấu hình Android Player Settings thành công!");
        EditorUtility.DisplayDialog("Thành Công", "Đã cấu hình Player Settings chuẩn cho Android Landscape!", "Đã hiểu");
    }

    public static void SwitchToAndroid()
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            Debug.Log("Đã chuyển Build Target sang Android!");
        }
        else
        {
            EditorUtility.DisplayDialog("Thông báo", "Build Target hiện tại đã là Android!", "OK");
        }
    }

    public static void BuildAPK()
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
        {
            bool result = EditorUtility.DisplayDialog(
                "Chưa Switch Platform",
                "Dự án chưa chuyển sang nền tảng Android. Bạn có muốn chuyển ngay bây giờ không?",
                "Chuyển sang Android", "Hủy"
            );

            if (result)
            {
                SwitchToAndroid();
            }
            else
            {
                return;
            }
        }

        ConfigurePlayerSettings();

        // Đường dẫn lưu file APK
        string defaultPath = Path.Combine(Application.dataPath, "../Builds/Android/ProjectSaiyan.apk");
        string savePath = EditorUtility.SaveFilePanel("Chọn Nơi Lưu File APK", Path.GetDirectoryName(defaultPath), "ProjectSaiyan", "apk");

        if (string.IsNullOrEmpty(savePath)) return;

        // Lấy danh sách scenes trong Build Settings
        string[] scenes = new string[EditorBuildSettings.scenes.Length];
        int enabledSceneCount = 0;

        for (int i = 0; i < EditorBuildSettings.scenes.Length; i++)
        {
            if (EditorBuildSettings.scenes[i].enabled)
            {
                scenes[enabledSceneCount++] = EditorBuildSettings.scenes[i].path;
            }
        }

        if (enabledSceneCount == 0)
        {
            // Nếu chưa có Scene nào trong Build Settings, lấy Scene đang mở
            scenes = new string[] { UnityEngine.SceneManagement.SceneManager.GetActiveScene().path };
        }
        else
        {
            System.Array.Resize(ref scenes, enabledSceneCount);
        }

        BuildPlayerOptions buildOptions = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = savePath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        Debug.Log($"Bắt đầu xuất APK tới: {savePath}...");
        BuildReport report = BuildPipeline.BuildPlayer(buildOptions);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"[Thành công] Xuất APK hoàn tất! Dung lượng: {summary.totalSize / (1024 * 1024)} MB");
            EditorUtility.DisplayDialog("Xuất APK Thành Công", $"File APK đã được xuất thành công tại:\n{savePath}", "Mở Thư Mục", "OK");
            EditorUtility.RevealInFinder(savePath);
        }
        else if (summary.result == BuildResult.Failed)
        {
            Debug.LogError($"[Lỗi] Xuất APK thất bại! Vui lòng kiểm tra Console log.");
            EditorUtility.DisplayDialog("Lỗi Xuất APK", "Quá trình xuất APK không thành công. Hãy kiểm tra cửa sổ Console để xem chi tiết lỗi.", "Đã hiểu");
        }
    }
}
#endif
