using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleCreator : CreatorBase
{
    public List<GameObject> Obstacles = new List<GameObject>();
    public List<SelectType> SelectTypes = new List<SelectType>();

    // Use this for initialization
    public override void Start () {
        base.Start();
        mainTag = "Obstacle";
        for (int i = 0; i < Obstacles.Count; i++)
        {
            objectList.Add(Obstacles[i].name);
        }
        selectType = SelectTypes[selectIndex];
    }

    protected override void selectAdd()
    {
        switch (selectIndex)
        {
            case 0:
                {
                    RaycastHit2D check = getRayCast(selectors[0].transform.position.x, selectors[0].transform.position.y, "Obstacle");
                    if (!check)
                    {
                        setName(Instantiate(Obstacles[selectIndex], selectors[0].transform.position, Quaternion.identity));
                    }
                    break;
                }
            case 1:
                {
                    foreach (GameObject s in selectors)
                    {
                        RaycastHit2D check = getRayCast(s.transform.position.x, s.transform.position.y, "Obstacle");
                        if (check)
                        {
                            return;
                        }
                    }
                    GameObject slideBridge = setName(Instantiate(Obstacles[selectIndex], startingPos, Quaternion.identity));
                    slideBridge.GetComponent<SlideBridgeController>().SetSlide(selectors.Length,lineDir);
                    break;
                }
            default:
                break;
        }
    }
    protected override void selectDelete()
    {
        foreach (GameObject s in selectors)
        {
            RaycastHit2D check = getRayCast(s.transform.position.x, s.transform.position.y, "Obstacle");
            if (check)
            {
                if (check.collider.transform.parent != null)
                {
                    Destroy(check.collider.transform.parent.gameObject);
                }
                else
                {
                    Destroy(check.collider.gameObject);
                }
            }
        }
    }
    public override void selectUp()
    {
        base.selectUp();
        selectType = SelectTypes[selectIndex];
    }
    public override void selectDown()
    {
        base.selectDown();
        selectType = SelectTypes[selectIndex];
    }
    public override void selectReset()
    {
        base.selectReset();
        selectType = SelectTypes[selectIndex];
    }
}
