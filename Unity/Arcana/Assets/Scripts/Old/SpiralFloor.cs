using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SpiralDir
{
    Left = 180, Right = 0, Forward = 90, Backward = -90
}


public class SpiralFloor : MonoBehaviour {

    public int radius;
    public float rounds;
    public int slope;
    public float elevation;
    public bool reverse;

    public SpiralDir enterTriggerEntry;
    public SpiralDir enterTriggerExit;
    public SpiralDir exitTriggerEntry;
    public SpiralDir exitTriggerExit;

    public int partRotation;
    public float triggerAdjustDistance;
    public float partLenght = 3;
    public bool slowdown;

	// Use this for initialization
	void Start () {
        GameObject startRamp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        startRamp.name = "StartRamp";
        startRamp.transform.position = transform.position;
        startRamp.transform.localScale = new Vector3(1, transform.localScale.y, 1);
        startRamp.layer = LayerMask.NameToLayer("Floor");

        //Start Ramp Spacing
        transform.localScale = new Vector3(partLenght, transform.localScale.y, transform.localScale.z);
        transform.Rotate(new Vector3(0,0, slope));
        Collider boxCollider = GetComponent<BoxCollider>();
        if (slope > 0)
        {
            transform.Translate(new Vector3(transform.position.x - boxCollider.bounds.min.x + (startRamp.transform.localScale.x / 2f), transform.position.y - boxCollider.bounds.min.y, 0), Space.World);
        }
        else
        {
            transform.Translate(new Vector3(transform.position.x - boxCollider.bounds.min.x + (startRamp.transform.localScale.x / 2f), transform.position.y - boxCollider.bounds.max.y, 0), Space.World);
        }
        transform.RotateAround(startRamp.transform.position, Vector3.down,(int) enterTriggerExit);

        //Center
        GameObject center = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        center.name = "Center";
        center.transform.position = transform.position;
        if (reverse)
            center.transform.Translate(transform.forward * -radius);
        else
            center.transform.Translate(transform.forward * radius);
        transform.parent = center.transform;
        startRamp.transform.parent = center.transform;

        int parts = (int)(rounds * (360 / partRotation));

        //Enter Trigger
        GameObject enterTrigger = GameObject.CreatePrimitive(PrimitiveType.Cube);
        BoxCollider enterTriggerCol = enterTrigger.GetComponent<BoxCollider>();
        enterTrigger.name = "EnterTrigger";
        enterTriggerCol.isTrigger = true;
        enterTrigger.transform.localScale = new Vector3(0.1f, 3, 0.1f);
        enterTrigger.transform.position = startRamp.transform.position +
            triggerAdjust(startRamp, enterTriggerExit, triggerAdjustDistance)
            + new Vector3(0, enterTrigger.transform.localScale.y / 2, 0);
        enterTrigger.AddComponent<SpiralTrigger>();
        enterTrigger.GetComponent<SpiralTrigger>().setDetails(radius, true, reverse, enterTriggerEntry, enterTriggerExit, slowdown);
        enterTrigger.transform.parent = center.transform;

        GameObject lastPart = null;
        for (int i = 0; i < parts; i++)
        {
            GameObject nextPart = GameObject.CreatePrimitive(PrimitiveType.Cube);
            nextPart.name = "Slide";
            nextPart.transform.localScale = new Vector3(partLenght, 0.001f, 2);
            nextPart.transform.position = gameObject.transform.position + new Vector3(0, (i + 1) * elevation, 0);
            nextPart.transform.parent = center.transform;
            nextPart.transform.Rotate(new Vector3(0, transform.rotation.eulerAngles.y, slope));
            nextPart.transform.RotateAround(center.transform.position, reverse ? Vector3.up : Vector3.down, partRotation * (i + 1));
            nextPart.tag = "Platform";
            nextPart.layer = LayerMask.NameToLayer("Floor");

            lastPart = nextPart;
        }

        //End Ramp
        GameObject endRamp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        endRamp.name = "EndRamp";
        endRamp.transform.localScale = new Vector3(1, transform.localScale.y, 1);
        endRamp.layer = LayerMask.NameToLayer("Floor");

        //End Ramp Spacing
        Collider endCollider = lastPart.GetComponent<BoxCollider>();
        Vector3 endPosition = new Vector3();
        switch (exitTriggerExit)
        {
            case SpiralDir.Left:
                endPosition.x = endCollider.bounds.max.x + (endRamp.transform.localScale.x / 2);
                endPosition.z = lastPart.transform.position.z;
                break;
            case SpiralDir.Right:
                endPosition.x = endCollider.bounds.min.x - (endRamp.transform.localScale.x / 2);
                endPosition.z = lastPart.transform.position.z;
                break;
            case SpiralDir.Forward:
                endPosition.x = lastPart.transform.position.x;
                endPosition.z = endCollider.bounds.min.z - (endRamp.transform.localScale.z / 2);
                break;
            case SpiralDir.Backward:
                endPosition.x = lastPart.transform.position.x;
                endPosition.z = endCollider.bounds.max.z + (endRamp.transform.localScale.z / 2);
                break;
            default:
                break;
        }
        endRamp.transform.position = new Vector3(endPosition.x,slope > 0 ? endCollider.bounds.max.y : endCollider.bounds.min.y, endPosition.z);
        endRamp.transform.parent = center.transform;


        //Exit Trigger
        GameObject exitTrigger = GameObject.CreatePrimitive(PrimitiveType.Cube);
        BoxCollider exitTriggerCol = exitTrigger.GetComponent<BoxCollider>();
        exitTrigger.name = "ExitTrigger";
        exitTriggerCol.isTrigger = true;
        exitTrigger.transform.localScale = new Vector3(0.1f, 3, 0.1f);
        exitTrigger.transform.position = endRamp.transform.position +
            triggerAdjust(endRamp, exitTriggerExit, triggerAdjustDistance)
            + new Vector3(0, exitTrigger.transform.localScale.y / 2, 0);
        exitTrigger.AddComponent<SpiralTrigger>();
        exitTrigger.GetComponent<SpiralTrigger>().setDetails(radius, false, reverse, exitTriggerEntry, exitTriggerExit, slowdown);
        exitTrigger.transform.parent = center.transform;
    }

    private Vector3 triggerAdjust(GameObject ramp, SpiralDir dir, float distance)
    {
        Vector3 adjust = Vector3.zero;
        switch (dir)
        {
            case SpiralDir.Left:
                adjust += new Vector3(-ramp.transform.localScale.x * distance, 0, 0);
                break;
            case SpiralDir.Right:
                adjust += new Vector3(ramp.transform.localScale.x * distance, 0, 0);
                break;
            case SpiralDir.Forward:
                adjust += new Vector3(0, 0, ramp.transform.localScale.z * distance);
                break;
            case SpiralDir.Backward:
                adjust += new Vector3(0, 0, -ramp.transform.localScale.z * distance);
                break;
        }

        return adjust;
    }
}

public class SpiralTrigger : MonoBehaviour
{

    private int radius;
    private bool isEntry;
    private bool reverse;
    private SpiralDir triggerEntry;
    private SpiralDir triggerExit;
    private bool slowdown;

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            float difference = 0;
            switch (triggerExit)
            {
                case SpiralDir.Left:
                    difference = transform.position.x - other.transform.position.x;
                    break;
                case SpiralDir.Right:
                    difference = other.transform.position.x - transform.position.x;
                    break;
                case SpiralDir.Forward:
                    difference = other.transform.position.z - transform.position.z;
                    break;
                case SpiralDir.Backward:
                    difference = transform.position.z - other.transform.position.z;
                    break;
            }
            print(difference);
            //if (difference > 0)
            //{
            //    other.GetComponent<PlayerController>().setSpiral(true, reverse, transform.parent.position, radius, slowdown);
            //}
            //else
            //{
            //    other.GetComponent<PlayerController>().setSpiral(false, reverse, transform.parent.position, radius, slowdown);
            //    int yExit = 0;
            //    switch (triggerEntry)
            //    {
            //        case SpiralDir.Left:
            //        case SpiralDir.Right:
            //            other.transform.position = new Vector3(other.transform.position.x, other.transform.position.y, transform.position.z);
            //            yExit = isEntry ? (int)triggerExit : (int)triggerEntry;
            //            break;
            //        case SpiralDir.Forward:
            //        case SpiralDir.Backward:
            //            other.transform.position = new Vector3(transform.position.x, other.transform.position.y, other.transform.position.z);
            //            yExit = isEntry ? (int)triggerEntry : (int)triggerExit;
            //            break;
            //        default:
            //            break;
            //    }
            //    other.transform.eulerAngles = new Vector3(other.transform.rotation.eulerAngles.x, yExit, other.transform.rotation.eulerAngles.z);
               
            //}
        }
    }

    public void setDetails(int radius, bool isEntry, bool reverse, SpiralDir triggerEntry, SpiralDir triggerExit, bool slowdown)
    {
        this.radius = radius;
        this.isEntry = isEntry;
        this.reverse = reverse;
        this.triggerEntry = triggerEntry;
        this.triggerExit = triggerExit;
        this.slowdown = slowdown;
    }
}
