using UnityEngine;

public class SpellCaster : MonoBehaviour
{
    [SerializeField] Projectile spellPrefab;
    [SerializeField] float fireRate = 1f;   // shots per second
    [SerializeField] float range = 8f;

    float timer;

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer > 0f) return;

        Transform target = FindNearestEnemy();
        if (target == null) return;

        Vector2 direction = target.position - transform.position;
        Projectile spell = Instantiate(spellPrefab, transform.position, Quaternion.identity);
        spell.Launch(direction);

        timer = 1f / fireRate;
    }

    Transform FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        Transform nearest = null;
        float bestDistance = range * range;

        foreach (GameObject enemy in enemies)
        {
            Vector2 offset = enemy.transform.position - transform.position;
            if (offset.sqrMagnitude < bestDistance)
            {
                bestDistance = offset.sqrMagnitude;
                nearest = enemy.transform;
            }
        }
        return nearest;
    }
}