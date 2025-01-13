using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit; // Import XR Interaction Toolkit

public class ElevatorDoorController : MonoBehaviour
{
    public SkinnedMeshRenderer leftDoor; // Assign the left door
    public SkinnedMeshRenderer rightDoor; // Assign the right door
    public float openSpeed = 1f; // Speed to open doors
    public UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable cubeInteractable; // Assign the cube interactable in the Inspector

    private bool opening = false;

    void Start()
    {
        // Subscribe to the select event on the interactable cube
        cubeInteractable.selectEntered.AddListener(OnCubePressed);
    }

    void Update()
    {
        if (opening)
        {
            float currentWeight = Mathf.Lerp(leftDoor.GetBlendShapeWeight(0), 100f, Time.deltaTime * openSpeed);
            leftDoor.SetBlendShapeWeight(0, currentWeight);
            rightDoor.SetBlendShapeWeight(0, currentWeight);

            if (currentWeight >= 99.9f) // Doors fully opened
                opening = false;
        }
    }

    private void OnCubePressed(SelectEnterEventArgs args)
    {
        OpenDoors(); // Trigger door opening when the cube is "pressed" or selected
    }

    public void OpenDoors()
    {
        opening = true;
    }

    private void OnDestroy()
    {
        // Unsubscribe to avoid memory leaks
        cubeInteractable.selectEntered.RemoveListener(OnCubePressed);
    }
}
