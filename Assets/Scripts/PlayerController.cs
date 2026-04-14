using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;

    [Header("Held Ingredient")]
    public Transform holdPoint;  // Assign a child transform above player head

    private CharacterController cc;
    private Ingredient heldIngredient;
    private IInteractable nearbyInteractable;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (GameManager.Instance.State != GameState.Playing) return;

        HandleMovement();
        HandleInput();

        if (Input.GetKeyDown(KeyCode.Escape))
            GameManager.Instance.TogglePause();
    }

    void HandleMovement()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 dir = new Vector3(h, 0, v).normalized;

        if (dir.magnitude > 0.1f)
        {
            transform.rotation = Quaternion.LookRotation(dir);
            cc.Move(dir * moveSpeed * Time.deltaTime);
        }

        // Apply gravity
        cc.Move(Vector3.down * 9.8f * Time.deltaTime);
    }

    void HandleInput()
    {
        // E or Space to interact
        if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space))
        {
            if (nearbyInteractable != null)
                nearbyInteractable.Interact(this);
        }
    }

    // ── Ingredient holding ──────────────────────────────────────

    public bool IsHolding => heldIngredient != null;
    public Ingredient HeldIngredient => heldIngredient;

    public bool TryPickup(Ingredient ingredient)
    {
        if (IsHolding) return false;
        heldIngredient = ingredient;
        ingredient.transform.SetParent(holdPoint);
        ingredient.transform.localPosition = Vector3.zero;
        ingredient.transform.localRotation = Quaternion.identity;
        ingredient.SetHeld(true);
        return true;
    }

    public Ingredient TakeIngredient()
    {
        if (!IsHolding) return null;
        var ing = heldIngredient;
        heldIngredient = null;
        ing.transform.SetParent(null);
        ing.SetHeld(false);
        return ing;
    }

    public void DropIngredient()
    {
        if (!IsHolding) return;
        Destroy(heldIngredient.gameObject);
        heldIngredient = null;
    }

    // ── Proximity detection ─────────────────────────────────────

    void OnTriggerEnter(Collider other)
    {
        var interactable = other.GetComponent<IInteractable>();
        if (interactable != null)
            nearbyInteractable = interactable;
    }

    void OnTriggerExit(Collider other)
    {
        var interactable = other.GetComponent<IInteractable>();
        if (interactable != null && nearbyInteractable == interactable)
            nearbyInteractable = null;
    }
}
