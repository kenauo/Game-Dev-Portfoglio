using UnityEngine;
using System.Collections;

public class PlayerControllerTake1 : MonoBehaviour {

    private bool facingRight = true; 
    private bool jump = false;


    private float moveForce = 300f;
    private float maxSpeed = 6f;
    private float jumpForce = 1000f;

    //private Transform groundCheck;
    private bool grounded = false;
    //private Animator anim;


    private bool inSpiral = false;
    private Vector3 centerPos;
    private int radius;
    

    void Awake()
    {
        // Setting up references.
        //groundCheck = transform.Find("groundCheck");
        //anim = GetComponent<Animator>();
    }


    void Update()
    {
        grounded = true;//Physics2D.Linecast(transform.position, groundCheck.position, 1 << LayerMask.NameToLayer("Ground"));
        jump = Input.GetButtonDown("Jump") && grounded;

        //transform.Rotate(new Vector3(0, -30, 0) * Time.deltaTime);
    }


    void FixedUpdate()
    {
        float h = Input.GetAxis("Horizontal");
        //anim.SetFloat("Speed", Mathf.Abs(h));

        if (inSpiral)
        {
            //Quaternion rotation = new Quaternion();
            //rotation.eulerAngles = new Vector3(0, -40, 0);
            //transform.rotation = rotation;
            //transform.RotateAround(centerPos, Vector3.down, h * 10);
            //transform.LookAt(centerPos);
            Vector3 relativePos = centerPos - transform.position;
            Quaternion rotation = Quaternion.LookRotation(relativePos);
            rotation.eulerAngles = new Vector3(transform.rotation.x, rotation.eulerAngles.y, transform.rotation.z);
            transform.rotation = rotation;

            float dist = Vector2.Distance(new Vector2(centerPos.x,centerPos.z), new Vector2(transform.position.x, transform.position.z));
            Vector2 distCorrect = Vector2.Lerp(new Vector2(centerPos.x, centerPos.z), new Vector2(transform.position.x, transform.position.z), (radius / dist));
            transform.position = new Vector3(distCorrect.x,transform.position.y,distCorrect.y);
        }

        // If the player is changing direction (h has a different sign to velocity.x) or hasn't reached maxSpeed yet...
        if (h * GetComponent<Rigidbody>().linearVelocity.x < maxSpeed)
            // ... add a force to the player.
            GetComponent<Rigidbody>().AddForce(transform.right * h * moveForce);

        // If the player's horizontal velocity is greater than the maxSpeed...
        if (Mathf.Abs(GetComponent<Rigidbody>().linearVelocity.x) > maxSpeed)
            // ... set the player's velocity to the maxSpeed in the x axis.
            GetComponent<Rigidbody>().linearVelocity = new Vector3(
                Mathf.Sign(GetComponent<Rigidbody>().linearVelocity.x) * maxSpeed, 
                GetComponent<Rigidbody>().linearVelocity.y,
                Mathf.Sign(GetComponent<Rigidbody>().linearVelocity.z) * maxSpeed);

        // If the input is moving the player right and the player is facing left...
        if (h > 0 && !facingRight)
            // ... flip the player.
            Flip();
        // Otherwise if the input is moving the player left and the player is facing right...
        else if (h < 0 && facingRight)
            // ... flip the player.
            Flip();

        // If the player should jump...
        if (jump)
        {
            // Set the Jump animator trigger parameter.
            //anim.SetTrigger("Jump");

            // Play a random jump audio clip.
            //int i = Random.Range(0, jumpClips.Length);
            //AudioSource.PlayClipAtPoint(jumpClips[i], transform.position);

            // Add a vertical force to the player.
            GetComponent<Rigidbody>().AddForce(new Vector2(0f, jumpForce));

            // Make sure the player can't jump again until the jump conditions from Update are satisfied.
            jump = false;
        }
    }


    void Flip()
    {
        // Switch the way the player is labelled as facing.
        facingRight = !facingRight;

        // Multiply the player's x local scale by -1.
        //Vector3 theScale = transform.localScale;
        //theScale.x *= -1;
        //transform.localScale = theScale;
    }

    public void setCenter(Vector3 centerPos, int radius)
    {
        inSpiral = true;
        this.centerPos = centerPos;
        this.radius = radius;
        GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeRotation;// | RigidbodyConstraints.FreezePositionX;
    }
    
}
