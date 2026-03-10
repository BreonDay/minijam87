using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{

    public List<Enemy> _enemies;
    public List<Breakable> _breakables;
    public Transform playerTransform;
    public Enemy test;
    public Boundary _spawnBoundary;
    public float timeTillNextSpawn;
    private float maxTimeBetweenSpawns;
    private Vector3 spawnPoint;
    
    // Start is called before the first frame update
    private void Start()
    {
        maxTimeBetweenSpawns = timeTillNextSpawn;
        playerTransform = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
    }

    // Update is called once per frame
    void Update()
    {
       
        SpawnSomething();
    }

    public void SpawnSomething()
    {
        
             
        if (timeTillNextSpawn<=0)
        {
            int spawnTable = Random.Range(1, 3);
            spawnPoint = SetSpawnPoint();
            switch(spawnTable)
            {
                case 0:
                    SpawnTreasure();
                    break;
                case 1:
                    SpawnBreakable();
                    break;
                case 2:
                    SpawnEnemy();
                    break;
                default:
                    //Debug.Log("No match found");
                    ResetSpawnTime();
                    break;
            }

        }
        timeTillNextSpawn -= Time.deltaTime;
       
    }

    Vector3 SetSpawnPoint()
    {
        float offsetX = Random.Range(_spawnBoundary.getBottomXBound(), _spawnBoundary.getTopXBound());
        float offsetY = Random.Range(_spawnBoundary.getBottomYBound(), _spawnBoundary.getTopYBound());
        float offsetZ = Random.Range(-0, 0);
        Vector3 spawnPoint = new Vector3(offsetX, offsetY, offsetZ);
        return  spawnPoint;
    }
    void SpawnBreakable()
    {
       int listposition= Random.Range(0, _breakables.Count);
      //  Debug.Log("Spawning Breakable");
        var clone = Instantiate(_breakables[listposition], spawnPoint, Quaternion.identity);
        clone.transform.SetParent(this.transform);
        ResetSpawnTime();

    }
    void SpawnTreasure()
    {
       // Debug.Log("Spawning Treasure");
        ResetSpawnTime();

    }
    void SpawnEnemy()
    {
       
        if(playerTransform)
        {
          //  Debug.Log("Spawning Enemy");
            var clone = Instantiate(test, spawnPoint, Quaternion.identity);
            //var clone2 = ObjectPooler.Instance.GetFromPool();
            clone.transform.SetParent(this.transform);
            clone.Init(playerTransform);
            
            //clone2.Init(playerTransform);

            ResetSpawnTime();
        }
        
    }

    private void ResetSpawnTime()
    {
        timeTillNextSpawn = maxTimeBetweenSpawns;
    }
    void SpawnPowerup()
    {

    }
}
