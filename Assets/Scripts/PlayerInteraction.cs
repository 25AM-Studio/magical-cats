using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputActionReference interactAction;

    [Header("Interaction Settings")]
    [SerializeField] private Transform playerCamera;
    [SerializeField] private float interactionDistance = 3f;

    void OnEnable()
    {
        interactAction.action.Enable();
    }

    void OnDisable()
    {
        interactAction.action.Disable();
    }

    void Update()
    {
        if (interactAction.action.WasPressedThisFrame())
        {
            TryInteract();
        }
    }

    private void TryInteract()
    {
        Vector3 origin = playerCamera.position;
        Vector3 direction = playerCamera.forward;

        Debug.DrawRay(
            origin,
            direction * interactionDistance,
            Color.yellow,
            1f
        );

        bool hasHit = Physics.Raycast(
            origin,
            direction,
            out RaycastHit hit,
            interactionDistance,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore
        );

        if (!hasHit)
        {
            Debug.Log("상호작용 실패");
            return;
        }

        if (hit.collider.TryGetComponent<IInteractable>(out var interactable))
        {
            interactable.Interact();
        }
    }

}
