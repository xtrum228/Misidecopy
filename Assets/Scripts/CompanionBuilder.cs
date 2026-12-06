using UnityEngine;

// Оригинальный персонаж Люми: низкополигональная модель из примитивов (всё считается дёшево на Mali-G76)
public static class CompanionBuilder
{
    public static GameObject Build(Transform parent, Vector3 pos, Transform lookAt, System.Action onTalk)
    {
        Color skin = new Color(1f, .87f, .78f), hair = new Color(.25f, .45f, .85f), sweater = new Color(.95f, .8f, .85f);
        Color skirt = new Color(.3f, .3f, .45f), shoe = new Color(.15f, .12f, .18f), eye = new Color(.55f, .3f, .85f), rose = new Color(.9f, .3f, .5f);

        var root = new GameObject("Lumi");
        root.transform.SetParent(parent, false);
        root.transform.position = pos;
        var P = PrimitiveType.Sphere; var Cap = PrimitiveType.Capsule;

        foreach (float s in new[] { -1f, 1f })
        {
            Gfx.Prim(Cap, "Leg", root.transform, new Vector3(s * .09f, .38f, 0), new Vector3(.11f, .38f, .11f), skin);
            Gfx.Prim(P, "Shoe", root.transform, new Vector3(s * .09f, .05f, .04f), new Vector3(.13f, .09f, .2f), shoe);
            var arm = Gfx.Prim(Cap, "Arm", root.transform, new Vector3(s * .2f, 1.03f, 0), new Vector3(.08f, .22f, .08f), sweater);
            arm.transform.localRotation = Quaternion.Euler(0, 0, s * 8f);
            Gfx.Prim(P, "Hand", root.transform, new Vector3(s * .235f, .8f, 0), new Vector3(.07f, .07f, .07f), skin);
        }
        Gfx.Prim(PrimitiveType.Cylinder, "Skirt", root.transform, new Vector3(0, .78f, 0), new Vector3(.4f, .12f, .4f), skirt);
        Gfx.Prim(Cap, "Torso", root.transform, new Vector3(0, 1.05f, 0), new Vector3(.3f, .22f, .2f), sweater);

        var headT = new GameObject("Head").transform;
        headT.SetParent(root.transform, false);
        headT.localPosition = new Vector3(0, 1.35f, 0);

        Gfx.Prim(P, "Face", headT, new Vector3(0, .14f, 0), new Vector3(.26f, .28f, .26f), skin);
        Gfx.Prim(P, "HairBack", headT, new Vector3(0, .16f, -.03f), new Vector3(.30f, .32f, .29f), hair);
        Gfx.Prim(P, "Bangs", headT, new Vector3(0, .25f, .07f), new Vector3(.27f, .12f, .14f), hair);
        Gfx.Prim(P, "Mouth", headT, new Vector3(0, .07f, .125f), new Vector3(.04f, .015f, .02f), rose);

        var eyes = new Transform[2]; int i = 0;
        foreach (float s in new[] { -1f, 1f })
        {
            Gfx.Prim(P, "Tail", headT, new Vector3(s * .17f, .06f, -.02f), new Vector3(.1f, .22f, .1f), hair);
            Gfx.Prim(P, "Bow", headT, new Vector3(s * .06f, .31f, .05f), new Vector3(.07f, .045f, .03f), rose);
            eyes[i++] = Gfx.Prim(P, "Eye", headT, new Vector3(s * .055f, .14f, .12f), new Vector3(.05f, .07f, .03f), eye).transform;
        }
        Gfx.Prim(P, "BowCenter", headT, new Vector3(0, .31f, .05f), new Vector3(.03f, .03f, .03f), rose);

        var col = root.AddComponent<CapsuleCollider>();
        col.center = new Vector3(0, .8f, 0); col.radius = .3f; col.height = 1.6f;

        var it = root.AddComponent<Interactable>();
        it.prompt = "Поговорить с Люми";
        it.action = onTalk;

        var c = root.AddComponent<Companion>();
        c.head = headT; c.target = lookAt; c.eyes = eyes;
        return root;
    }
}
