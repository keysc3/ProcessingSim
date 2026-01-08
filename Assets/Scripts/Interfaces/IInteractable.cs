using UnityEngine;

public interface IInteractable
{
    void Interact(GameObject player);
    void Deselect();
    Material Material { get; set; }
    void Highlight();
    void Unhighlight();
}
