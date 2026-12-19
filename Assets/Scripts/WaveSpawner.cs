using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    [SerializeField] GameObject[] enemyPrefabs;
    [SerializeField] float startInterval = 1.5f;     // seconds between spawns at the start
    [SerializeField] float endInterval = 0.3f;       // seconds between spawns at max difficulty
    [SerializeField] float rampDuration = 300f;      // seconds to reach max difficulty
    [SerializeField] float unlockEverySeconds = 60f; // a new enemy type joins each minute
    [SerializeField] int maxEnemies = 150;

    public float Elapsed => elapsed;

    Transform player;
    Camera cam;
    float elapsed;
    float timer;

    void Start()
    {
        cam = Camera.main;

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null) player = playerObject.transform;
    }

    void Update()
    {
        if (player == null || enemyPrefabs.Length == 0) return;

        elapsed += Time.deltaTime;
        timer -= Time.deltaTime;
        if (timer > 0f) return;

        // Spawns get faster as time passes
        float t = Mathf.Clamp01(elapsed / rampDuration);
        timer = Mathf.Lerp(startInterval, endInterval, t);

        if (GameObject.FindGameObjectsWithTag("Enemy").Length >= maxEnemies) return;

        // Enemy types unlock one by one over time
        int unlocked = Mathf.Clamp(1 + (int)(elapsed / unlockEverySeconds), 1, enemyPrefabs.Length);
        GameObject prefab = enemyPrefabs[Random.Range(0, unlocked)];

        Instantiate(prefab, GetSpawnPosition(), Quaternion.identity);
    }

    Vector2 GetSpawnPosition()
    {
        // A circle just outside the corners of the camera view, centred on the player
        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;
        float radius = new Vector2(halfWidth, halfHeight).magnitude + 1.5f;

        Vector2 direction = Random.insideUnitCircle.normalized;
        return (Vector2)player.position + direction * radius;
    }
}