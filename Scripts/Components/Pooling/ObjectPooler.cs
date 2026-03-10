using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPooler : MonoBehaviour

{
    [SerializeField] private GameObject prefab;
   
    private Queue<GameObject> availableObjects = new Queue<GameObject>();

    public static ObjectPooler Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
        AddToPool(30);

    }

    public GameObject GetFromPool()
    {
        if(availableObjects.Count==0)
        {
            AddToPool(1);
        }
        return availableObjects.Dequeue();
    }


    private void AddToPool(int count)
    {
     
        for( int i = 0;i<count;i++)
        {

        
            GameObject gameObjectToPool = Instantiate(prefab);
           gameObjectToPool.transform.SetParent(this.transform);
            ReturnToPool(gameObjectToPool);
        gameObjectToPool.GetComponent<IPoolable>().Pool=this;
        }   

    }

    public void ReturnToPool(GameObject gameObjectToPool)
    {
        gameObjectToPool.SetActive(false);
        availableObjects.Enqueue(gameObjectToPool);
    }

 
}
