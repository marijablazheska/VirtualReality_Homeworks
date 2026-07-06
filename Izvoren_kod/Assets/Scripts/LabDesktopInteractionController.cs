using UnityEngine;

public class LabDesktopInteractionController : MonoBehaviour
{
    private LabInteractionObject draggedObject;

    private void Update()
    {
        if (Camera.main == null)
            return;

        if (Input.GetMouseButtonDown(0))
            HandleClick();

        if (Input.GetMouseButton(0) && draggedObject != null)
            draggedObject.DragSelectedObject();

        if (Input.GetMouseButtonUp(0))
            draggedObject = null;

        if (Input.GetKeyDown(KeyCode.E))
            LabInteractionObject.ToggleSelectedHeater();

        if (Input.GetKeyDown(KeyCode.H))
            LabInteractionObject.HeatSelectedMaterial();
    }

    private void HandleClick()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (!Physics.Raycast(ray, out hit, 30f))
            return;

        LabInteractionObject interaction = hit.collider.GetComponentInParent<LabInteractionObject>();
        if (interaction == null)
            interaction = hit.collider.GetComponent<LabInteractionObject>();

        if (interaction == null)
            return;

        interaction.SelectObject();

        if (interaction.isHeater || interaction.isHeaterButton)
        {
            interaction.ToggleHeater();
            return;
        }

        if (interaction.canBeGrabbed)
        {
            interaction.BeginDesktopDrag();
            draggedObject = interaction;
        }
    }
}
