using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CamFallowScript : MonoBehaviour
{
    public Transform Target;
    public float speed;
    Vector3 fal;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        fal = Target.position;
        fal.z = -10;
        transform.position= Vector3.Lerp(transform.position, fal, speed * Time.deltaTime);
    }
}
