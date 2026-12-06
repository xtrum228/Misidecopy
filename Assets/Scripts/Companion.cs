using UnityEngine;

public class Companion : MonoBehaviour
{
    public Transform head, target;
    public Transform[] eyes;
    Vector3[] eyeScale;

    void Start()
    {
        eyeScale = new Vector3[eyes.Length];
        for (int i = 0; i < eyes.Length; i++) eyeScale[i] = eyes[i].localScale;
    }

    void Update()
    {
        Vector3 d = target.position - transform.position; d.y = 0;
        float dist = d.magnitude;
        if (dist < 5f && dist > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(d), 2.5f * Time.deltaTime);

        Vector3 toT = target.position - head.position;
        Quaternion want = Quaternion.LookRotation(toT);
        float ang = Vector3.Angle(transform.forward, new Vector3(toT.x, 0, toT.z));
        if (ang > 75f || dist > 6f) want = transform.rotation;
        head.rotation = Quaternion.RotateTowards(head.rotation, want, 200f * Time.deltaTime);

        bool blink = (Time.time % 4f) < 0.12f;
        for (int i = 0; i < eyes.Length; i++)
        {
            var s = eyeScale[i];
            eyes[i].localScale = blink ? new Vector3(s.x, s.y * 0.1f, s.z) : s;
        }
    }
}
