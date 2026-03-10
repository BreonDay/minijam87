using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Stats", menuName = "CustomSO/Stats")]
public class Stats :ScriptableObject
{
    public List<Stat> stats;
    public int initialHp;
    public int currentHp;
    public int initialMoney;
    public int currentMoney;
    public float currentMoveSpeed;
    public float initialMoveSpeed;
    public float currentScore;
    public float initialScore;
    public Vector3 location = new Vector3(0,0,0);

   public Vector3 getLocation()
    {
        return location;
    }
    public void SetLocation(Vector3 pos)
    {
        location = pos;
    }
    public void init()
    {
        currentHp = initialHp;
        currentMoney = initialMoney;
        currentMoveSpeed = initialMoveSpeed;
        currentScore = 0;
    }

    public void SetMoney(int change)
    {
        if (change>0)
        {
            addToScore(change);
        }
        currentMoney = currentMoney + change;
    }

    public void addToScore(int change)
    {
        currentScore = currentScore + change;
    }

    public void ModifyHealth(int change)
    {
        currentHp =currentHp+ change;
    }

}
