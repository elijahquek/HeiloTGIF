using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private InputSystemActions inputActions;
    private ConveyorItem draggedItem;
    private Vector3 dragOffset;
    private Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;

        // Initialize input actions
        inputActions = new InputSystemActions();
        inputActions.Player.Enable();

        // Subscribe to pointer input actions
        inputActions.Player.Drag.started += OnPointerDown;
        inputActions.Player.Drag.canceled += OnPointerUp;
    }

    private void OnDestroy()
    {
        // Clean up input actions
        if (inputActions != null)
        {
            inputActions.Player.Drag.started -= OnPointerDown;
            inputActions.Player.Drag.canceled -= OnPointerUp;
            inputActions.Dispose();
        }
    }

    private void Update()
    {
        if (!GameManager.Instance.IsGameActive) return;

        // Update dragging if an item is being dragged
        if (draggedItem != null)
        {
            UpdateDragPosition();
        }
    }

    private void OnPointerDown(InputAction.CallbackContext context)
    {
        if (!GameManager.Instance.IsGameActive) return;

        ConveyorItem item = GetItemAtPointer();
        if (item != null)
        {
            StartDragging(item);
        }
    }

    private void OnPointerUp(InputAction.CallbackContext context)
    {
        if (draggedItem != null)
        {
            StopDragging();
        }
    }

    private ConveyorItem GetItemAtPointer()
    {
        Vector2 pointerPosition = Mouse.current != null ? Mouse.current.position.ReadValue() : Touchscreen.current.primaryTouch.position.ReadValue();
        Ray ray = mainCamera.ScreenPointToRay(pointerPosition);
        RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction);

        if (hit.collider != null)
        {
            ConveyorItem item = hit.collider.GetComponent<ConveyorItem>();
            return item;
        }

        return null;
    }

    private void StartDragging(ConveyorItem item)
    {
        draggedItem = item;
        Vector2 pointerPos = GetPointerWorldPosition();
        dragOffset = draggedItem.transform.position - new Vector3(pointerPos.x, pointerPos.y, 0);
        draggedItem.StartDrag();
    }

    private void UpdateDragPosition()
    {
        Vector2 pointerPos = GetPointerWorldPosition();
        Vector3 newPos = new Vector3(pointerPos.x, pointerPos.y, draggedItem.transform.position.z) + dragOffset;
        draggedItem.SetPosition(newPos);
    }

    private void StopDragging()
    {
        if (draggedItem != null)
        {
            draggedItem.EndDrag();
            draggedItem.Collect();
            Debug.Log($"Grabbed: {draggedItem.GetIngredient().name}");
            draggedItem = null;
        }
    }

    private Vector2 GetPointerWorldPosition()
    {
        Vector2 pointerScreenPos = Mouse.current != null ? Mouse.current.position.ReadValue() : Touchscreen.current.primaryTouch.position.ReadValue();
        Vector3 worldPos = mainCamera.ScreenToWorldPoint(pointerScreenPos);
        return new Vector2(worldPos.x, worldPos.y);
    }
}
