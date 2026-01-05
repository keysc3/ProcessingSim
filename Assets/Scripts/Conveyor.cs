using UnityEngine;

public class Conveyor : MonoBehaviour, IInteractable
{
    public Material Material { get; set; }

    private Transform _indicator;

    void Awake()
    {
        _indicator = transform.GetChild(0);
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Selected(GameObject box)
    {
        
    }

    public void Deselect()
    {
        
    }

    public void Highlight()
    {
        _indicator.gameObject.SetActive(true);
    }

    public void Unhighlight()
    {
        _indicator.gameObject.SetActive(false);
    }
    
}
