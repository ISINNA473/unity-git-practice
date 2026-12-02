
using UnityEngine;

public class Item : MonoBehaviour
{
    // 아이템 종류
    public enum ItemType
    {
        Power,
        Boom,
        Coin,
        Follower
    }

    public ItemType itemType;

    // 아이템 하강 속도
    public float speed = 1.5f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;

    private float minY;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        // 카메라 아래쪽 경계 계산
        Camera cam = Camera.main;

        minY = cam.transform.position.y
            - cam.orthographicSize;

        // 일정한 속도로 하강
        rb.linearVelocity = Vector2.down * speed;
    }

    void FixedUpdate()
    {
        // 카메라 아래쪽으로 완전히 벗어나면 제거
        if (sr.bounds.max.y < minY)
        {
            Destroy(gameObject);
        }
    }
}
