using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit; // Import XR Interaction Toolkit

public class MenuController : MonoBehaviour
{
    public SkinnedMeshRenderer leftDoor; // Assign the left door
    public SkinnedMeshRenderer rightDoor; // Assign the right door
    public Collider leftDoorCollider; // Assign the collider for the left door
    public Collider rightDoorCollider; // Assign the collider for the right door
    public float openSpeed = 1f; // Speed to open doors

    public UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable button1Interactable; // Assign the first button (door)
    public UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable button2Interactable; // Assign the second button (settings)
    public UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable button3Interactable; // Assign the third button (quit)

    public GameObject settingsMenuCanvas; // Assign the settings menu Canvas in the Inspector

    private bool opening = false;

    void Start()
    {
        // Subscribe to the select events for all buttons
        button1Interactable.selectEntered.AddListener(OnButton1Pressed);
        button2Interactable.selectEntered.AddListener(OnButton2Pressed);
        button3Interactable.selectEntered.AddListener(OnButton3Pressed);
    }

    void Update()
    {
        // Handle door opening logic
        if (opening)
        {
            float currentWeight = Mathf.Lerp(leftDoor.GetBlendShapeWeight(0), 100f, Time.deltaTime * openSpeed);
            leftDoor.SetBlendShapeWeight(0, currentWeight);
            rightDoor.SetBlendShapeWeight(0, currentWeight);
            

            if (currentWeight >= 99.9f) // Doors fully opened
                opening = false;
        }
    }

    // Button 1: Open the doors
    private void OnButton1Pressed(SelectEnterEventArgs args)
    {
        OpenDoors();
    }

    // Button 2: Toggle the settings menu
    private void OnButton2Pressed(SelectEnterEventArgs args)
    {
        ToggleSettingsMenu();
    }

    // Button 3: Quit the game
    private void OnButton3Pressed(SelectEnterEventArgs args)
    {
        QuitGame();
    }

    // Method to open the doors
    public void OpenDoors()
    {
        opening = true;
        DisableDoorCollisions();
    }

    //disable door colliders
    private void DisableDoorCollisions()
    {
        if (leftDoorCollider != null) leftDoorCollider.enabled = false;
        if (rightDoorCollider != null) rightDoorCollider.enabled = false;
    }


    // Method to toggle the settings menu visibility
    public void ToggleSettingsMenu()
    {
        if (settingsMenuCanvas != null)
        {
            settingsMenuCanvas.SetActive(!settingsMenuCanvas.activeSelf);
        }
    }

    // Method to quit the game
    public void QuitGame()
    {
        Debug.Log("Quit Game"); // Logs for testing in the editor
        Application.Quit();
    }

    void OnDestroy()
    {
        // Unsubscribe from the select events to avoid memory leaks
        button1Interactable.selectEntered.RemoveListener(OnButton1Pressed);
        button2Interactable.selectEntered.RemoveListener(OnButton2Pressed);
        button3Interactable.selectEntered.RemoveListener(OnButton3Pressed);
    }
}
