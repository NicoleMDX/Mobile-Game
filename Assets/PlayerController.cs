using System;
using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float runningSpeed = 9f;

    [SerializeField] private float jumpforce = 5f;
    [SerializeField] private float gravity = -10f;

    [SerializeField] private float LookSensitivity = 0.2f;
    [SerializeField] private float LookAngleLimit = 90.0f;

    private Camera mainCamera;
    private CharacterController characterController;

    private InputAction moveInput;
    private InputAction runInput;
    private InputAction jumpInput;

    private float currentMoveSpeed = 5.0f;
    private Vector3 moveDirection = Vector3.zero;
    private float lookAngle = 0.0f;
    private bool jumped = false;

    //private float walkSpeed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        mainCamera = GetComponentInChildren<Camera>();
        characterController = GetComponent<CharacterController>();

        moveInput = InputSystem.actions.FindAction("Move");
        runInput = InputSystem.actions.FindAction("Run");
        jumpInput = InputSystem.actions.FindAction("Jump");
        
          Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        currentMoveSpeed = walkSpeed;

        jumpInput.started += Jumped;

    }

    // Update is called once per frame
    private void Update()
    {
        Vector2 moveVector2 = moveInput.ReadValue<Vector2>();
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        //Debug.Log("Input vector " + moveVector2);

        if (characterController.isGrounded)
            jumped = false;

        currentMoveSpeed = runInput.IsPressed() ? runningSpeed : walkSpeed;
       
        HandleMovement(moveVector2);
        HandleLooking(mouseDelta);

    }

    private void HandleMovement(Vector2 moveVector2)
    {
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);

        float oldY = moveDirection.y;
        //Debug.Log("inpu befoe y vector " + moveVector2 + "Current Speed " + currentMoveSpeed);

        Vector2 newSpeed = new Vector2(moveVector2.y * currentMoveSpeed, moveVector2.x * currentMoveSpeed);
        //Debug.Log("newspeed befoe y vector " + newSpeed);

        moveDirection = (forward * newSpeed.x) + (right * newSpeed.y);

        moveDirection.y = (jumped && characterController.isGrounded) ? jumpforce : oldY;

        if (!characterController.isGrounded)
            moveDirection.y += gravity * Time.deltaTime;

        //Debug.Log("Move vector " + moveDirection);
        characterController.Move(moveDirection * Time.deltaTime);

    }
    private void HandleLooking(Vector2 mouseDelta)
    
    {
      lookAngle += -mouseDelta.y * LookSensitivity;
        lookAngle = Mathf.Clamp(lookAngle, -LookAngleLimit, LookAngleLimit);

        mainCamera.transform.localRotation = Quaternion.Euler(lookAngle, 0, 0);
        transform.rotation *= Quaternion.Euler(0, mouseDelta.x * LookSensitivity, 0);
    }

    private void Jumped(InputAction.CallbackContext _)
    {
       jumped = true;
    }

}


