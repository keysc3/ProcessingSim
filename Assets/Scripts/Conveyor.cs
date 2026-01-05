using UnityEngine;

public class Conveyor : MonoBehaviour, IInteractable
{
    public Material Material { get; set; }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Selected(GameObject player)
    {

    }

    public void Deselect()
    {
        
    }

    public void Highlight()
    {
        transform.GetChild(0).gameObject.SetActive(true);
    }

    public void Unhighlight()
    {
        transform.GetChild(0).gameObject.SetActive(false);
    }
    
}
