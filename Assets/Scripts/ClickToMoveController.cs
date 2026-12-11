using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class ClickToMoveController : MonoBehaviour
{
    [SerializeField] private Camera inputCamera;
    [SerializeField] private LayerMask raycastLayers = Physics.DefaultRaycastLayers;
    [SerializeField] private float raycastDistance = 1000f;
    [SerializeField] private float moveOrderRepeatDelay = 0.1f;

    private float nextMoveOrderTime;

    public Actor SelectedUnit { get; private set; }

    private void Update()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null)
            return;

        // Ignore clicks on UI buttons
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        bool selectPressed = mouse.leftButton.wasPressedThisFrame;
        bool movePressed = mouse.rightButton.wasPressedThisFrame ||
                           (mouse.rightButton.isPressed && Time.time >= nextMoveOrderTime);

        if (!selectPressed && !movePressed)
            return;

        Ray ray = inputCamera.ScreenPointToRay(mouse.position.ReadValue());
        bool hasHit = Physics.Raycast(ray, out RaycastHit hit, raycastDistance,
            raycastLayers, QueryTriggerInteraction.Ignore);

        // GetComponentInParent is required here: the clicked actor is only known at runtime,
        // so it cannot be assigned in the Inspector.
        Actor clickedUnit = hasHit ? hit.collider.GetComponentInParent<Actor>() : null;

        if (selectPressed)
            SelectUnit(clickedUnit);
        else if (hasHit && clickedUnit == null)
            HandleMoveOrder(hit);
    }

    private void HandleMoveOrder(RaycastHit hit)
    {
        if (SelectedUnit == null)
            return;

        nextMoveOrderTime = Time.time + moveOrderRepeatDelay;
        SelectedUnit.TryMoveTo(hit.point);
    }

    // Turns off the old unit's ring and turns on the new one's
    private void SelectUnit(Actor unit)
    {
        if (SelectedUnit != null)
            SelectedUnit.SetSelected(false);

        SelectedUnit = unit;

        if (SelectedUnit != null)
            SelectedUnit.SetSelected(true);
    }
}