using UnityEngine;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour
{
    RectTransform panel; Text speaker, body; Button[] btns = new Button[3]; PlayerController player;

    public void Build(Transform canvas, PlayerController p)
    {
        player = p;
        panel = UIKit.Panel(canvas, "Dialogue", new Color(0.08f, 0.06f, 0.12f, 0.88f), new Vector2(.1f, 0), new Vector2(.9f, 0), new Vector2(0, 20), new Vector2(0, 300));
        speaker = UIKit.Label(panel, "Speaker", 30, TextAnchor.MiddleLeft, new Vector2(0, 1), new Vector2(1, 1), new Vector2(24, -50), new Vector2(-24, -10));
        speaker.color = new Color(1f, 0.7f, 0.9f);
        body = UIKit.Label(panel, "Body", 28, TextAnchor.UpperLeft, new Vector2(0, 1), new Vector2(1, 1), new Vector2(24, -140), new Vector2(-24, -55));
        for (int i = 0; i < btns.Length; i++)
            btns[i] = UIKit.Btn(panel, "Choice" + i, new Vector2(0, 0), new Vector2(1, 0), new Vector2(12, 12), new Vector2(-12, 72));
        panel.gameObject.SetActive(false);
    }

    public void Show(Node n)
    {
        panel.gameObject.SetActive(true);
        player.frozen = true;
        speaker.text = n.speaker;
        body.text = n.text;
        int count = n.choices.Length;
        for (int i = 0; i < btns.Length; i++)
        {
            bool on = i < count;
            btns[i].gameObject.SetActive(on);
            if (!on) continue;
            var r = (RectTransform)btns[i].transform;
            r.anchorMin = new Vector2((float)i / count, 0);
            r.anchorMax = new Vector2((float)(i + 1) / count, 0);
            r.offsetMin = new Vector2(12, 12); r.offsetMax = new Vector2(-12, 72);
            var ch = n.choices[i];
            btns[i].GetComponentInChildren<Text>().text = ch.text;
            btns[i].onClick.RemoveAllListeners();
            btns[i].onClick.AddListener(() => Pick(ch));
        }
    }

    void Pick(Choice c)
    {
        if (c.onPick != null) c.onPick();
        Node nx = c.next != null ? c.next() : null;
        if (nx == null) { panel.gameObject.SetActive(false); player.frozen = false; }
        else Show(nx);
    }
}
