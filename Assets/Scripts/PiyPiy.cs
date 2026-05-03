using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PiyPiy : MonoBehaviour
{
    public Rigidbody _bullet;
    public Transform _attach;
    public int _power;
    public GameObject _Anima;
    private Animator _Animation;


    private void Start()
    {
        _Animation = _Anima.GetComponent<Animator>();
    }
    void Update()
    {
        
    }
    public void fire()
    {
        Rigidbody clone;
        clone = Instantiate(_bullet, _attach.position, transform.rotation);
        // Give the cloned object an initial velocity along the current
        // object's Z axis
        clone.velocity = transform.TransformDirection(Vector3.forward * _power);

        _Animation.Play("AnimForGun");


    }
}
