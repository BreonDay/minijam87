using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Breakable : MonoBehaviour
{
    public float dropPercentChance;
    public float initialHp;
    private float currentHp;
    public List<Drop> drops;
    public List<Pickup> pickups;
    public Stats playerStats;
    public int value;
    protected Rigidbody2D rb2d;


    //public 
    //rarity which affects drop table
    //powerup chance

    private void Awake()
    {
        currentHp = initialHp;
        //maybe also include time
        //gemCostToOpen = rarity * baseCost;
    }

    protected void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
    }


    public void TakeDamage(int damageReceived)
    {

        currentHp = currentHp - damageReceived;
       // Debug.Log(currentHp);
        // play a hurt animation
        //change sprite based on current hp
        if (currentHp <= 0)
        {
            playerStats.addToScore(value);
            DropItem();
            Destroy(this.gameObject);
        }
    }


    protected void DropItem()
    {

        if (dropPercentChance >= Random.Range(0f, 100f))
        {
            int dropListPosition = Random.Range(0, drops.Count);
            var clone = Instantiate(drops[dropListPosition], this.transform.position, Quaternion.identity);
        }
    }

}
