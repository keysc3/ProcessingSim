using UnityEngine;
using UnityEngine.Rendering;

public class ApparelBox : MonoBehaviour, IInteractable
{
    public Material Material { get; set; }
    public GameObject player;
    private Rigidbody _rb;
    
    void Awake()
    {
        Material = GetComponent<Renderer>().material;
        _rb = GetComponent<Rigidbody>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Interact()
    {
        _rb.isKinematic = true;
        transform.SetParent(player.transform);
        transform.localRotation = Quaternion.Euler(Vector3.zero);
        transform.localPosition = new Vector3(0.0f, -0.1f, 0.9f);
    }

    public void Deselect()
    {
        transform.parent = null;
        _rb.isKinematic = false;
    }
}
