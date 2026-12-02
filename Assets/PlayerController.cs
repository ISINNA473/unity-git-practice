
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public GameObject BulletPrefab;
    public float BulletSpeed = 100f;

    // 플레이어 체력
    public float maxHealth = 100.0f;
    private float health;

    void Start()
    {
        health = maxHealth;
    }

    void Update()
    {
        // 플레이어 이동
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        Vector3 direction = new Vector3(x, y, 0);

        transform.position +=
            direction.normalized * speed * Time.deltaTime;

        // 플레이어 총알 발사
        if (Input.GetKeyDown(KeyCode.Space))
        {
            for (int i = 0; i < 3; i++)
            {
                GameObject Bullet = Instantiate(BulletPrefab);

                Vector3 bulletPos = transform.position;
                bulletPos.y += 0.3f * i;

                Bullet.transform.position = bulletPos;

                Bullet.GetComponent<Rigidbody2D>()
                    .AddForce(Vector2.up * BulletSpeed);
            }
        }
    }

    // 플레이어 피해 처리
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

    // 플레이어 사망
    void Die()
    {
        Debug.Log("Player Die");
        Destroy(gameObject);
    }

    // 플레이어 피격 판정
    private void OnTriggerEnter2D(Collider2D coll)
    {
        if (coll.gameObject.CompareTag("EnemyBullet"))
        {
            TakeDamage(10);

            coll.gameObject.SetActive(false);
            Destroy(coll.gameObject);
        }
    }
}
