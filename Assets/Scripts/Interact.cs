using UnityEngine;

public class Interact : MonoBehaviour
{
    private float _maxInteractDistance = 5.0f;
    private IInteractable _interactObject;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        InteractObject();
    }
    
    private void InteractObject()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, _maxInteractDistance))
            {
                _interactObject = hit.collider.GetComponent<IInteractable>();
                if (_interactObject != null)
                {
                    _interactObject.Interact(gameObject);
                    //_holdingObject = true;
                }
            }

        }
    }
}
