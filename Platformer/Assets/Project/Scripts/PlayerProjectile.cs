using UnityEngine;

public class PlayerProjectile : MonoBehaviour
{
    [SerializeField]
    private float m_MovementForce;

    [SerializeField]
    private float m_LifeTime;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, m_LifeTime);
       
    }




}
