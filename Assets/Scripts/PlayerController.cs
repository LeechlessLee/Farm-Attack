using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float interactRange = 1.5f;
    public float attackRange = 1f;
    public float attackOffset = 0.6f;
    public LayerMask interactLayer;
    public LayerMask enemyLayer;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Vector2 movement;
    private Vector2 facingDirection = Vector2.down;
    private StatsUI statsUI;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        statsUI = FindFirstObjectByType<StatsUI>(FindObjectsInactive.Include);
    }

    void Update()
    {
        movement.x = Input.GetAxis("Horizontal");
        movement.y = Input.GetAxis("Vertical");

        if (movement != Vector2.zero)
            facingDirection = movement.normalized;

        animator?.SetFloat("moveY", facingDirection.y);
        animator?.SetBool("isWalking", movement != Vector2.zero);

        if (movement.x != 0)
            spriteRenderer.flipX = movement.x > 0;

        if (Input.GetKeyDown(KeyCode.E))
            TryInteract();

        if (Input.GetKeyDown(KeyCode.P))
        {
            if (statsUI != null) statsUI.TogglePanel();
        }

        if (Input.GetKeyDown(KeyCode.Space) && Inventory.Instance.HasWeapon())
            MeleeAttack();
    }

    void FixedUpdate()
    {
        float spd = PlayerStats.Instance != null ? PlayerStats.Instance.spd : moveSpeed;
        rb.linearVelocity = movement * spd;
    }

    void TryInteract()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, interactRange, interactLayer);
        float closest = float.MaxValue;
        IInteractable target = null;

        foreach (var hit in hits)
        {
            float dist = Vector2.Distance(transform.position, hit.transform.position);
            if (dist < closest)
            {
                var interactable = hit.GetComponent<IInteractable>();
                if (interactable != null)
                {
                    closest = dist;
                    target = interactable;
                }
            }
        }

        target?.Interact();
    }

    void MeleeAttack()
    {
        animator?.SetTrigger("attack");
        Vector2 hitCenter = (Vector2)transform.position + facingDirection * attackOffset;
        Collider2D[] hits = Physics2D.OverlapCircleAll(hitCenter, attackRange, enemyLayer);

        int dmg = PlayerStats.Instance != null ? PlayerStats.Instance.atk : 1;
        foreach (var hit in hits)
            hit.GetComponent<IDamageable>()?.TakeDamage(dmg);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere((Vector2)transform.position + facingDirection * attackOffset, attackRange);
    }
}
