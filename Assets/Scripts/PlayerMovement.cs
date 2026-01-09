using UnityEngine;
using UnityEngine.Serialization;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 6f;
    
    [Header("Rotation")]
    [SerializeField] private float mouseSensitivity = 4.0f;
    [SerializeField] private float lookRange = 80.0f;

    [Header("Jumping")]
    [SerializeField] private float jumpSpeed = 5f;
    [SerializeField] private float gravity = 10.0f;
    
    private KeyCode _jumpKey = KeyCode.Space;
    private float _yRot;
    private Vector3 _currentMovement = Vector3.zero;
    private Camera _mainCamera;
    private CharacterController _characterController;
    public bool canMove = true;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _mainCamera = Camera.main;
        _characterController = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        if(canMove){
            HandleMovement();
            HandleRotation();
        }
    }

    private void HandleMovement()
    {
        // Get input direction and apply speed.
        float vertical = Input.GetAxis("Vertical") * walkSpeed;
        float horizontal = Input.GetAxis("Horizontal") * walkSpeed;
        
        // Apply movement with reference to the direction the player is facing.
        Vector3 horizontalMovement = new Vector3(horizontal, 0.0f, vertical);
        horizontalMovement = transform.rotation * horizontalMovement;
        
        HandleJumpAndGravity();
        
        _currentMovement.x = horizontalMovement.x;
        _currentMovement.z = horizontalMovement.z;
        
        _characterController.Move(_currentMovement * Time.deltaTime);
    }

    private void HandleRotation()
    {
        // Left/Right
        float xRot = Input.GetAxis("Mouse X") * mouseSensitivity;
        transform.Rotate(0, xRot, 0);
        
        // Up/Down
        _yRot -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        _yRot = Mathf.Clamp(_yRot, -lookRange, lookRange);
        _mainCamera.transform.localRotation = Quaternion.Euler(_yRot, 0, 0);
    }

    private void HandleJumpAndGravity()
    {
        if (_characterController.isGrounded)
        {
            // Keep player grounded.
            _currentMovement.y = -0.5f;
            if (Input.GetKeyDown(_jumpKey))
            {
                _currentMovement.y = jumpSpeed;
            }
        }
        else
        {
            _currentMovement.y -= gravity * Time.deltaTime;
        }
    }
}
