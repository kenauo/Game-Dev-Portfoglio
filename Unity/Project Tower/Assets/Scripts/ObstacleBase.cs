using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum Direction { Up, Down, Left, Right}

public abstract class ObstacleBase : MonoBehaviour {

    public abstract void Action();

    public virtual List<string> getSaveString()
    {
        return new List<string>
        {
            gameObject.name,
            gameObject.transform.position.x.ToString(),
            gameObject.transform.position.y.ToString()
        };
    }
    public virtual void setFromString(string[] setString)
    {
        gameObject.name = setString[0];
    }
}
