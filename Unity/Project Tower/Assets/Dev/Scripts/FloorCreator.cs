using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEditor;
using System;

public class FloorCreator : CreatorBase{
    public GameObject prefab;
    public List<string> spriteNames;

    Sprite[] spriteParts;
    enum SpriteSegment {
        UL_UL = 0, UL_UR = 1, UL_BL = 5, UL_BR = 6,
        UR_UL = 2, UR_UR = 3, UR_BL = 7, UR_BR = 8,
        BL_UL = 10, BL_UR = 11, BL_BL = 15, BL_BR = 16,
        BR_UL = 12, BR_UR = 13, BR_BL = 17, BR_BR = 18,
        C_UL = 19, C_UR = 14, C_BL = 9, C_BR = 4,
    };
    
    public override void Start ()
    {
        base.Start();
        mainTag = "Floor";
        for (int i = 0; i < spriteNames.Count; i++)
        {
            objectList.Add(spriteNames[i]);
        }
        setSpriteParts(objectList[0]);
    }

    protected override void selectAdd()
    {
        foreach (GameObject s in selectors)
        {
            RaycastHit2D check = getRayCast(s.transform.position.x, s.transform.position.y, "Floor");
            if (!check)
            {
                createTile(s.transform.position);
            }
        }
    }
    protected override void selectDelete()
    {
        foreach (GameObject s in selectors)
        {
            RaycastHit2D check = getRayCast(s.transform.position.x, s.transform.position.y, "Floor");
            if (check)
            {
                deleteTile(check.collider.gameObject);
            }
        }
    }
    public override void selectUp()
    {
        base.selectUp();
        setSpriteParts(objectList[selectIndex]);
    }
    public override void selectDown()
    {
        base.selectDown();
        setSpriteParts(objectList[selectIndex]);
    }
    public override void selectReset()
    {
        base.selectReset();
        setSpriteParts(objectList[selectIndex]);
    }

    private void createTile(Vector3 pos)
    {
        GameObject tile = (GameObject)Instantiate(prefab, pos, Quaternion.identity);
        tile.name = spriteNames[selectIndex];
        setUpperLeft(tile, pos, true);
        setUpperRight(tile, pos, true);
        setBottomLeft(tile, pos, true);
        setBottomRight(tile, pos, true);
    }

    private void deleteTile(GameObject tile)
    {
        Vector3 pos = tile.transform.position;
        Destroy(tile);

        setUpperLeft(null, pos, true);
        setUpperRight(null, pos, true);
        setBottomLeft(null, pos, true);
        setBottomRight(null, pos, true);
    }

    private void setUpperLeft(GameObject tile, Vector3 pos, bool start)
    {
        RaycastHit2D leftTile = getRayCast(pos.x - spriteSizeTile, pos.y, "Floor", spriteNames[selectIndex]);
        RaycastHit2D upperTile = getRayCast(pos.x, pos.y + spriteSizeTile, "Floor", spriteNames[selectIndex]);
        RaycastHit2D upperLeftTile = getRayCast(pos.x - spriteSizeTile, pos.y + spriteSizeTile, "Floor", spriteNames[selectIndex]);

        if (tile)
        {
            if (!leftTile && !upperTile)
            {
                tile.transform.Find("UpperLeft").GetComponent<SpriteRenderer>().sprite = spriteParts[(int)SpriteSegment.UL_UL];
            }
            else if (leftTile && !upperTile)
            {
                tile.transform.Find("UpperLeft").GetComponent<SpriteRenderer>().sprite = spriteParts[(int)SpriteSegment.UR_UL];
            }
            else if (!leftTile && upperTile)
            {
                tile.transform.Find("UpperLeft").GetComponent<SpriteRenderer>().sprite = spriteParts[(int)SpriteSegment.BL_UL];
            }
            else if (leftTile && upperTile)
            {
                if (upperLeftTile)
                {
                    tile.transform.Find("UpperLeft").GetComponent<SpriteRenderer>().sprite = spriteParts[(int)SpriteSegment.BR_UL];
                }
                else
                {
                    tile.transform.Find("UpperLeft").GetComponent<SpriteRenderer>().sprite = spriteParts[(int)SpriteSegment.C_UL];
                }
            }
        }

        if (start)
        {
            if (leftTile) { setUpperRight(leftTile.transform.gameObject,leftTile.transform.position,false); }
            if (upperTile) { setBottomLeft(upperTile.transform.gameObject, upperTile.transform.position, false); }
            if (upperLeftTile) { setBottomRight(upperLeftTile.transform.gameObject, upperLeftTile.transform.position, false); }
        }
    }

    private void setUpperRight(GameObject tile, Vector3 pos, bool start)
    {
        RaycastHit2D rightTile = getRayCast(pos.x + spriteSizeTile, pos.y, "Floor", spriteNames[selectIndex]);
        RaycastHit2D upperTile = getRayCast(pos.x, pos.y + spriteSizeTile, "Floor", spriteNames[selectIndex]);
        RaycastHit2D upperRightTile = getRayCast(pos.x + spriteSizeTile, pos.y + spriteSizeTile, "Floor", spriteNames[selectIndex]);

        if (tile)
        {
            if (!rightTile && !upperTile)
            {
                tile.transform.Find("UpperRight").GetComponent<SpriteRenderer>().sprite = spriteParts[(int)SpriteSegment.UR_UR];
            }
            else if (rightTile && !upperTile)
            {
                tile.transform.Find("UpperRight").GetComponent<SpriteRenderer>().sprite = spriteParts[(int)SpriteSegment.UL_UR];
            }
            else if (!rightTile && upperTile)
            {
                tile.transform.Find("UpperRight").GetComponent<SpriteRenderer>().sprite = spriteParts[(int)SpriteSegment.BR_UR];
            }
            else if (rightTile && upperTile)
            {
                if (upperRightTile)
                {
                    tile.transform.Find("UpperRight").GetComponent<SpriteRenderer>().sprite = spriteParts[(int)SpriteSegment.BL_UR];
                }
                else
                {
                    tile.transform.Find("UpperRight").GetComponent<SpriteRenderer>().sprite = spriteParts[(int)SpriteSegment.C_UR];
                }
            }
        }

        if (start)
        {
            if (rightTile) { setUpperLeft(rightTile.transform.gameObject, rightTile.transform.position, false); }
            if (upperTile) { setBottomRight(upperTile.transform.gameObject, upperTile.transform.position, false); }
            if (upperRightTile) { setBottomLeft(upperRightTile.transform.gameObject, upperRightTile.transform.position, false); }
        }
    }

    private void setBottomLeft(GameObject tile, Vector3 pos, bool start)
    {
        RaycastHit2D leftTile = getRayCast(pos.x - spriteSizeTile, pos.y, "Floor", spriteNames[selectIndex]);
        RaycastHit2D bottomTile = getRayCast(pos.x, pos.y - spriteSizeTile, "Floor", spriteNames[selectIndex]);
        RaycastHit2D bottomLeftTile = getRayCast(pos.x - spriteSizeTile, pos.y - spriteSizeTile, "Floor", spriteNames[selectIndex]);

        if (tile)
        {
            if (!leftTile && !bottomTile)
            {
                tile.transform.Find("BottomLeft").GetComponent<SpriteRenderer>().sprite = spriteParts[(int)SpriteSegment.BL_BL];
            }
            else if (leftTile && !bottomTile)
            {
                tile.transform.Find("BottomLeft").GetComponent<SpriteRenderer>().sprite = spriteParts[(int)SpriteSegment.BR_BL];
            }
            else if (!leftTile && bottomTile)
            {
                tile.transform.Find("BottomLeft").GetComponent<SpriteRenderer>().sprite = spriteParts[(int)SpriteSegment.UL_BL];
            }
            else if (leftTile && bottomTile)
            {
                if (bottomLeftTile)
                {
                    tile.transform.Find("BottomLeft").GetComponent<SpriteRenderer>().sprite = spriteParts[(int)SpriteSegment.UR_BL];
                }
                else
                {
                    tile.transform.Find("BottomLeft").GetComponent<SpriteRenderer>().sprite = spriteParts[(int)SpriteSegment.C_BL];
                }
            }
        }

        if (start)
        {
            if (leftTile) { setBottomRight(leftTile.transform.gameObject, leftTile.transform.position, false); }
            if (bottomTile) { setUpperLeft(bottomTile.transform.gameObject, bottomTile.transform.position, false); }
            if (bottomLeftTile) { setUpperRight(bottomLeftTile.transform.gameObject, bottomLeftTile.transform.position, false); }
        }
    }

    private void setBottomRight(GameObject tile, Vector3 pos, bool start)
    {
        RaycastHit2D rightTile = getRayCast(pos.x + spriteSizeTile, pos.y, "Floor", spriteNames[selectIndex]);
        RaycastHit2D bottomTile = getRayCast(pos.x, pos.y - spriteSizeTile, "Floor", spriteNames[selectIndex]);
        RaycastHit2D bottomRightTile = getRayCast(pos.x + spriteSizeTile, pos.y - spriteSizeTile, "Floor", spriteNames[selectIndex]);

        if (tile)
        {
            if (!rightTile && !bottomTile)
            {
                tile.transform.Find("BottomRight").GetComponent<SpriteRenderer>().sprite = spriteParts[(int)SpriteSegment.BR_BR];
            }
            else if (rightTile && !bottomTile)
            {
                tile.transform.Find("BottomRight").GetComponent<SpriteRenderer>().sprite = spriteParts[(int)SpriteSegment.BL_BR];
            }
            else if (!rightTile && bottomTile)
            {
                tile.transform.Find("BottomRight").GetComponent<SpriteRenderer>().sprite = spriteParts[(int)SpriteSegment.UR_BR];
            }
            else if (rightTile && bottomTile)
            {
                if (bottomRightTile)
                {
                    tile.transform.Find("BottomRight").GetComponent<SpriteRenderer>().sprite = spriteParts[(int)SpriteSegment.UL_BR];
                }
                else
                {
                    tile.transform.Find("BottomRight").GetComponent<SpriteRenderer>().sprite = spriteParts[(int)SpriteSegment.C_BR];
                }
            }
        }

        if (start)
        {
            if (rightTile) { setBottomLeft(rightTile.transform.gameObject, rightTile.transform.position, false); }
            if (bottomTile) { setUpperRight(bottomTile.transform.gameObject, bottomTile.transform.position, false); }
            if (bottomRightTile) { setUpperLeft(bottomRightTile.transform.gameObject, bottomRightTile.transform.position, false); }
        }
    }

    private void setSpriteParts(string sheetName)
    {
        spriteParts = AssetDatabase.LoadAllAssetsAtPath("Assets/Sprites/Floor/" + sheetName + ".png").OfType<Sprite>().ToArray();
    }

    public Sprite getSpriteByName(string spriteName)
    {
        return spriteParts.Where(x => x.name == spriteName).ToArray()[0];
    }
}
