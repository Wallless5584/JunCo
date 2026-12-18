using System.Collections;
using System.Collections.Generic;
using UnityEditor.SceneManagement;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public RobotController robot;
    [SerializeField] Collider2D cameraBound1;
    [SerializeField] Collider2D cameraBound2;
    [SerializeField] float camFollowSpeed;
    [SerializeField] float camFollowTime;
    [SerializeField] float camPosZ;
    [SerializeField] Rigidbody2D rb;
    Vector3 camFollowSpeedVector;

    private void Awake()
    {
        camFollowSpeedVector = new Vector3(camFollowSpeed * Time.deltaTime, camFollowSpeed * Time.deltaTime);
    }

    // Update is called once per frame
    void LateUpdate()
    {
        //Camera movement is based on player being/not being in area with restricted camera movement (See RobotController)

        if (robot.currentCamBound)
        {
            ColliderDistance2D camBoundColPos = Physics2D.Distance(robot.col, robot.currentCamBound);
            SmoothMovement(gameObject.transform.position, camBoundColPos.pointB);
        }
        else
        {
            SmoothMovement(gameObject.transform.position, robot.transform.position);
        }
        //SmoothMovement(gameObject.transform.position, robot.transform.position);
    }

    void SmoothMovement(Vector2 currentPos, Vector2 targetPos)
    {
        gameObject.transform.position = Vector3.SmoothDamp(currentPos, targetPos, ref camFollowSpeedVector, camFollowTime) + new Vector3(0,0,-10f);
    }
}
