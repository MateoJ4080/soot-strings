using UnityEngine;
using System.Collections;

public class InteractableWater : Interactable
{
    [SerializeField] private CameraController _camController;
    [SerializeField] private CameraDizziness _camDizziness;
    [SerializeField] private AudioClip _sfx;
    [SerializeField] private GameObject _hallwayFire;
    [SerializeField] private GameObject _doorsParent;

    public override void Interact()
    {
        StartCoroutine(Execute());
    }

    private IEnumerator Execute()
    {
        GetComponent<Renderer>().enabled = false;
        GetComponent<Collider>().enabled = false;

        yield return AudioManager.Instance.PlaySFXCoroutine(_sfx);

        UIManager.Instance.HideObjective();
        _camDizziness.SetDizziness(false);

        yield return StartCoroutine(UIManager.Instance.ShowDialogue("Ughhh... that's much better. Thank god."));

        yield return new WaitForSeconds(2);

        _hallwayFire.SetActive(true);
        var _hallwaySource = _hallwayFire.GetComponentInChildren<AudioSource>();
        yield return StartCoroutine(AudioManager.Instance.FadeIn(_hallwaySource, 3f));
        foreach (var door in _doorsParent.GetComponentsInChildren<InteractableDoor>()) door.Deactivate();

        Destroy(gameObject);
    }
}
