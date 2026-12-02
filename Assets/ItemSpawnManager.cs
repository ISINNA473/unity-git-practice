
using UnityEngine;

public class ItemSpawnManager : MonoBehaviour
{
    // 아이템 프리팹
    public GameObject PowerPrefab;
    public GameObject BoomPrefab;
    public GameObject CoinPrefab;
    public GameObject FollowerPrefab;

    // 아이템 등장 확률
    [Range(0, 100)]
    public int PowerChance = 25;

    [Range(0, 100)]
    public int BoomChance = 15;

    [Range(0, 100)]
    public int CoinChance = 45;

    [Range(0, 100)]
    public int FollowerChance = 5;

    // 아이템 생성 간격
    public float spawnInterval = 5.0f;
    public float startDelay = 3.0f;

    // 카메라 경계 여유 공간
    public float horizontalMargin = 0.5f;
    public float verticalMargin = 1.0f;

    private Camera cam;

    void Start()
    {
        cam = Camera.main;

        // 확률 합계 검사
        int totalChance = PowerChance + BoomChance
            + CoinChance + FollowerChance;

        if (totalChance > 100)
        {
            Debug.LogError("아이템 확률의 합이 100%를 초과했습니다.");
            return;
        }

        InvokeRepeating(
            nameof(SpawnItem),
            startDelay,
            spawnInterval
        );
    }

    void SpawnItem()
    {
        int randomValue = Random.Range(0, 100);

        GameObject selectedItem;

        // Power 등장 확률
        if (randomValue < PowerChance)
        {
            selectedItem = PowerPrefab;
        }

        // Boom 등장 확률
        else if (randomValue < PowerChance + BoomChance)
        {
            selectedItem = BoomPrefab;
        }

        // Coin 등장 확률
        else if (randomValue < PowerChance + BoomChance
                 + CoinChance)
        {
            selectedItem = CoinPrefab;
        }

        // Follower 등장 확률
        else if (randomValue < PowerChance + BoomChance
                 + CoinChance + FollowerChance)
        {
            selectedItem = FollowerPrefab;
        }

        // 아이템 미생성
        else
        {
            return;
        }

        if (selectedItem == null)
        {
            return;
        }

        // 카메라 좌우 경계 계산
        float halfWidth = cam.orthographicSize * cam.aspect;

        float minX = cam.transform.position.x
            - halfWidth + horizontalMargin;

        float maxX = cam.transform.position.x
            + halfWidth - horizontalMargin;

        // 카메라 상단 경계 계산
        float spawnY = cam.transform.position.y
            + cam.orthographicSize + verticalMargin;

        // 랜덤 생성 위치
        Vector3 spawnPosition = new Vector3(
            Random.Range(minX, maxX),
            spawnY,
            0f
        );

        // 아이템 생성
        Instantiate(
            selectedItem,
            spawnPosition,
            Quaternion.identity
        );
    }
}
