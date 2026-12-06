using UnityEngine;

// Уютная комната, собранная из кубов. Один материал-шейдер Mobile/Diffuse, без теней и постэффектов.
public static class HouseBuilder
{
    static Transform R;
    static GameObject Box(string n, Vector3 pos, Vector3 sc, Color c, bool col = true) { return Gfx.Prim(PrimitiveType.Cube, n, R, pos, sc, c, col); }

    public static void Build(Transform root)
    {
        R = root;
        Color wall = new Color(.96f, .88f, .84f), wood = new Color(.62f, .45f, .34f);

        Box("Floor", new Vector3(0, -.05f, 0), new Vector3(8, .1f, 6), wood);
        Box("Ceiling", new Vector3(0, 3.05f, 0), new Vector3(8, .1f, 6), new Color(.98f, .95f, .93f));
        Box("WallN", new Vector3(0, 1.5f, 3.05f), new Vector3(8.2f, 3, .1f), wall);
        Box("WallS", new Vector3(0, 1.5f, -3.05f), new Vector3(8.2f, 3, .1f), wall);
        Box("WallW", new Vector3(-4.05f, 1.5f, 0), new Vector3(.1f, 3, 6), wall);
        Box("WallE", new Vector3(4.05f, 1.5f, 0), new Vector3(.1f, 3, 6), wall);
        Box("Window", new Vector3(-1.5f, 1.7f, 2.98f), new Vector3(2, 1.2f, .05f), new Color(.75f, .9f, 1f), false);
        Gfx.Prim(PrimitiveType.Cylinder, "Rug", R, new Vector3(0, .01f, -.5f), new Vector3(3, .005f, 3), new Color(.75f, .45f, .55f));

        // кровать
        Box("Bed", new Vector3(3, .3f, 1.8f), new Vector3(1.6f, .6f, 2.2f), new Color(.5f, .35f, .3f));
        Box("Mattress", new Vector3(3, .68f, 1.8f), new Vector3(1.5f, .2f, 2.1f), new Color(.95f, .75f, .85f), false);
        Box("Pillow", new Vector3(3, .85f, 2.55f), new Vector3(.9f, .15f, .4f), Color.white, false);

        // стол
        Box("TableTop", new Vector3(0, .75f, .6f), new Vector3(1.4f, .08f, .9f), wood);
        foreach (float sx in new[] { -.6f, .6f }) foreach (float sz in new[] { -.35f, .35f })
            Box("Leg", new Vector3(sx, .36f, .6f + sz), new Vector3(.08f, .72f, .08f), wood);
        var note = Box("Note", new Vector3(.3f, .81f, .6f), new Vector3(.3f, .02f, .2f), Color.white);
        var ni = note.AddComponent<Interactable>();
        ni.prompt = "Прочитать записку";
        ni.action = () => Game.Dialogue.Show(new Node {
            speaker = "Записка", text = "«Не открывай шкаф.»\n...Какой шкаф?",
            choices = new[] { new Choice { text = "Закрыть" } } });

        // диван
        Box("CouchSeat", new Vector3(-2.8f, .25f, -2.2f), new Vector3(2.2f, .5f, .9f), new Color(.45f, .55f, .75f));
        Box("CouchBack", new Vector3(-2.8f, .7f, -2.6f), new Vector3(2.2f, .6f, .2f), new Color(.4f, .5f, .7f));

        // полка
        Box("Shelf", new Vector3(-3.2f, 1f, 2.8f), new Vector3(1.4f, 2f, .4f), wood);

        // телевизор (вкл/выкл)
        Box("TVStand", new Vector3(3.7f, .3f, -1f), new Vector3(.5f, .6f, 1.6f), wood);
        var tv = Box("TV", new Vector3(3.9f, 1.3f, -1f), new Vector3(.08f, .8f, 1.4f), new Color(.05f, .05f, .08f));
        var tvr = tv.GetComponent<Renderer>(); bool tvOn = false;
        var ti = tv.AddComponent<Interactable>();
        ti.prompt = "Телевизор";
        ti.action = () => { tvOn = !tvOn; tvr.sharedMaterial = Gfx.Mat(tvOn ? new Color(.5f, .75f, 1f) : new Color(.05f, .05f, .08f)); };

        // торшер (вкл/выкл), единственный точечный свет в сцене
        Gfx.Prim(PrimitiveType.Cylinder, "LampPole", R, new Vector3(-3.5f, .75f, 2.2f), new Vector3(.06f, .75f, .06f), new Color(.3f, .3f, .3f));
        var shade = Gfx.Prim(PrimitiveType.Cylinder, "LampShade", R, new Vector3(-3.5f, 1.6f, 2.2f), new Vector3(.35f, .15f, .35f), new Color(1f, .9f, .7f), true);
        var lg = new GameObject("LampLight"); lg.transform.SetParent(R, false); lg.transform.position = new Vector3(-3.5f, 1.5f, 2.2f);
        var light = lg.AddComponent<Light>();
        light.type = LightType.Point; light.range = 7; light.intensity = 1.1f; light.color = new Color(1f, .85f, .65f); light.shadows = LightShadows.None;
        var li = shade.AddComponent<Interactable>();
        li.prompt = "Торшер";
        li.action = () => light.enabled = !light.enabled;

        // свет из окна
        var sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional; sun.intensity = .7f; sun.shadows = LightShadows.None;
        sun.transform.rotation = Quaternion.Euler(50, -30, 0);
    }
}
