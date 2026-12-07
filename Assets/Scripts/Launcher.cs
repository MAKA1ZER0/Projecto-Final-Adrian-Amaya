using UnityEngine;
public class Launcher : MonoBehaviour
{
    [Header("Missile")]
    [Tooltip("Missile prefab (the one with HomingMissile). If it doesn't have it, it is added automatically.")]
    public GameObject missilePrefab;

    [Tooltip("Optional empty child placed at the front of the object. If empty, the missile spawns Spawn Distance in front.")]
    public Transform firePoint;
    public float spawnDistance = 1.5f;

    [Header("Firing")]
    public float fireCooldown = 0.5f;
    [Tooltip("ON: the missile chases the closest enemy. OFF: it just flies straight forward.")]
    public bool homing = true;
    public string enemyTag = "Enemy";

    private float nextFireTime;

    private void Update()
    {
        if (Input.GetButton("Fire1") && Time.time >= nextFireTime)
        {
            Fire();
            nextFireTime = Time.time + fireCooldown;
        }
    }

    private void Fire()
    {
        if (missilePrefab == null)
        {
            Debug.LogWarning("MissileLauncher: assign a missile prefab.");
            return;
        }

        Vector3 position = firePoint != null
            ? firePoint.position
            : transform.position + transform.forward * spawnDistance;
        Quaternion rotation = firePoint != null ? firePoint.rotation : transform.rotation;

        GameObject missile = Instantiate(missilePrefab, position, rotation);

        // Don't let the missile collide with the shooter
        Collider[] shooterColliders = GetComponentsInChildren<Collider>();
        Collider[] missileColliders = missile.GetComponentsInChildren<Collider>();
        foreach (Collider a in shooterColliders)
            foreach (Collider b in missileColliders)
                Physics.IgnoreCollision(a, b);

        HomingMissile homingMissile = missile.GetComponent<HomingMissile>();
        if (homingMissile == null) homingMissile = missile.AddComponent<HomingMissile>();

        homingMissile.missileTarget = homing ? FindClosestEnemy(position) : null;
    }

    private Transform FindClosestEnemy(Vector3 from)
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag(enemyTag);
        Transform closest = null;
        float closestSqrDistance = float.MaxValue;

        foreach (GameObject enemy in enemies)
        {
            float sqrDistance = (enemy.transform.position - from).sqrMagnitude;
            if (sqrDistance < closestSqrDistance)
            {
                closestSqrDistance = sqrDistance;
                closest = enemy.transform;
            }
        }
        return closest;
    }
}
