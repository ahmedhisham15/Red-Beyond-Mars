using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerStats : MonoBehaviour
{
    public int maxHealth = 3;
    public int currentHealth = 3;
    public int maxLives = 3;
    public int currentLives = 3;
    public int energyCores;
    public int shipParts;
    public int maxShipParts = 6;

    public Image healthBar;
    public TMP_Text coinsText;
    public TMP_Text shipPartsText;
    TMP_Text livesText;

    public float damageCooldown = 1f;
    public float knockbackForce = 4f;
    public float knockbackUpForce = 2f;
    public float flashDuration = 0.12f;
    public LevelManager levelManager;

    Rigidbody2D rb;
    SpriteRenderer sr;
    Color originalColor;
    float nextDamageTime;
    bool isDead;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) originalColor = sr.color;

        GameObject lives = GameObject.Find("Red_Lives");
        if (lives != null) livesText = lives.GetComponent<TMP_Text>();

        currentHealth = maxHealth;
        currentLives = maxLives;
        UpdateUI();
    }

    public void TakeDamage(float damage)
    {
        if (isDead || Time.time < nextDamageTime) return;

        currentHealth -= Mathf.Max(1, Mathf.CeilToInt(damage));
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        nextDamageTime = Time.time + damageCooldown;

        if (sr != null) StartCoroutine(SpriteFlicker());
        if (rb != null && sr != null)
            rb.velocity = new Vector2((sr.flipX ? 1 : -1) * knockbackForce, knockbackUpForce);

        if (currentHealth <= 0) LoseLife();
        UpdateUI();
    }

    IEnumerator SpriteFlicker()
    {
        sr.color = Color.red;
        yield return new WaitForSeconds(flashDuration);
        if (sr != null) sr.color = originalColor;
    }

    void LoseLife()
    {
        currentLives--;
        if (currentLives <= 0)
        {
            currentLives = 0;
            isDead = true;
            UpdateUI();
            return;
        }

        currentHealth = maxHealth;
        if (levelManager != null) levelManager.RespawnPlayer();
        UpdateUI();
    }

    public bool Heal(int amount)
    {
        if (isDead || currentHealth >= maxHealth) return false;
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        UpdateUI();
        return true;
    }

    public void AddEnergyCores(int amount)
    {
        energyCores += amount;
        UpdateUI();
    }

    public void AddCoins(int amount)
    {
        AddEnergyCores(amount);
    }

    public void AddShipPart()
    {
        if (shipParts < maxShipParts) shipParts++;
        UpdateUI();
    }

    public void RestoreFullHealth()
    {
        if (isDead) return;
        currentHealth = maxHealth;
        UpdateUI();
    }

    public void UpdateUI()
    {
        if (healthBar != null) healthBar.fillAmount = (float)currentHealth / maxHealth;
        if (livesText != null) livesText.text = currentLives.ToString();
        if (coinsText != null) coinsText.text = energyCores.ToString();
        if (shipPartsText != null) shipPartsText.text = shipParts + " / " + maxShipParts;
    }
}
