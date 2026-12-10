using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class InteractableNewspaper : Interactable
{
    [SerializeField] private GameObject _newspaperPanel;

    private bool _isOpen;

    public override void Interact()
    {
        _newspaperPanel.SetActive(true);

        _isOpen = true;
    }

    private void Update()
    {
        if (_isOpen && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            _newspaperPanel.SetActive(false);
            _isOpen = false;

            Destroy(gameObject);
        }
    }
}