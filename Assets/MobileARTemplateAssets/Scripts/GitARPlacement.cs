
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class GitARPlacement : MonoBehaviour
{
    [Header("AR Components")]
    public ARRaycastManager raycastManager;

    [Header("Git Content")]
    public GameObject gitARContent;

    [Header("Placement Settings")]
    public bool allowReposition = false;
    public float heightOffset = 0.05f;

    private bool isPlaced = false;

    private static readonly List<ARRaycastHit> hits =
        new List<ARRaycastHit>();

    void Start()
    {
        if (gitARContent == null)
        {
            Debug.LogError("GitARContent is not assigned!");
            return;
        }

        // Unity Editor Mode
        if (Application.isEditor)
        {
            gitARContent.SetActive(true);

            Debug.Log(
                "Editor Mode: GitARContent is active."
            );
        }
        else
        {
            // Android AR Mode
            gitARContent.SetActive(false);

            Debug.Log(
                "Android AR Mode: Waiting for surface placement."
            );
        }
    }

    void Update()
    {
        // Skip AR placement in Unity Editor
        if (Application.isEditor)
            return;

        if (isPlaced && !allowReposition)
            return;

        if (Touchscreen.current == null)
            return;

        var touch = Touchscreen.current.primaryTouch;

        if (!touch.press.wasPressedThisFrame)
            return;

        Vector2 screenPosition =
            touch.position.ReadValue();

        // Ignore touches on UI
        if (IsPointerOverUI(screenPosition))
            return;

        if (raycastManager == null || gitARContent == null)
            return;

        // Detect horizontal AR surface
        if (raycastManager.Raycast(
            screenPosition,
            hits,
            TrackableType.PlaneWithinPolygon))
        {
            Pose pose = hits[0].pose;

            Vector3 position =
                pose.position + Vector3.up * heightOffset;

            float cameraYRotation = 0f;

            if (Camera.main != null)
            {
                cameraYRotation =
                    Camera.main.transform.eulerAngles.y;
            }

            Quaternion rotation =
                Quaternion.Euler(0f, cameraYRotation, 0f);

            gitARContent.transform.SetPositionAndRotation(
                position,
                rotation
            );

            gitARContent.SetActive(true);
            isPlaced = true;

            Debug.Log("Git AR Content Placed!");
        }
    }

    bool IsPointerOverUI(Vector2 screenPosition)
    {
        if (EventSystem.current == null)
            return false;

        PointerEventData pointer =
            new PointerEventData(EventSystem.current);

        pointer.position = screenPosition;

        List<RaycastResult> results =
            new List<RaycastResult>();

        EventSystem.current.RaycastAll(
            pointer,
            results
        );

        foreach (RaycastResult result in results)
        {
            if (result.gameObject
                .GetComponentInParent<Canvas>() != null)
            {
                return true;
            }
        }

        return false;
    }

    public void ResetPlacement()
    {
        isPlaced = false;

        if (gitARContent == null)
            return;

        if (Application.isEditor)
        {
            // Keep content active in Editor
            gitARContent.SetActive(true);
        }
        else
        {
            // Hide content until next AR placement
            gitARContent.SetActive(false);
        }

        Debug.Log("AR Placement Reset!");
    }
}
