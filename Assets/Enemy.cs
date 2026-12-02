
using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    float health = 50.0f;

    public float speed = 2.0f;

    // 피격 애니메이션 관련 변수
    public Sprite hitSprite;
    public float hitDuration = 0.1f;

    // 폭발 프리팹 관련 변수
    public GameObject ExplosionPrefab;
    public float explosionScale = 1.0f;

    private SpriteRenderer spriteRenderer;
    private Sprite originalSprite;
    private Coroutine hitCoroutine;

    private bool isDead = false;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalSprite = spriteRenderer.sprite;
    }

    private void TakeDamege(int value)
    {
        if (isDead)
        {
            return;
        }

        health = Mathf.Max(health - value, 0);

        Debug.Log("Enemy Health : " + health);

        if (health <= 0)
        {
            Die();
        }
        else
        {
            // 피격 효과 중복 실행 방지
            if (hitCoroutine != null)
            {
                StopCoroutine(hitCoroutine);
            }

            hitCoroutine = StartCoroutine(HitEffect());
        }
    }

    // 피격 애니메이션
    IEnumerator HitEffect()
    {
        if (hitSprite != null)
        {
            spriteRenderer.sprite = hitSprite;
        }

        yield return new WaitForSeconds(hitDuration);

        spriteRenderer.sprite = originalSprite;

        hitCoroutine = null;
    }

    public float GetHealth()
    {
        return health;
    }

    // 적기 사망 처리
    // 적기 사망 처리
    public void Die()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;
        health = 0;

        // 총알 발사 등 예약된 함수 실행 중단
        CancelInvoke();

        // 폭발 프리팹 생성
        if (ExplosionPrefab != null)
        {
            GameObject explosion = Instantiate(
                ExplosionPrefab,
                transform.position,
                Quaternion.identity
            );

            explosion.transform.localScale *= explosionScale;
        }

        // 적기 제거
        gameObject.SetActive(false);
        Destroy(gameObject);
    }

    public void OnCollisionEnter2D(Collision2D coll)
    {
        if (coll.gameObject.CompareTag("Bullet") && !isDead)
        {
            coll.gameObject.SetActive(false);
            Destroy(coll.gameObject);

            TakeDamege(10);
        }
    }

    public virtual void Move()
    {

    }

    void FixedUpdate()
    {
        if (!isDead)
        {
            Move();
        }
    }
}
