using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{

    public float speed =5f;
    private CharacterController cc;
   
    void Start()
    {
       cc = GetComponent<CharacterController>();
    }

    void Update()
    {
        float Xdir = 0;
        float Zdir = 0;

        if (Keyboard.current.wKey.isPressed) {
            Zdir += 1;
        }
        if (Keyboard.current.sKey.isPressed) {
            Zdir -= 1;
        }
        if (Keyboard.current.aKey.isPressed) {
            Xdir -= 1;
        }
        if (Keyboard.current.dKey.isPressed) {
            Xdir += 1;
        }

        Vector3 moveDir = transform.forward * Zdir + transform.right * Xdir;

        cc.Move(moveDir * speed * Time.deltaTime);
    }
}
