
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float lifeTime = 2.0f;

    void Start()
    {
        Invoke(nameof(DestroySelf), lifeTime);
    }

    void DestroySelf()
    {
        Destroy(gameObject);
    }
}
