using System.Collections;
using UnityEngine;

public class InteractableCellphone : Interactable
{
    public override void Interact()
    {
        GameEvents.RaiseOnBrokenCellphoneTaken();
    }
}
