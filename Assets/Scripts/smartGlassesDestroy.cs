using UnityEngine;

public class smartGlassesDestroy : MonoBehaviour
{
    public void DestroyGlasses()
    {
        Destroy(gameObject, .5f);
    }
}
