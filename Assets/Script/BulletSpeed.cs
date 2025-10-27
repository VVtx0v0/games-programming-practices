using UnityEngine;

public class BulletSpeed : MonoBehaviour
{
    Rigidbody rb;
    float speed=10;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb= GetComponent<Rigidbody>();
        rb.linearVelocity = transform.forward * speed;

    }

    // Update is called once per frame
    void Update()
    {
       rb.linearVelocity= transform.forward*speed;
    }
}
