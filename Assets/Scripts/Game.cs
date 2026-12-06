using UnityEngine;
using UnityEngine.EventSystems;

public static class Game
{
    public static DialogueUI Dialogue;

    // Запускается сам при старте игры, пустая сцена тоже подойдёт
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        // настройки под Mali-G76: 60 FPS, без теней и MSAA, рендер в 75% разрешения
        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 0;
        QualitySettings.shadows = ShadowQuality.Disable;
        QualitySettings.antiAliasing = 0;
        QualitySettings.skinWeights = SkinWeights.TwoBones;
        if (Application.isMobilePlatform)
            Screen.SetResolution((int)(Screen.width * .75f), (int)(Screen.height * .75f), true);

        foreach (var c in UnityEngine.Object.FindObjectsOfType<Camera>()) UnityEngine.Object.Destroy(c.gameObject);
        foreach (var l in UnityEngine.Object.FindObjectsOfType<Light>()) UnityEngine.Object.Destroy(l.gameObject);
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(.5f, .45f, .5f);
        RenderSettings.fog = false;

        var world = new GameObject("World").transform;
        HouseBuilder.Build(world);

        var pg = new GameObject("Player");
        pg.transform.position = new Vector3(-2f, .1f, -1f);
        var cc = pg.AddComponent<CharacterController>();
        cc.height = 1.7f; cc.radius = .3f; cc.center = new Vector3(0, .85f, 0);
        var player = pg.AddComponent<PlayerController>();

        var cg = new GameObject("Camera", typeof(Camera), typeof(AudioListener));
        cg.tag = "MainCamera";
        cg.transform.SetParent(pg.transform, false);
        cg.transform.localPosition = new Vector3(0, 1.6f, 0);
        var cam = cg.GetComponent<Camera>();
        cam.fieldOfView = 70; cam.nearClipPlane = .05f; cam.farClipPlane = 30;
        cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.black;
        cam.allowMSAA = false; cam.allowHDR = false;
        player.Init(cg.transform);

        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        var canvas = UIKit.MakeCanvas();
        var hud = new GameObject("Hud").AddComponent<Hud>();
        hud.Build(canvas, player);
        player.hud = hud;
        Dialogue = new GameObject("DialogueUI").AddComponent<DialogueUI>();
        Dialogue.Build(canvas, player);

        CompanionBuilder.Build(world, new Vector3(.5f, 0, 1.8f), cam.transform, () => Dialogue.Show(Story.Start()));
    }
}
