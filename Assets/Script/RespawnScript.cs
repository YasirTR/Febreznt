using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RespawnScript : MonoBehaviour
{
    public List< Transform> Point;
    public GameObject Char;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
  
    public void reSpan()
    {
        for (int i = Point.Count - 1; i >= 0; i--)
        {
            if (Point[i] != null)
            {
                Char.transform.position = Point[i].position;
                break;
            }
            else
            {
                Point.RemoveAt(i);
            }
        }

    }

    public void AddPos(Transform pos)
    {
        Point.Add(pos);
    }
    public void RemovePos(Transform pos)
    {
        Point.Remove(pos);
    }
}
