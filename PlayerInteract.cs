using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    //For More https://github.com/Shirazakbar

    [Header("Interaction Settings")]
    public float interactionDistance = 3f;      // Interaction Distance
    public Camera playerCamera;                 
    public KeyCode interactKey = KeyCode.E;     // Interaction key

    [Header("UI (Optional)")]
    public GameObject interactPrompt;           // Optional UI prompt

    private void Update()
    {
        CheckForInteractable();
    }

    void CheckForInteractable()
    {
        
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit hit;


        if (Physics.Raycast(ray, out hit, interactionDistance))
        {
            Interactable interactable = hit.collider.GetComponent<Interactable>();

            if (interactable != null)
            {
                if (interactPrompt != null)
                    interactPrompt.SetActive(true);         
                if (Input.GetKeyDown(interactKey))
                {
                    interactable.Interact();
                }
            }
            else
            {
                if (interactPrompt != null)
                    interactPrompt.SetActive(false);
            }
        }
        else
        {
            if (interactPrompt != null)
                interactPrompt.SetActive(false);
        }
    }
}
