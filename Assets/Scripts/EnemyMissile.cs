using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody))]
public class EnemyMissile : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 8f;
    [Tooltip("ON: el misil persigue al jugador. OFF: vuela recto hacia donde fue disparado.")]
    public bool homing = true;
    [Tooltip("Qué tan rápido gira hacia el jugador (grados por segundo). Más bajo = más fácil de esquivar.")]
    public float turnSpeed = 90f;
    public Transform target;

    [Header("Daño")]
    public string targetTag = "Player";
    public int damage = 1;

    [Header("Efecto al impactar (opcional)")]
    [Tooltip("Prefab de efecto (partículas, por ejemplo). Déjalo vacío para no mostrar efecto.")]
    public GameObject hitEffectPrefab;
    public float hitEffectLifetime = 2f;

    [Header("Seguridad")]
    [Tooltip("El misil se destruye solo después de estos segundos.")]
    public float maxLifetime = 8f;
    [Tooltip("Si está activo, el misil también se destruye al chocar con cualquier otra cosa (paredes, etc.). " +
             "Cuidado: si tu suelo tiene Collider, puede destruirlo apenas aparece.")]

    [SerializeField] AudioClip MissileHit;
    [SerializeField] float hitVolume = 1f;
    public bool destroyOnOtherCollisions = false;

    private Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.freezeRotation = true;

        if (homing && target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag(targetTag);
            if (player != null) target = player.transform;
        }

        Destroy(gameObject, maxLifetime);
    }

    private void FixedUpdate()
    {
        Quaternion rotation = rb.rotation;

        if (homing && target != null)
        {
            Vector3 toTarget = target.position - rb.position;
            toTarget.y = 0f;

            if (toTarget.sqrMagnitude > 0.0001f)
            {
                Quaternion desired = Quaternion.LookRotation(toTarget.normalized, Vector3.up);
                rotation = Quaternion.RotateTowards(rotation, desired, turnSpeed * Time.fixedDeltaTime);
                rb.MoveRotation(rotation);
            }
        }

        SetVelocity(rotation * Vector3.forward * speed);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag(targetTag))
        {
            AudioSource.PlayClipAtPoint(MissileHit, transform.position, hitVolume);
            Health health = collision.gameObject.GetComponentInParent<Health>();
            if (health != null) health.TakeDamage(damage);
            SpawnHitEffect(collision);
            Destroy(gameObject);
        }
        else if (destroyOnOtherCollisions && !collision.gameObject.CompareTag("Enemy"))
        {
            AudioSource.PlayClipAtPoint(MissileHit, transform.position, hitVolume);
            SpawnHitEffect(collision);
            Destroy(gameObject);
        }
    }

    private void SpawnHitEffect(Collision collision)
    {
        if (hitEffectPrefab == null) return;

        ContactPoint contact = collision.GetContact(0);
        GameObject effect = Instantiate(
            hitEffectPrefab,
            contact.point,
            Quaternion.LookRotation(contact.normal));

        Destroy(effect, hitEffectLifetime);
    }

    private void SetVelocity(Vector3 velocity)
    {
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = velocity;
#else
        rb.velocity = velocity;
#endif
    }
}
