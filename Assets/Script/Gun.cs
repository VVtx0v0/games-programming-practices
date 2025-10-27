using UnityEngine;

public class Gun : MonoBehaviour
{
    [Header("Bullet")]
    public BulletSpeed bulletprefab; 
    public Transform Firepos;
    [Header("FireCooldown")]
    public float cdTime,_cdTimer;


    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        Instantiate(bulletprefab,transform.position,Quaternion.identity);

    }
    void Fire()
    {
        if (_cdTimer <= 0)
        {

        }
    }
}
