using System.Collections;
using UnityEngine;

public class EnemyController : MonoBehaviour, IDamageable
{
    [Header("Movement")]
    public float moveSpeed = 2f;
    public float patrolRadius = 4f;

    [Header("Combat")]
    public float aggroRange = 5f;
    public float attackRange = 0.8f;
    public float attackCooldown = 1.5f;
    public int maxHealth = 3;

    [Header("Rewards")]
    public int xpReward = 30;

    [Header("Health Bar")]
    public Transform healthBarFill;

    private Transform player;
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private Vector2 startPosition;
    private int currentHealth;
    private float attackTimer;
    private bool isDead;
    private float healthBarFullWidth;
    private Vector3 healthBarStartPos;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        player = GameObject.FindWithTag("Player")?.transform;
        startPosition = transform.position;
        currentHealth = maxHealth;
        if (healthBarFill != null)
        {
            healthBarFullWidth = healthBarFill.localScale.x;
            healthBarStartPos = healthBarFill.localPosition;
        }
        StartCoroutine(BehaviourLoop());
    }

    IEnumerator BehaviourLoop()
    {
        while (!isDead)
        {
            if (player != null && Vector2.Distance(transform.position, player.position) <= aggroRange)
                yield return StartCoroutine(ChaseRoutine());
            else
                yield return StartCoroutine(PatrolStep());
        }
    }

    bool PlayerAlive() => player != null && player.GetComponent<PlayerController>()?.enabled == true;

    IEnumerator ChaseRoutine()
    {
        while (!isDead && PlayerAlive() && Vector2.Distance(transform.position, player.position) <= aggroRange)
        {
            float dist = Vector2.Distance(transform.position, player.position);

            if (dist <= attackRange)
            {
                rb.linearVelocity = Vector2.zero;
                animator.SetBool("isWalking", false);
                attackTimer -= Time.deltaTime;

                if (attackTimer <= 0 && PlayerAlive())
                {
                    attackTimer = attackCooldown;
                    animator.SetTrigger("attack");
                    player.GetComponent<IDamageable>()?.TakeDamage(1);
                }
            }
            else
            {
                Vector2 dir = ((Vector2)player.position - (Vector2)transform.position).normalized;
                rb.linearVelocity = dir * moveSpeed;
                animator.SetFloat("moveY", dir.y);
                animator.SetBool("isWalking", true);
                spriteRenderer.flipX = dir.x > 0;
            }

            yield return null;
        }

        rb.linearVelocity = Vector2.zero;
        animator.SetBool("isWalking", false);
    }

    IEnumerator PatrolStep()
    {
        rb.linearVelocity = Vector2.zero;
        animator.SetBool("isWalking", false);
        yield return new WaitForSeconds(Random.Range(1f, 3f));

        if (isDead || (player != null && Vector2.Distance(transform.position, player.position) <= aggroRange))
            yield break;

        Vector2 target = startPosition + Random.insideUnitCircle * patrolRadius;
        Vector2 dir = (target - (Vector2)transform.position).normalized;

        rb.linearVelocity = dir * moveSpeed;
        animator.SetFloat("moveY", dir.y);
        animator.SetBool("isWalking", true);
        spriteRenderer.flipX = dir.x > 0;

        float walkTime = Vector2.Distance(transform.position, target) / moveSpeed;
        float elapsed = 0;

        while (elapsed < walkTime && !isDead)
        {
            if (player != null && Vector2.Distance(transform.position, player.position) <= aggroRange)
                break;
            elapsed += Time.deltaTime;
            yield return null;
        }

        rb.linearVelocity = Vector2.zero;
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;
        currentHealth -= amount;
        UpdateHealthBar();
        if (currentHealth <= 0) Die();
    }

    void UpdateHealthBar()
    {
        if (healthBarFill == null) return;
        float ratio = (float)currentHealth / maxHealth;
        float newWidth = healthBarFullWidth * ratio;
        healthBarFill.localScale = new Vector3(newWidth, healthBarFill.localScale.y, 1);
        healthBarFill.localPosition = new Vector3(
            healthBarStartPos.x - (healthBarFullWidth - newWidth) / 2f,
            healthBarStartPos.y,
            healthBarStartPos.z
        );
    }

    void Die()
    {
        isDead = true;
        StopAllCoroutines();
        rb.linearVelocity = Vector2.zero;
        animator.SetTrigger("death");
        GetComponent<Collider2D>().enabled = false;
        QuestManager.Instance?.RegisterKill();
        PlayerStats.Instance?.AddXP(xpReward);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, aggroRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
