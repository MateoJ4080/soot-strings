using UnityEngine;
using System.Collections;

public class InteractablePills : Interactable
{
    [SerializeField] private CameraController _camController;
    [SerializeField] private AudioClip _sfx;

    public override void Interact()
    {
        AudioManager.Instance.PlaySFX(_sfx);
        UIManager.Instance.HideObjective();
        Destroy(this.gameObject);

        _camController.SetDizziness(false);
    }
}
