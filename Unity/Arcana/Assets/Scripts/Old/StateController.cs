using System.Collections;
using System.Collections.Generic;
using UnityEngine;




public class StateController : MonoBehaviour
{
    protected VerticalState verticalState = VerticalState.Idle;
    protected HorizontalState horizontalState = HorizontalState.Idle;

    //Collision Variables
    private float collisionLineSize = 1;
    private int horizontalLineChecks = 4;
    protected bool bumpRight = false;
    protected bool bumpLeft = false;
    private int topLineChecks = 3;

    //Speed Variables
    protected int baseMoveSpeed = 10;
    protected int moveSpeed = 10;
    protected int fallSpeed = 15;

    //Jump Variables
    protected int jumpSpeed = 15;
    protected float jumpMax = 3.2f;
    protected float currentJump = 0f;
    protected float jumpHangMax = 0.1f;
    protected float currentJumpHang = 0f;

    //Spiral Variables
    private bool inSpiral;
    private bool spiralReverse;
    private Vector3 centerPos;
    private int radius;

    //Debug Variables
    //private Vector3 point1;
    //private Vector3 point2;

    protected virtual void Update()
    {
        //Debug.DrawLine(point1, point2, Color.blue);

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


    protected void HorizontalIdleState()
    {
        bumpRight = checkWall(1);
        bumpLeft = checkWall(-1);
    }
    protected void HorizontalMovingState()
    {
        if (inSpiral)
        {
            Vector3 relativePos = spiralReverse ? transform.position - centerPos : centerPos - transform.position;
            Quaternion rotation = Quaternion.LookRotation(relativePos);
            rotation.eulerAngles = new Vector3(transform.rotation.x, rotation.eulerAngles.y, transform.rotation.z);
            transform.rotation = rotation;

            float dist = Vector2.Distance(new Vector2(centerPos.x, centerPos.z), new Vector2(transform.position.x, transform.position.z));
            Vector2 distCorrect = Vector2.Lerp(new Vector2(centerPos.x, centerPos.z), new Vector2(transform.position.x, transform.position.z), (radius / dist));
            transform.position = new Vector3(distCorrect.x, transform.position.y, distCorrect.y);
        }
    }

    protected void VerticalIdleState()
    {
        //Platform Physics
        Vector3 bottomPoint = transform.position - new Vector3(0, transform.localScale.y / 2, 0);
        RaycastHit floorHit;
        if (Physics.Linecast(transform.position, bottomPoint + new Vector3(0, -collisionLineSize, 0), out floorHit, 1 << LayerMask.NameToLayer("Floor"))
            && floorHit.transform.tag == "Platform")
        {
            transform.Translate(new Vector2(0f, floorHit.point.y - bottomPoint.y));
            verticalState = VerticalState.Idle;
            return;
        }
        
        //Check if falling
        if (!Physics.Linecast(transform.position, bottomPoint + new Vector3(0, -0.005f, 0), 1 << LayerMask.NameToLayer("Floor")))
        {
            verticalState = VerticalState.Falling;
        };
    }
    protected void VerticalJumpingState()
    {
        if (checkFloor(new Vector3(0f, (Time.deltaTime * jumpSpeed))))
        {
            verticalState = VerticalState.Idle;
        }
        else
        {
            Vector3 moveTotal = new Vector3(0f, (Time.deltaTime * jumpSpeed));

            Vector3 topLeftPoint = transform.position + new Vector3(-transform.localScale.x / 2, transform.localScale.y / 2, 0);
            Vector3 topRightPoint = transform.position + new Vector3(transform.localScale.x / 2, transform.localScale.y / 2, 0);

            Vector3 leftPoint = transform.position + new Vector3(-transform.localScale.x / 2, 0, 0);
            Vector3 rightPoint = transform.position + new Vector3(transform.localScale.x / 2, 0, 0);

            bool bumpTop = false;
            for (int i = 0; i < topLineChecks; i++)
            {
                Vector3 checkPoint = Vector3.Lerp(topLeftPoint, topRightPoint, (float)i / (topLineChecks - 1));
                Vector3 otherPoint = Vector3.Lerp(leftPoint, rightPoint, (float)i / (topLineChecks - 1));

                RaycastHit ceilingHit;
                if (Physics.Linecast(otherPoint, checkPoint + new Vector3(0, collisionLineSize, 0), out ceilingHit, 1 << LayerMask.NameToLayer("Ceiling"))
                    && (checkPoint.y + moveTotal.y) > ceilingHit.point.y)
                {
                    verticalState = VerticalState.JumpHang;
                    currentJumpHang = 0f;
                    transform.Translate(new Vector2(0f, ceilingHit.point.y - checkPoint.y));
                    bumpTop = true;
                    break;
                }

            }
            if (!bumpTop)
            {
                float nextJump = (currentJump + moveTotal.y);
                if (nextJump > jumpMax)
                {
                    transform.Translate(moveTotal - new Vector3(0, nextJump - jumpMax));
                    verticalState = VerticalState.JumpHang;
                    currentJumpHang = 0f;
                }
                else
                {
                    transform.Translate(moveTotal);
                    currentJump = nextJump;
                }
            }
        }
    }
    protected void VerticalJumpHangState()
    {
        currentJumpHang += Time.deltaTime;
        if (currentJumpHang > jumpHangMax)
        {
            verticalState = VerticalState.Falling;
        }

        if (checkFloor(Vector3.zero))
        {
            verticalState = VerticalState.Idle;
        }
    }
    protected void VerticalFallingState()
    {
        Vector3 moveTotal = new Vector3(0f, Time.deltaTime * -fallSpeed);
        if (checkFloor(moveTotal))
        {
            verticalState = VerticalState.Idle;
        }
        else
        {
            transform.Translate(moveTotal);
        }
    }


    public void moveActorHorizontal(float moveValue)
    {
        Vector3 moveTotal = new Vector3((moveValue * Time.deltaTime * moveSpeed), 0f);
        if (moveValue > 0)
        {
            bumpRight = checkHorizontalCollision(1, moveTotal);
            if (!bumpRight)
            {
                transform.Translate(moveTotal);
                horizontalState = HorizontalState.Moving;
            }
        }
        else if (moveValue < 0)
        {
            bumpLeft = checkHorizontalCollision(-1, moveTotal);
            if (!bumpLeft)
            {
                transform.Translate(moveTotal);
                horizontalState = HorizontalState.Moving;
            }
        }
    }
    public bool moveActorHorizontalLimited(float moveValue, ref float currentMove, int moveLimit)
    {
        bool limitReached = false;

        float moveFloat = (moveValue * Time.deltaTime * moveSpeed);
        float moveCheck = Mathf.Abs(moveFloat);
        if (currentMove + moveCheck > moveLimit)
        {
            moveFloat += moveValue > 0 ? -((currentMove + moveFloat) - moveLimit) : ((currentMove - moveFloat) - moveLimit);
            limitReached = true;
        }
        currentMove += moveCheck;

        Vector3 moveTotal = new Vector3(moveFloat, 0f);
        if (moveValue > 0)
        {
            bumpRight = checkHorizontalCollision(1, moveTotal);
            if (!bumpRight)
            {
                transform.Translate(moveTotal);
                horizontalState = HorizontalState.Moving;
            }
            else
            {
                limitReached = true;
            }
        }
        else if (moveValue < 0)
        {
            bumpLeft = checkHorizontalCollision(-1, moveTotal);
            if (!bumpLeft)
            {
                transform.Translate(moveTotal);
                horizontalState = HorizontalState.Moving;
            }
            else
            {
                limitReached = true;
            }
        }

        return limitReached;
    }
    public void stopActorHorizontal()
    {
        horizontalState = HorizontalState.Idle;
    }
    public void jumpActor()
    {
        verticalState = VerticalState.Jumping;
        currentJump = 0f;
    }
    public void stopJumpActor()
    {
        verticalState = VerticalState.JumpHang;
        currentJumpHang = 0f;
    }
    public void setSpiral(bool spiral, bool reverse, Vector3 centerPos, int radius, bool slowdown)
    {
        inSpiral = spiral;
        spiralReverse = reverse;
        this.centerPos = centerPos;
        this.radius = radius;

        if (slowdown)
        {
            moveSpeed = inSpiral ? baseMoveSpeed / 2 : baseMoveSpeed;
        }
    }

    private bool checkHorizontalCollision(int dir, Vector3 moveTotal)
    {
        Vector3 topDirPoint = transform.position + new Vector3((transform.localScale.x * dir) / 2, transform.localScale.y / 2, 0);
        Vector3 bottomDirPoint = transform.position + new Vector3((transform.localScale.x * dir) / 2, -transform.localScale.y / 2, 0);

        Vector3 topPoint = transform.position + new Vector3(0, transform.localScale.y / 2, 0);
        Vector3 bottomPoint = transform.position + new Vector3(0, -transform.localScale.y / 2, 0);

        for (int i = 0; i < horizontalLineChecks; i++)
        {
            Vector3 checkPoint = Vector3.Lerp(topDirPoint, bottomDirPoint, (float)i / (horizontalLineChecks - 1));
            Vector3 otherPoint = Vector3.Lerp(topPoint, bottomPoint, (float)i / (horizontalLineChecks - 1));

            RaycastHit wallHit;
            if (Physics.Linecast(otherPoint, checkPoint + new Vector3(collisionLineSize * dir, 0, 0), out wallHit, 1 << LayerMask.NameToLayer("Wall")))
            {
                if (dir == 1 &&
                    (checkPoint.x + moveTotal.x) >  wallHit.point.x)
                {
                    transform.Translate(new Vector2(wallHit.point.x - checkPoint.x, 0f));
                    return true;
                }
                else if(dir == -1 &&
                    checkPoint.x + moveTotal.x < wallHit.point.x)
                {
                    transform.Translate(new Vector2(wallHit.point.x - checkPoint.x, 0f));
                    return true;
                }
            }
        }

        return false;
    }
    private bool checkWall(int dir)
    {
        Vector3 topDirPoint = transform.position + new Vector3((transform.localScale.x * dir) / 2, transform.localScale.y / 2, 0);
        Vector3 bottomDirPoint = transform.position + new Vector3((transform.localScale.x * dir) / 2, -transform.localScale.y / 2, 0);

        Vector3 topPoint = transform.position + new Vector3(0, transform.localScale.y / 2, 0);
        Vector3 bottomPoint = transform.position + new Vector3(0, -transform.localScale.y / 2, 0);

        for (int i = 0; i < horizontalLineChecks; i++)
        {
            Vector3 otherPoint = Vector3.Lerp(topPoint, bottomPoint, (float)i / (horizontalLineChecks - 1));
            Vector3 checkPoint = Vector3.Lerp(topDirPoint, bottomDirPoint, (float)i / (horizontalLineChecks - 1));

            if (Physics.Linecast(otherPoint, checkPoint + new Vector3(-0.005f, 0, 0), 1 << LayerMask.NameToLayer("Wall")))
            {
                return true;
            }
        }

        return false;
    }
    private bool checkFloor(Vector3 moveTotal)
    {
        Vector3 bottomPoint = transform.position - new Vector3(0, transform.localScale.y / 2, 0);

        RaycastHit floorHit;
        if (Physics.Linecast(transform.position, bottomPoint + new Vector3(0, -collisionLineSize, 0), out floorHit, 1 << LayerMask.NameToLayer("Floor"))
            && (bottomPoint.y + moveTotal.y) < floorHit.point.y)
        {
            transform.Translate(new Vector2(0f, floorHit.point.y - bottomPoint.y));
            return true;
            
        }
        else
        {
            return false;
        }
    }
}
