using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class HomingMissile : MonoBehaviour
{
    Rigidbody missileRigidBody;
    public float missileSpeed = 20;

    public Transform missileTarget;

    [Header("Hit effect (optional)")]
    [Tooltip("Particle system / effect prefab spawned where the missile hits an enemy. Leave empty for no effect.")]
    public GameObject hitEffectPrefab;
    [Tooltip("Seconds before the spawned effect is removed.")]
    public float hitEffectLifetime = 2f;

    [Header("Safety")]
    [Tooltip("The missile destroys itself after this many seconds, in case it never leaves the screen.")]
    [SerializeField] AudioClip MissileHit;
    [SerializeField] float hitVolume = 1f;
    public float maxLifetime = 8f;

    void Start()
    {
        missileRigidBody = GetComponent<Rigidbody>();
        Destroy(gameObject, maxLifetime);
    }

    void NormalMissileMovement()
    {
        transform.LookAt(missileTarget);
        missileRigidBody.AddForce(transform.forward * missileSpeed);
    }


    void Update()
    {
        if (missileTarget != null)
        {
            NormalMissileMovement();
        }
        else
        {
            missileRigidBody.AddForce(transform.forward * missileSpeed);
        }
    }

    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            AudioSource.PlayClipAtPoint(MissileHit, transform.position, hitVolume);
            SpawnHitEffect(collision);
            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }

    void SpawnHitEffect(Collision collision)
    {
        if (hitEffectPrefab == null) return;

        ContactPoint contact = collision.GetContact(0);
        GameObject effect = Instantiate(
            hitEffectPrefab,
            contact.point,
            Quaternion.LookRotation(contact.normal));

        Destroy(effect, hitEffectLifetime);
    }

    public void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}
