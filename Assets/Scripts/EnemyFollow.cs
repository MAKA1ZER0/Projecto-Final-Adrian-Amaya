using UnityEngine;

/// <summary>
/// Hace que el enemigo persiga al jugador sobre el plano XZ.
/// El EnemySpawner lo agrega solo si el prefab no lo tiene.
/// </summary>
public class EnemyFollow : MonoBehaviour
{
    public float speed = 3f;
    [Tooltip("Velocidad de giro hacia el jugador en grados por segundo. 0 = instantáneo.")]
    public float turnSpeed = 540f;
    [Tooltip("Se detiene a esta distancia del jugador para no empujarlo ni vibrar.")]
    public float stopDistance = 0.5f;

    private Transform target;
    private Rigidbody rb;

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb != null) rb.freezeRotation = true;

        if (target == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) target = p.transform;
        }
    }

    // Sin Rigidbody se mueve en Update; con Rigidbody, en FixedUpdate (física estable).
    private void Update()
    {
        if (rb == null) Move(Time.deltaTime);
    }

    private void FixedUpdate()
    {
        if (rb != null) Move(Time.fixedDeltaTime);
    }

    private void Move(float dt)
    {
        if (target == null) return;

        Vector3 position = rb != null ? rb.position : transform.position;
        Quaternion rotation = rb != null ? rb.rotation : transform.rotation;

        Vector3 toTarget = target.position - position;
        toTarget.y = 0f;   // solo se mueve en el plano horizontal

        float distance = toTarget.magnitude;
        if (distance < 0.001f) return;

        Vector3 direction = toTarget / distance;

        Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);
        Quaternion newRotation = turnSpeed > 0f
            ? Quaternion.RotateTowards(rotation, targetRotation, turnSpeed * dt)
            : targetRotation;

        Vector3 newPosition = distance > stopDistance ? position + direction * speed * dt : position;

        if (rb != null)
        {
            rb.MovePosition(newPosition);
            rb.MoveRotation(newRotation);
        }
        else
        {
            transform.SetPositionAndRotation(newPosition, newRotation);
        }
    }
}
