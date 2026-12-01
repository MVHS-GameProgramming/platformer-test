using UnityEngine;

public class EnemyAIController : MonoBehaviour, IMoveInput
{

    [SerializeField]
    private Transform m_PatrolPoint1;

    [SerializeField]
    private Transform m_PatrolPoint2;

    [SerializeField]
    private float m_WaypointMaxDistance;

    [SerializeField]
    private Transform m_EnemyCharacter;

    private bool m_PatrolPointReached;
    private Transform m_TargetPatrolPoint;
    private Vector2 m_MoveInput;

    private void Start()
    {
        m_TargetPatrolPoint = m_PatrolPoint1;
        m_PatrolPointReached = false;
    }

    public bool GetJumpInput()
    {
        return false;
    }

    public Vector2 GetMoveInput()
    {
        return m_MoveInput;
    }

    private void Update()
    {
        float distanceToWaypoint = Vector2.Distance(m_EnemyCharacter.position, m_TargetPatrolPoint.position);

        if (distanceToWaypoint < m_WaypointMaxDistance && !m_PatrolPointReached)
        {
            m_PatrolPointReached = true;
            m_TargetPatrolPoint = m_TargetPatrolPoint == m_PatrolPoint1 ? m_PatrolPoint2 : m_PatrolPoint1;
        }
        else if (distanceToWaypoint > m_WaypointMaxDistance)
        {
            m_PatrolPointReached = false;
        }

        Vector2 direction = (Vector2)(m_TargetPatrolPoint.position - m_EnemyCharacter.position);
        m_MoveInput = direction.normalized;

    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(m_PatrolPoint1.position, 0.1f);
        Gizmos.DrawSphere(m_PatrolPoint2.position, 0.1f);
    }



}
