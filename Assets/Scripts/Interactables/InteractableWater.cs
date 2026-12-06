using UnityEngine;
using System.Collections;

public class InteractableWater : Interactable
{
    [SerializeField] private CameraController _camController;
    [SerializeField] private CameraDizziness _camDizziness;
    [SerializeField] private AudioClip _sfx;

    public override void Interact()
    {
        StartCoroutine(Execute());
    }

    private IEnumerator Execute()
    {
        GetComponent<Renderer>().enabled = false;
        GetComponent<Collider>().enabled = false;

        AudioManager.Instance.PlaySFX(_sfx);

        UIManager.Instance.HideObjective();
        _camDizziness.SetDizziness(false);

        yield return StartCoroutine(UIManager.Instance.ShowDialogue("Ughhh... that's much better. Thank god."));

        Destroy(gameObject);
    }
}
