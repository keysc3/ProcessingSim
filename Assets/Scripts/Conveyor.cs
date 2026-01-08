using System.Collections.Generic;
using UnityEngine;

public class Conveyor : MonoBehaviour, IInteractable
{
    public Material Material { get; set; }

    private Dictionary<int, ApparelBoxInfo>  _boxes = new Dictionary<int, ApparelBoxInfo>();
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

    public void Interact(GameObject box)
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

    public bool IsOccupied(int slot)
    {
        return _boxes.ContainsKey(slot);
    }

    public void AddBox(int slot, ApparelBoxInfo info)
    {
        _boxes[slot] = info;
    }
    
    public void RemoveBox(int slot)
    {
        _boxes.Remove(slot);
    }
}
