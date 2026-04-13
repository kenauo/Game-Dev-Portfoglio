using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEditor;

public abstract class CreatorBase : MonoBehaviour {
    public enum SelectType { Grid, Drag, Line }

    protected string mainTag;
    protected GameObject selector;
    protected float spriteSize;
    protected SelectType selectType = SelectType.Grid;
    protected Direction lineDir = Direction.Right;
    protected Vector3 startingPos;
    protected List<string> objectList = new List<string>();
    protected int selectIndex;

    bool selectingAdd = false;
    bool selectingDelete = false;
    Vector3 prevPos;
    Color addColor = Color.green;
    Color deleteColor = Color.red;

    protected float spriteSizeTile;
    protected GameObject[] selectors;

    public List<string> ObjectList
    {
        get { return objectList; }
    }

    public virtual void Start()
    {
        selectIndex = 0;
        spriteSize = 80;
        spriteSizeTile = spriteSize / 100;
        selector = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Dev/Prefabs/Selector.prefab");
        objectList = new List<string>();
    }

    void Update()
    {
        if (!selectingAdd && !selectingDelete)
        {
            if (Input.GetMouseButtonDown(0))
            {
                startingPos = getMousePos();
                prevPos = startingPos;

                createSelector(startingPos, addColor);
                selectingAdd = true;
            }
            else if (Input.GetMouseButtonDown(1))
            {
                startingPos = getMousePos();
                prevPos = startingPos;

                createSelector(startingPos, deleteColor);
                selectingDelete = true;
            }
        }
        if (selectingAdd)
        {
            if (Input.GetMouseButtonUp(0))
            {
                selectors = GameObject.FindGameObjectsWithTag("Selector");
                selectAdd();
                foreach (GameObject s in selectors) { Destroy(s); }
                selectingAdd = false;
            }
            else
            {
                selectUpdate(addColor, selectType);
            }
        }
        if (selectingDelete)
        {
            if (Input.GetMouseButtonUp(1))
            {
                selectors = GameObject.FindGameObjectsWithTag("Selector");
                selectDelete();
                foreach (GameObject s in selectors) { Destroy(s); }
                selectingDelete = false;
            }
            else
            {
                selectUpdate(deleteColor, SelectType.Grid);
            }
        }
    }

    private void selectUpdate(Color color, SelectType select)
    {
        Vector3 currentPos = getMousePos();

        if (currentPos != prevPos)
        {
            GameObject[] selectors = GameObject.FindGameObjectsWithTag("Selector");
            foreach (GameObject s in selectors) { Destroy(s); }

            switch (select)
            {
                case SelectType.Grid:
                    {
                        int xDif = (int)Mathf.Round((currentPos.x - startingPos.x) / spriteSizeTile);
                        int yDif = (int)Mathf.Round((currentPos.y - startingPos.y) / spriteSizeTile);

                        Vector3 bottomRight = startingPos;
                        if (xDif < 0 && yDif < 0) { bottomRight = currentPos; }
                        else if (xDif < 0) { bottomRight = new Vector3(currentPos.x, startingPos.y, 0); }
                        else if (yDif < 0) { bottomRight = new Vector3(startingPos.x, currentPos.y, 0); }

                        for (int a = 0; a < (Mathf.Abs(xDif) + 1); a++)
                        {
                            for (int b = 0; b < (Mathf.Abs(yDif) + 1); b++)
                            {
                                createSelector(bottomRight + new Vector3(a * spriteSizeTile, b * spriteSizeTile, 0), color);
                            }
                        }
                        break;
                    }
                case SelectType.Drag:
                    {
                        createSelector(currentPos, color);
                        break;
                    }
                case SelectType.Line:
                    {
                        int xDif = (int)Mathf.Round((currentPos.x - startingPos.x) / spriteSizeTile);
                        int yDif = (int)Mathf.Round((currentPos.y - startingPos.y) / spriteSizeTile);

                        Vector3 bottomRight = startingPos;

                        if (Mathf.Abs(yDif) > Mathf.Abs(xDif))
                        {
                            if (yDif < 0) { bottomRight = new Vector3(startingPos.x, currentPos.y, 0); lineDir = Direction.Down; }
                            else { lineDir = Direction.Up; }
                            for (int b = 0; b < (Mathf.Abs(yDif) + 1); b++)
                            {
                                createSelector(bottomRight + new Vector3(0, b * spriteSizeTile, 0), color);
                            }
                        }
                        else
                        {
                            if (xDif < 0) { bottomRight = new Vector3(currentPos.x, startingPos.y, 0); lineDir = Direction.Left; }
                            else { lineDir = Direction.Right; }
                            for (int a = 0; a < (Mathf.Abs(xDif) + 1); a++)
                            {
                                createSelector(bottomRight + new Vector3(a * spriteSizeTile, 0, 0), color);
                            }
                        }

                        break;
                    }
                default:
                    break;
            }
            prevPos = currentPos;
        }
    }
    private void createSelector(Vector3 pos, Color color)
    {
        GameObject currentSelect = (GameObject)Instantiate(selector, pos, Quaternion.identity);
        currentSelect.transform.localScale = new Vector3(spriteSize, spriteSize, 1);
        currentSelect.GetComponent<SpriteRenderer>().color = color;
    }
    private Vector3 getMousePos()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0));
        mousePos.x = Mathf.Round(mousePos.x / spriteSizeTile) * spriteSizeTile;
        mousePos.y = Mathf.Round(mousePos.y / spriteSizeTile) * spriteSizeTile;
        mousePos.z = 0;

        return mousePos;
    }

    protected RaycastHit2D getRayCast(float x, float y, string tag)
    {
        List<RaycastHit2D> tile = Physics2D.RaycastAll(new Vector2(x, y), Vector2.zero).Where(z => z.transform.tag == tag).ToList();
        if (tile.Count > 0)
        {
            return tile[0];
        }
        else
        {
            return new RaycastHit2D();
        }
    }
    protected RaycastHit2D getRayCast(float x, float y, string tag, string name)
    {
        List<RaycastHit2D> tile = Physics2D.RaycastAll(new Vector2(x, y), Vector2.zero).Where(z => z.transform.tag == tag && z.transform.name.StartsWith(name)).ToList();
        if (tile.Count > 0)
        {
            return tile[0];
        }
        else
        {
            return new RaycastHit2D();
        }
    }
    protected GameObject setName(GameObject gameObject)
    {
        gameObject.name = gameObject.name.Remove(gameObject.name.Length - 7);
        List<GameObject> objects = GameObject.FindGameObjectsWithTag(gameObject.tag).Where(x => x.name.StartsWith(gameObject.name)).ToList();
        if (objects.Count == 0)
        {
            gameObject.name += ".1";
        }
        else
        {
            int i = 1;
            while (objects.Exists(x => x.name == gameObject.name + "." + i))
            {
                i++;
            }
            gameObject.name += ("." + i);
        }

        return gameObject;
    }

    protected abstract void selectAdd();
    protected abstract void selectDelete();
    public virtual void selectUp()
    {
        selectIndex--;
        if (selectIndex < 0)
        {
            selectIndex = objectList.Count - 1;
        }
    }
    public virtual void selectDown()
    {
        selectIndex = (selectIndex + 1) % objectList.Count;
    }
    public virtual void selectReset()
    {
        selectIndex = 0;
    }

    public bool objectsExist()
    {
        GameObject[] objects = GameObject.FindGameObjectsWithTag(mainTag);
        return objects.Length > 0;
    }
    public void deleteObjects()
    {
        GameObject[] objects = GameObject.FindGameObjectsWithTag(mainTag);
        foreach (GameObject currentObject in objects)
        {
            if (currentObject.transform.parent != null)
            {
                DestroyImmediate(currentObject.transform.parent.gameObject);
            }
            else
            {
                DestroyImmediate(currentObject);
            }
        }
    }
}
