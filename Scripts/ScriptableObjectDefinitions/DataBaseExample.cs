using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DataBaseExample<T> : MonoBehaviour
{
    private List<T> database;
    // Start is called before the first frame update
    void populateDatabase ()
    {
        //database = FindObjectOfType<T>().Where(T=>T.name.ToLower().Contains("test").ToList();
           
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
