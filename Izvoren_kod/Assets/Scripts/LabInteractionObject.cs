using System;
using UnityEngine;

public class LabInteractionObject : MonoBehaviour
{
    public string displayName;
    public bool canBeGrabbed;
    public bool canBeHeated;
    public bool isHeater;
    public bool isHeaterButton;
    public LabInteractionObject linkedHeater;
    public Renderer processRenderer;

    private static LabInteractionObject selectedObject;
    private static LabInteractionObject activeHeater;
    private static TextMesh statusText;

    private Renderer[] renderers;
    private Color[] originalColors;
    private GameObject selectionMarker;
    private bool heaterEnabled;
    private bool processApplied;
    private Vector3 dragOffset;
    private float dragHeight;

    private void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>();
        originalColors = new Color[renderers.Length];

        for (int i = 0; i < renderers.Length; i++)
            originalColors[i] = renderers[i].material.color;

        if (canBeGrabbed)
            PrepareGrabInteraction();

        PrepareDistanceSelection();
        CreateSelectionMarker();
    }

    private void Update()
    {
        if (selectionMarker != null)
            selectionMarker.transform.Rotate(0f, 70f * Time.deltaTime, 0f);
    }

    private void OnMouseDown()
    {
    }

    private void OnMouseDrag()
    {
    }

    private void OnMouseEnter()
    {
        if (selectedObject != this)
            TintObject(new Color(1f, 0.92f, 0.45f));
    }

    private void OnMouseExit()
    {
        if (selectedObject != this)
            RestoreObjectColor();
    }

    public void SelectObject()
    {
        if (selectedObject != null && selectedObject != this)
            selectedObject.RestoreObjectColor();

        selectedObject = this;
        TintObject(new Color(0.45f, 1f, 0.65f));

        if (selectionMarker != null)
            selectionMarker.SetActive(true);

        SetStatus("Selected: " + displayName);
    }

    public void BeginDesktopDrag()
    {
        dragHeight = transform.position.y;
        dragOffset = transform.position - GetMouseWorldPoint(dragHeight);
    }

    public void DragSelectedObject()
    {
        if (!canBeGrabbed)
            return;

        Vector3 target = GetMouseWorldPoint(dragHeight) + dragOffset;
        transform.position = new Vector3(target.x, dragHeight, target.z);
        SetStatus("Moving: " + displayName);
    }

    public void ToggleHeater()
    {
        LabInteractionObject heater = isHeater ? this : linkedHeater;
        if (heater == null)
            heater = this;

        heater.heaterEnabled = !heater.heaterEnabled;
        activeHeater = heater;

        Color heaterColor = heater.heaterEnabled ? new Color(1f, 0.35f, 0.05f) : new Color(0.58f, 0.6f, 0.62f);
        if (heater.processRenderer != null)
            heater.processRenderer.material.color = heaterColor;

        SetStatus(heater.heaterEnabled ? "Heater activated. Select a flask and press H." : "Heater deactivated.");
    }

    public static void ToggleSelectedHeater()
    {
        if (selectedObject != null && (selectedObject.isHeater || selectedObject.isHeaterButton))
            selectedObject.ToggleHeater();
        else
            SetStatus("Select the heater or green button first, then press E.");
    }

    public static void HeatSelectedMaterial()
    {
        if (selectedObject != null && selectedObject.canBeHeated)
            selectedObject.HeatSelectedObject();
        else
            SetStatus("Select the acid or base flask first, then press H.");
    }

    public static void RegisterStatusText(TextMesh text)
    {
        statusText = text;
        SetStatus("Click an object to select it.");
    }

    private void HeatSelectedObject()
    {
        if (activeHeater == null || !activeHeater.heaterEnabled)
        {
            SetStatus("Activate the heater first.");
            return;
        }

        float distance = Vector3.Distance(transform.position, activeHeater.transform.position);
        if (distance > 1.7f)
        {
            SetStatus(displayName + " is too far from the heater.");
            return;
        }

        processApplied = true;

        if (processRenderer != null)
            processRenderer.material.color = new Color(0.65f, 0.15f, 0.95f, 0.9f);

        SetStatus(displayName + " heated. Substance changed color.");
    }

    private void PrepareGrabInteraction()
    {
        Rigidbody body = GetComponent<Rigidbody>();
        if (body == null)
            body = gameObject.AddComponent<Rigidbody>();

        body.useGravity = false;
        body.linearDamping = 8f;
        body.angularDamping = 8f;

        AddComponentIfAvailable("UnityEngine.XR.Interaction.Toolkit.XRGrabInteractable, Unity.XR.Interaction.Toolkit");
    }

    private void PrepareDistanceSelection()
    {
        if (canBeGrabbed)
            return;

        AddComponentIfAvailable("UnityEngine.XR.Interaction.Toolkit.XRSimpleInteractable, Unity.XR.Interaction.Toolkit");
    }

    private void AddComponentIfAvailable(string typeName)
    {
        Type componentType = Type.GetType(typeName);
        if (componentType != null && GetComponent(componentType) == null)
            gameObject.AddComponent(componentType);
    }

    private void TintObject(Color tint)
    {
        for (int i = 0; i < renderers.Length; i++)
        {
            Color color = originalColors[i];
            renderers[i].material.color = Color.Lerp(color, tint, 0.35f);
        }
    }

    private void RestoreObjectColor()
    {
        if (selectionMarker != null)
            selectionMarker.SetActive(false);

        if (processApplied)
            return;

        for (int i = 0; i < renderers.Length; i++)
            renderers[i].material.color = originalColors[i];
    }

    private void CreateSelectionMarker()
    {
        if (renderers.Length == 0)
            return;

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);

        selectionMarker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        selectionMarker.name = displayName + " Selection Marker";
        selectionMarker.transform.position = new Vector3(bounds.center.x, bounds.min.y + 0.015f, bounds.center.z);
        selectionMarker.transform.localScale = new Vector3(
            Mathf.Max(bounds.extents.x, bounds.extents.z) * 1.35f,
            0.01f,
            Mathf.Max(bounds.extents.x, bounds.extents.z) * 1.35f
        );
        selectionMarker.transform.SetParent(transform, true);
        selectionMarker.GetComponent<Renderer>().material = CreateMarkerMaterial();

        Collider markerCollider = selectionMarker.GetComponent<Collider>();
        if (markerCollider != null)
            markerCollider.enabled = false;

        selectionMarker.SetActive(false);
    }

    private Material CreateMarkerMaterial()
    {
        Material material = new Material(Shader.Find("Standard"));
        material.name = "Selection Yellow";
        material.color = new Color(1f, 0.85f, 0.05f, 0.45f);
        material.SetFloat("_Mode", 3);
        material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        material.SetInt("_ZWrite", 0);
        material.DisableKeyword("_ALPHATEST_ON");
        material.EnableKeyword("_ALPHABLEND_ON");
        material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        material.renderQueue = 3000;
        return material;
    }

    private static void SetStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;

        Debug.Log(message);
    }

    private Vector3 GetMouseWorldPoint(float yPosition)
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Plane plane = new Plane(Vector3.up, new Vector3(0f, yPosition, 0f));
        float distance;

        if (plane.Raycast(ray, out distance))
            return ray.GetPoint(distance);

        return transform.position;
    }
}
