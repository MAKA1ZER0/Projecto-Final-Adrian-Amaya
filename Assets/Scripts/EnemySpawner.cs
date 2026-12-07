using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Genera enemigos (prefabs) justo fuera del área visible de la cámara.
/// Pensado para cámara top-down (ortográfica o perspectiva mirando hacia abajo).
/// </summary>
public class EnemySpawner : MonoBehaviour
{
    [Header("Enemigos")]
    [Tooltip("Arrastra aquí tus prefabs. Se elige uno al azar en cada spawn.")]
    public GameObject[] enemyPrefabs;

    [Header("Referencias")]
    [Tooltip("Si se deja vacío busca el objeto con tag Player.")]
    public Transform player;
    [Tooltip("Si se deja vacío usa la cámara con tag MainCamera.")]
    public Camera cam;

    [Header("Spawn")]
    public float spawnInterval = 2f;     // segundos entre enemigos al empezar
    public float minInterval = 0.5f;     // el intervalo nunca baja de esto
    public float intervalDecay = 0.05f;  // cuánto se acorta en cada spawn
    public int maxEnemies = 20;          // límite de enemigos vivos a la vez

    [Tooltip("Qué tan lejos del borde de la pantalla aparecen (0.1 = 10% del tamaño de la pantalla).")]
    [Range(0.02f, 0.5f)] public float viewportMargin = 0.1f;
    [Tooltip("Ajuste de altura respecto al jugador (normalmente 0).")]
    public float spawnHeightOffset = 0f;

    private readonly List<GameObject> alive = new List<GameObject>();
    private float currentInterval;

    private void Start()
    {
        if (cam == null) cam = Camera.main;

        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        currentInterval = spawnInterval;
        StartCoroutine(SpawnLoop());
    }

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(currentInterval);
            TrySpawn();
            currentInterval = Mathf.Max(minInterval, currentInterval - intervalDecay);
        }
    }

    private void TrySpawn()
    {
        alive.RemoveAll(e => e == null);   // quita los que ya fueron destruidos
        if (alive.Count >= maxEnemies) return;

        if (enemyPrefabs == null || enemyPrefabs.Length == 0 || player == null || cam == null) return;

        GameObject prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        if (prefab == null) return;

        if (!TryGetOffscreenPosition(out Vector3 position)) return;

        GameObject enemy = Instantiate(prefab, position, Quaternion.identity);

        // Si el prefab no tiene EnemyFollow, se agrega solo
        EnemyFollow follow = enemy.GetComponent<EnemyFollow>();
        if (follow == null) follow = enemy.AddComponent<EnemyFollow>();
        follow.SetTarget(player);

        alive.Add(enemy);
    }

    /// <summary>
    /// Elige un punto en el viewport justo FUERA de la pantalla (uno de los 4 lados)
    /// y lo proyecta al suelo con un rayo.
    /// </summary>
    private bool TryGetOffscreenPosition(out Vector3 position)
    {
        Plane ground = new Plane(Vector3.up, new Vector3(0f, player.position.y + spawnHeightOffset, 0f));
        float m = viewportMargin;

        for (int i = 0; i < 10; i++)
        {
            Vector2 vp;
            switch (Random.Range(0, 4))
            {
                case 0: vp = new Vector2(Random.Range(-m, 0f), Random.Range(-m, 1f + m)); break;        // izquierda
                case 1: vp = new Vector2(Random.Range(1f, 1f + m), Random.Range(-m, 1f + m)); break;    // derecha
                case 2: vp = new Vector2(Random.Range(-m, 1f + m), Random.Range(-m, 0f)); break;        // abajo
                default: vp = new Vector2(Random.Range(-m, 1f + m), Random.Range(1f, 1f + m)); break;    // arriba
            }

            Ray ray = cam.ViewportPointToRay(vp);
            if (ground.Raycast(ray, out float distance))
            {
                position = ray.GetPoint(distance);
                return true;
            }
        }

        position = Vector3.zero;
        return false;
    }
}
