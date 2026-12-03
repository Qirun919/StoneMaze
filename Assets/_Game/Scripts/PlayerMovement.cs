using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{

    public float speed =5f;
    private CharacterController cc;
    public float mouseSensitivity =0.1f;
    private float pitch = 0f;
    public Transform cameraTransform;

   
    void Start()
    {
       cc = GetComponent<CharacterController>();
       Cursor.lockState = CursorLockMode.Locked; // lock mouse screen 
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

        // Mouse (x,y,z)
        // extra inside this got Yaw / Pitch / Roll 
        // Roll is for screen Effect like FPS game E/Q peak or racing car when u go right the scrren also follow
        Vector2 mouse = Mouse.current.delta.ReadValue();
        
        transform.Rotate(0,mouse.x * mouseSensitivity, 0); // Yaw = right and left

        pitch -= mouse.y * mouseSensitivity; // pitch = up and down
        pitch = Mathf.Clamp(pitch,-80,80);
        cameraTransform.localRotation = Quaternion.Euler(pitch,0,0);
    }
}
