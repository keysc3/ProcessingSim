using UnityEngine;

public interface IInteractable
{
    void Selected(GameObject player);
    void Deselect();
    Material Material { get; set; }
    void Highlight();
    void Unhighlight();
}
