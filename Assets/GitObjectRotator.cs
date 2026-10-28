
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class GitObjectRotator : MonoBehaviour
{
    [Header("Rotation Settings")]
    public float rotationSpeed = 0.3f;

    private Camera mainCamera;
    private bool isDragging = false;
    private Vector2 lastPointerPosition;

    void Start()
    {
        mainCamera = Camera.main;
    }

    void Update()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
            if (mainCamera == null) return;
        }

        // Mouse input for Unity Editor
        if (Mouse.current != null)
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();

            if (Mouse.current.leftButton.wasPressedThisFrame)
                BeginDrag(mousePos);

            if (Mouse.current.leftButton.isPressed && isDragging)
                RotateObject(mousePos);

            if (Mouse.current.leftButton.wasReleasedThisFrame)
                isDragging = false;
        }

        // Touch input for Android
        if (Touchscreen.current != null)
        {
            var touch = Touchscreen.current.primaryTouch;
            Vector2 touchPos = touch.position.ReadValue();

            if (touch.press.wasPressedThisFrame)
                BeginDrag(touchPos);

            if (touch.press.isPressed && isDragging)
                RotateObject(touchPos);

            if (touch.press.wasReleasedThisFrame)
                isDragging = false;
        }
    }

    void BeginDrag(Vector2 screenPosition)
    {
        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject())
            return;

        Ray ray = mainCamera.ScreenPointToRay(screenPosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (hit.transform == transform ||
                hit.transform.IsChildOf(transform))
            {
                isDragging = true;
                lastPointerPosition = screenPosition;
                Debug.Log("Dragging: " + gameObject.name);
            }
        }
    }

    void RotateObject(Vector2 currentPosition)
    {
        Vector2 delta = currentPosition - lastPointerPosition;

        transform.Rotate(
            Vector3.up,
            -delta.x * rotationSpeed,
            Space.World
        );

        transform.Rotate(
            Vector3.right,
            delta.y * rotationSpeed,
            Space.World
        );

        lastPointerPosition = currentPosition;
    }
}
