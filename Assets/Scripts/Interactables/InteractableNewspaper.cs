using UnityEngine;
using UnityEngine.InputSystem;

public class InteractableNewspaper : Interactable
{
    [SerializeField] private GameObject _newspaperPanel;
    [SerializeField] private AudioClip _sfx;
    [SerializeField] private GameObject _hallwayFire;
    [SerializeField] private GameObject _doorsParent;
    private ParticleSystem[] _particleSystems;

    private bool _isOpen;

    public override void Interact()
    {
        AudioManager.Instance.PlaySFX(_sfx);

        _newspaperPanel.SetActive(true);
        _isOpen = true;

        _particleSystems = _hallwayFire.GetComponentsInChildren<ParticleSystem>();
        foreach (var ps in _particleSystems)
        {
            // EmissionModule is a struct wrapper that internally references the original ParticleSystem, so modifying its properties still affects the original system. (CS1612)
            var emission = ps.emission;
            emission.enabled = false;
        }

        var _hallwaySource = _hallwayFire.GetComponentInChildren<AudioSource>();
        StartCoroutine(AudioManager.Instance.FadeOut(_hallwaySource, _particleSystems[0].main.startLifetime.constant));
    }

    private void Update()
    {
        if (_isOpen && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            _newspaperPanel.SetActive(false);
            _isOpen = false;

            foreach (var door in _doorsParent.GetComponentsInChildren<InteractableDoor>()) door.Activate();

            Destroy(gameObject);
        }
    }
}