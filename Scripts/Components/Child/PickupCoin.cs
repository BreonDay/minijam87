using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickupCoin : Pickup
{
    public int value;
    public override void pickedUp()
    {
        //TODO play a sound and replace with object pooling
        playerStats.SetMoney(value);
        Destroy(this.gameObject);
    }
}

    

