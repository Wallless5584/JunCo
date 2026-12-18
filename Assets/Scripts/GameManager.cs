using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] RobotController robotPrefab;
    [SerializeField] CameraController mainCamera;
    RobotController PlayerInstance;
    Vector2 spawnPos = new Vector2(0f, 10f);


    void Start()
    {
        PlayerInstance = Instantiate(robotPrefab, position:spawnPos, rotation:Quaternion.identity);
        mainCamera.robot = PlayerInstance;
    }

    void Update()
    {
        
    }
}
