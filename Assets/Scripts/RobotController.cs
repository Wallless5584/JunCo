using System;
using Unity.Mathematics;
using Unity.PlasticSCM.Editor.WebApi;
using UnityEngine;
using UnityEngine.UI;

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
    #region Fields
    [Header("Movement Constants")]
    [SerializeField] float maxSpeed;
    [SerializeField] float acceleration;
    [SerializeField] float frictionGround;
    [SerializeField] float frictionAir;   
    [SerializeField] float jumpHeight;

    [SerializeField] float gravityDefault;
    [SerializeField] float gravityAir;

    [Header("Dynamic Variables")]
    [SerializeField] Vector3 currentSpeed;
    [SerializeField] float currentFriction;
    public bool camFollowX = true;
    public bool camFollowY = true;
    public Transform currentCamBoundX;
    public Transform currentCamBoundY;

    //Collider Dimensions
    const float colOffset = 0.5f;
    const float colWidth = 0.9f;
    const float colThickness = 0.01f;
    const float camCheckColWidth = 1.5f;
    

    [Header("References")]
    public Rigidbody2D rb;
    [SerializeField] LayerMask GroundLayer;
    [SerializeField] string CamBoundXLayer;
    [SerializeField] string CamBoundYLayer;
    #endregion


    #region Unity Messages
    void Start()
    {

    }

    void FixedUpdate()
    {
        //Stats changes and restrictions based on Robot's collision with ground
        switch (CheckGround())
        {
            case Sides.Bottom:
                rb.gravityScale = gravityDefault;
                currentFriction = frictionGround;
                CheckJump();
                break;
            //case Sides.Left:
            //    rb.gravityScale = gravityAir;
            //    currentFriction = frictionAir;
            //    break;
            //case Sides.Right:
            //    rb.gravityScale = gravityAir;
            //    currentFriction = frictionAir;
            //    break;
            //case Sides.Top:
            //    rb.gravityScale = gravityAir;
            //    currentFriction = frictionAir;
            //    break;
            case Sides.None:
                rb.gravityScale = gravityAir;
                currentFriction = frictionAir;
                break;
        }

        //Updating and adding current speed to Robot's position
        UpdateXMovement();
        gameObject.transform.position += currentSpeed * Time.fixedDeltaTime;
    }
    #endregion


    #region Player Movement
    public void UpdateXMovement()
    {
        //Calculating and changing current speed
        if (Input.GetKey(KeyCode.D))
        {
            currentSpeed = new Vector3(Mathf.Lerp(currentSpeed.x, maxSpeed, acceleration), 0f);
        }
        else if (Input.GetKey(KeyCode.A))
        {
            currentSpeed = new Vector3(Mathf.Lerp(currentSpeed.x, -maxSpeed, acceleration), 0f);
        }
        else if (currentSpeed.x != 0f)
        {
            currentSpeed = new Vector3(Mathf.Lerp(currentSpeed.x, 0f, currentFriction), 0f);
        }

        //Moderating current speed
        currentSpeed = new Vector2(Mathf.Clamp(currentSpeed.x, -maxSpeed, maxSpeed), currentSpeed.y);
    }

    public void CheckJump()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            Debug.Log("JUMPED!");
            rb.velocity = new Vector2(rb.velocity.x, Mathf.Sqrt(2f * rb.gravityScale * jumpHeight));
        }
    }

    public Sides CheckGround()
    {
        Vector2 robot_pos = gameObject.transform.position;
        //Debug.Log($"Position: {gameObject.transform.position}");
        Sides currentSide;

        //Bottom
        Collider2D Bot = Physics2D.OverlapBox(new Vector2(robot_pos.x, robot_pos.y - colOffset), new Vector2(colWidth, colThickness), angle: 0, GroundLayer);
        //Top
        //Collider2D Top = Physics2D.OverlapBox(new Vector2(robot_pos.x, robot_pos.y + colOffset), new Vector2(colWidth, colThickness), angle: 0, GroundLayer);
        ////Left
        //Collider2D Left = Physics2D.OverlapBox(new Vector2(robot_pos.x - colOffset, robot_pos.y), new Vector2(colThickness, colWidth), angle: 0, GroundLayer);
        ////Right
        //Collider2D Right = Physics2D.OverlapBox(new Vector2(robot_pos.x + colOffset, robot_pos.y), new Vector2(colThickness, colWidth), angle: 0, GroundLayer);

        //Debug.Log($"Bottom Col Pos: {new Vector2(robot_pos.x, robot_pos.y - colOffset)}");

        if (Bot) currentSide = Sides.Bottom;
        //else if (Top) currentSide = Sides.Top;
        //else if (Left) currentSide = Sides.Left;
        //else if (Right) currentSide = Sides.Right;
        else currentSide = Sides.None;

        //Debug.Log($"Current Side: {currentSide}");
        return currentSide;
    }
    #endregion


    #region Camera Checks

    //Checks if Player is in Area with Camera Movement Restrictions based on LayerMask
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer(CamBoundYLayer))
        {
            currentCamBoundY = collision.gameObject.transform;
            camFollowY = false;
            Debug.Log($"ENTER Cam Y Follow: {camFollowY}");
        }
        else if (collision.gameObject.layer == LayerMask.NameToLayer(CamBoundXLayer))
        {
            currentCamBoundX = collision.gameObject.transform;
            camFollowX = false;
            Debug.Log($"ENTER Cam X Follow: {camFollowX}");
        } 
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer(CamBoundYLayer))
        {
            camFollowY = true;
            Debug.Log($"EXIT Cam Y Follow: {camFollowY}");
        }
        else if (collision.gameObject.layer == LayerMask.NameToLayer(CamBoundXLayer))
        {
            camFollowX = true;
            Debug.Log($"EXIT Cam X Follow: {camFollowX}");
        }
    }
    #endregion
}
