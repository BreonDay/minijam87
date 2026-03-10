using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveCharacter : MonoBehaviour
{

   
    public Boundary _bounds;
    // Start is called before the first frame update
  
    private SpriteRenderer _sprite;
    [SerializeField] private Rigidbody2D _rb2d;
    private Vector3 offset;
    [SerializeField] private Vector3 _target;
    [SerializeField] private Vector3 _chaser;
    private LayerMask playerMask;
    public bool inRange;
    private float rotationStep;
    private float movementStep;
    public float distanceFromTarget;

    private float Distance;
    void Awake()
    {

        
        _sprite = GetComponent<SpriteRenderer>();
        offset = new Vector3(_sprite.bounds.extents.x * 2, _sprite.bounds.extents.y * 2, 0);
        //offset = new Vector3(0, _sprite.bounds.extents.y * 2, 0);


    }

    private void Start()
    {
        //playerMask = LayerMask.GetMask("Player");
    }
    // Update is called once per frame
    public void init(GameObject mover)
    {
        _rb2d = mover.GetComponent<Rigidbody2D>();
    }

    public void move(Vector3 Movement, float moveSpeed)

    {       
        var position = _rb2d.transform.position + Movement * Time.deltaTime * moveSpeed;
        _rb2d.MovePosition(position);       
        _bounds.ConstrainBounds(_rb2d, offset);
        //bounds.ConstrainBounds(this.transform);

    }


    public void moveTowards( Transform target, float moveSpeed,float rotationSpeed)
    {
        SetMovementVariables(target, moveSpeed);
        //LookAt2D(target, rotationSpeed);
        var position = Vector2.MoveTowards(_chaser, _target, movementStep);
        //Debug.Log(_chaser + "" + _target + "" + movementStep + "" + position);
        _rb2d.MovePosition(position);
        _bounds.ConstrainBounds(_rb2d, offset);
    }

    public float InRange()
    {
        return Distance;
    }

    public void moveInRange(Transform target, float moveSpeed, float rotationSpeed,float range)
    {
        SetMovementVariables(target, moveSpeed, rotationSpeed);
        Distance = Vector3.Distance(_target, _chaser);
       // LookAt2D(target, rotationSpeed);
        //Debug.Log(Distance);
        if (Distance>range)
        {
            moveTowards(target, moveSpeed,rotationSpeed);
        }
     
    }



    void LookAt2D(Transform target, float rotationSpeed)
    {
        SetMovementVariables(target, rotationSpeed);
        Vector3 LookDirection = _target - _chaser;
        float angle = Mathf.Atan2(LookDirection.y, LookDirection.x) * Mathf.Rad2Deg - 90f;
        Quaternion q = Quaternion.AngleAxis(angle, Vector3.forward);
        _rb2d.transform.rotation = Quaternion.Slerp(transform.rotation, q, Time.deltaTime * 5f);
    }

    void SetMovementVariables(Transform target=null, float moveSpeed=1,float rotationSpeed=1)
    {
        if (target==null)
        {
            target = this.transform;
        }
        _target = target.transform.position;
        _chaser = _rb2d.transform.position;
        movementStep = moveSpeed * Time.deltaTime;
        rotationStep = rotationSpeed * Time.deltaTime;

    }
}
