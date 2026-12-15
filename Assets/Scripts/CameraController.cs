using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public RobotController robot;

    // Update is called once per frame
    void Update()
    {
        gameObject.transform.position = new Vector3(robot.transform.position.x, robot.transform.position.y, -10f);
    }
}
