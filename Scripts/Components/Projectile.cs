using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour,IPoolable
{
    public int damage;
    private Transform _firePoint;
    private GameObject whoFiredMe;
    [SerializeField]  public float moveSpeed;
    [SerializeField] private float lifeTime;
    Rigidbody2D rb2d;

    private ObjectPooler internalPool;
    public ObjectPooler Pool
    {
        get
        {
            return internalPool;
        }
        set
        {
            if (internalPool == null)
            {
                internalPool = value;
            }
            else
            {
                throw new System.Exception("This pool should only be set once");
            }
        }

    }

    public void SetWhoFiredMe(GameObject parent)
    {
        whoFiredMe = parent;
    }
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
           internalPool.ReturnToPool(this.gameObject);
            
            //Destroy(this.gameObject);
        }
    }
    private void FixedUpdate()
    {       
        Move();
    }
    private void Move()
    {
        
        rb2d.MovePosition(rb2d.transform.position+ this.transform.TransformDirection(Vector3.up)*Time.deltaTime*moveSpeed);
        
    }
    private void OnTriggerEnter2D(Collider2D other)
    {

        //Debug.Log("trigger" + other.tag);
        if (other.CompareTag("Player"))
        {

            //Destroy(this.gameObject);
            internalPool.ReturnToPool(this.gameObject);
        }
        if (other.CompareTag("Breakable")&& other.gameObject!=whoFiredMe)
        {
           // Debug.Log("hit");
            internalPool.ReturnToPool(this.gameObject);
            other.GetComponent<Breakable>().TakeDamage(damage);
            //Destroy(this.gameObject);
        }
    }
    //private void OnCollisionEnter2D(Collision2D collision)
    //{
    //    GameObject other = collision.gameObject;
    //    Debug.Log("" + other.tag);
    //    if (other.CompareTag("Player"))
    //    {

    //        Destroy(this.gameObject);
    //    }
    //    if (other.CompareTag("Breakable"))
    //    {
    //        Debug.Log("hit");
    //        Destroy(this.gameObject);
    //    }
    //}
 
}
