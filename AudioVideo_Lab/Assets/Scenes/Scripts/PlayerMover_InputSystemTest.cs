using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMover_InputSystemTest : MonoBehaviour
{
    public float speed = 5f;

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        // TEST: bấm phím có hiện log không?
        if (kb.wKey.wasPressedThisFrame) Debug.Log("W pressed");
        if (kb.aKey.wasPressedThisFrame) Debug.Log("A pressed");
        if (kb.sKey.wasPressedThisFrame) Debug.Log("S pressed");
        if (kb.dKey.wasPressedThisFrame) Debug.Log("D pressed");

        float x = 0, z = 0;
        if (kb.aKey.isPressed) x -= 1;
        if (kb.dKey.isPressed) x += 1;
        if (kb.wKey.isPressed) z += 1;
        if (kb.sKey.isPressed) z -= 1;

        Vector3 dir = new Vector3(x, 0, z).normalized;
        transform.position += dir * speed * Time.deltaTime;
    }
}
