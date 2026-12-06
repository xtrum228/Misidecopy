using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

public static class BuildScript
{
    const string ScenePath = "Assets/Scenes/Main.unity";

    [InitializeOnLoadMethod]
    static void OnLoad() { EditorApplication.delayCall += Prepare; }

    // Создаёт пустую сцену, материал и мобильные настройки. Можно вызывать много раз.
    public static void Prepare()
    {
        Directory.CreateDirectory("Assets/Resources");
        if (!File.Exists("Assets/Resources/BaseMat.mat"))
        {
            var m = new Material(Shader.Find("Mobile/Diffuse"));
            AssetDatabase.CreateAsset(m, "Assets/Resources/BaseMat.mat");
        }
        if (!File.Exists(ScenePath))
        {
            Directory.CreateDirectory("Assets/Scenes");
            var s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(s, ScenePath);
        }
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };

        PlayerSettings.companyName = "Demo";
        PlayerSettings.productName = "Cozy House";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.demo.cozyhouse");
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        // GLES3 самый стабильный вариант на Mali
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3 });
        EditorUserBuildSettings.androidBuildSubtarget = MobileTextureSubtarget.ASTC;
        AssetDatabase.SaveAssets();
    }

    public static void BuildAndroid()
    {
        Prepare();
        string dir = "build/Android";
        var args = System.Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length - 1; i++)
            if (args[i] == "-customBuildPath") dir = args[i + 1];
        Directory.CreateDirectory(dir);

        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = Path.Combine(dir, "CozyHouse.apk"),
            target = BuildTarget.Android,
            options = BuildOptions.None
        });
        if (report.summary.result != BuildResult.Succeeded) EditorApplication.Exit(1);
    }
}
