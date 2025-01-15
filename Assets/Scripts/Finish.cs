using UnityEngine;
using UnityEngine.UI;

public class Finish : MonoBehaviour
{
    private GameObject currentTechObject;
    public Button FinishButton;

    private bool InsideTrigger = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnTriggerEnter(Collider other)
    {

        if (other.gameObject.tag == "Tech")
        {

            currentTechObject = other.gameObject;
            Debug.Log("Tech object entered trigger.");
            InsideTrigger = true;

        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Tech")
        {
            currentTechObject = null;
            Debug.Log("Tech object exited trigger.");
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
                }
                else
                {
                    Debug.Log("Ýou lost you idiot!");
                }
            }
        }
    }
}
