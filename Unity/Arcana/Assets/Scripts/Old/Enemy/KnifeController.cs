using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum KnifeShot { Normal, sHome }

public class KnifeController : StateController
{

    public int shots = 3;
    public int disperse = 6;
    public bool startRight = true;
    public KnifeShot shotType;
    public int moveLimit = 4;
    public bool msgMode;
    public bool blastMode = true;
    public float msgInterval = 0.4f;
    public int knifeMoveSpeed = 3;

    private bool goRight;
    private float currentMove;
    private bool floatHang;
    private float floatHangMax = 0.2f;
    private float currentFloatHang = 0f;

    private GameObject mainKnife;

    // Use this for initialization
    void Start () {
        verticalState = VerticalState.Float;
        goRight = startRight;
        moveSpeed = knifeMoveSpeed;
        mainKnife = transform.GetChild(0).gameObject;
	}

    // Update is called once per frame
    protected override void  Update() {
        mainKnife.transform.Rotate(Vector3.back * Time.deltaTime * 200);

        if (!floatHang)
        {
            bool limitReached = moveActorHorizontalLimited(goRight ? 1 : -1, ref currentMove, moveLimit);
            if (limitReached)
            {
                floatHang = true;
                currentMove = 0f;
            }
        }
        else
        {
            currentFloatHang += Time.deltaTime;
            if (currentFloatHang > floatHangMax)
            {
                currentFloatHang = 0f;
                floatHang = false;
                goRight = !goRight;
            }
        }

        base.Update();
    }
}
