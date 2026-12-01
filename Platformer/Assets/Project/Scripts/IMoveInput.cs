using System;
using UnityEngine;


public interface IMoveInput 
{
    public bool GetJumpInput();
    public Vector2 GetMoveInput();
}
