
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public GameObject BulletPrefab;
    public float BulletSpeed = 100f;

    // 플레이어 애니메이션
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // 플레이어 이동
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        Vector3 direction = new Vector3(x, y, 0);

        transform.position +=
            direction.normalized * speed * Time.deltaTime;

        // 플레이어 애니메이션
        animator.SetInteger("Horizontal", (int)x);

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
}
