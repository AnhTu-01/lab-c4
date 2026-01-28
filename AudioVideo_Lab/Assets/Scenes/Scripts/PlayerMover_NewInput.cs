using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMover_NewInput : MonoBehaviour
{
    public float speed = 5f;

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        float h = 0f;
        float v = 0f;

        if (kb.aKey.isPressed) h -= 1f;
        if (kb.dKey.isPressed) h += 1f;
        if (kb.wKey.isPressed) v += 1f;
        if (kb.sKey.isPressed) v -= 1f;

        Vector3 dir = new Vector3(h, 0, v).normalized;
        transform.Translate(dir * speed * Time.deltaTime, Space.World);
    }
}
