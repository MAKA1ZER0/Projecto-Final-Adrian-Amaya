using UnityEngine;

/// <summary>
/// Ponlo en el prefab del enemigo. Dispara misiles hacia el jugador cada cierto tiempo.
/// </summary>
public class EnemyShooter : MonoBehaviour
{
    [Header("Misil")]
    public GameObject missilePrefab;
    [Tooltip("Opcional: hijo vacío en el frente del enemigo. Si no hay, el misil sale Spawn Distance adelante.")]
    public Transform firePoint;
    public float spawnDistance = 1.2f;

    [Header("Disparo")]
    public float fireInterval = 3f;
    [Tooltip("Distancia máxima al jugador para disparar. 0 = sin límite.")]
    public float range = 15f;
    [Tooltip("Solo dispara si el enemigo está dentro de la pantalla (evita misiles desde fuera de cámara).")]
    public bool onlyShootOnScreen = true;

    private Transform player;
    private Camera cam;
    private float nextFireTime;

    private void Start()
    {
        cam = Camera.main;

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        // Primer disparo con retraso aleatorio para que los enemigos no disparen todos a la vez
        nextFireTime = Time.time + Random.Range(0.5f, fireInterval);
    }

    private void Update()
    {
        if (player == null || missilePrefab == null) return;
        if (Time.time < nextFireTime) return;

        if (CanShoot())
        {
            Fire();
            nextFireTime = Time.time + fireInterval;
        }
    }

    private bool CanShoot()
    {
        if (range > 0f && (player.position - transform.position).sqrMagnitude > range * range)
            return false;

        if (onlyShootOnScreen && cam != null)
        {
            Vector3 vp = cam.WorldToViewportPoint(transform.position);
            bool onScreen = vp.z > 0f && vp.x >= 0f && vp.x <= 1f && vp.y >= 0f && vp.y <= 1f;
            if (!onScreen) return false;
        }

        return true;
    }

    private void Fire()
    {
        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;
        if (toPlayer.sqrMagnitude < 0.0001f) return;
        Vector3 direction = toPlayer.normalized;

        Vector3 position = firePoint != null
            ? firePoint.position
            : transform.position + direction * spawnDistance;
        Quaternion rotation = Quaternion.LookRotation(direction, Vector3.up);

        GameObject missile = Instantiate(missilePrefab, position, rotation);

        // El misil no debe chocar con quien lo disparó
        foreach (Collider a in GetComponentsInChildren<Collider>())
            foreach (Collider b in missile.GetComponentsInChildren<Collider>())
                Physics.IgnoreCollision(a, b);

        EnemyMissile enemyMissile = missile.GetComponent<EnemyMissile>();
        if (enemyMissile == null) enemyMissile = missile.AddComponent<EnemyMissile>();
        enemyMissile.target = player;
    }
}
