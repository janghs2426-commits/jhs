using UnityEngine;

public class BulletSpawner : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float spawnRateMin = 0.2f;
    public float spawnRateMax = 3f;

    private Transform target;
    private float spawnRate;
    private float timeAfterSpawn;

    void Start()
    {
        timeAfterSpawn = 0f;
        spawnRate = Random.Range(spawnRateMin, spawnRateMax);
        target = FindAnyObjectByType<PlayerController>().transform;
    }
    void Update()
    {
        GameManager gameManager = FindObjectOfType<GameManager>();

        // 만약 매니저를 찾았고, 아직 게임이 시작되지 않았다면 아무것도 하지 않고 돌아갑니다(return).
        if (gameManager != null && !gameManager.IsGameStarted)
        {
            return;
        }

        timeAfterSpawn += Time.deltaTime;

        if (timeAfterSpawn >= spawnRate)
        {
            timeAfterSpawn = 0f;
            GameObject bullet
                = Instantiate(bulletPrefab, transform.position, transform.rotation);

            bullet.transform.LookAt(target);
                spawnRate = Random.Range(spawnRateMin, spawnRateMax);
        }
    }
}
