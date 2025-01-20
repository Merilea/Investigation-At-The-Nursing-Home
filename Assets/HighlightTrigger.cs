using HighlightPlus;
using UnityEngine;

public class HighlightTrigger : MonoBehaviour
{
    public HighlightEffect highlightEffect;
    private void OnTriggerEnter(Collider other)
    {
        // Check if the object has the HighlightEffect script
        HighlightEffect highlightEffect = other.GetComponent<HighlightEffect>();
        if (highlightEffect != null)
        {
            // Turn on the highlight
            highlightEffect._highlighted = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // Check if the object has the HighlightEffect script
        HighlightEffect highlightEffect = other.GetComponent<HighlightEffect>();
        if (highlightEffect != null)
        {
            // Turn off the highlight
            highlightEffect._highlighted = false;
        }
    }
}
