using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    private Vector3 _Movement;
    public float moveSpeed;
    private MoveCharacter mover;
    private Rigidbody2D rb2D;
    public Stats playerStats;
    public float rollCoolDown;
    public float maxRollCoolDown;
    public float iFrameDuration;
    public float rollIFrameDuration;
    public float hurtIFrameDuration;


    // turn the string name of the animator to an int for faster comparisons
     int hashIsWalking= Animator.StringToHash("isWalking");
     int hashHit = Animator.StringToHash("Hit");
     int hashRoll = Animator.StringToHash("Roll");
   
    [SerializeField, HideInInspector] Animator animator;
    // Start is called before the first frame update
    void Start()
    {
        playerStats.SetLocation(this.transform.position);
        //Debug.Log(hashIsWalking);
        animator = GetComponent<Animator>();
        rb2D = GetComponent<Rigidbody2D>(); 
        mover = GetComponent<MoveCharacter>();
        mover.init(this.gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        playerStats.SetLocation(this.transform.position);
        HandleCoolDowns();
        HandleMovement();

        
    }

    private void HandleCoolDowns()
    {
        if (iFrameDuration > 0)
        {
            iFrameDuration -= Time.deltaTime;
        }
        if(rollCoolDown>0)
        {
            rollCoolDown -= Time.deltaTime;
        }
    }

    public void TakeDamage(int Damage)
    {
        if(iFrameDuration<=0)
        {
            playerStats.ModifyHealth(-Damage);
            animator.SetTrigger(hashHit);
            ResetIFrames(hurtIFrameDuration);
        }
        
        //maybe raise a gameover event or set the scene here

    }
    private void HandleMovement()
    {
        _Movement = new Vector3(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"), 0);
       
        if (_Movement != Vector3.zero)
        {
            if (_Movement.x>0)
            {
                      
                float angle = 0;
                Quaternion q = Quaternion.AngleAxis(angle, Vector3.up);
                rb2D.transform.rotation = Quaternion.Slerp(transform.rotation, q, Time.deltaTime * 5f);
            }
            if(_Movement.x<0)
            {
                float angle = -180;
                Quaternion q = Quaternion.AngleAxis(angle, Vector3.up);
                rb2D.transform.rotation = Quaternion.Slerp(transform.rotation, q, Time.deltaTime * 5f);
            }
                //Debug.Log("true");
                animator.SetBool(hashIsWalking, true);
        }
        else
        {
            animator.SetBool(hashIsWalking, false);
        }
        if (Input.GetAxis("Jump")>0&&rollCoolDown<=0)
        {
            animator.SetTrigger(hashRoll);
            ResetIFrames(rollIFrameDuration);
            ResetRollCoolDown(maxRollCoolDown);
        }

        mover.move(_Movement, playerStats.currentMoveSpeed);
    }
    private void ResetIFrames(float duration)
    {
        iFrameDuration = duration;
    }
    private void ResetRollCoolDown(float duration)
    {
        rollCoolDown = duration;
    }
}
