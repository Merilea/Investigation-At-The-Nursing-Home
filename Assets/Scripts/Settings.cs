using UnityEngine;
uusing UnityEngine;

public class LanguageOptionToggle : MonoBehaviour
{
    public GameObject languageOptionCanvas; // Reference to the canvas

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
