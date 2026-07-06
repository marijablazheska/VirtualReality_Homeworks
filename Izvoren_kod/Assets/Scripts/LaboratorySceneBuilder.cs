using System;
using UnityEngine;
using UnityEngine.XR;

public class LaboratorySceneBuilder : MonoBehaviour
{
    private const float TableSurfaceY = 0.86f;

    private Material tableMaterial;
    private Material glassMaterial;
    private Material metalMaterial;
    private Material acidMaterial;
    private Material baseMaterial;
    private Material heaterMaterial;
    private Renderer heaterPlateRenderer;

    private void Start()
    {
        CreateMaterials();
        CreateVrSupportObjects();
        CreateEnvironment();
        CreateLabTable();
        CreateFlask(new Vector3(-1.15f, TableSurfaceY + 0.17f, 0.45f), acidMaterial, "Acid Flask");
        CreateFlask(new Vector3(1.15f, TableSurfaceY + 0.17f, 0.45f), baseMaterial, "Base Flask");
        CreateLabel("ACID", new Vector3(-1.15f, 1.6f, 0.38f), acidMaterial);
        CreateLabel("BASE", new Vector3(1.15f, 1.6f, 0.38f), baseMaterial);
        CreateCup(new Vector3(-0.45f, TableSurfaceY + 0.28f, 0.75f), "Glass Cup 1");
        CreateCup(new Vector3(0.45f, TableSurfaceY + 0.28f, 0.75f), "Glass Cup 2");
        CreateMeasurer(new Vector3(0f, TableSurfaceY + 0.47f, 0.25f));
        CreateHeater(new Vector3(0f, TableSurfaceY + 0.07f, 1.18f));
        CreateInstructionPanel();
        CreateInteractionController();
        CreateCamera();
    }

    private void CreateMaterials()
    {
        tableMaterial = CreateMaterial("Dark Table", new Color(0.28f, 0.18f, 0.11f));
        glassMaterial = CreateMaterial("Transparent Glass", new Color(0.68f, 0.9f, 1f, 0.28f), true);
        metalMaterial = CreateMaterial("Soft Metal", new Color(0.58f, 0.6f, 0.62f));
        acidMaterial = CreateMaterial("Acid - Red", new Color(0.95f, 0.12f, 0.08f, 0.85f), true);
        baseMaterial = CreateMaterial("Base - Blue", new Color(0.05f, 0.38f, 0.95f, 0.85f), true);
        heaterMaterial = CreateMaterial("Heater Plate", new Color(0.08f, 0.08f, 0.08f));
    }

    private void CreateVrSupportObjects()
    {
        AddComponentToNewObjectIfAvailable(
            "XR Interaction Manager",
            "UnityEngine.XR.Interaction.Toolkit.XRInteractionManager, Unity.XR.Interaction.Toolkit"
        );
    }

    private void AddComponentToNewObjectIfAvailable(string objectName, string typeName)
    {
        Type componentType = Type.GetType(typeName);
        if (componentType == null)
            return;

        GameObject xrObject = new GameObject(objectName);
        xrObject.AddComponent(componentType);
    }

    private Material CreateMaterial(string materialName, Color color, bool transparent = false)
    {
        Material material = new Material(Shader.Find("Standard"));
        material.name = materialName;
        material.color = color;

        if (transparent)
        {
            material.SetFloat("_Mode", 3);
            material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            material.SetInt("_ZWrite", 0);
            material.DisableKeyword("_ALPHATEST_ON");
            material.EnableKeyword("_ALPHABLEND_ON");
            material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            material.renderQueue = 3000;
        }

        return material;
    }

    private void CreateEnvironment()
    {
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.name = "Floor";
        floor.transform.position = new Vector3(0f, -0.05f, 0f);
        floor.transform.localScale = new Vector3(7f, 0.1f, 6f);
        floor.GetComponent<Renderer>().material = CreateMaterial("Light Floor", new Color(0.76f, 0.78f, 0.8f));

        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = "Back Wall";
        wall.transform.position = new Vector3(0f, 1.7f, 2.6f);
        wall.transform.localScale = new Vector3(7f, 3.4f, 0.1f);
        wall.GetComponent<Renderer>().material = CreateMaterial("Plain Wall", new Color(0.86f, 0.88f, 0.9f));

        GameObject lightObject = new GameObject("Ceiling Light");
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.2f;
        light.transform.rotation = Quaternion.Euler(50f, -25f, 0f);
    }

    private void CreateLabTable()
    {
        GameObject top = GameObject.CreatePrimitive(PrimitiveType.Cube);
        top.name = "Lab Table";
        top.transform.position = new Vector3(0f, 0.78f, 0.65f);
        top.transform.localScale = new Vector3(3.8f, 0.16f, 1.65f);
        top.GetComponent<Renderer>().material = tableMaterial;

        for (int x = -1; x <= 1; x += 2)
        {
            for (int z = -1; z <= 1; z += 2)
            {
                GameObject leg = GameObject.CreatePrimitive(PrimitiveType.Cube);
                leg.name = "Table Leg";
                leg.transform.position = new Vector3(x * 1.65f, 0.36f, 0.65f + z * 0.65f);
                leg.transform.localScale = new Vector3(0.14f, 0.72f, 0.14f);
                leg.GetComponent<Renderer>().material = tableMaterial;
            }
        }
    }

    private void CreateFlask(Vector3 position, Material liquidMaterial, string flaskName)
    {
        GameObject flaskRoot = new GameObject(flaskName + " Interactable");
        flaskRoot.transform.position = position;
        SphereCollider flaskCollider = flaskRoot.AddComponent<SphereCollider>();
        flaskCollider.radius = 0.5f;
        flaskCollider.center = new Vector3(0f, 0.14f, 0f);

        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        body.name = flaskName;
        body.transform.SetParent(flaskRoot.transform);
        body.transform.position = position;
        body.transform.localScale = new Vector3(0.42f, 0.34f, 0.42f);
        body.GetComponent<Renderer>().material = glassMaterial;
        Destroy(body.GetComponent<Collider>());

        GameObject neck = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        neck.name = flaskName + " Neck";
        neck.transform.SetParent(flaskRoot.transform);
        neck.transform.position = position + new Vector3(0f, 0.34f, 0f);
        neck.transform.localScale = new Vector3(0.11f, 0.34f, 0.11f);
        neck.GetComponent<Renderer>().material = glassMaterial;
        Destroy(neck.GetComponent<Collider>());

        GameObject liquid = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        liquid.name = flaskName + " Liquid";
        liquid.transform.SetParent(flaskRoot.transform);
        liquid.transform.position = position + new Vector3(0f, -0.08f, 0f);
        liquid.transform.localScale = new Vector3(0.34f, 0.14f, 0.34f);
        Renderer liquidRenderer = liquid.GetComponent<Renderer>();
        liquidRenderer.material = liquidMaterial;
        Destroy(liquid.GetComponent<Collider>());

        LabInteractionObject interaction = flaskRoot.AddComponent<LabInteractionObject>();
        interaction.displayName = flaskName;
        interaction.canBeGrabbed = true;
        interaction.canBeHeated = true;
        interaction.processRenderer = liquidRenderer;
    }

    private void CreateCup(Vector3 position, string cupName)
    {
        GameObject cup = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        cup.name = cupName;
        cup.transform.position = position;
        cup.transform.localScale = new Vector3(0.23f, 0.28f, 0.23f);
        cup.GetComponent<Renderer>().material = glassMaterial;

        LabInteractionObject interaction = cup.AddComponent<LabInteractionObject>();
        interaction.displayName = cupName;
        interaction.canBeGrabbed = true;
    }

    private void CreateMeasurer(Vector3 position)
    {
        GameObject measurerRoot = new GameObject("Measuring Cylinder Interactable");
        measurerRoot.transform.position = position;
        BoxCollider measurerCollider = measurerRoot.AddComponent<BoxCollider>();
        measurerCollider.center = new Vector3(0f, 0f, 0f);
        measurerCollider.size = new Vector3(0.5f, 0.9f, 0.5f);

        GameObject cylinder = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        cylinder.name = "Measuring Cylinder";
        cylinder.transform.SetParent(measurerRoot.transform);
        cylinder.transform.position = position;
        cylinder.transform.localScale = new Vector3(0.14f, 0.4f, 0.14f);
        cylinder.GetComponent<Renderer>().material = glassMaterial;
        Destroy(cylinder.GetComponent<Collider>());

        GameObject basePlate = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        basePlate.name = "Measuring Cylinder Base";
        basePlate.transform.SetParent(measurerRoot.transform);
        basePlate.transform.position = new Vector3(position.x, TableSurfaceY + 0.035f, position.z);
        basePlate.transform.localScale = new Vector3(0.28f, 0.035f, 0.28f);
        basePlate.GetComponent<Renderer>().material = metalMaterial;
        Destroy(basePlate.GetComponent<Collider>());

        for (int i = 0; i < 4; i++)
        {
            GameObject mark = GameObject.CreatePrimitive(PrimitiveType.Cube);
            mark.name = "Measuring Mark";
            mark.transform.SetParent(measurerRoot.transform);
            mark.transform.position = position + new Vector3(0.13f, -0.26f + i * 0.16f, -0.02f);
            mark.transform.localScale = new Vector3(0.035f, 0.012f, 0.012f);
            mark.GetComponent<Renderer>().material = metalMaterial;
            Destroy(mark.GetComponent<Collider>());
        }

        LabInteractionObject interaction = measurerRoot.AddComponent<LabInteractionObject>();
        interaction.displayName = "Measuring Cylinder";
        interaction.canBeGrabbed = true;
    }

    private void CreateHeater(Vector3 position)
    {
        GameObject baseObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
        baseObject.name = "Laboratory Heater";
        baseObject.transform.position = position;
        baseObject.transform.localScale = new Vector3(0.72f, 0.14f, 0.52f);
        baseObject.GetComponent<Renderer>().material = heaterMaterial;

        GameObject plate = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        plate.name = "Heater Round Plate";
        plate.transform.position = position + new Vector3(0f, 0.1f, 0f);
        plate.transform.localScale = new Vector3(0.24f, 0.025f, 0.24f);
        heaterPlateRenderer = plate.GetComponent<Renderer>();
        heaterPlateRenderer.material = metalMaterial;

        GameObject button = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        button.name = "Heater Button";
        button.transform.position = position + new Vector3(0.25f, 0.13f, -0.12f);
        button.transform.localScale = new Vector3(0.07f, 0.02f, 0.07f);
        button.GetComponent<Renderer>().material = CreateMaterial("Green Button", new Color(0.1f, 0.75f, 0.25f));

        LabInteractionObject heaterInteraction = baseObject.AddComponent<LabInteractionObject>();
        heaterInteraction.displayName = "Laboratory Heater";
        heaterInteraction.isHeater = true;
        heaterInteraction.processRenderer = heaterPlateRenderer;

        LabInteractionObject buttonInteraction = button.AddComponent<LabInteractionObject>();
        buttonInteraction.displayName = "Heater Button";
        buttonInteraction.isHeaterButton = true;
        buttonInteraction.linkedHeater = heaterInteraction;
        buttonInteraction.processRenderer = heaterPlateRenderer;
    }

    private void CreateInstructionPanel()
    {
        GameObject panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
        panel.name = "Interaction Instruction Panel";
        panel.transform.position = new Vector3(0f, 2.22f, 2.53f);
        panel.transform.localScale = new Vector3(2.5f, 0.38f, 0.03f);
        panel.GetComponent<Renderer>().material = CreateMaterial("Instruction Panel", new Color(0.15f, 0.18f, 0.2f));

        GameObject textObject = new GameObject("Interaction Instructions");
        TextMesh text = textObject.AddComponent<TextMesh>();
        text.text = "Click: select  |  Drag: move  |  Heater/E: on/off  |  Flask + H: heat";
        text.fontSize = 30;
        text.characterSize = 0.04f;
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        text.color = Color.white;
        textObject.transform.position = new Vector3(0f, 2.23f, 2.48f);
        textObject.transform.rotation = Quaternion.identity;

        GameObject statusObject = new GameObject("Interaction Status");
        TextMesh status = statusObject.AddComponent<TextMesh>();
        status.text = "Click an object to select it.";
        status.fontSize = 34;
        status.characterSize = 0.045f;
        status.anchor = TextAnchor.MiddleCenter;
        status.alignment = TextAlignment.Center;
        status.color = new Color(1f, 0.95f, 0.3f);
        statusObject.transform.position = new Vector3(0f, 1.88f, 2.48f);
        statusObject.transform.rotation = Quaternion.identity;
        LabInteractionObject.RegisterStatusText(status);
    }

    private void CreateInteractionController()
    {
        GameObject controller = new GameObject("Desktop Interaction Controller");
        controller.AddComponent<LabDesktopInteractionController>();
    }

    private void CreateLabel(string text, Vector3 position, Material material)
    {
        GameObject labelObject = new GameObject(text + " Label");
        TextMesh label = labelObject.AddComponent<TextMesh>();
        label.text = text;
        label.fontSize = 48;
        label.characterSize = 0.045f;
        label.anchor = TextAnchor.MiddleCenter;
        label.alignment = TextAlignment.Center;
        label.color = material.color;
        labelObject.transform.position = position;
        labelObject.transform.rotation = Quaternion.Euler(18f, 0f, 0f);
    }

    private void CreateCamera()
    {
        if (!XRSettings.isDeviceActive)
        {
            CreateDesktopPreviewCamera();
            CreateInactiveXrOriginRigIfAvailable();
            return;
        }

        Type xrOriginType = Type.GetType("Unity.XR.CoreUtils.XROrigin, Unity.XR.CoreUtils");
        if (xrOriginType != null)
        {
            CreateXrOriginCameraRig(xrOriginType, true);
            return;
        }

        CreateDesktopPreviewCamera();
    }

    private void CreateDesktopPreviewCamera()
    {
        GameObject cameraObject = new GameObject("Main Camera");
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 1.55f, -2.75f);
        cameraObject.transform.rotation = Quaternion.Euler(13f, 0f, 0f);
        camera.fieldOfView = 52f;
    }

    private void CreateInactiveXrOriginRigIfAvailable()
    {
        Type xrOriginType = Type.GetType("Unity.XR.CoreUtils.XROrigin, Unity.XR.CoreUtils");
        if (xrOriginType != null)
            CreateXrOriginCameraRig(xrOriginType, false);
    }

    private void CreateXrOriginCameraRig(Type xrOriginType, bool cameraIsMain)
    {
        GameObject xrOriginObject = new GameObject("XR Origin");
        xrOriginObject.transform.position = new Vector3(0f, 0f, -1.8f);
        Component xrOrigin = xrOriginObject.AddComponent(xrOriginType);

        GameObject cameraOffset = new GameObject("Camera Offset");
        cameraOffset.transform.SetParent(xrOriginObject.transform);
        cameraOffset.transform.localPosition = Vector3.zero;
        cameraOffset.transform.localRotation = Quaternion.identity;

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.transform.SetParent(cameraOffset.transform);
        cameraObject.transform.localPosition = new Vector3(0f, 1.65f, 0f);
        cameraObject.transform.localRotation = Quaternion.identity;
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.tag = cameraIsMain ? "MainCamera" : "Untagged";

        if (cameraIsMain)
        {
            AddOptionalComponent(cameraObject, "UnityEngine.InputSystem.XR.TrackedPoseDriver, Unity.InputSystem");
            AddOptionalComponent(cameraObject, "UnityEngine.SpatialTracking.TrackedPoseDriver, UnityEngine.SpatialTracking");
        }
        else
        {
            camera.enabled = false;
            xrOriginObject.SetActive(false);
        }

        SetMemberIfAvailable(xrOrigin, "Camera", camera);
        SetMemberIfAvailable(xrOrigin, "CameraFloorOffsetObject", cameraOffset);

        CreateVrController("Left Controller", cameraOffset.transform, new Vector3(-0.28f, 1.25f, 0.45f));
        CreateVrController("Right Controller", cameraOffset.transform, new Vector3(0.28f, 1.25f, 0.45f));
    }

    private void CreateVrController(string controllerName, Transform parent, Vector3 localPosition)
    {
        GameObject controller = new GameObject(controllerName);
        controller.transform.SetParent(parent);
        controller.transform.localPosition = localPosition;
        controller.transform.localRotation = Quaternion.identity;

        AddOptionalComponent(controller, "UnityEngine.XR.Interaction.Toolkit.ActionBasedController, Unity.XR.Interaction.Toolkit");
        AddOptionalComponent(controller, "UnityEngine.XR.Interaction.Toolkit.XRDirectInteractor, Unity.XR.Interaction.Toolkit");
        AddOptionalComponent(controller, "UnityEngine.XR.Interaction.Toolkit.XRRayInteractor, Unity.XR.Interaction.Toolkit");
        AddOptionalComponent(controller, "UnityEngine.XR.Interaction.Toolkit.XRInteractorLineVisual, Unity.XR.Interaction.Toolkit");
    }

    private void AddOptionalComponent(GameObject target, string typeName)
    {
        Type componentType = Type.GetType(typeName);
        if (componentType != null && target.GetComponent(componentType) == null)
            target.AddComponent(componentType);
    }

    private void SetMemberIfAvailable(Component component, string memberName, object value)
    {
        System.Reflection.PropertyInfo property = component.GetType().GetProperty(memberName);
        if (property != null && property.CanWrite)
        {
            property.SetValue(component, value, null);
            return;
        }

        System.Reflection.FieldInfo field = component.GetType().GetField(memberName);
        if (field != null)
            field.SetValue(component, value);
    }
}
