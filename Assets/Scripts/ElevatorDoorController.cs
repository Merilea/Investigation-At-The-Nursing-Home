using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit; // Import XR Interaction Toolkit

public class MenuController : MonoBehaviour
{
    public SkinnedMeshRenderer leftDoor; // Assign the left door
    public SkinnedMeshRenderer rightDoor; // Assign the right door
    public Collider leftDoorCollider; // Assign the collider for the left door
    public Collider rightDoorCollider; // Assign the collider for the right door
    public float openSpeed = 1f; // Speed to open doors

    private bool opening = false;

    public AudioSource elevator;
    public AudioSource elevatorMusic;
    public AudioSource backgroundMusic;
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
    public void OpenDoors()
    {
        opening = true;
        elevator.Play();
        elevatorMusic.Stop();
        backgroundMusic.Play();
        DisableDoorCollisions();
    }

    //disable door colliders
    private void DisableDoorCollisions()
    {
        if (leftDoorCollider != null) leftDoorCollider.enabled = false;
        if (rightDoorCollider != null) rightDoorCollider.enabled = false;
    }

    // Method to quit the game
    public void QuitGame()
    {
        Debug.Log("Quit Game"); // Logs for testing in the editor
        Application.Quit();
    }

    void OnDestroy()
    {

    }
}
