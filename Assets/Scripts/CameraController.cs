using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public RobotController robot;
    [SerializeField] Collider2D cameraBoundsArea;
    [SerializeField] Rigidbody2D rb;

    // Update is called once per frame
    void Update()
    {
        //Camera movement is based on player being/not being in area with restricted camera movement (See RobotController)
        if (robot.camFollowX)
        {
            gameObject.transform.position = new Vector3(robot.transform.position.x, gameObject.transform.position.y, -10f);
        }
        else
        {
            //gameObject.transform.position = new Vector3(robot.currentCamBoundX.position.x, gameObject.transform.position.y, -10f); //Unfinished
        }

        //Camera moves (with SmoothDamp) to a certain X/Y based on the position and scale of the bound's transform <---
        //Add another variable for direction (since camera is reposisitoned differently based on if robot is at Top/Bottom Y-bound or Left/Right X-bound) <---

        if (robot.camFollowY)
        {
            gameObject.transform.position = new Vector3(gameObject.transform.position.x, robot.transform.position.y, -10f);
        }
        else
        {

        }
    }
}
