using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{

    // speed 
    public float walkSpeed = 5f;
    public float runSpeed = 7f;
    // keyboard
    private CharacterController cc;
    // mouse
    public float mouseSensitivity =0.1f;
    private float pitch = 0f;
    public Transform cameraTransform;
    
    //energy
    public float maxEnergy = 100f;
    public float energy = 100f;
    public float everySecDrain = 10f;
    public float everySecRefil = 10f;
    private bool takeABreather = false;

    // Crouching
    public float crouchSpeed = 2f;
    private float standHigh = 1.7f;
    private float crouchHigh = 1f;
    private float standBodyHeight = 2f;
    private float crouchBodyHeight = 1.2f;

   
    void Start()
    {
       cc = GetComponent<CharacterController>(); // get the controller from player
       Cursor.lockState = CursorLockMode.Locked; // lock mouse screen 
    }

    void Update()
    {
        float Xdir = 0;
        float Zdir = 0;
        float currentSpeed = 0;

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

        // running
        // bool to check move is true or not 
        bool isMoving = (Xdir != 0) || (Zdir != 0); 

        // crouching
        bool isCrouching = (Keyboard.current.leftCtrlKey.isPressed);

        // if press left shift & move & got energy start running
        // else normal walk
        if (Keyboard.current.leftShiftKey.isPressed && isMoving && energy > 0 && takeABreather == false && isCrouching == false) {
            currentSpeed =  runSpeed;
            energy -= everySecDrain * Time.deltaTime;
        } else {
            currentSpeed = walkSpeed;
            energy += everySecRefil * Time.deltaTime;
        }

        // using clamp to set the limit of the energy
        energy = Mathf.Clamp(energy,0,maxEnergy);

        // if the energy down to 0 takeABreather will be true and start walking and if over 80 it will go back to false and can start running
        if (energy <=0 ) {
            takeABreather = true;
            currentSpeed = walkSpeed;
        } else if (energy > 80) {
            takeABreather = false;
        }


        // crouching
        if (isCrouching) {
            currentSpeed = crouchSpeed;
            cameraTransform.localPosition = new Vector3(0,crouchHigh,0);
            cc.height = crouchBodyHeight;
        } else if (!isCrouching) {
            cameraTransform.localPosition = new Vector3(0,standHigh,0);
            cc.height = standBodyHeight;
        }

        cc.center = new Vector3(0, cc.height/2, 0);

        


        Vector3 moveDir = transform.forward * Zdir + transform.right * Xdir;

        cc.Move(moveDir * currentSpeed * Time.deltaTime);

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
