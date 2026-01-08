using UnityEngine;

public class ApparelBehaviour : MonoBehaviour, IGrabbable
{
    public Apparel Apparel;
    
    private Rigidbody _rb;
    private BoxCollider _boxCollider;
    
    void Awake()
    {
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

    public void Grabbed(GameObject obj)
    {
        _rb.isKinematic = true;
        _boxCollider.enabled = false;
    }
    
    public void Dropped()
    {
        throw new System.NotImplementedException();
    }
}
