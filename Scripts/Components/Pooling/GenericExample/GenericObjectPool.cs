using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class GenericObjectPool<T> : MonoBehaviour where T:Component
{

    [SerializeField] private T prefab;

    private Queue<T> availableObjects = new Queue<T>();

    public static GenericObjectPool<T> Instance { get; private set; }

    private void Awake()
    {
        Instance = this;

    }

    public T GetFromPool()
    {
        if (availableObjects.Count == 0)
        {
            AddToPool(1);
        }
        return availableObjects.Dequeue();
    }


    private void AddToPool(int count)
    {

        var gameObjectToPool = GameObject.Instantiate(prefab);
        gameObjectToPool.transform.SetParent(this.transform);
        ReturnToPool(gameObjectToPool);


    }

    public void ReturnToPool(T ObjectToPool)
    {
        ObjectToPool.gameObject.SetActive(false);
        availableObjects.Enqueue(ObjectToPool);
    }
}
