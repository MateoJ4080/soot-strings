using UnityEngine;
using System.Collections;

public class InteractablePills : Interactable
{
    [SerializeField] private CameraController _camController;
    [SerializeField] private AudioClip _sfx;
    [SerializeField] private InteractableWater _water;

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

        yield return StartCoroutine(UIManager.Instance.ShowDialogue("Fine... the water should be in the kitchen."));
        UIManager.Instance.ShowObjective("- Find water for the pills");

        _water.Activate();

        Destroy(gameObject);
    }
}
