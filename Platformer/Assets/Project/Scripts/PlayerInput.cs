using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour, IMoveInput
{

    public Vector2 MoveInput { get; private set; }


    public bool Fire
    {
        get
        {
            if (m_WantsToFire)
            {
                m_WantsToFire = false;
                return true;
            }
            return false;
        }
    }


    private bool m_WantsToJump = false;
    private bool m_WantsToFire = false;


    public bool GetJumpInput()
    {
        if (m_WantsToJump)
        {
            m_WantsToJump = false;
            return true;
        }
        return false;
    }

    public Vector2 GetMoveInput()
    {
        return MoveInput;
    }

    // Update is called once per frame
    private void Update()
    {
        MovementInput();
        JumpInput();
        FireInput();
    }

    private void MovementInput()
    {
        Vector2 input = Vector2.zero;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
        {
            input.x -= 1f;
        }

        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
        {
            input.x += 1f;
        }

        MoveInput = input.normalized;
    }

    private void JumpInput()
    {
        if (!m_WantsToJump)
            m_WantsToJump = Keyboard.current.spaceKey.wasPressedThisFrame;
    }

    private void FireInput()
    {
        if (!m_WantsToFire)
            m_WantsToFire = Mouse.current.leftButton.wasPressedThisFrame;
    }
}
