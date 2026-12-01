using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
[RequireComponent(typeof(CharacterController))]

public class PlayerCharacterVR : MonoBehaviour
{
    private CharacterController characterController;

    [SerializeField] private float walkSpeed = 5.5f;
    [SerializeField] private float runningSpeed = 9.0f;
    [SerializeField] private float jumpForce = 8.0f;
    [SerializeField] private float gravity = 20.0f;
    [SerializeField] private float lookSensitivity = 0.2f;
    [SerializeField] private float lookAngleLimit = 90.0f;

    private float currentMoveSpeed = 0.0f;
    private float verticalVelocity = 0.0f;
    private float lookAngle = 0.0f;

    private InputAction moveInput;
    private InputAction runInput;
    private InputAction jumpInput;
    private InputAction lookInput;

    private Camera mainCamera;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        mainCamera = GetComponentInChildren<Camera>();

        moveInput = InputSystem.actions.FindAction("Move");
        runInput = InputSystem.actions.FindAction("Sprint");
        jumpInput = InputSystem.actions.FindAction("Jump");
        lookInput = InputSystem.actions.FindAction("Look");

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        currentMoveSpeed = walkSpeed;

    }

    void Update()
    {
        Vector2 moveVector = moveInput.ReadValue<Vector2>();

        currentMoveSpeed = runInput.IsPressed() ? runningSpeed : walkSpeed;
        HandleMovement(moveVector);

        Vector2 lookVector = lookInput.ReadValue<Vector2>();
        //HandleCamera(lookVector);
    }

    private void HandleMovement(Vector2 moveVector)
    {
        /*
        Vector3 moveDirection = (transform.forward * moveVector.y + transform.right * moveVector.x) * currentMoveSpeed;

        if (characterController.isGrounded)
        {
            if (jumpInput.WasPressedThisFrame())
            {
                verticalVelocity = jumpForce;
            }
            else
            {
                verticalVelocity = -2.0f;
            }
        }
        else
        {
            verticalVelocity -= gravity * Time.deltaTime;
        }

        moveDirection.y = verticalVelocity;

        characterController.Move(moveDirection * Time.deltaTime);
        */

        Vector3 right = Vector3.ProjectOnPlane(mainCamera.transform.right, Vector3.up).normalized;
        Vector3 forward = Vector3.Cross(right, Vector3.up);
        Vector3 moveDirection = (forward * moveVector.y + right * moveVector.x) * currentMoveSpeed;

        if (characterController.isGrounded)
        {
            if (jumpInput.WasPressedThisFrame())
            {
                verticalVelocity = jumpForce;
            }
            else
            {
                verticalVelocity = -2.0f;
            }
        }
        else
        {
            verticalVelocity -= gravity * Time.deltaTime;
        }

        moveDirection.y = verticalVelocity;
        characterController.Move(moveDirection * Time.deltaTime);
    }

    /*
    private void HandleCamera(Vector2 lookVector)
    {
        lookAngle += -lookVector.y *lookSensitivity;
        lookAngle = Mathf.Clamp(lookAngle , -lookAngleLimit , lookAngleLimit);
        mainCamera.transform.localRotation = Quaternion.Euler(lookAngle , 0 , 0);
        transform.rotation *= Quaternion.Euler(0 , lookVector.x * lookSensitivity , 0); 
    }
    */
}
