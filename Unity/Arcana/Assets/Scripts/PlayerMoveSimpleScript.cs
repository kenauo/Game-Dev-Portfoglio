using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum VerticalState
{
    Idle,
    Jumping,
    JumpHang,
    Falling,
    Float
}

public enum HorizontalState
{
    Idle,
    Moving
}

public class PlayerMoveSimpleScript : MonoBehaviour
{
    private VerticalState verticalState = VerticalState.Idle;
    private HorizontalState horizontalState = HorizontalState.Idle;


    //Button Press Variables
    private bool horizontalLinePressed = false;
    private bool horizontalSidePressed = false;
    private bool jumpPressed = false;
    private bool jumpReleased = true;
    private bool jumpLanded = true;


    //Check variables
    private RaycastHit hitCheck;
    private Vector3 pointCheck;

    //Speed Variables
    private int moveSpeed = 15;
    private int fallSpeed = 20;

    //Jump Variables
    private int jumpSpeed = 20;
    private float jumpMax = 6f;
    private float currentJump = 0f;
    private float jumpHangMax = 0.1f;
    private float currentJumpHang = 0f;

    //Camera Variables
    private Transform cameraAxis;
    private Transform cameraMain;
    private float cameraSpeed = 500f;
    private float cameraZoomSpeed = 150f;




    private void Start()
    {
        cameraAxis = transform.GetChild(0);
        cameraMain = cameraAxis.GetChild(0);
    }

    void Update()
    {
        moveCamera();

        if ((Input.GetAxisRaw("Vertical") > 0.5f) ||
            (Input.GetAxisRaw("Vertical") < -0.5f))
        {
            horizontalLinePressed = true;
        }
        else
        {
            horizontalLinePressed = false;
        }

        if ((Input.GetAxisRaw("Horizontal") > 0.5f) ||
            (Input.GetAxisRaw("Horizontal") < -0.5f))
        {
            horizontalSidePressed = true;
        }
        else
        {
            horizontalSidePressed = false;
        }



        if (Input.GetButtonDown("Jump") && jumpReleased && jumpLanded)
        {
            jumpPressed = true;
        }
        if (!Input.GetButton("Jump"))
        {
            jumpPressed = false;
            jumpReleased = true;
        }
    }


    void FixedUpdate()
    {


        switch (horizontalState)
        {
            case HorizontalState.Idle:
                HorizontalIdleState();
                break;
            case HorizontalState.Moving:
                HorizontalMovingState();
                break;
        }


        switch (verticalState)
        {
            case VerticalState.Idle:
                VerticalIdleState();
                break;
            case VerticalState.Jumping:
                VerticalJumpingState();
                break;
            case VerticalState.JumpHang:
                VerticalJumpHangState();
                break;
            case VerticalState.Falling:
                VerticalFallingState();
                break;
        }

    }

    #region Horizontal updates
    protected void HorizontalIdleState()
    {
        if (horizontalLinePressed)
        {
            horizontalState = HorizontalState.Moving;
            moveActorHorizontalLine(Input.GetAxisRaw("Vertical"));
        }
        if (horizontalSidePressed)
        {
            horizontalState = HorizontalState.Moving;
            moveActorHorizontalSide(Input.GetAxisRaw("Horizontal"));
        }
    }
    protected void HorizontalMovingState()
    {
        moveActorHorizontalLine(Input.GetAxisRaw("Vertical"));
        moveActorHorizontalSide(Input.GetAxisRaw("Horizontal"));
        if (!horizontalLinePressed && !horizontalSidePressed)
        {
            horizontalState = HorizontalState.Idle;
        }
    }
    #endregion

    #region Vertical updates
    private void VerticalIdleState()
    {
        //Jump
        if (jumpPressed && jumpReleased)
        {
            currentJump = 0f;
            verticalState = VerticalState.Jumping;
            jumpReleased = false;
            jumpLanded = false;
            return;
        }

        //Slope adjust
        pointCheck = transform.position - new Vector3(0, transform.localScale.y / 2, 0);
        //Debug.DrawLine(transform.position, pointCheck + new Vector3(0, -0.01f, 0), Color.red);
        if (collideCheck(transform.position, pointCheck + new Vector3(0, -1, 0)))
        {
            transform.Translate(new Vector2(0f, hitCheck.point.y - pointCheck.y));
            jumpLanded = true;
            return;
        }


        //Check if falling
        if (!collideCheck(pointCheck, pointCheck + new Vector3(0, -0.01f, 0)))
        {
            verticalState = VerticalState.Falling;
        };
    }
    private void VerticalJumpingState()
    {
        pointCheck = transform.position + new Vector3(0, transform.localScale.y / 2, 0);
        Vector3 moveTotal = new Vector3(0f, (Time.deltaTime * jumpSpeed));
        //Debug.DrawLine(transform.position, pointCheck + moveTotal, Color.red);
        if (!jumpReleased)
        {
            if (collideCheck(transform.position, pointCheck + moveTotal)
            && (pointCheck.y + moveTotal.y) > hitCheck.point.y)
            {
                transform.Translate(new Vector2(0f, hitCheck.point.y - pointCheck.y));
                currentJumpHang = 0f;
                verticalState = VerticalState.JumpHang;
            }
            else
            {
                currentJump += moveTotal.y;
                if (currentJump > jumpMax)
                {
                    transform.Translate(moveTotal - new Vector3(0, currentJump - jumpMax));
                    verticalState = VerticalState.JumpHang;
                    currentJumpHang = 0f;
                }
                else
                {
                    transform.Translate(moveTotal);
                }
            }
        }
        else
        {
            currentJumpHang = 0f;
            verticalState = VerticalState.JumpHang;
        }
        
    }
    private void VerticalJumpHangState()
    {
        currentJumpHang += Time.deltaTime;
        if (currentJumpHang > jumpHangMax)
        {
            verticalState = VerticalState.Falling;
        }
    }
    private void VerticalFallingState()
    {
        Vector3 moveTotal = new Vector3(0f, Time.deltaTime * -fallSpeed);
        pointCheck = transform.position - new Vector3(0, transform.localScale.y / 2, 0);
        //Debug.DrawLine(transform.position, pointCheck + moveTotal, Color.red);
        if (collideCheck(transform.position, pointCheck + moveTotal)
            && (pointCheck.y + moveTotal.y) < hitCheck.point.y)
        {
            transform.Translate(new Vector2(0f, hitCheck.point.y - pointCheck.y));
            verticalState = VerticalState.Idle;
            jumpLanded = true;
        }
        else
        {
            transform.Translate(moveTotal);
        }
    }
    #endregion

    private void moveActorHorizontalLine(float moveValue)
    {
        Vector3 moveTotal = new Vector3(0f, 0f, (moveValue * Time.deltaTime * moveSpeed));
        if (moveValue > 0)
        {
            pointCheck = transform.position + new Vector3(0, 0, transform.localScale.z / 2);
            //Debug.DrawLine(transform.position, pointCheck + moveTotal, Color.red);
            if (collideCheck(transform.position, pointCheck + moveTotal)
                && (pointCheck.z + moveTotal.z) > hitCheck.point.z)
            {
                transform.Translate(new Vector3(0f, 0f, hitCheck.point.z - pointCheck.z));
            }
            else
            {
                transform.Translate(moveTotal);
            }
        }
        else if (moveValue < 0)
        {
            pointCheck = transform.position - new Vector3(0, 0, transform.localScale.z / 2);
            //Debug.DrawLine(transform.position, pointCheck + moveTotal, Color.red);
            if (collideCheck(transform.position, pointCheck + moveTotal)
                && (pointCheck.z + moveTotal.z) < hitCheck.point.z)
            {
                transform.Translate(new Vector3(0f, 0f, hitCheck.point.z - pointCheck.z));

            }
            else
            {
                transform.Translate(moveTotal);
            }
        }
    }

    private void moveActorHorizontalSide(float moveValue)
    {
        Vector3 moveTotal = new Vector3((moveValue * Time.deltaTime * moveSpeed), 0f);
        if (moveValue > 0)
        {
            pointCheck = transform.position + new Vector3(transform.localScale.x / 2, 0);
            //Debug.DrawLine(transform.position, pointCheck + moveTotal, Color.red);
            if (collideCheck(transform.position, pointCheck + moveTotal)
                && (pointCheck.x + moveTotal.x) > hitCheck.point.x)
            {
                transform.Translate(new Vector3(hitCheck.point.x - pointCheck.x, 0f));
            }
            else
            {
                transform.Translate(moveTotal);
            }
        }
        else if (moveValue < 0)
        {
            pointCheck = transform.position - new Vector3(transform.localScale.x / 2, 0);
            //Debug.DrawLine(transform.position, pointCheck + moveTotal, Color.red);
            if (collideCheck(transform.position, pointCheck + moveTotal)
                && (pointCheck.x + moveTotal.x) < hitCheck.point.x)
            {
                transform.Translate(new Vector3(hitCheck.point.x - pointCheck.x, 0f));
            }
            else
            {
                transform.Translate(moveTotal);
            }
        }
    }

    private void moveCamera()
    {
        if (Input.GetAxis("Mouse ScrollWheel") > 0f)
        {
            cameraMain.localPosition = new Vector3(0, 0, cameraMain.localPosition.z + (cameraZoomSpeed * Time.deltaTime));
        }
        else if (Input.GetAxis("Mouse ScrollWheel") < 0f)
        {
            cameraMain.localPosition = new Vector3(0, 0, cameraMain.localPosition.z - (cameraZoomSpeed * Time.deltaTime));
        }

        if (Input.GetKey(KeyCode.Mouse1))
        {
            Cursor.lockState = CursorLockMode.Confined;
            Cursor.visible = false;
            if (Input.GetAxis("Mouse Y") != 0 || Input.GetAxis("Mouse X") != 0)
            {
                cameraAxis.Rotate(Vector3.right, Input.GetAxis("Mouse Y") * cameraSpeed * Time.deltaTime);
                cameraAxis.Rotate(Vector3.up, Input.GetAxis("Mouse X") * cameraSpeed * Time.deltaTime, Space.World);
            }
        }
        else if (Input.GetKeyUp(KeyCode.Mouse1))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }


    private bool collideCheck(Vector3 start, Vector3 end)
    {
        return Physics.Linecast(
            start,
            end, 
            out hitCheck,
            1 << LayerMask.NameToLayer("Collision") | 1 << LayerMask.NameToLayer("MovingPlatform"));
    }


}
