using UnityEngine;

public interface IInteractable
{
    float InteractionRange { get; }
    bool IsActive { get; }
    void Interact();
    void Activate();
    void Deactivate();
}
