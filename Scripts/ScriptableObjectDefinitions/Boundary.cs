using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Boundary", menuName = "CustomSO/Boundary")]

public class Boundary : ScriptableObject
{
    // Start is called before the first frame update
    //[InitializeOnLoad]
 
    
    public BoxCollider2D boundaryBox;
    [SerializeField] private Vector3 bottomAndLeftMostBound;
    [SerializeField] private Vector3 topAndRightMostBound;
    // Start is called before the first frame update
    void Start()
    {
        SetBounds(boundaryBox);
        //Debug.Log(boundaryBox);
    }



        public void ConstrainBounds(Rigidbody2D _rb2d, Vector3 boundOffset = new Vector3())
    {
        Vector3 pos = _rb2d.transform.position;
        float clampedX = Mathf.Clamp(pos.x, bottomAndLeftMostBound.x + boundOffset.x, topAndRightMostBound.x - boundOffset.x);
        float clampedY = Mathf.Clamp(pos.y, bottomAndLeftMostBound.y + boundOffset.y, topAndRightMostBound.y - boundOffset.y);
        _rb2d.transform.position = new Vector3(clampedX, clampedY,pos.z);
    }

    public void SetBounds(BoxCollider2D test)
    {
        bottomAndLeftMostBound = test.bounds.min;
        topAndRightMostBound = test.bounds.max;

    }

    public BoxCollider2D GetBounds()
    {
        return boundaryBox;
    }

    public float getTopXBound()
    {
        return topAndRightMostBound.x;
    }
    public float getBottomXBound()
    {
        return bottomAndLeftMostBound.x;
       
    }
    public float getTopYBound()
    {
        return bottomAndLeftMostBound.y;
    }
    public float getBottomYBound()
    {
        return topAndRightMostBound.y;
    }
 

}
