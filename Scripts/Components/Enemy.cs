using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class Enemy : Breakable
{

    
    public Transform target;
    public float moveSpeed;
    public float rotationSpeed;
    public float attackRange;
    public int collisionDmg;
    private MoveCharacter _moveEnemy;
    private GenericShooter Gun;
    private Rigidbody2D _rb2d;
    
    // Start is called before the first frame update
    void Awake()
    {
        _moveEnemy = GetComponent<MoveCharacter>();
        Gun = GetComponentInChildren<GenericShooter>();
        _rb2d = this.GetComponent<Rigidbody2D>();
        _moveEnemy.init(this.gameObject);
    }

    public void Init(Transform _target)
    {
        target = _target;
   
    }

    // Update is called once per frame
    void Update()
    {
        //aim();
        var Range = _moveEnemy.InRange();
        if(Range<=attackRange)
        {

            Gun.TryShot();
        }
    }

    //void aim()
    //{
    //    LookAt2D(target, rotationSpeed);
    //}
    void LookAt2D(Transform target, float rotationSpeed)
    {
       
        Vector3 LookDirection = target.position - Gun.transform.position;
        float angle = Mathf.Atan2(LookDirection.y, LookDirection.x) * Mathf.Rad2Deg - 90f;
        Quaternion q = Quaternion.AngleAxis(angle, Vector3.forward);
        Gun.transform.rotation = Quaternion.Slerp(Gun.transform.rotation, q, Time.deltaTime * 5f);
    }
    //private void SetTarget()
    //{
    //    Physics2D.OverlapCircle(this.transform.position, attackRange, playerMask);
    // physics2d.circlecast
    //}
    private void ResetTarget()
    {
        
    }
    private void FixedUpdate()
    {
        //_moveEnemy.moveTowards(target, moveSpeed, rotationSpeed);
        _moveEnemy.moveInRange(target, moveSpeed, rotationSpeed, attackRange);
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        
       // Debug.Log("" + other.tag);
        if (other.CompareTag("Player"))
        {
           // Debug.Log("i died");
            Destroy(this.gameObject);
            other.GetComponent<Player>().TakeDamage(collisionDmg);
        }
    }


  

    
}
