using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShooterPool : MonoBehaviour
{
    
    public GameObject _projetilePrefab;
    public float fireTolerance;
    public float fireRate;
    public float fireDelay;

    private void Start()
    {

    }

    private void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            Shoot();
        }
        if (fireDelay > 0)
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
        var proj = GenericShotPool.Instance.GetFromPool();
        proj.transform.position = this.transform.position;
        proj.transform.rotation = this.transform.rotation;
        proj.gameObject.SetActive(true);
    }

    void resetFireRate()
    {
        fireDelay = fireRate;
    }

}
