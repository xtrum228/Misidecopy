using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float speed = 2.6f, lookSens = 0.15f;
    public bool frozen;
    public Hud hud;
    Transform cam; float pitch, vy;
    CharacterController cc;
    int moveId = -1, lookId = -1; Vector2 moveStart;
    Interactable target;

    public void Init(Transform camera) { cam = camera; cc = GetComponent<CharacterController>(); }

    void Update()
    {
        if (frozen) { moveId = lookId = -1; if (hud != null) hud.SetTarget(null); return; }

        Vector2 move = Vector2.zero, look = Vector2.zero;

#if UNITY_EDITOR || UNITY_STANDALONE
        move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (Input.GetMouseButton(1)) look = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * 3f;
        if (Input.GetKeyDown(KeyCode.E)) Interact();
#endif
        // Тач: левая половина экрана = ходьба (стик), правая = камера
        float radius = Screen.height * 0.12f;
        foreach (var t in Input.touches)
        {
            bool ended = t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled;
            if (t.phase == TouchPhase.Began)
            {
                bool overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(t.fingerId);
                if (!overUI)
                {
                    if (t.position.x < Screen.width * 0.5f && moveId < 0) { moveId = t.fingerId; moveStart = t.position; }
                    else if (t.position.x >= Screen.width * 0.5f && lookId < 0) lookId = t.fingerId;
                }
            }
            if (t.fingerId == moveId)
            {
                if (ended) moveId = -1;
                else move = Vector2.ClampMagnitude((t.position - moveStart) / radius, 1f);
            }
            if (t.fingerId == lookId)
            {
                if (ended) lookId = -1;
                else look += t.deltaPosition * lookSens;
            }
        }

        transform.Rotate(0, look.x, 0);
        pitch = Mathf.Clamp(pitch - look.y, -80f, 80f);
        cam.localEulerAngles = new Vector3(pitch, 0, 0);

        vy = cc.isGrounded ? -1f : vy - 9.8f * Time.deltaTime;
        Vector3 dir = transform.right * move.x + transform.forward * move.y;
        cc.Move((dir * speed + Vector3.up * vy) * Time.deltaTime);

        target = null;
        RaycastHit hit;
        if (Physics.Raycast(cam.position, cam.forward, out hit, 2.8f))
            target = hit.collider.GetComponentInParent<Interactable>();
        if (hud != null) hud.SetTarget(target != null ? target.prompt : null);
    }

    public void Interact() { if (!frozen && target != null) target.Use(); }
}
