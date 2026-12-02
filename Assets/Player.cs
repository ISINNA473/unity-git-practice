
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

    // 플레이어 사망 처리
    void Die()
    {
        Debug.Log("Player Die");
        Destroy(gameObject);
    }

    // 플레이어 피격 판정
    public void OnTriggerEnter2D(Collider2D collision)
    {
        // 적기 총알 피격
        if (collision.gameObject.CompareTag("EnemyBullet"))
        {
            TakeDamage(bulletDamage);

            collision.gameObject.SetActive(false);
            Destroy(collision.gameObject);
        }

        // 적기 직접 충돌
        else if (collision.gameObject.layer ==
                 LayerMask.NameToLayer("Enemy"))
        {
            Enemy enemy = collision.GetComponentInParent<Enemy>();

            if (enemy != null && enemy.gameObject.activeInHierarchy)
            {
                // 플레이어에게 피해 적용
                TakeDamage(collisionDamage);

                // 적기 폭발 및 제거
                enemy.Die();
            }
        }
    }
}
