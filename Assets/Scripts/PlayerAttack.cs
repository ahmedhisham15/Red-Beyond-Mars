using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public Animator anim;
    public Transform attackPoint;
    public AudioClip attackSound;
    public float attackCooldown = 0.5f;
    public float attackDuration = 0.6f;
    public Vector2 attackSize = new Vector2(1.5f, 1f);
    public int attackDamage = 1;
    public LayerMask enemyLayer;

    bool isAttacking;
    float nextAttackTime;
    AudioSource audioSource;
    HashSet<Spider_Enemy> hitEnemies = new HashSet<Spider_Enemy>();

    void Start()
    {
        if (anim == null) anim = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q)) StartAttack();
    }

    public void StartAttack()
    {
        if (isAttacking || Time.time < nextAttackTime || anim == null || attackPoint == null) return;

        isAttacking = true;
        nextAttackTime = Time.time + attackCooldown;
        hitEnemies.Clear();

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            Vector3 pos = attackPoint.localPosition;
            pos.x = Mathf.Abs(pos.x) * (sr.flipX ? -1 : 1);
            attackPoint.localPosition = pos;
        }

        anim.SetTrigger("Attack");
        if (attackSound != null) audioSource.PlayOneShot(attackSound);
        StartCoroutine(ResetAttack());
    }

    // Add this function as an Animation Event on the attack animation.
    public void DealDamage()
    {
        if (!isAttacking || attackPoint == null) return;

        Collider2D[] hits = Physics2D.OverlapBoxAll(attackPoint.position, attackSize, 0, enemyLayer);
        foreach (Collider2D hit in hits)
        {
            Spider_Enemy spider = hit.GetComponentInParent<Spider_Enemy>();
            if (spider != null && !hitEnemies.Contains(spider))
            {
                hitEnemies.Add(spider);
                spider.TakeDamage(attackDamage);
            }
        }
    }

    IEnumerator ResetAttack()
    {
        yield return new WaitForSeconds(attackDuration);
        isAttacking = false;
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(attackPoint.position, attackSize);
    }
}
