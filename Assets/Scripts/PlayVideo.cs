using UnityEngine;
using UnityEngine.Video;
public class PlayVideo : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public VideoPlayer videoPlayer; // Reference to the VideoPlayer component
    public bool stopOnExit = true;  // Option to stop the video when the player exits the trigger box

    private bool hasbeenplayed = false;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (videoPlayer != null)
            {
                if (!hasbeenplayed)
                {
                    videoPlayer.Play(); // Play the video
                    Debug.Log("Player entered trigger. Playing video.");
                    hasbeenplayed = true;
                }
            }
            else
            {
                Debug.LogWarning("VideoPlayer is not assigned in the inspector!");
            }
        }
    }

    public void Replay()
    {
        hasbeenplayed = false;
        if (videoPlayer != null)
        {
            if (!hasbeenplayed)
            {
                videoPlayer.Play(); // Play the video
                Debug.Log("Player entered trigger. Playing video.");
                hasbeenplayed = true;
            }
        }
        else
        {
            Debug.LogWarning("VideoPlayer is not assigned in the inspector!");
        }

    }
}
