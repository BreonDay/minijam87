using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bounds : MonoBehaviour
{
    [SerializeField] private BoxCollider2D boundaryBox;
    
    public Boundary boundaryArea;
    // Start is called before the first frame update

    private void Awake()
    {

        boundaryBox=this.gameObject.GetComponent<BoxCollider2D>();
        
        boundaryArea.SetBounds(boundaryBox);
        //Debug.Log(boundaryBox);
    }




   
}
