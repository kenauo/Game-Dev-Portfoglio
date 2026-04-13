using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlideBridgeController : ObstacleBase
{
    private Vector2 originalPos;
    public bool start = false;
    private float totalMove;
    private int bridgeSize;
    private Direction bridgeDir;
    private Vector2 dirVector;
    private const float tileSize = 0.8f;
    private bool bridgeOut = false;
    private BoxCollider2D boxCollider;
    private int speed = 10;
	
	// Update is called once per frame
	void Update () {
        if (start)
        {
            CreateBridge();
        }
	}
    
    public override void Action()
    {
        start = true;
    }
    public override List<string> getSaveString()
    {
        List<string> saveString = base.getSaveString();
        saveString[1] = originalPos.x.ToString();
        saveString[2] = originalPos.y.ToString();
        saveString.Add(bridgeSize.ToString());
        saveString.Add(((int)bridgeDir).ToString());
        return saveString;
    }
    public override void setFromString(string[] setString)
    {
        base.setFromString(setString);
        SetSlide(int.Parse(setString[3]), (Direction)int.Parse(setString[4]));
    }

    private void CreateBridge()
    {
        float currentMove = bridgeOut? -Time.deltaTime * speed: Time.deltaTime * speed;

        transform.Translate(new Vector2(currentMove * dirVector.x, currentMove * dirVector.y));
        GetComponent<SpriteRenderer>().size += new Vector2(currentMove * 2 * Mathf.Abs(dirVector.x), currentMove * 2 * Mathf.Abs(dirVector.y));
        if (boxCollider != null) { boxCollider.offset -= new Vector2(currentMove * dirVector.x, currentMove * dirVector.y); }
        totalMove += currentMove;

        if (Mathf.Abs(totalMove) > ((tileSize/2) * bridgeSize))
        {
            if (bridgeOut)
            {
                transform.position = new Vector3(originalPos.x - ((tileSize / 2) * dirVector.x), originalPos.y - ((tileSize / 2) * dirVector.y), 0);
                GetComponent<SpriteRenderer>().size = new Vector2(
                    dirVector.x == 0 ? tileSize : 0,
                    dirVector.y == 0 ? tileSize : 0);
                if (boxCollider != null) { boxCollider.offset = new Vector2(
                    dirVector.x == 0 ? 0 : (tileSize / 2) * bridgeSize * dirVector.x,
                    dirVector.y == 0 ? 0 : (tileSize / 2) * bridgeSize * dirVector.y); }
                bridgeOut = false;
            }
            else
            {
                transform.position = new Vector3(
                originalPos.x + ((tileSize / 2) * (bridgeSize - 1) * dirVector.x),
                originalPos.y + ((tileSize / 2) * (bridgeSize - 1) * dirVector.y), 0);
                GetComponent<SpriteRenderer>().size = new Vector2(
                    dirVector.x == 0 ? tileSize : (tileSize * bridgeSize),
                    dirVector.y == 0 ? tileSize : (tileSize * bridgeSize));
                if (boxCollider != null){ boxCollider.offset = new Vector2(0,0); }
                bridgeOut = true;
            }
            start = false;
            totalMove = 0;
        }
    }

    public void SetSlide(int size, Direction dir)
    {
        originalPos = new Vector2(transform.position.x, transform.position.y);

        bridgeSize = size;
        bridgeDir = dir;

        switch (bridgeDir)
        {
            case Direction.Up:
                dirVector = new Vector2(0,1);
                GetComponent<SpriteRenderer>().flipY = true;
                break;
            case Direction.Down:
                dirVector = new Vector2(0, -1);
                GetComponent<SpriteRenderer>().flipY = false;
                break;
            case Direction.Left:
                dirVector = new Vector2(-1,0);
                GetComponent<SpriteRenderer>().flipX = false;
                break;
            case Direction.Right:
                dirVector = new Vector2(1, 0);
                GetComponent<SpriteRenderer>().flipX = true;
                break;
        }

        transform.position = new Vector3(originalPos.x - ((tileSize / 2) * dirVector.x), originalPos.y - ((tileSize / 2) * dirVector.y), 0);
        GetComponent<SpriteRenderer>().size = new Vector2(
            dirVector.x == 0 ? tileSize : 0,
            dirVector.y == 0 ? tileSize : 0);

        boxCollider = GetComponent<BoxCollider2D>();
        if (boxCollider != null)
        {
            GetComponent<BoxCollider2D>().offset = new Vector2((tileSize / 2) * dirVector.x * bridgeSize, (tileSize / 2) * dirVector.y * bridgeSize);
            GetComponent<BoxCollider2D>().size = new Vector2(
                dirVector.x == 0 ? tileSize : bridgeSize * tileSize,
                dirVector.y == 0 ? tileSize : bridgeSize * tileSize);
        }
    }
}
