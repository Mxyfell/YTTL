using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookTo : MonoBehaviour
{
    void Start()
    {

    }

    void Update()
    {
        transform.LookAt(GameObject.FindWithTag("Player").transform);
    }
}
