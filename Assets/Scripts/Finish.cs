using UnityEngine;
using UnityEngine.UI;

public class Finish : MonoBehaviour
{
    private GameObject currentTechObject;
    public Button FinishButton;

    private bool InsideTrigger = false;

    public GameObject winParticlePrefab; // Add a reference to the particle prefab
    public Transform particleSpawnPoint; // Optional: Specify where the particle should spawn

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter(Collider other)
    {

        if (other.gameObject.tag == "Suspect")
        {

            currentTechObject = other.gameObject;
            Debug.Log("Suspect object entered trigger.");
            InsideTrigger = true;

        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Suspect")
        {
            currentTechObject = null;
            Debug.Log("Suspect object exited trigger.");
            InsideTrigger = false;
        }
    }

    void Start()
    {
        Button btn = FinishButton.GetComponent<Button>();
        btn.onClick.AddListener(TaskOnClick);
    }

    public void TaskOnClick()
    {
        Debug.Log("You have clicked the button!");
        if (currentTechObject != null && InsideTrigger == true)
        {
            ID techID = currentTechObject.GetComponent<ID>();
            if (techID != null)
            {
                // Get the canvas prefab based on the ItemID
                int itemID = techID.ItemID;
                if (itemID == 2)
                {
                    Debug.Log("You Won");
                    // Spawn the particle effect
                    if (winParticlePrefab != null)
                    {
                        Vector3 spawnPosition = particleSpawnPoint != null ? particleSpawnPoint.position : currentTechObject.transform.position;
                        Instantiate(winParticlePrefab, spawnPosition, Quaternion.identity);
                    }
                }
                else
                {
                    Debug.Log("You lost you idiot!");
                }
            }
        }
    }
}
