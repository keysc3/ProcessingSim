using UnityEngine;
using UnityEngine.Serialization;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 3f;
    
    [Header("Rotation")]
    [SerializeField] private float mouseSensitivity = 4.0f;
    [SerializeField] private float lookRange = 80.0f;

    private float _yRot;
    private Camera _mainCamera;
    private CharacterController _characterController;
    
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
        HandleMovement();
        HandleRotation();
    }

    private void HandleMovement()
    {
        float vertical = Input.GetAxis("Vertical") * walkSpeed;
        float horizontal = Input.GetAxis("Horizontal") * walkSpeed;
        
        Vector3 speed = new Vector3(horizontal, 0.0f, vertical);
        speed = transform.rotation * speed;
        
        _characterController.SimpleMove(speed);
    }

    private void HandleRotation()
    {
        float xRot = Input.GetAxis("Mouse X") * mouseSensitivity;
        transform.Rotate(0, xRot, 0);
        
        _yRot -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        _yRot = Mathf.Clamp(_yRot, -lookRange, lookRange);
        _mainCamera.transform.localRotation = Quaternion.Euler(_yRot, 0, 0);
    }
}
