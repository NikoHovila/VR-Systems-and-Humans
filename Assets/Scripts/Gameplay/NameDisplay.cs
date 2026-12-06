using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class NameDisplay : MonoBehaviour
{
    private const int SurfaceSampleGridSize = 5;

    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private Camera viewCamera;
    [SerializeField] private List<GameObject> crosshairs = new List<GameObject>();
    [SerializeField] private Vector2 textAnchoredPosition = Vector2.zero;
    [SerializeField] private float maxDistance = 30f;
    [SerializeField, Min(0f)] private float surfaceOffset = 0.05f;
    [SerializeField] private LayerMask displayLayer = ~0;
    private readonly Dictionary<GameObject, bool> crosshairInitialStates = new Dictionary<GameObject, bool>();
    private AppleCrosshair appleCrosshair;
    private Vector3 initialCameraLocalPosition;
    private readonly Vector3[] initialCameraLocalCorners = new Vector3[4];
    private Quaternion initialCameraRelativeRotation;
    private Vector3 initialLocalScale;
    private float referenceDisplayDistance;
    private bool initialTextTransformCached;

    private void Awake()
    {
        if (viewCamera == null)
            viewCamera = Camera.main;

        if (viewCamera != null)
            appleCrosshair = viewCamera.GetComponentInChildren<AppleCrosshair>(true);

        if (crosshairs != null)
        {
            foreach (GameObject crosshair in crosshairs)
            {
                if (crosshair != null && !crosshairInitialStates.ContainsKey(crosshair))
                    crosshairInitialStates.Add(crosshair, crosshair.activeSelf);
            }
        }

        if (nameText != null)
        {
            nameText.text = string.Empty;
            nameText.rectTransform.anchoredPosition = textAnchoredPosition;
        }

        CacheInitialTextTransform();
    }

    private void OnDisable()
    {
        SetCrosshairVisible(true);
    }

    private void Update()
    {
        if (nameText == null)
            return;

        if (viewCamera == null)
            viewCamera = Camera.main;

        if (viewCamera == null || !CacheInitialTextTransform() ||
            !Physics.Raycast(viewCamera.transform.position, viewCamera.transform.forward, out RaycastHit hit, maxDistance, displayLayer))
        {
            ClearDisplayedName();
            return;
        }

        ObjectName objectName = hit.collider.GetComponentInParent<ObjectName>();
        string label = objectName != null ? objectName.DisplayName : null;
        if (string.IsNullOrWhiteSpace(label))
        {
            ClearDisplayedName();
            return;
        }

        nameText.text = label;
        PositionTextInFrontOfSurface(hit.distance);
        SetCrosshairVisible(false);
    }

    private void ClearDisplayedName()
    {
        nameText.text = string.Empty;
        RestoreTextTransform();
        SetCrosshairVisible(true);
    }

    private bool CacheInitialTextTransform()
    {
        if (initialTextTransformCached)
            return true;

        if (nameText == null || viewCamera == null)
            return false;

        Transform textTransform = nameText.transform;
        initialCameraLocalPosition = viewCamera.transform.InverseTransformPoint(textTransform.position);
        initialCameraRelativeRotation = Quaternion.Inverse(viewCamera.transform.rotation) * textTransform.rotation;
        initialLocalScale = textTransform.localScale;
        Vector3[] worldCorners = new Vector3[4];
        nameText.rectTransform.GetWorldCorners(worldCorners);
        for (int i = 0; i < worldCorners.Length; i++)
            initialCameraLocalCorners[i] = viewCamera.transform.InverseTransformPoint(worldCorners[i]);

        referenceDisplayDistance = Mathf.Abs(initialCameraLocalPosition.z);
        if (referenceDisplayDistance < 0.01f)
            referenceDisplayDistance = 2f;

        initialTextTransformCached = true;
        return true;
    }

    private void PositionTextInFrontOfSurface(float surfaceDistance)
    {
        Transform cameraTransform = viewCamera.transform;
        Transform textTransform = nameText.transform;
        float scaleFactor = 1f;
        bool foundSurface = false;

        for (int vertical = 0; vertical < SurfaceSampleGridSize; vertical++)
        {
            float verticalT = vertical / (float)(SurfaceSampleGridSize - 1);
            for (int horizontal = 0; horizontal < SurfaceSampleGridSize; horizontal++)
            {
                float horizontalT = horizontal / (float)(SurfaceSampleGridSize - 1);
                Vector3 left = Vector3.Lerp(
                    initialCameraLocalCorners[0],
                    initialCameraLocalCorners[1],
                    verticalT);
                Vector3 right = Vector3.Lerp(
                    initialCameraLocalCorners[3],
                    initialCameraLocalCorners[2],
                    verticalT);
                Vector3 samplePoint = Vector3.Lerp(left, right, horizontalT);
                if (samplePoint.z <= 0f || samplePoint.sqrMagnitude < 0.0001f)
                    continue;

                Vector3 direction = cameraTransform.TransformDirection(samplePoint.normalized);
                if (!Physics.Raycast(
                    cameraTransform.position,
                    direction,
                    out RaycastHit sampleHit,
                    maxDistance,
                    displayLayer))
                    continue;

                float availableDistance = Mathf.Max(0f, sampleHit.distance - surfaceOffset);
                float sampleScaleFactor = availableDistance / samplePoint.magnitude;
                scaleFactor = Mathf.Min(scaleFactor, sampleScaleFactor);
                foundSurface = true;
            }
        }

        if (!foundSurface)
        {
            float offset = Mathf.Min(surfaceOffset, surfaceDistance * 0.5f);
            scaleFactor = Mathf.Max(0f, surfaceDistance - offset) / referenceDisplayDistance;
        }

        float nearestTextDepth = Mathf.Min(
            initialCameraLocalCorners[0].z,
            initialCameraLocalCorners[1].z,
            initialCameraLocalCorners[2].z,
            initialCameraLocalCorners[3].z);
        float minimumScaleFactor = (viewCamera.nearClipPlane + 0.01f) / Mathf.Max(nearestTextDepth, 0.01f);
        scaleFactor = Mathf.Max(scaleFactor, minimumScaleFactor);

        textTransform.position = cameraTransform.TransformPoint(initialCameraLocalPosition * scaleFactor);
        textTransform.rotation = cameraTransform.rotation * initialCameraRelativeRotation;
        textTransform.localScale = initialLocalScale * scaleFactor;
    }

    private void RestoreTextTransform()
    {
        if (!initialTextTransformCached || viewCamera == null || nameText == null)
            return;

        Transform cameraTransform = viewCamera.transform;
        Transform textTransform = nameText.transform;
        textTransform.position = cameraTransform.TransformPoint(initialCameraLocalPosition);
        textTransform.rotation = cameraTransform.rotation * initialCameraRelativeRotation;
        textTransform.localScale = initialLocalScale;
    }

    private void SetCrosshairVisible(bool visible)
    {
        if (appleCrosshair == null && viewCamera != null)
            appleCrosshair = viewCamera.GetComponentInChildren<AppleCrosshair>(true);
        if (appleCrosshair != null)
            appleCrosshair.SetVisible(visible);

        foreach (KeyValuePair<GameObject, bool> crosshairState in crosshairInitialStates)
        {
            if (crosshairState.Key != null)
                crosshairState.Key.SetActive(visible && crosshairState.Value);
        }
    }
}
