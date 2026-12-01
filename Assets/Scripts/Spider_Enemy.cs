using System.Collections;
using UnityEngine;

public class Spider_Enemy : MonoBehaviour
{
    public Transform player;
    public BoxCollider2D groundCheck;
    public BoxCollider2D attackRange;
    public LayerMask groundLayer;
    public LayerMask playerLayer;

    public float moveSpeed = 2f;
    public float groundProbeAhead = 0.15f;
    public float chaseDistance = 8f;
    public float attackDistance = 1.5f;
    public float maxAttackHeightDifference = 1.2f;
    public float attackWindUp = 0.8f;
    public float attackCooldown = 1.5f;
    public int attackDamage = 1;

    public int maxHealth = 3;
    public int currentHealth = 3;
    public float stunDuration = 0.5f;
    public AudioClip spiderAttackedSound;
    public float flickerDuration = 0.1f;
    public int flickerCount = 2;

    Rigidbody2D rb;
    SpriteRenderer sr;
    Animator anim;
    AudioSource audioSource;
    Color originalColor;
    int direction = 1;
    float attackRangeStartX;
    float groundCheckStartX;
    float nextAttackTime;
    bool isAttacking;
    bool isStunned;
    bool isDead;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
        if (sr != null) originalColor = sr.color;
        if (player == null)
        {
            GameObject obj = GameObject.FindGameObjectWithTag("Player");
            if (obj != null) player = obj.transform;
        }
        if (groundCheck != null) groundCheckStartX = Mathf.Abs(groundCheck.transform.localPosition.x);
        if (attackRange != null) attackRangeStartX = Mathf.Abs(attackRange.transform.localPosition.x);
        currentHealth = maxHealth;
    }

    void FixedUpdate()
    {
        if (isDead || isStunned || player == null || rb == null || groundCheck == null || attackRange == null)
        {
            SetWalk(false);
            return;
        }

        UpdateDirection();
        if (Vector2.Distance(transform.position, player.position) > chaseDistance || !PlayerDetected())
        {
            StopMoving();
            return;
        }

        float distanceX = Mathf.Abs(player.position.x - transform.position.x);
        float height = Mathf.Abs(player.position.y - transform.position.y);
        if (distanceX <= attackDistance && height <= maxAttackHeightDifference)
        {
            StopMoving();
            if (!isAttacking && Time.time >= nextAttackTime) StartCoroutine(Attack());
            return;
        }

        if (isAttacking || !GroundAhead())
        {
            StopMoving();
            return;
        }

        rb.MovePosition(rb.position + Vector2.right * direction * moveSpeed * Time.fixedDeltaTime);
        SetWalk(true);
    }

    void UpdateDirection()
    {
        direction = player.position.x < transform.position.x ? -1 : 1;
        if (sr != null) sr.flipX = direction < 0;

        Vector3 pos;
        if (attackRange != null)
        {
            pos = attackRange.transform.localPosition;
            pos.x = attackRangeStartX * direction;
            attackRange.transform.localPosition = pos;
        }
        if (groundCheck != null)
        {
            pos = groundCheck.transform.localPosition;
            pos.x = groundCheckStartX * direction;
            groundCheck.transform.localPosition = pos;
        }
    }

    bool PlayerDetected()
    {
        return Physics2D.OverlapBox(attackRange.bounds.center, attackRange.bounds.size, 0, playerLayer) != null;
    }

    bool GroundAhead()
    {
        Bounds b = groundCheck.bounds;
        Vector2 point = new Vector2(b.center.x + direction * groundProbeAhead, b.center.y - 0.1f);
        return Physics2D.OverlapBox(point, b.size, 0, groundLayer) != null;
    }

    IEnumerator Attack()
    {
        isAttacking = true;
        StopMoving();
        yield return new WaitForSeconds(attackWindUp);

        if (!isDead && !isStunned && player != null)
        {
            float x = Mathf.Abs(player.position.x - transform.position.x);
            float y = Mathf.Abs(player.position.y - transform.position.y);
            if (PlayerDetected() && x <= attackDistance && y <= maxAttackHeightDifference)
            {
                PlayerStats stats = player.GetComponent<PlayerStats>();
                if (stats == null) stats = player.GetComponentInParent<PlayerStats>();
                if (stats != null) stats.TakeDamage(attackDamage);
            }
        }

        isAttacking = false;
        nextAttackTime = Time.time + attackCooldown;
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;
        currentHealth -= damage;

        if (spiderAttackedSound != null) audioSource.PlayOneShot(spiderAttackedSound);
        StopAllCoroutines();
        isAttacking = false;

        if (currentHealth <= 0)
        {
            isDead = true;
            StopMoving();
            Destroy(gameObject);
        }
        else StartCoroutine(HitEffect());
    }

    IEnumerator HitEffect()
    {
        isStunned = true;
        for (int i = 0; i < flickerCount; i++)
        {
            if (sr != null) sr.color = Color.red;
            yield return new WaitForSeconds(flickerDuration);
            if (sr != null) sr.color = originalColor;
            yield return new WaitForSeconds(flickerDuration);
        }
        yield return new WaitForSeconds(stunDuration);
        isStunned = false;
    }

    void StopMoving()
    {
        if (rb != null) rb.velocity = Vector2.zero;
        SetWalk(false);
    }

    void SetWalk(bool walking)
    {
        if (anim != null) anim.SetFloat("Speed", walking ? moveSpeed : 0);
    }

    void OnDrawGizmosSelected()
    {
        if (attackRange != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(attackRange.bounds.center, attackRange.bounds.size);
        }
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(groundCheck.bounds.center, groundCheck.bounds.size);
        }
    }
}
