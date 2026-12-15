using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using Unity.XR.CoreUtils;

/// <summary>ARCore plane scan, placement, tracking feedback, and simple touch manipulation support.</summary>
public class GitARExperienceSupport : MonoBehaviour
{
    private static readonly List<ARRaycastHit> Hits = new List<ARRaycastHit>();
    private ARRaycastManager raycaster;
    private ARPlaneManager planes;
    private Camera arCamera;
    private Transform placedRoot;
    private Transform placementIndicator;
    private TMP_Text status;
    private bool placed;
    private bool trackingPreviouslyLost;
    private static readonly string[] ContentNames = { "GitARContent", "WorkingDirectoryModel", "StagingAreaModel", "CommitNode", "MainBranchLine", "MergePoint" };

    private void Start()
    {
        if (Application.isEditor) return;
        ConfigureAR();
        CreateStatusUI();
#if UNITY_ANDROID && !UNITY_EDITOR
        if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Camera))
            UnityEngine.Android.Permission.RequestUserPermission(UnityEngine.Android.Permission.Camera);
#endif
        ARSession.stateChanged += OnStateChanged;
        SetSessionStatus(ARSession.state);
    }

    private void OnDestroy() { ARSession.stateChanged -= OnStateChanged; }

    private void OnApplicationFocus(bool hasFocus)
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (hasFocus && UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Camera) && status != null)
            status.text = "Camera permission granted · move your phone slowly to scan a surface";
#endif
    }

    private void ConfigureAR()
    {
        ARSession session = FindFirstObjectByType<ARSession>();
        if (session == null) session = new GameObject("AR Session").AddComponent<ARSession>();
        ARInputManager inputManager = session.GetComponent<ARInputManager>();
        if (inputManager == null) session.gameObject.AddComponent<ARInputManager>();

        arCamera = Camera.main;
        GameObject originObject = GameObject.Find("Git AR Origin");
        if (originObject == null) originObject = new GameObject("Git AR Origin");
        XROrigin origin = originObject.GetComponent<XROrigin>();
        if (origin == null) origin = originObject.AddComponent<XROrigin>();
        if (arCamera == null)
        {
            GameObject cameraObject = new GameObject("AR Camera", typeof(Camera), typeof(AudioListener));
            cameraObject.tag = "MainCamera";
            arCamera = cameraObject.GetComponent<Camera>();
        }
        if (arCamera.transform.parent != originObject.transform) arCamera.transform.SetParent(originObject.transform, false);
        arCamera.transform.localPosition = Vector3.zero;
        arCamera.transform.localRotation = Quaternion.identity;
        origin.Camera = arCamera;
        if (arCamera.GetComponent<ARCameraManager>() == null) arCamera.gameObject.AddComponent<ARCameraManager>();
        if (arCamera.GetComponent<ARCameraBackground>() == null) arCamera.gameObject.AddComponent<ARCameraBackground>();
        if (originObject.GetComponent<ARRaycastManager>() == null) originObject.AddComponent<ARRaycastManager>();
        raycaster = originObject.GetComponent<ARRaycastManager>();
        planes = originObject.GetComponent<ARPlaneManager>();
        if (planes == null) planes = originObject.AddComponent<ARPlaneManager>();
        planes.requestedDetectionMode = PlaneDetectionMode.Horizontal;
        GameObject planePrefab = Resources.Load<GameObject>("ARPlaneVisualizer");
        if (planePrefab != null) planes.planePrefab = planePrefab;

        GameObject indicator = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        indicator.name = "AR Placement Indicator"; indicator.transform.localScale = new Vector3(0.16f, 0.008f, 0.16f);
        Collider indicatorCollider = indicator.GetComponent<Collider>(); if (indicatorCollider != null) Destroy(indicatorCollider);
        indicator.GetComponent<Renderer>().material.color = new Color(0.12f, 0.8f, 0.94f, 0.9f);
        indicator.SetActive(false); placementIndicator = indicator.transform;

        foreach (string candidate in ContentNames)
        {
            GameObject content = GameObject.Find(candidate);
            if (content != null) { placedRoot = content.transform; break; }
        }
        if (placedRoot != null && placedRoot.name != "GitARContent")
        {
            GameObject wrapper = new GameObject("GitARContent");
            placedRoot.SetParent(wrapper.transform, true);
            placedRoot = wrapper.transform;
        }
        if (placedRoot != null) placedRoot.gameObject.SetActive(false);

        if (FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject events = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        }
    }

    private void CreateStatusUI()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            GameObject c = new GameObject("AR Status Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = c.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            c.GetComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        }
        GameObject label = new GameObject("AR Tracking Status", typeof(RectTransform), typeof(TextMeshProUGUI), typeof(Outline));
        label.transform.SetParent(canvas.transform, false);
        RectTransform rect = label.GetComponent<RectTransform>(); rect.anchorMin = new Vector2(0.08f, 0.66f); rect.anchorMax = new Vector2(0.92f, 0.71f); rect.offsetMin = rect.offsetMax = Vector2.zero;
        status = label.GetComponent<TextMeshProUGUI>(); status.fontSize = 20; status.color = Color.white; status.alignment = TextAlignmentOptions.Center;
        status.text = "Move your phone slowly to scan a horizontal surface";
        GameObject reset = new GameObject("Reset AR Placement", typeof(RectTransform), typeof(Image), typeof(Button)); reset.transform.SetParent(canvas.transform, false);
        RectTransform resetRect = reset.GetComponent<RectTransform>(); resetRect.anchorMin = new Vector2(0.68f, 0.105f); resetRect.anchorMax = new Vector2(0.94f, 0.15f); resetRect.offsetMin = resetRect.offsetMax = Vector2.zero;
        reset.GetComponent<Image>().color = new Color(0.67f, 0.22f, 0.23f, 0.96f);
        reset.GetComponent<Button>().onClick.AddListener(ResetPlacement);
        GameObject resetText = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI)); resetText.transform.SetParent(reset.transform, false);
        RectTransform resetTextRect = resetText.GetComponent<RectTransform>(); resetTextRect.anchorMin = Vector2.zero; resetTextRect.anchorMax = Vector2.one; resetTextRect.offsetMin = resetTextRect.offsetMax = Vector2.zero;
        TextMeshProUGUI resetLabel = resetText.GetComponent<TextMeshProUGUI>(); resetLabel.text = "Reset placement"; resetLabel.fontSize = 18; resetLabel.color = Color.white; resetLabel.alignment = TextAlignmentOptions.Center;
    }

    private void OnStateChanged(ARSessionStateChangedEventArgs args)
    {
        SetSessionStatus(args.state);
    }

    private void SetSessionStatus(ARSessionState state)
    {
        if (status == null) return;
#if UNITY_ANDROID && !UNITY_EDITOR
        if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Camera))
        {
            status.text = "Camera permission is needed for AR. Allow access when prompted, or in Android app settings.";
            return;
        }
#endif
        switch (state)
        {
            case ARSessionState.None: case ARSessionState.CheckingAvailability: status.text = "Checking ARCore support…"; break;
            case ARSessionState.NeedsInstall: status.text = "ARCore is required. Follow the install prompt to continue."; break;
            case ARSessionState.Unsupported: status.text = "This device does not support ARCore."; break;
            case ARSessionState.SessionInitializing: status.text = "Starting AR tracking… Move your phone slowly."; break;
            case ARSessionState.SessionTracking: status.text = placed ? "AR tracking active · tap an object to select it; pinch to scale" : "AR tracking active · scan a flat surface, then tap to place"; break;
        }
    }

    private void Update()
    {
        if (Application.isEditor || arCamera == null) return;
        if (ARSession.notTrackingReason != NotTrackingReason.None)
        {
            trackingPreviouslyLost = true;
            if (status != null) status.text = "Tracking limited: " + ARSession.notTrackingReason + ". Move slowly and improve lighting.";
        }
        else if (trackingPreviouslyLost)
        {
            trackingPreviouslyLost = false;
            if (status != null) status.text = placed ? "Tracking restored · tap an object to select it" : "Tracking restored · scan a flat surface, then tap to place";
        }

        if (!placed && raycaster != null)
        {
            Vector2 center = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
            bool foundPlane = raycaster.Raycast(center, Hits, TrackableType.PlaneWithinPolygon);
            if (placementIndicator != null)
            {
                placementIndicator.gameObject.SetActive(foundPlane);
                if (foundPlane) placementIndicator.SetPositionAndRotation(Hits[0].pose.position + Vector3.up * 0.01f, Hits[0].pose.rotation);
            }
        }

        if (Touchscreen.current == null) return;
        if (placed && placedRoot != null && Touchscreen.current.touches.Count >= 2)
        {
            var first = Touchscreen.current.touches[0]; var second = Touchscreen.current.touches[1];
            if (first.press.isPressed && second.press.isPressed)
            {
                Vector2 p1 = first.position.ReadValue(); Vector2 p2 = second.position.ReadValue();
                Vector2 old1 = p1 - first.delta.ReadValue(); Vector2 old2 = p2 - second.delta.ReadValue();
                float oldDistance = Vector2.Distance(old1, old2); float newDistance = Vector2.Distance(p1, p2);
                if (oldDistance > 1f) placedRoot.localScale = Vector3.ClampMagnitude(placedRoot.localScale * (newDistance / oldDistance), 3f);
                placedRoot.Rotate(Vector3.up, (p1.x - old1.x + p2.x - old2.x) * 0.08f, Space.World);
                return;
            }
        }
        var touch = Touchscreen.current.primaryTouch;
        if (!touch.press.wasPressedThisFrame) return;
        Vector2 point = touch.position.ReadValue();
        if (IsPointerOverUI(point)) return;

        if (placed && placedRoot != null)
        {
            Ray ray = arCamera.ScreenPointToRay(point);
            if (Physics.Raycast(ray, out RaycastHit hit, 10f) && hit.transform.IsChildOf(placedRoot))
            {
                GitObjectInfo info = hit.transform.GetComponentInParent<GitObjectInfo>();
                if (status != null) status.text = info != null && !string.IsNullOrEmpty(info.information) ? hit.transform.name + ": " + info.information : hit.transform.name + " selected · rotate or pinch to resize";
                return;
            }
            if (raycaster != null && raycaster.Raycast(point, Hits, TrackableType.PlaneWithinPolygon) && placedRoot != null)
            {
                placedRoot.position = Hits[0].pose.position;
                return;
            }
        }

        if (!placed && raycaster != null && raycaster.Raycast(point, Hits, TrackableType.PlaneWithinPolygon))
        {
            Pose pose = Hits[0].pose;
            if (placedRoot == null) placedRoot = CreateFallbackModel();
            placedRoot.SetPositionAndRotation(pose.position, Quaternion.Euler(0f, arCamera.transform.eulerAngles.y, 0f));
            placedRoot.gameObject.SetActive(true);
            placed = true;
            if (status != null) status.text = "Placed · drag to reposition, swipe with two fingers to rotate, pinch to scale";
        }
    }

    private Transform CreateFallbackModel()
    {
        string model = "WorkingDirectoryModel";
        switch (SceneManager.GetActiveScene().name)
        {
            case "Module2_StagingArea": model = "StagingAreaModel"; break;
            case "Module3_GitCommit": model = "CommitNodeModel"; break;
            case "Module4_GitBranching": model = "BranchingRailModel"; break;
            case "Module5_GitMerging": model = "MergePointModel"; break;
        }
        GameObject modelPrefab = Resources.Load<GameObject>("GitARModels/" + model);
        if (modelPrefab != null) return Instantiate(modelPrefab).transform;
        GameObject group = new GameObject("GitARContent");
        GameObject platform = GameObject.CreatePrimitive(PrimitiveType.Cylinder); platform.name = "Repository Platform"; platform.transform.SetParent(group.transform, false); platform.transform.localScale = new Vector3(0.48f, 0.035f, 0.48f);
        GameObject node = GameObject.CreatePrimitive(PrimitiveType.Sphere); node.name = "Git Commit Node"; node.transform.SetParent(group.transform, false); node.transform.localPosition = new Vector3(0, 0.17f, 0); node.transform.localScale = Vector3.one * 0.22f;
        foreach (Renderer renderer in group.GetComponentsInChildren<Renderer>()) renderer.material.color = new Color(0.15f, 0.52f, 0.9f);
        return group.transform;
    }

    private static bool IsPointerOverUI(Vector2 screenPosition)
    {
        if (EventSystem.current == null) return false;
        PointerEventData pointer = new PointerEventData(EventSystem.current) { position = screenPosition };
        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointer, results);
        return results.Count > 0;
    }

    public void ResetPlacement()
    {
        placed = false;
        if (placedRoot != null) placedRoot.gameObject.SetActive(false);
        if (status != null) status.text = "Placement cleared · scan a flat surface and tap to place again";
    }

    public void RotatePlaced(float degrees)
    {
        if (placedRoot != null) placedRoot.Rotate(Vector3.up, degrees, Space.World);
    }

    public void ScalePlaced(float multiplier)
    {
        if (placedRoot != null) placedRoot.localScale = Vector3.ClampMagnitude(placedRoot.localScale * multiplier, 3f);
    }
}
