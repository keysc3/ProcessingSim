using UnityEngine;

public class ApparelBox : MonoBehaviour, IInteractable
{
    public Material Material { get; set; }

    void Awake()
    {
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

    public void Interact()
    {
        
    }
}
