
using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class SpriteMovementController : MonoBehaviour
{

    [SerializeField]
    private MonoBehaviour m_MoveInput;

    [SerializeField]
    private float m_WalkForce = 120f;

    [SerializeField]
    private float m_MaxWalkSpeed = 3f;

    [SerializeField]
    private float m_JumpForce = 30f;

    [SerializeField]
    private Rigidbody2D m_Rigidbody2D;

    [SerializeField]
    private LayerMask m_GroundLayer;

    [SerializeField]
    private float m_GroundDistanceCheck = 0.6f;

    [SerializeField]
    private float m_GroundCheckHorizontalOffset = 0.1f;

    [SerializeField]
    private Animator m_Animator;

    [SerializeField]
    private Transform m_Sprite;


    [SerializeField]
    private float m_AirControl = 80f;

    private IMoveInput m_MoveInputInterface;

    private void Awake()
    {
        m_MoveInputInterface = m_MoveInput as IMoveInput;
    }

    // Update is called once per frame
    void Update()
    {

        SetSpriteDirection();
        UpdateAnimation();
    }


    private void FixedUpdate()
    {
        ApplyMovement();
        ApplyJump();
    }

    public void ApplyMovement()
    {
        if (IsGrounded())
            m_Rigidbody2D.AddForce(m_MoveInputInterface.GetMoveInput() * m_WalkForce);
        else
            m_Rigidbody2D.AddForce(m_MoveInputInterface.GetMoveInput() * m_AirControl);
        
        Vector2 velocity = m_Rigidbody2D.linearVelocity;
        velocity.x = Mathf.Clamp(velocity.x, -m_MaxWalkSpeed, m_MaxWalkSpeed);

        m_Rigidbody2D.linearVelocity = velocity;
        
    }

    public void ApplyJump()
    {
        if (m_MoveInputInterface.GetJumpInput() && IsGrounded())
        {
            //m_WantsToJump = false;
            m_Rigidbody2D.AddForce(transform.up * m_JumpForce, ForceMode2D.Impulse);
        }
    }


    public void SetSpriteDirection()
    {
        if (m_Rigidbody2D.linearVelocity.x > 0.01f)
            m_Sprite.localScale = new Vector3(1, 1, 1);
        else if (m_Rigidbody2D.linearVelocity.x < -0.01f)
            m_Sprite.localScale = new Vector3(-1, 1, 1);
    }

    public void UpdateAnimation()
    {
        if (!IsGrounded())
        {
            m_Animator.SetBool("IsFalling", true);
            m_Animator.SetBool("Walk", false);
        }
        else
        {
            m_Animator.SetBool("IsFalling", false);
            bool isWalking = Mathf.Abs(m_Rigidbody2D.linearVelocity.x) > 0.01f;
            m_Animator.SetBool("Walk", isWalking);
        }
    }

    public bool IsGrounded()
    {
        Vector2 start = new Vector2(transform.position.x, transform.position.y);
        Vector2 startLeft = start + Vector2.left * m_GroundCheckHorizontalOffset;
        Vector2 startRight = start + Vector2.right * m_GroundCheckHorizontalOffset;


        bool leftGrounded = Physics2D.Raycast(startLeft, Vector2.down, m_GroundDistanceCheck, m_GroundLayer);
        bool rightGrounded = Physics2D.Raycast(startRight, Vector2.down, m_GroundDistanceCheck, m_GroundLayer);

        return leftGrounded || rightGrounded;
    }

    public void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;


        Vector3 start = transform.position;

        // Left Ground Check
        Vector3 startLeft = start + Vector3.left * m_GroundCheckHorizontalOffset;
        Vector3 endLeft = startLeft + Vector3.down * m_GroundDistanceCheck;
        Gizmos.DrawLine(startLeft, endLeft);

        // Right Ground Check
        Vector3 startRight = start + Vector3.right * m_GroundCheckHorizontalOffset;
        Vector3 endRight = startRight + Vector3.down * m_GroundDistanceCheck;
        Gizmos.DrawLine(startRight, endRight);
    }
}
