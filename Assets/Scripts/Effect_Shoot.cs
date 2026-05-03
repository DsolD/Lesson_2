using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Effect_Shoot : MonoBehaviour
{
    public GameObject splash;

    // Start is called before the first frame update
    void Start()
    {
        splash.SetActive(false);
       
    }

    private void OnTriggerEnter(Collider other)
    {
        splash.SetActive(true);
        Invoke("_SetDeactive", 0.2f);
    }

    public void _SetDeactive()
    {
        splash.SetActive(false);
    }

}
