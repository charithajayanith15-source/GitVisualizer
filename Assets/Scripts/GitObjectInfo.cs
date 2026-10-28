
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class GitObjectInfo : MonoBehaviour
{
    [Header("Object Information")]
    [TextArea(2, 5)]
    public string information;

    [Header("UI")]
    public TMP_Text objectInfoText;

    [Header("Tap Settings")]
    public float tapThreshold = 15f;

    private Camera mainCamera;
    private Vector2 pressPosition;
    private bool pointerDown;
    private bool usingTouch;

    void Start()
    {
        mainCamera = Camera.main;
    }

    void Update()
    {
        // Touch input for Android
        if (Touchscreen.current != null)
        {
            var touch = Touchscreen.current.primaryTouch;

            if (touch.press.wasPressedThisFrame)
            {
                usingTouch = true;
                BeginPress(touch.position.ReadValue());
            }

            if (usingTouch && touch.press.wasReleasedThisFrame)
            {
                EndPress(touch.position.ReadValue());
                usingTouch = false;
            }
        }

        // Mouse input for Unity Editor
        if (!usingTouch && Mouse.current != null)
        {
            var mouse = Mouse.current;

            if (mouse.leftButton.wasPressedThisFrame)
            {
                BeginPress(mouse.position.ReadValue());
            }

            if (mouse.leftButton.wasReleasedThisFrame)
            {
                EndPress(mouse.position.ReadValue());
            }
        }
    }

    void BeginPress(Vector2 position)
    {
        pressPosition = position;
        pointerDown = true;
    }

    void EndPress(Vector2 position)
    {
        if (!pointerDown)
            return;

        pointerDown = false;

        float distance = Vector2.Distance(
            pressPosition,
            position
        );

        if (distance <= tapThreshold)
        {
            TrySelect(position);
        }
    }

    void TrySelect(Vector2 screenPosition)
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        if (mainCamera == null)
        {
            Debug.LogWarning("Main Camera not found!");
            return;
        }

        // Ignore UI button clicks
        if (EventSystem.current != null)
        {
            PointerEventData pointer =
                new PointerEventData(EventSystem.current);

            pointer.position = screenPosition;

            List<RaycastResult> uiHits =
                new List<RaycastResult>();

            EventSystem.current.RaycastAll(
                pointer,
                uiHits
            );

            foreach (RaycastResult uiHit in uiHits)
            {
                if (uiHit.gameObject
                    .GetComponentInParent<Canvas>() != null)
                {
                    return;
                }
            }
        }

        // Detect 3D object click
        Ray ray = mainCamera.ScreenPointToRay(
            screenPosition
        );

        if (Physics.Raycast(ray, out RaycastHit objectHit))
        {
            bool selected =
                objectHit.transform == transform ||
                objectHit.transform.IsChildOf(transform);

            if (selected)
            {
                if (objectInfoText != null)
                {
                    objectInfoText.text = information;
                }

                Debug.Log(
                    "Selected Object: " + gameObject.name
                );
            }
        }
    }
}

