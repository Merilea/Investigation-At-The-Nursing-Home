using UnityEngine;

public class LanguageOptionToggle : MonoBehaviour
{
    public GameObject languageOptionCanvas; // Reference to the canvas


    private void Start()
    {
        bool isActive = languageOptionCanvas.activeSelf;
        languageOptionCanvas.SetActive(!isActive);
    }
    public void ToggleCanvas()
    {
        // Toggle the active state of the canvas
        if (languageOptionCanvas != null)
        {
            bool isActive = languageOptionCanvas.activeSelf;
            languageOptionCanvas.SetActive(!isActive);
        }
    }
}
