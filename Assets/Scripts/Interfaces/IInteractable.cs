using UnityEngine;

public interface IInteractable
{
    void Interact();
    Material Material { get; set; }
}
