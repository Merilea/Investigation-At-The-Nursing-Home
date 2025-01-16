using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using System.Collections.Generic;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class PolaroidCamera : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public Camera captureCamera; // Camera to capture the photo
    public GameObject photoPrefab; // Prefab for the printed photo
    public Transform photoSlot; // Slot where the photo appears
    public int photoResolution = 256; // Resolution of the captured photo

    public InputActionReference TakePic;
    public bool CanTakePic = false;
    public XRSocketInteractor snapSocket;

    public Light flashLight; // The Point Light used for the flash
    public float flashIntensity = 10f; // The maximum intensity of the flash
    public float flashDuration = 0.2f; // Total duration of the flash effect

    private bool isTakingPhoto = false;
    void Update()
    {

        TakePic.action.started += ButtonPressed;
    }

    void ButtonPressed(InputAction.CallbackContext context)
    {
        if (CanTakePic)
        {
            StartCoroutine(TakePhoto());
        }
    }

    private IEnumerator TakePhoto()
    {
        isTakingPhoto = true;
        StartCoroutine(FlashRoutine());

        // Wait for the end of the frame to ensure everything is rendered
        yield return new WaitForEndOfFrame();

        // Create a RenderTexture to capture the photo
        RenderTexture renderTexture = new RenderTexture(photoResolution, photoResolution, 24);
        captureCamera.targetTexture = renderTexture;
        Texture2D photoTexture = new Texture2D(photoResolution, photoResolution, TextureFormat.RGB24, false);

        // Render the camera's view to the texture
        captureCamera.Render();

        // Read the pixels from the RenderTexture into the Texture2D
        RenderTexture.active = renderTexture;
        photoTexture.ReadPixels(new Rect(0, 0, photoResolution, photoResolution), 0, 0);
        photoTexture.Apply();

        // Reset the camera's target texture and clean up
        captureCamera.targetTexture = null;
        RenderTexture.active = null;
        Destroy(renderTexture);

        // Create the photo object
        GameObject photoObject = Instantiate(photoPrefab, photoSlot.position, photoSlot.rotation);
        Renderer photoRenderer = photoObject.GetComponent<Renderer>();
        if (photoRenderer != null)
        {
            Material material = new Material(photoRenderer.sharedMaterial);
            material.mainTexture = photoTexture;
            photoRenderer.sharedMaterial = material;
        }
        // If the photoSocket is assigned, place the photo into it
        if (snapSocket != null)
        {
            XRGrabInteractable grabInteractable = photoObject.GetComponent<XRGrabInteractable>();
            if (grabInteractable == null)
            {
                grabInteractable = photoObject.AddComponent<XRGrabInteractable>();
            }

            // Start interaction using the updated API
            snapSocket.StartManualInteraction(grabInteractable as IXRSelectInteractable);
        }

        isTakingPhoto = false;
    }
    private IEnumerator FlashRoutine()
    {
        float halfDuration = flashDuration / 2f;

        // Fade in
        for (float t = 0; t < halfDuration; t += Time.deltaTime)
        {
            flashLight.intensity = Mathf.Lerp(0, flashIntensity, t / halfDuration);
            yield return null;
        }

        // Ensure the light reaches full intensity
        flashLight.intensity = flashIntensity;

        // Fade out
        for (float t = 0; t < halfDuration; t += Time.deltaTime)
        {
            flashLight.intensity = Mathf.Lerp(flashIntensity, 0, t / halfDuration);
            yield return null;
        }

        // Ensure the light is completely off
        flashLight.intensity = 0;

    }
}
