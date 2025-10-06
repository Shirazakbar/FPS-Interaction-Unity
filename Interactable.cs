using UnityEngine;

public class Interactable : MonoBehaviour
{
    [TextArea] public string description = "An interactable object.";

    public virtual void Interact()
    {
        Debug.Log("Interacted with " + gameObject.name);
        // Override this in child classes for custom behavior
    }
}
