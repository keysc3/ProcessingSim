using UnityEngine;

public class Grab : MonoBehaviour
{
    private float _maxGrabDistance = 5f;
    private IGrabbable _grabbedObject;
    [SerializeField] private bool _holdingObject = false;
    public bool canGrab = true;
    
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
        if (Input.GetKeyDown(KeyCode.E) && canGrab)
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
                        SetGrabbed(hit.collider.transform);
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

    public void SetGrabbed(Transform grabbed)
    {
        _grabbedObject = grabbed.GetComponent<IGrabbable>();
        _grabbedObject.Grabbed(gameObject);
        _holdingObject = true;
        grabbed.SetParent(transform);
        grabbed.localRotation = Quaternion.Euler(Vector3.zero);
        grabbed.localPosition = new Vector3(0.0f, -0.1f, 0.9f);
    }
    
    public bool IsHoldingObject()
    {
        return _holdingObject;
    }
}
