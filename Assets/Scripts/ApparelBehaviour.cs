using UnityEngine;

public class ApparelBehaviour : GrabbableBehaviour, IInteractable
{
    public Apparel Apparel;
    public Material Material { get; set; }
    private Rigidbody _rb;
    private BoxCollider _boxCollider;
    
    new void Awake()
    {
        base.Awake();
        ValidPlacementTag = "ConveyorPlacement";
        MaxSnapRange = 5.0f;
        Material = GetComponent<Renderer>().material;
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public override void Dropped()
    {
        transform.parent = null;
        Collider.enabled = true;
        Rb.isKinematic = false;
        //GameObject beltPlacement = CheckForPlacement();
        /*if (beltPlacement != null)
        {
            int slot = beltPlacement.transform.GetSiblingIndex();
            Conveyor conveyor = beltPlacement.GetComponent<Conveyor>();
            if (!conveyor.IsOccupied(slot))
            {
                //conveyor.AddBox(slot, _boxInfo);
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
        }*/
    }
    
    public void Highlight()
    {
        Material.EnableKeyword("_EMISSION");
    }
    
    public void Unhighlight()
    {
        Material.DisableKeyword("_EMISSION");
    }
    
    public void Deselect()
    {
        
    }
    
    public void Interact(GameObject obj)
    {

    }
}
