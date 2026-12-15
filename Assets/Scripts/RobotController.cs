using UnityEngine;
using System;
using Unity.PlasticSCM.Editor.WebApi;
using Unity.Mathematics;

public enum Sides
{
    None,
    Top,
    Bottom,
    Left,
    Right
}

public class RobotController : MonoBehaviour
{

    [SerializeField] Rigidbody2D rb;

    [SerializeField] float maxSpeed;
    [SerializeField] float maxAirSpeed;
    [SerializeField] float airMoveForce;
    [SerializeField] float jumpPower;
    [SerializeField] float gravityDefault;
    [SerializeField] float gravityJump;

    [Header("Colliders")]
    float colOffset = 0.5f;
    float colWidth = 0.8f;
    float colThickness = 0.05f;

    [Header("Layer Masks")]
    [SerializeField] LayerMask GroundLayer;


    void Start()
    {
        
    }

    void FixedUpdate()
    {
        if (CheckGround() == Sides.Bottom)
        {
            MoveOnGround();
        }
        else if (CheckGround() == Sides.None)
        {
            MoveInAir();
        }
    }

    public void MoveOnGround()
    {
        Vector3 moveAdded = Vector2.zero;
        rb.gravityScale = 10f;

        if (Input.GetKey(KeyCode.A))
        {
            moveAdded += new Vector3(-maxSpeed * Time.fixedDeltaTime, 0);
        }
        if (Input.GetKey(KeyCode.D))
        {
            moveAdded += new Vector3(maxSpeed * Time.fixedDeltaTime, 0);
        }
        if (Input.GetKey(KeyCode.Space))
        {
            Debug.Log("JUMPED!");
            rb.gravityScale = 10f;
            moveAdded += new Vector3(0, jumpPower * Time.fixedDeltaTime);
        }
        gameObject.transform.position += moveAdded;
    }

    public void MoveInAir()
    {
        Vector2 forceAdded = Vector2.zero;

        if (Input.GetKey(KeyCode.A))
        {
            forceAdded = new Vector2(-airMoveForce * Time.fixedDeltaTime, 0);
        }
        else if (Input.GetKey(KeyCode.D))
        {
            forceAdded = new Vector2(airMoveForce * Time.fixedDeltaTime, 0);
        }
        else
        {
            forceAdded = -forceAdded;
        }
        rb.AddForce(forceAdded);

        rb.velocity = new Vector2(Mathf.Clamp(rb.velocity.x, -maxSpeed, maxSpeed), rb.velocity.y);

        //Replace all AddForce with manual position control, also for Jump <---
    }

    public Sides CheckGround()
    {
        Vector2 robot_pos = gameObject.transform.position;
        Debug.Log($"Position: {gameObject.transform.position}");
        Sides currentSide;

        //Bottom
        Collider2D Bot = Physics2D.OverlapBox(new Vector2(robot_pos.x, robot_pos.y - colOffset), new Vector2(colWidth, colThickness), angle: 0, GroundLayer);
        //Top
        Collider2D Top = Physics2D.OverlapBox(new Vector2(robot_pos.x, robot_pos.y + colOffset), new Vector2(colWidth, colThickness), angle: 0, GroundLayer);
        //Left
        Collider2D Left = Physics2D.OverlapBox(new Vector2(robot_pos.x - colOffset, robot_pos.y), new Vector2(colThickness, colWidth), angle: 0, GroundLayer);
        //Right
        Collider2D Right = Physics2D.OverlapBox(new Vector2(robot_pos.x + colOffset, robot_pos.y), new Vector2(colThickness, colWidth), angle: 0, GroundLayer);

        Debug.Log($"Bottom Col Pos: {new Vector2(robot_pos.x, robot_pos.y - colOffset)}");

        if (Bot) currentSide = Sides.Bottom;
        else if (Top) currentSide = Sides.Top;
        else if (Left) currentSide = Sides.Left;
        else if (Right) currentSide = Sides.Right;
        else currentSide = Sides.None;

        Debug.Log($"Current Side: {currentSide}");
        return currentSide;
    }
}
