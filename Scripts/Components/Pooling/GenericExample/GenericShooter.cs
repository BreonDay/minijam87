using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GenericShooter : MonoBehaviour
{

    [SerializeField] private AudioSource audioSource;
    public GameObject _projetilePrefab;
    
    public Stats PlayerStats;
    

    private float fireRate;
    public float fireDelay;

    private void Awake()
    {
        fireRate = fireDelay;
        if(GetComponent<AudioSource>())
        {
            audioSource = GetComponent<AudioSource>();
        }
        

        
    }
   

    private void Update()
    {
        Aim();
        if (Input.GetButtonDown("Fire1"))
        {
            Shoot();
        }
        if (fireDelay > 0)
        {
            fireDelay -= Time.deltaTime;
        }

    }

    void Aim()
    {
        Vector3 pos = PlayerStats.getLocation();
        Vector3 LookDirection = pos - this.transform.position;
        float angle = Mathf.Atan2(LookDirection.y, LookDirection.x) * Mathf.Rad2Deg - 90f;
        Quaternion q = Quaternion.AngleAxis(angle, Vector3.forward);
        this.transform.rotation = Quaternion.Slerp(transform.rotation, q, Time.deltaTime * 5f);
    }

    public void TryShot()
    {
        
        Shoot();
    }


    void Shoot()
    {
        //Debug.Log("test");
        if (fireDelay <= 0)
        {
            //Debug.Log("test2");
            audioSource.Play();
            TakeFromObjectPool();
            resetFireRate();

        }

    }

    void TakeFromObjectPool()
    {
        var proj = GenericShotPool.Instance.GetFromPool();
        Physics2D.IgnoreCollision(GetComponentInParent<Collider2D>(), proj.GetComponent<Collider2D>());
        //Physics2D.IgnoreCollision(this.GetComponent<Collider2D>(), proj.GetComponent<Collider2D>());
        proj.transform.position = this.transform.position;
        proj.transform.rotation = this.transform.rotation;
       // proj.SetWhoFiredMe(this.gameObject);
       // proj.transform.position = firePoint.position;
       // proj.transform.rotation = firePoint.rotation;
        proj.gameObject.SetActive(true);
    }

    void resetFireRate()
    {
        fireDelay = fireRate;
    }
}


