using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shooter : MonoBehaviour
{
    public Transform _firePoint;
    public GameObject _projetilePrefab;
    public float fireTolerance;
    public float fireRate;
    public float fireDelay;

    private void Start()
    {
        
    }

    private void Update()
    {
        if(Input.GetButtonDown("Fire1"))
        {
            Shoot();
        }
        if(fireDelay>0)
        {
            fireDelay -= Time.deltaTime;
        }
       
    }

    void Shoot()
    {
        if (fireDelay <= 0)
        {
            TakeFromObjectPool();
            //GameObject projectile = Instantiate(_projetilePrefab, _firePoint.position, _firePoint.rotation);
            resetFireRate();
            
        }
       
    }

    void TakeFromObjectPool()
    {
        var proj = ObjectPooler.Instance.GetFromPool();
        proj.transform.position = _firePoint.position;
        proj.transform.rotation = _firePoint.rotation;
        proj.gameObject.SetActive(true);
    }

    void resetFireRate()
    {
        fireDelay = fireRate;
    }



}
