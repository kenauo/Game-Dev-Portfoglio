using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonController : ObstacleBase
{
    public List<ObstacleBase> triggers = new List<ObstacleBase>();
    public bool stayPressed = false;
    private bool pressed = false;

    public override void Action()
    {
        foreach (ObstacleBase trigger in triggers)
        {
            trigger.Action();
        }
    }
    public override List<string> getSaveString()
    {
        List<string> saveString = base.getSaveString();
        saveString[0] = transform.parent.name;
        saveString.Add(stayPressed.ToString());
        return saveString;
    }
    public override void setFromString(string[] setString)
    {
        transform.parent.name = setString[0];
        this.stayPressed = bool.Parse(setString[3]);
    }

    void OnTriggerEnter2D(Collider2D coll)
    {
        if (!pressed && coll.gameObject.tag == "PlayerLegs")
        {
            Action();
            GetComponent<SpriteRenderer>().color = Color.black;
            pressed = true;
        }
    }
    void OnTriggerExit2D(Collider2D coll)
    {
        if (!stayPressed)
        {
            if (coll.gameObject.tag == "PlayerLegs")
            {
                GetComponent<SpriteRenderer>().color = Color.white;
                pressed = false;
            }
        }
    }
}
