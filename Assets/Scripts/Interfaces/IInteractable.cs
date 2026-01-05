using UnityEngine;

public interface IInteractable
{
    void Interact();
    void Deselect();
    Material Material { get; set; }
}
