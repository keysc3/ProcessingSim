using UnityEngine;
using UnityEngine.Rendering;

public class ApparelBox : MonoBehaviour, IInteractable, IGrabbable
{
    public Material Material { get; set; }
    public int boxSize;
    public GameObject apparelPrefab;
    
    private Rigidbody _rb;
    private BoxCollider _boxCollider;
    private float _maxSnapRange = 5.0f;
    private Transform _beltPlacement = null;
    private ApparelBoxInfo _boxInfo;
    
    void Awake()
    {
        _boxInfo = new ApparelBoxInfo(boxSize);
        Material = GetComponent<Renderer>().material;
        _rb = GetComponent<Rigidbody>();
        _boxCollider = GetComponent<BoxCollider>();
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Interact(GameObject obj)
    {
        if (_boxInfo.IsOpen)
        {
            if (_boxInfo.ApparelItems.Count > 0)
            {
                // Take out an item.
                //Apparel apparel = _boxInfo.ApparelItems.Pop();
                GameObject apparelObject = Instantiate(apparelPrefab, transform.position, transform.rotation);
                apparelObject.GetComponent<ApparelBehaviour>().Apparel = _boxInfo.ApparelItems.Pop();
                obj.GetComponent<Grab>().SetGrabbed(apparelObject.transform);
                //GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                //cube.transform.SetParent(obj.transform);
                //cube.transform.localRotation = Quaternion.Euler(Vector3.zero);
                //cube.transform.localPosition = new Vector3(0.0f, -0.1f, 0.9f);
            }
        }
        else
        {
            // WHATS IN THE BOX?!
            // TODO: OPEN BOX
            _boxInfo.IsOpen = true;
        }
    }

    public void Deselect()
    {
        
    }
    
    public void Grabbed(GameObject player)
    {
        _rb.isKinematic = true;
        /*transform.SetParent(player.transform);
        transform.localRotation = Quaternion.Euler(Vector3.zero);
        transform.localPosition = new Vector3(0.0f, -0.1f, 0.9f);*/
        _boxCollider.enabled = false;
    }

    public void Dropped()
    {
        CheckForPlacement();
        transform.parent = null;
        _boxCollider.enabled = true;
        
        if (_beltPlacement != null)
        {
            transform.position = new Vector3(_beltPlacement.position.x, _beltPlacement.position.y + transform.localScale.y/2f, _beltPlacement.position.z);
            transform.rotation = Quaternion.Euler(Vector3.zero);
        }
        else
        {
            _rb.isKinematic = false;  
        }
    }

    public void Highlight()
    {
        Material.EnableKeyword("_EMISSION");
    }
    
    public void Unhighlight()
    {
        Material.DisableKeyword("_EMISSION");
    }

    private void CheckForPlacement()
    {
        _beltPlacement = null;
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, _maxSnapRange))
        {
            GameObject hitObj = hit.collider.gameObject;
            if (hitObj != null && hitObj.CompareTag("ConveyorPlacement"))
            { 
                int slot = hitObj.transform.GetSiblingIndex();
                Conveyor conveyor = hitObj.GetComponent<Conveyor>();
                if (!conveyor.IsOccupied(slot))
                {
                    _beltPlacement = hitObj.transform;
                    conveyor.AddBox(slot, _boxInfo);
                }
                else
                {
                    Debug.Log("OCCUPIED");
                }
            }
        }
    }
}
