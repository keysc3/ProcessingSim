using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    private float speed = 3f;
    private CharacterController characterController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        DirectionalMovement();
    }

    private void DirectionalMovement()
    {
        float translation = Input.GetAxis("Vertical") * speed;
        //float rotation = Input.GetAxus("Horizontal") * rotationSpeed;
    }
}
