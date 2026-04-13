using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System;
using System.Xml.Serialization;
using System.Linq;

public class CreatorMain : MonoBehaviour {

    public List<CreatorBase> scripts = new List<CreatorBase>();
    CreatorBase currentScript;


	// Use this for initialization
	void Start () {
        for (int i = 0; i < scripts.Count; i++)
        {
            scripts[i].Start();
        }
        selectScript(0);
	}
	
	// Update is called once per frame
	void Update () {
        if (!Input.GetKey(KeyCode.LeftShift) &&
            !Input.GetKey(KeyCode.LeftControl) &&
            !Input.GetKey(KeyCode.LeftAlt))
        {
            for (int i = 0; i < scripts.Count; i++)
            {
                if (Input.GetKeyDown("f" + (i + 1).ToString()))
                {
                    selectScript(i);
                }
            }
        }
        if (Input.GetKeyDown("o"))
        {
            currentScript.selectUp();
        }
        if (Input.GetKeyDown("p"))
        {
            currentScript.selectDown();
        }

        if (Input.GetKey(KeyCode.LeftShift))
        {
            for (int i = 0; i < 11; i++)
            {
                if (Input.GetKeyDown("f" + (i + 1).ToString()))
                {
                    Save(i + 1);
                }
            }
            
        }
        if (Input.GetKey(KeyCode.LeftControl))
        {
            for (int i = 0; i < 11; i++)
            {
                if (Input.GetKeyDown("f" + (i + 1).ToString()))
                {
                    if (scripts.TrueForAll(x => !x.objectsExist()))
                    {
                        Load(i + 1);
                    }
                }
            }

        }
        if (Input.GetKey(KeyCode.RightControl))
        {
            for (int i = 0; i < 11; i++)
            {
                if (Input.GetKeyDown("f" + (i + 1).ToString()))
                {
                    foreach (CreatorBase script in scripts)
                    {
                        script.deleteObjects();
                    }
                    Load(i + 1);
                }
            }

        }
    }

    private void selectScript(int index)
    {
        for (int i = 0; i < scripts.Count; i++)
        {
            scripts[i].enabled = false;
        }

        currentScript = scripts[index];
        currentScript.enabled = true;
        currentScript.Start();
    }

    private void Save(int saveFile)
    {
        string SavePath = "D:\\Unity\\Project Tower\\Assets\\Dev\\SaveFiles\\Save" + saveFile + ".xml";

        List<List<string[]>> SaveFile = new List<List<string[]>>();

        #region Floor
        List<string[]> floorSave = new List<string[]>();
        GameObject[] tiles = GameObject.FindGameObjectsWithTag("Floor");
        foreach (GameObject tile in tiles)
        {
            string[] record = new string[7];
            record[0] = tile.name;
            record[1] = tile.transform.position.x.ToString();
            record[2] = tile.transform.position.y.ToString();
            record[3] = tile.transform.Find("UpperLeft").GetComponent<SpriteRenderer>().sprite.name;
            record[4] = tile.transform.Find("UpperRight").GetComponent<SpriteRenderer>().sprite.name;
            record[5] = tile.transform.Find("BottomLeft").GetComponent<SpriteRenderer>().sprite.name;
            record[6] = tile.transform.Find("BottomRight").GetComponent<SpriteRenderer>().sprite.name;
            floorSave.Add(record);
        }
        #endregion
        #region Obstacles
        List<string[]> obstacleSave = new List<string[]>();
        GameObject[] obstacles = GameObject.FindGameObjectsWithTag("Obstacle");
        foreach (GameObject obstacle in obstacles)
        {
            ObstacleBase baseScript = obstacle.GetComponent<ObstacleBase>();
            baseScript = baseScript == null ? obstacle.GetComponentInChildren<ObstacleBase>() : baseScript;
            obstacleSave.Add(baseScript.getSaveString().ToArray());
        }
        #endregion

        #region Relations
        List<string[]> relationSave = new List<string[]>();
        GameObject[] buttonRelations = GameObject.FindGameObjectsWithTag("Obstacle").Where(x => x.name.StartsWith("Button")).ToArray();
        foreach (GameObject relation in buttonRelations)
        {
            ButtonController baseScript = relation.GetComponentInChildren<ButtonController>();
            if (baseScript.triggers.Count > 0)
            {
                string[] record = new string[baseScript.triggers.Count + 1];
                record[0] = relation.transform.parent.name;
                for (int i = 0; i < baseScript.triggers.Count; i++)
                {
                    record[i + 1] = baseScript.triggers[i].name;
                }
                relationSave.Add(record);
            }
        }
        #endregion

        SaveFile.Add(floorSave);
        SaveFile.Add(obstacleSave);

        SaveFile.Add(relationSave);

        Type SaveType = SaveFile.GetType();
        XmlSerializer xmlSerial = new XmlSerializer(SaveType);
        TextWriter writer = new StreamWriter(SavePath);


        xmlSerial.Serialize(writer, SaveFile);

        writer.Close();
    }

    private void Load(int saveFile)
    {
        FileStream stream = null;
        stream = new FileStream("D:\\Unity\\Project Tower\\Assets\\Dev\\SaveFiles\\Save" + saveFile + ".xml", FileMode.Open);

        XmlSerializer Serial = new XmlSerializer(typeof(List<List<string[]>>));
        stream.Position = 0;

        List<List<string[]>> LoadFile;

        LoadFile = (List<List<string[]>>)Serial.Deserialize(stream);
        stream.Close();

        if (LoadFile != null)
        {
            #region Floor
            List<string[]> floorSave = LoadFile[0];
            selectScript(0);
            currentScript.selectReset();
            FloorCreator floorScript = (FloorCreator)currentScript;
            for (int i = 0; i < currentScript.ObjectList.Count; i++)
            {
                List<string[]> currentTile = floorSave.Where(x => x[0] == currentScript.ObjectList[i]).ToList();
                foreach (string[] tile in currentTile)
                {
                    GameObject singleTile = (GameObject)Instantiate(floorScript.prefab, new Vector3(float.Parse(tile[1]), float.Parse(tile[2]), 0), Quaternion.identity);
                    singleTile.name = tile[0];
                    singleTile.transform.Find("UpperLeft").GetComponent<SpriteRenderer>().sprite = floorScript.getSpriteByName(tile[3]);
                    singleTile.transform.Find("UpperRight").GetComponent<SpriteRenderer>().sprite = floorScript.getSpriteByName(tile[4]);
                    singleTile.transform.Find("BottomLeft").GetComponent<SpriteRenderer>().sprite = floorScript.getSpriteByName(tile[5]);
                    singleTile.transform.Find("BottomRight").GetComponent<SpriteRenderer>().sprite = floorScript.getSpriteByName(tile[6]);
                }
                currentScript.selectDown();
            }
            #endregion
            #region Obstacles
            List<string[]> obstacleSave = LoadFile[1];
            selectScript(1);
            currentScript.selectReset();
            ObstacleCreator obstacleScript = (ObstacleCreator)currentScript;
            for (int i = 0; i < currentScript.ObjectList.Count; i++)
            {
                List<string[]> currentObstacle = obstacleSave.Where(x => x[0].StartsWith(currentScript.ObjectList[i])).ToList();
                foreach (string[] obstacle in currentObstacle)
                {
                    GameObject singleObstacle = Instantiate(obstacleScript.Obstacles[i], new Vector3(float.Parse(obstacle[1]), float.Parse(obstacle[2]), 0), Quaternion.identity);
                    ObstacleBase baseScript = singleObstacle.GetComponent<ObstacleBase>();
                    baseScript = baseScript == null ? singleObstacle.GetComponentInChildren<ObstacleBase>() : baseScript;
                    baseScript.setFromString(obstacle);
                }
                currentScript.selectDown();
            }
            #endregion

            #region Relations
            List<string[]> relationSave = LoadFile[LoadFile.Count-1];
            foreach (var relation in relationSave)
            {
                GameObject currentObject = GameObject.Find(relation[0]);
                for (int i = 1; i < relation.Length; i++)
                {
                    ButtonController baseScript = currentObject.GetComponentInChildren<ButtonController>();
                    if (baseScript != null)
                    {
                        ObstacleBase subScript = GameObject.Find(relation[i]).GetComponent<ObstacleBase>();
                        subScript = baseScript == null ? GameObject.Find(relation[i]).GetComponentInChildren<ObstacleBase>() : subScript;
                        baseScript.triggers.Add(subScript);
                    }
                }
            }
            #endregion
        }

        selectScript(0);
    }
}
