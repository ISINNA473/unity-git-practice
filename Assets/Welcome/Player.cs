
using UnityEngine;

public class Player : MonoBehaviour
{
    public float maxHealth = 100.0f;
    public int collisionDamage = 20;
    public int bulletDamage = 10;

    private float health;

    void Start()
    {
        health = maxHealth;
    }

    // 피해 처리
    private void TakeDamage(int value)
    {
        if (health <= 0)
        {
            return;
        }

        health = Mathf.Max(health - value, 0);

        Debug.Log("Player Health : " + health);

        if (health <= 0)
        {
            Die();
        }
    }

    // 현재 체력 반환
    public float GetHealth()
    {
        return health;
    }

    // 사망 처리
    void Die()
    {
        Debug.Log("Player Die");
        Destroy(gameObject);
    }

    // 적기 직접 충돌 판정
    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer ==
            LayerMask.NameToLayer("Enemy"))
        {
            TakeDamage(collisionDamage);

            collision.gameObject.SetActive(false);
            Destroy(collision.gameObject);
        }
    }

    // 적기 총알 피격 판정
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("EnemyBullet"))
        {
            TakeDamage(bulletDamage);

            collision.gameObject.SetActive(false);
            Destroy(collision.gameObject);
        }
    }
}
