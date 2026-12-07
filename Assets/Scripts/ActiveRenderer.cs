using UnityEngine;

public class ActiveRenderer : MonoBehaviour
{
    Renderer myRenderer;

    void Start()
    {
        myRenderer = GetComponent<Renderer>();
        if(myRenderer != null)
            myRenderer.enabled = true;
    }


    void Update()
    {
        
    }
}
