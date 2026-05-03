using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Screamer_ : MonoBehaviour
{

    public AudioSource _AudioSource;
    public AudioSource _AudioSource2;
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            _AudioSource.Play();

            Invoke("StopPlayAudio", 5);
        }

        if (other.tag == "Respawn")
        {
            _AudioSource2.Play();

            Invoke("StopPlayAudio2", 5);
        }

    }

    void StopPlayAudio()
    {
        _AudioSource.Stop();
    }
    void StopPlayAudio2()
    {
        _AudioSource2.Stop();
    }

}
