using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Pickup : MonoBehaviour
{
    public Stats playerStats;
    public Drop itemDrop;
    // Start is called before the first frame update
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Debug.Log("picked up"+ this.gameObject.name);
        pickedUp();
    }

    public abstract void pickedUp();
   
}
