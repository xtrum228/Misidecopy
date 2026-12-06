using System.Collections.Generic;
using UnityEngine;

// Помощник: примитивы с кэшем материалов (мало материалов = мало draw calls)
public static class Gfx
{
    static readonly Dictionary<int, Material> cache = new Dictionary<int, Material>();
    static Material baseMat;

    public static Material Mat(Color c)
    {
        if (baseMat == null)
        {
            baseMat = Resources.Load<Material>("BaseMat");
            if (baseMat == null) baseMat = new Material(Shader.Find("Mobile/Diffuse"));
        }
        Color32 k32 = c;
        int k = (k32.r << 24) | (k32.g << 16) | (k32.b << 8) | k32.a;
        if (!cache.TryGetValue(k, out var m)) { m = new Material(baseMat) { color = c }; cache[k] = m; }
        return m;
    }

    public static GameObject Prim(PrimitiveType t, string name, Transform parent, Vector3 pos, Vector3 scale, Color c, bool collider = false)
    {
        var g = GameObject.CreatePrimitive(t);
        g.name = name;
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localScale = scale;
        g.GetComponent<Renderer>().sharedMaterial = Mat(c);
        if (!collider) Object.Destroy(g.GetComponent<Collider>());
        return g;
    }
}
