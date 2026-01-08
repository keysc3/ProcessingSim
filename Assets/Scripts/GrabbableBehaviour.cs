using UnityEngine;

public class GrabbableBehaviour : MonoBehaviour, IGrabbable
{
    protected Rigidbody Rb;
    protected Collider Collider;

    //private GameObject _placement = null;
    protected float MaxSnapRange = 0.0f;
    protected string ValidPlacementTag = "";
    
    protected void Awake()
    {
        Rb = GetComponent<Rigidbody>();
        Collider = GetComponent<Collider>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public virtual void Grabbed(GameObject player)
    {
        Rb.isKinematic = true;
        transform.SetParent(player.transform);
        transform.localRotation = Quaternion.Euler(Vector3.zero);
        transform.localPosition = new Vector3(0.0f, -0.1f, 0.9f);
        Collider.enabled = false;
    }

    public virtual void Dropped()
    {
        throw new System.NotImplementedException();
    }
    
    protected GameObject CheckForPlacement()
    {
        GameObject placement = null;
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, MaxSnapRange))
        {
            GameObject hitObj =  hit.collider.gameObject;
            if (hitObj != null && hitObj.CompareTag((ValidPlacementTag)))
            { 
                placement = hitObj;
            }
        }
        return placement;
    }
}
