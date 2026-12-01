using UnityEngine;

public class PlayerCollisionHandler : MonoBehaviour
{

    [SerializeField]
    private Rigidbody2D m_RigidBody;

    [SerializeField]
    private float m_BounceOfEnemyForce = 18f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Vector2 directionToPlayer = (transform.position - collision.transform.position).normalized;
            float dot = Vector2.Dot(directionToPlayer, transform.up);
            Debug.Log(dot);
            if (dot > 0.7f)
            {
                Destroy(collision.gameObject.transform.parent.gameObject);
                m_RigidBody.AddForce(transform.up * m_BounceOfEnemyForce, ForceMode2D.Impulse);

            }
        }
    }


}
