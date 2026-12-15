using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SafeAreaScript : MonoBehaviour
{
    public float pissTime,rotForce;
    public ParticleSystem ps,ps2;
    public bool a;
    public bool b;
    void Start()
    {
        if (!a)
        {

            if (b)
            {
                StartCoroutine(vv());
            }
            else
            {
                GameObject.Find("Char").GetComponent<RespawnScript>().AddPos(transform);
            }
            
        }
       
    }

    IEnumerator vv()
    {
        yield return new WaitForSeconds(0.1f);
        GameObject.Find("Char").GetComponent<RespawnScript>().AddPos(transform);
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, 0, rotForce*Time.deltaTime);
    }
    private void OnDisable()
    {
        GameObject.Find("Char").GetComponent<RespawnScript>().RemovePos(transform);
    }

}
