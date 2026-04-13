using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMoveScript : MonoBehaviour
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

    //Collision variables
    private Vector3 checkFallOffset;
    private Vector3 checkFallAdjust;
    private float checkFallDistance;

    private Vector3 checkLandOffset;
    private Vector3 checkLandAdjust;
    private float checkLandDistance;

    private Vector3 topBumpOffset;
    private Vector3 topBumpAdjust;
    private float topBumpDistance;




    private void Start()
    {
        //Check if falling while landed
        checkFallOffset = new Vector3(0, 0.49f, 0);
        checkFallAdjust = new Vector3((transform.localScale.x / 2) * 0.4f, (transform.localScale.y / 2) * 0.5f, (transform.localScale.z / 2) * 0.4f);
        checkFallDistance = transform.localScale.y/2;

        //Check if landed while falling
        //checkLandOffset = Vector3.zero;
        //checkLandAdjust = 0.4f;
        //checkLandDistanceIncrease = 0.5f;

        checkLandOffset = new Vector3(0, transform.localScale.y/2, 0);
        checkLandAdjust = new Vector3((transform.localScale.x / 2) * 0.4f, (transform.localScale.y / 2), (transform.localScale.z / 2) * 0.4f);
        checkLandDistance = transform.localScale.y;


        //Check if landed while falling
        topBumpOffset = new Vector3(0, -transform.localScale.y / 2, 0);
        //topBumpAdjust = 0.8f;
        topBumpAdjust = new Vector3((transform.localScale.x / 2) * 0.8f, (transform.localScale.y / 2), (transform.localScale.z / 2) * 0.8f);
        topBumpDistance = transform.localScale.y;
    }

    void Update()
    {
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

        //debugDraw(checkFallOffset, checkFallAdjust, -transform.up, checkFallDistance);
        //debugDraw(checkLandOffset, checkLandAdjust, -transform.up, checkLandDistance);
        //debugDraw(topBumpOffset, topBumpAdjust, transform.up, topBumpDistance);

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
        if (Physics.Linecast(transform.position, pointCheck + new Vector3(0, -1, 0), out hitCheck, 1 << LayerMask.NameToLayer("Collision") | 1 << LayerMask.NameToLayer("MovingPlatform")))
        {
            transform.Translate(new Vector2(0f, hitCheck.point.y - pointCheck.y));
            jumpLanded = true;
            return;
        }


        //Check if falling
        if (!collideCheck(checkFallOffset, checkFallAdjust, -transform.up, checkFallDistance))
        {
            verticalState = VerticalState.Falling;
        };
    }
    private void VerticalJumpingState()
    {
        pointCheck = transform.position + new Vector3(0, transform.localScale.y / 2, 0);
        Vector3 moveTotal = new Vector3(0f, (Time.deltaTime * jumpSpeed));
        
        if (!jumpReleased)
        {
            if (collideCheck(topBumpOffset, topBumpAdjust, transform.up, topBumpDistance)
            && (pointCheck.y + moveTotal.y) > hitCheck.point.y)
            {
                //Debug.Log(pointCheck.y + " " + hitCheck.point.y);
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
        if (collideCheck(checkLandOffset, checkLandAdjust, -transform.up, checkLandDistance)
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
            //bumpRight = checkHorizontalCollision(1, moveTotal);
            //if (!bumpRight)
            //{
            transform.Translate(moveTotal);
            //}
        }
        else if (moveValue < 0)
        {
            //bumpLeft = checkHorizontalCollision(-1, moveTotal);
            //if (!bumpLeft)
            //{
            transform.Translate(moveTotal);
            //}
        }
    }

    private void moveActorHorizontalSide(float moveValue)
    {
        Vector3 moveTotal = new Vector3((moveValue * Time.deltaTime * moveSpeed), 0f);
        if (moveValue > 0)
        {
            //bumpRight = checkHorizontalCollision(1, moveTotal);
            //if (!bumpRight)
            //{
                transform.Translate(moveTotal);
            //}
        }
        else if (moveValue < 0)
        {
            //bumpLeft = checkHorizontalCollision(-1, moveTotal);
            //if (!bumpLeft)
            //{
                transform.Translate(moveTotal);
            //}
        }
    }

    private bool collideCheck(Vector3 positionOffset, Vector3 boundAdjust, Vector3 direction, float distance)
    {
        return Physics.BoxCast(
            transform.position + positionOffset, 
            boundAdjust,
            direction, 
            out hitCheck,
            transform.rotation,
            distance, 
            1 << LayerMask.NameToLayer("Collision") | 1 << LayerMask.NameToLayer("MovingPlatform"));
    }




    private void debugDraw(Vector3 positionOffset, Vector3 boundAdjust, Vector3 direction, float distance)
    {
        Color color = collideCheck(positionOffset, boundAdjust, direction, distance) ? Color.red : Color.blue;

        ExtDebug.DrawBoxCastBox(transform.position + positionOffset,
           boundAdjust,
           transform.rotation,
           direction,
           distance,
           color);
    }
}
