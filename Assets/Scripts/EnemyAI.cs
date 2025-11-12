using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Patrol Settings")]
    public Transform[] waypoints;
    public float moveSpeed = 2f;
    public float waypointReachDistance = 0.5f;
    public float waitTimeAtWaypoint = 2f; // NOVO: Tempo de espera
    private int currentWaypointIndex = 0;
    private float waitTimer = 0f; // NOVO: Timer da espera
    private bool isWaiting = false; // NOVO: Está esperando?

    [Header("Detection Settings")]
    public float detectionRange = 5f;
    public float fieldOfViewAngle = 60f;
    public LayerMask playerLayer;
    private Transform player;
    private bool hasDetectedPlayer = false;

    [Header("Animation")]
    public Animator animator;
    private bool isMoving = false;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }
    }

    void Update()
    {
        Patrol();
        DetectPlayer();
        UpdateAnimation();
    }

    void Patrol()
    {
        if (waypoints.Length == 0) return;

        // Se tá esperando, conta o timer
        if (isWaiting)
        {
            waitTimer += Time.deltaTime;
            isMoving = false; // Para a animação de andar

            if (waitTimer >= waitTimeAtWaypoint)
            {
                // Terminou de esperar, vai pro próximo waypoint
                isWaiting = false;
                waitTimer = 0f;
                currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
            }
            return; // Não move enquanto espera
        }

        // Guarda posição anterior
        Vector3 previousPosition = transform.position;

        // Move em direção ao waypoint atual
        Transform targetWaypoint = waypoints[currentWaypointIndex];
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetWaypoint.position,
            moveSpeed * Time.deltaTime
        );

        // Detecta se tá se movendo
        isMoving = Vector3.Distance(previousPosition, transform.position) > 0.01f;

        // Olha na direção do movimento
        Vector3 direction = (targetWaypoint.position - transform.position).normalized;
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);
        }

        // Chegou no waypoint? Começa a esperar
        if (Vector3.Distance(transform.position, targetWaypoint.position) < waypointReachDistance)
        {
            isWaiting = true; // NOVO: Ativa modo espera
            Debug.Log("Esperando no waypoint...");
        }
    }

    void UpdateAnimation()
    {
        if (animator == null) return;
        animator.SetBool("isWalking", isMoving);
    }

    void DetectPlayer()
    {
        if (hasDetectedPlayer) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        if (distanceToPlayer > detectionRange) return;

        Vector3 directionToPlayer = (player.position - transform.position).normalized;
        float angleToPlayer = Vector3.Angle(transform.forward, directionToPlayer);

        if (angleToPlayer < fieldOfViewAngle / 2f)
        {
            RaycastHit hit;
            if (Physics.Raycast(transform.position, directionToPlayer, out hit, detectionRange))
            {
                if (hit.transform.CompareTag("Player"))
                {
                    PlayerDetected();
                }
            }
        }
    }

    void PlayerDetected()
    {
        hasDetectedPlayer = true;
        isMoving = false;
        
        if (animator != null)
        {
            animator.SetTrigger("Detected");
        }

        Debug.Log("🚨 INIMIGO TE VIU!");
        GameManager.Instance.PlayerDetected();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Vector3 leftBoundary = Quaternion.Euler(0, -fieldOfViewAngle / 2, 0) * transform.forward * detectionRange;
        Vector3 rightBoundary = Quaternion.Euler(0, fieldOfViewAngle / 2, 0) * transform.forward * detectionRange;

        Gizmos.DrawLine(transform.position, transform.position + leftBoundary);
        Gizmos.DrawLine(transform.position, transform.position + rightBoundary);
    }
}