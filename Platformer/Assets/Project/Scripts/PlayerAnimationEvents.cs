using UnityEngine;

public class PlayerAnimationEvents : MonoBehaviour
{
    [SerializeField]
    PlayerFire m_PlayerFire;


    public void OnAnimationEvent_PlayerFire()
    {
        m_PlayerFire.Fire();
    }
}
