using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerFire : MonoBehaviour
{

    [SerializeField]
    private PlayerInput m_PlayerInput;

    [SerializeField]
    private Transform m_FirePoint;

    [SerializeField]
    private GameObject m_Prefab;

    [SerializeField]
    private Animator m_Animator;
    
    

    // Update is called once per frame
    void Update()
    {
        if (m_PlayerInput.Fire)
        {
            PlayerFireAnimation();
        }
    }

    private void PlayerFireAnimation()
    {
        m_Animator.SetTrigger("Attack");



    }

    // Called via Animation Event
    public void Fire()
    {
        GameObject projectile = Instantiate(m_Prefab, m_FirePoint.position, Quaternion.identity);
        projectile.transform.position = m_FirePoint.position;
        projectile.transform.rotation = m_FirePoint.rotation;
        Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            bool facingRight = m_FirePoint.lossyScale.x > 0f;
            if (facingRight)
                rb.AddRelativeForce(m_FirePoint.right * 7f, ForceMode2D.Impulse);
            else
                rb.AddRelativeForce(m_FirePoint.right * -1 * 7f, ForceMode2D.Impulse);

        }
    }
}
