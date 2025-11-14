using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityStandardAssets.Characters.FirstPerson;
using YTTL;

public class YTTLai : MonoBehaviour
{
    public float CurSpeed = 0;
    public float targetSpeed = 20f;
    public float accelerationTime = 7f;
    private float speedTimer = 0f;
    void OnEnable()
    {
        AudioSource source = GetComponent<AudioSource>();
        source.Play();
    }

    void Update()
    {
        speedTimer += Time.deltaTime;
        float t = Mathf.Clamp01(speedTimer / accelerationTime);
        CurSpeed = Mathf.Lerp(5, targetSpeed, t * t);
        transform.LookAt(GameObject.FindWithTag("Player").transform);
        transform.position += transform.forward * CurSpeed * Time.deltaTime;
    }
    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<FirstPersonController>().Morir();
            YTTL.YTTL.Instance.Reset();
            Destroy(gameObject);
        }
    }
}
