using UnityEngine;

public class DoorsOpening : MonoBehaviour
{

    [SerializeField] private Animator animator;
    [SerializeField] private GameObject door;
    private bool isBoolIdkHelpPlz = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnTriggerEnter(Collider other)
    {
        Debug.Log("Working " + other.gameObject.name);
        if (other.gameObject.name == "key_card")
        {
            animator.SetBool("isOpen", true);
            door.GetComponent<BoxCollider>().isTrigger = true;
        }
    }
}
