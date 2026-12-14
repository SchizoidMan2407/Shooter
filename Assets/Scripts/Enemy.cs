
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    public enum State
    {
        idle,
        patrolling,
        chasing,
        attacking
    }

    [Header("Enemy Settings")]
    public int health = 100;
    public Material hitmat;

    [Header("Enemy Shooting Settings")]
    public GameObject bulletPrefab;
    public Transform bulletSpawnPoint;
    public GameObject weaponFlash;
    public float bloom = 0.75f;
    public float fireRate = 0.5f;
    private float lastShotTime = 0f;

    [Header("AI Settings")]
    public State state = State.idle;
    public int currentPointIndex = 0;
    public Vector3 currentTarget;
    public float positionThreshold = 2f;
    public float idleTime = 5f;
    public float attackDistance = 5f;
    public float maxVisionDistance = 20f;
    public float minimumChasingHealth = 30f;

    public Transform[] patrolPoints;

    private NavMeshAgent agent;
    private float idleTimeCounter;
    private Transform playerTransform;
    private bool canSeePlayer;
    private Vector3 lastKnownPlayerPosition;

    private Rigidbody rb;
    private Renderer rend;
    private Material originalMaterial;
    public AudioClip shootingSFX;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rend = GetComponent<Renderer>();
        originalMaterial = rend.material;

        agent = GetComponent<NavMeshAgent>();

        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }

        GameObject patrolPointParent = GameObject.FindWithTag("PatrolPoint");
        if (patrolPointParent != null)
        {
            patrolPoints = patrolPointParent.GetComponentsInChildren<Transform>()
                .Where(t => t != patrolPointParent.transform)
                .ToArray();
        }
    }

    private void Update()
    {
        LookForPlayer();

        switch (state)
        {
            case State.idle:
                Idle();
                break;
            case State.patrolling:
                Patrolling();
                break;
            case State.attacking:
                Attacking();
                break;
            case State.chasing:
                Chasing();
                break;
        }

        rb.linearVelocity = Vector3.zero;

        LookAtPlayer();
        SetLastKnownPlayerPosition();
    }

    private void LookForPlayer()
    {
        if (playerTransform == null) return;

        Vector3 directionToPlayer = playerTransform.position - transform.position;
        RaycastHit hit;

        if (Physics.Raycast(transform.position, directionToPlayer, out hit, maxVisionDistance))
        {
            canSeePlayer = (hit.transform == playerTransform);
        }
        else
        {
            canSeePlayer = false;
        }

        if (canSeePlayer && state != State.attacking)
        {
            state = State.chasing;
        }
    }

    private void Idle()
    {
        agent.ResetPath();
        idleTimeCounter -= Time.deltaTime;

        if (idleTimeCounter < 0)
        {
            state = State.patrolling;
            idleTimeCounter = idleTime;
        }
    }

    private void Patrolling()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;

        if (Vector3.Distance(transform.position, currentTarget) < positionThreshold)
        {
            float chance = Random.Range(0f, 100f);
            if (chance < 10f)
            {
                state = State.idle;
                return;
            }

            currentPointIndex++;
            currentTarget = patrolPoints[currentPointIndex % patrolPoints.Length].position;
        }
        else
        {
            agent.SetDestination(currentTarget);
        }
    }

    private void Attacking()
    {
        idleTimeCounter = idleTime;
        agent.ResetPath();

        // Trigger shooting mechanic
        Shoot();

        if (Vector3.Distance(transform.position, playerTransform.position) > attackDistance || !canSeePlayer)
        {
            if (health < minimumChasingHealth)
            {
                state = State.patrolling;
            }
            else
            {
                state = State.chasing;
            }
        }
    }

    private void Shoot()
    {
        if (Time.time > lastShotTime + fireRate)
        {
            Vector3 directionToPlayer = playerTransform.position - transform.position;
            directionToPlayer.Normalize();

            Quaternion bulletRotation = Quaternion.LookRotation(directionToPlayer);

            float maxInaccuracy = 10f;
            float currentInaccuracy = bloom * maxInaccuracy;

            float randomYaw = Random.Range(-currentInaccuracy, currentInaccuracy);
            float randomPitch = Random.Range(-currentInaccuracy, currentInaccuracy);

            bulletRotation *= Quaternion.Euler(randomPitch, randomYaw + 90f, 0f);

            Instantiate(bulletPrefab, bulletSpawnPoint.position, bulletRotation);

            if (weaponFlash != null)
            {
                Instantiate(weaponFlash, bulletSpawnPoint.position, bulletSpawnPoint.rotation);
            }

            if (shootingSFX != null) { 
                AudioManager.instance.PlaySFX(shootingSFX, 0.5f); 
            } 

            lastShotTime = Time.time;
        }
    }

    private void Chasing()
    {
        idleTimeCounter = idleTime;
        agent.SetDestination(lastKnownPlayerPosition);

        if (health < minimumChasingHealth)
        {
            state = State.patrolling;
        }
        else if (Vector3.Distance(transform.position, playerTransform.position) <= attackDistance && canSeePlayer)
        {
            state = State.attacking;
        }
        else if (Vector3.Distance(transform.position, playerTransform.position) > maxVisionDistance)
        {
            state = State.patrolling;
        }
        else if (Vector3.Distance(transform.position, currentTarget) < positionThreshold && !canSeePlayer)
        {
            state = State.patrolling;
        }
    }

    private void LookAtPlayer()
    {
        if (canSeePlayer && playerTransform != null)
        {
            transform.LookAt(new Vector3(playerTransform.position.x, transform.position.y, playerTransform.position.z));
        }
    }

    private void SetLastKnownPlayerPosition()
    {
        if (canSeePlayer && playerTransform != null)
        {
            lastKnownPlayerPosition = playerTransform.position;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!enabled) return;

        if (collision.gameObject.CompareTag("Damage"))
        {
            health -= 10;

            if (health <= 0)
            {
                Die();
            }
            else
            {
                StartCoroutine(Blink());
            }
        }
    }

    private void Die()
    {
       Destroy(gameObject);
    }

    private IEnumerator Blink()
    {
        rend.material = hitmat;
        yield return new WaitForSeconds(0.1f);
        rend.material = originalMaterial;
    }
}
