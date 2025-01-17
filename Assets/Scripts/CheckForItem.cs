using UnityEngine;
using UnityEngine.InputSystem;

public class CheckForItem : MonoBehaviour
{
    public PolaroidCamera polaroidCamera;
    public InputActionReference primaryButtonAction; // Input Action for the primary button
    public GameObject[] xrCanvasPrefabs; // Array of prefabs for XR Canvases based on ItemID

    private GameObject spawnedCanvas; // Tracks the currently spawned XR Canvas
    private bool isCanvasSpawned = false; // Tracks if the XR Canvas is spawned
    private GameObject currentTechObject; // The current "Tech" object in the trigger
    private bool CanSpawn = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Camera")
        {
            if (polaroidCamera != null)
            {
                polaroidCamera.CanTakePic = true; // Set the CanTakePic bool to true
                Debug.Log("Camera detected! CanTakePic set to true.");
            }
        }

        if (other.gameObject.tag == "Tech")
        {
            CanSpawn = true;
            currentTechObject = other.gameObject;
            Debug.Log("Tech object entered trigger.");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Camera")
        {
            if (polaroidCamera != null)
            {
                polaroidCamera.CanTakePic = false; // Set the CanTakePic bool to false
                Debug.Log("Camera exited! CanTakePic set to false.");
            }
        }

        if (other.gameObject.tag == "Tech")
        {
            CanSpawn = false;
            currentTechObject = null;
            Debug.Log("Tech object exited trigger.");
        }
    }

    private void Update()
    {
        if (primaryButtonAction.action.WasPressedThisFrame() && CanSpawn)
        {
            // If the canvas is not already spawned, spawn it
            if (!isCanvasSpawned)
            {
                SpawnXRCanvas();
            }
            else
            {
                // Otherwise, destroy the spawned canvas
                DestroyXRCanvas();
            }
        }
    }

    private void SpawnXRCanvas()
    {
        if (xrCanvasPrefabs != null && currentTechObject != null)
        {
            // Get the ItemID from the ID script on the Tech object
            ID techID = currentTechObject.GetComponent<ID>();
            if (techID != null)
            {
                // Get the canvas prefab based on the ItemID
                int itemID = techID.ItemID;

                // Make sure the itemID is within the bounds of the available prefabs
                if (itemID >= 0 && itemID < xrCanvasPrefabs.Length)
                {
                    // Get the position near the Tech object (you can adjust this offset)
                    Vector3 spawnPosition = currentTechObject.transform.position + new Vector3(0, 0.4f, 0); // Offset as needed

                    spawnedCanvas = Instantiate(xrCanvasPrefabs[itemID], spawnPosition, Quaternion.identity);
                    Transform playerTransform = Camera.main.transform; // Get the main camera's transform (assumes the camera represents the player)
                    if (playerTransform != null)
                    {
                        Vector3 directionToPlayer = (playerTransform.position - spawnedCanvas.transform.position).normalized;
                        Quaternion lookRotation = Quaternion.LookRotation(directionToPlayer);
                        spawnedCanvas.transform.rotation = lookRotation * Quaternion.Euler(0, 180, 0);
                    }
                    isCanvasSpawned = true;
                    Debug.Log($"XR Canvas spawned near Tech object with ItemID {itemID}.");
                }
                else
                {
                    Debug.LogWarning($"Invalid ItemID ({itemID}) for Tech object. No canvas spawned.");
                }
            }
            else
            {
                Debug.LogWarning("ID script not found on Tech object.");
            }
        }
        else
        {
            Debug.LogWarning("XR Canvas prefabs or Tech object is not assigned!");
        }
    }

    private void DestroyXRCanvas()
    {
        if (spawnedCanvas != null)
        {
            Destroy(spawnedCanvas);
            spawnedCanvas = null;
            isCanvasSpawned = false;
            Debug.Log("XR Canvas destroyed.");
        }
    }
}