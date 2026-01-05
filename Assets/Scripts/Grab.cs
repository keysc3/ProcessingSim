using UnityEngine;

public class Grab : MonoBehaviour
{
    private float _maxGrabDistance = 5f;
    private IGrabbable _grabbedObject;
    private bool _holdingObject = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        GrabObject();
        PlaceObject();
    }

    private void GrabObject()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if(!_holdingObject)
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;

                if (Physics.Raycast(ray, out hit, _maxGrabDistance))
                {
                    _grabbedObject = hit.collider.GetComponent<IGrabbable>();
                    if (_grabbedObject != null)
                    {
                        _grabbedObject.Grabbed(gameObject);
                        _holdingObject = true;
                    }
                }  
            }
            else
            {
                _grabbedObject.Dropped();
                _grabbedObject = null;
                _holdingObject = false;
            }

        }
    }

    private void PlaceObject()
    {
        if (Input.GetMouseButtonDown(0))
        {
            
        }
    }
}
