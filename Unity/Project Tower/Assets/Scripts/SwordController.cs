using UnityEngine;
using System.Collections;

public class SwordController : MonoBehaviour {

    public SpriteRenderer rend;
    public float speed;
    bool Animating = false;
    float currentMove = 0;
    public float moveLock;
     
    // Use this for initialization
    void Start () {
        
    }
	
	// Update is called once per frame
	void Update () {
        //If 'z' is pressed, rotate the sword 90 degrees anti-clockwise for attack
        
        if (Input.GetKeyDown("z") && !Animating){
            Animating = true;
        }

        if (Animating)
        {
            swingSword();
        }
    }

    void swingSword()
    {
        rend.enabled = true;

        transform.Rotate(Vector3.back * Time.deltaTime * speed);
            
        currentMove += 1;

        if (currentMove > moveLock)
        {
            rend.enabled = false;
            Animating = false;
            transform.rotation = Quaternion.identity;
            currentMove = 0;
        }
    }
}
