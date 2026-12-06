using UnityEngine;
using UnityEngine.UI;

public class Hud : MonoBehaviour
{
    Text prompt; Button use;

    public void Build(Transform canvas, PlayerController p)
    {
        UIKit.Panel(canvas, "Dot", new Color(1, 1, 1, 0.8f), new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(-3, -3), new Vector2(3, 3));
        prompt = UIKit.Label(canvas, "Prompt", 28, TextAnchor.MiddleCenter, new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(-300, -110), new Vector2(300, -60));
        use = UIKit.Btn(canvas, "Взаимодействовать", new Vector2(1, 0), new Vector2(1, 0), new Vector2(-340, 50), new Vector2(-40, 150));
        use.onClick.AddListener(p.Interact);
        use.gameObject.SetActive(false);
    }

    public void SetTarget(string s)
    {
        bool has = !string.IsNullOrEmpty(s);
        prompt.text = has ? s : "";
        if (use.gameObject.activeSelf != has) use.gameObject.SetActive(has);
    }
}
