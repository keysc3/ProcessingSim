using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class ApparelBox : GrabbableBehaviour, IInteractable
{
    public Material Material { get; set; }
    public int boxSize;
    public GameObject apparelPrefab;
    
    private ApparelBoxInfo _boxInfo;
    private Conveyor _conveyor = null;
    private int _slot = -1;


    public float decayRate = 2.5f;
    public float maxValue = 10f;
    public float openValue = 8f;
    public float currentValue = 0f;
    public bool isOpening = false;
    
    new void Awake()
    {
        base.Awake();
        ValidPlacementTag = "ConveyorPlacement";
        MaxSnapRange = 5.0f;
        _boxInfo = new ApparelBoxInfo(boxSize);
        Material = GetComponent<Renderer>().material;
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //OpenBox();
    }

    public void Interact(GameObject obj)
    {
        
        Grab grabScript = obj.GetComponent<Grab>();
        if (!grabScript.IsHoldingObject())
        {
            if (_boxInfo.IsOpen && !isOpening)
            {
                if (_boxInfo.ApparelItems.Count > 0)
                {
                    // Take out an item.
                    GameObject apparelObject = Instantiate(apparelPrefab, transform.position, transform.rotation);
                    apparelObject.GetComponent<ApparelBehaviour>().Apparel = _boxInfo.ApparelItems.Pop();
                    grabScript.SetGrabbed(apparelObject.transform);
                }
            }
            else
            {
                // WHATS IN THE BOX?!
                if (!isOpening)
                {
                    StartCoroutine(OpenBox(obj.GetComponent<PlayerMovement>(), obj.GetComponent<Grab>()));
                    currentValue = 0;
                    isOpening = true;
                }
            }
        }
    }

    IEnumerator OpenBox(PlayerMovement playerMovementScript, Grab grabScript)
    {
        playerMovementScript.canMove = false;
        grabScript.canGrab = false;
        while (!Input.GetKeyDown(KeyCode.K))
        {
            currentValue -= decayRate * Time.deltaTime;
            currentValue = Mathf.Clamp(currentValue, 0, maxValue);

            if (Input.GetKeyDown(KeyCode.Space))
            {
                currentValue += 1f;
                currentValue = Mathf.Clamp(currentValue, 0, maxValue);
            }
            
            if (currentValue >= openValue){
                _boxInfo.IsOpen = true;
                break;
            }
            
            //TODO: UPDATE VISUALS
            yield return null;
        }
        Debug.Log(("box opened"));
        isOpening = false;
        playerMovementScript.canMove = true;
        grabScript.canGrab = true;
    }

    public void Deselect()
    {
        
    }
    
    public override void Grabbed(GameObject player)
    {
        base.Grabbed(player);
        if (_conveyor != null)
        { 
            _conveyor.RemoveBox(_slot);
            _slot = -1;
            _conveyor = null;
        }
    }

    public override void Dropped()
    {
        GameObject beltPlacement = CheckForPlacement();
        transform.parent = null;
        Collider.enabled = true;
        
        if (beltPlacement != null)
        {
            int slot = beltPlacement.transform.GetSiblingIndex();
            _conveyor = beltPlacement.GetComponent<Conveyor>();
            if (!_conveyor.IsOccupied(slot))
            {
                _conveyor.AddBox(slot, _boxInfo);
                _slot = slot;
                Transform beltPlacementTransform = beltPlacement.transform;
                transform.position = new Vector3(beltPlacementTransform.position.x, beltPlacementTransform.position.y + transform.localScale.y/2f, beltPlacementTransform.position.z);
                transform.rotation = Quaternion.Euler(Vector3.zero);
            }
            else
            {
                Debug.Log("OCCUPIED");
                Rb.isKinematic = false;  
            }
        }
        else
        {
            Rb.isKinematic = false;  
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

    /*private void CheckForPlacement()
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
    }*/
}
