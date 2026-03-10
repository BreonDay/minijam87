using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Drop:MonoBehaviour
{
    public Stats playerStats;
    public float lifeTime;

    private void Update()
    {
        lifeTime -= Time.deltaTime;
        if (lifeTime == 0)
        {
            Destroy(this.gameObject);
        }
    }
    //Start is called before the first frame update
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            //Debug.Log("picked up" + this.gameObject.name);
            pickedUp();
        }
        
    }

    public abstract void pickedUp();

}
