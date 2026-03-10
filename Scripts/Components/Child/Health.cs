using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Health:Stat
{
   
    [SerializeField]  private int Hp { get; set; }
    public int initialHp;


    void Start()
    {
        addHealth(initialHp);
    }
    public void removeHealth(int dmg)
    {
        Hp -=  dmg;
    }

    public void addHealth(int increase)
    {
        Hp +=  increase;
    }
}
