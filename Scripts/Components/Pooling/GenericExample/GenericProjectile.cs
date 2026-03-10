using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GenericProjectile : MonoBehaviour
{
    public int damage;
    private Transform _firePoint;
    private GameObject whoFiredMe;
    [SerializeField] public float moveSpeed;
    [SerializeField] private float lifeTime;
    Rigidbody2D rb2d;

   
    private void OnEnable()
    {
        lifeTime = 12 / moveSpeed;

    }
    private void Start()
    {
        rb2d = this.GetComponent<Rigidbody2D>();

    }

    private void Update()
    {
        timeOut();
    }
    void timeOut()
    {
        lifeTime -= Time.deltaTime;
        if (lifeTime <= 0)
        {

            GenericShotPool.Instance.ReturnToPool(this);
            //Destroy(this.gameObject);
        }
    }
    private void FixedUpdate()
    {
        Move();
    }
    public void SetWhoFiredMe(GameObject parent)
    {
        whoFiredMe = parent;
    }
    private void Move()
    {

        rb2d.MovePosition(rb2d.transform.position + transform.TransformDirection(Vector3.up) * Time.deltaTime * moveSpeed);

    }
    private void OnTriggerEnter2D(Collider2D other)
    {

        //Debug.Log("trigger" + other.tag);
        if (other.CompareTag("Player"))
        {

            //Destroy(this.gameObject);
            GenericShotPool.Instance.ReturnToPool(this);
            other.GetComponent<Player>().TakeDamage(damage);
        }
        if (other.CompareTag("Breakable"))
        {
            //Debug.Log("hit");
            GenericShotPool.Instance.ReturnToPool(this);
            other.GetComponent<Breakable>().TakeDamage(damage);
           
        }
       
        if (other.CompareTag("Enemy"))
        {

            //Destroy(this.gameObject);
            GenericShotPool.Instance.ReturnToPool(this);
            other.GetComponent<Breakable>().TakeDamage(damage);
        }

    }
    

}
