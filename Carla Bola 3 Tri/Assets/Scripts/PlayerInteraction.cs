using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    
    [SerializeField] private float rayDistance;

    [SerializeField] private InputActionReference leftClick;
    [SerializeField] private FlamesManager fireController;
    [SerializeField] private GameObject playerTorch;

    private Interactables currentInteract;
    private FlamesManager torchFlame;
    private bool torchCheck;

    private Camera cam;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
        playerTorch.SetActive(false);
        torchCheck = false;
    }

    // Update is called once per frame
    void Update()
    {
        CheckInteractables();
    }

    void CheckInteractables()
    {
        RaycastHit hit;
        Vector3 rayOrigin = cam.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, 0.5f));

        if (Physics.Raycast(rayOrigin, cam.transform.forward, out hit, rayDistance))
        {
            Interactables interactable = hit.collider.GetComponent<Interactables>();

            if (interactable != null && leftClick.action.WasPressedThisFrame())
            {
                //UIManager.instance.SetInteractionCursor(true);

                currentInteract = interactable;

                if (currentInteract.item.fogueira)
                {
                    playerTorch.SetActive(true);
                    torchCheck = true;
                }

                if (currentInteract.item.tocha && torchCheck)
                {
                    torchFlame = hit.collider.GetComponent<FlamesManager>();
                    torchFlame.LitTorch();
                }
            }
        }
    }
}
