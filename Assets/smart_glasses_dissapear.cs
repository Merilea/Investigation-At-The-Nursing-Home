using System;
using Unity.VRTemplate;
using UnityEngine;

public class smart_glasses_dissapear : MonoBehaviour
{


    public void DestroyGlasses()
    {
        Destroy(gameObject, .5f);
    }

}
