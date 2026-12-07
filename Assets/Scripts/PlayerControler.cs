using UnityEngine;

/// <summary>
/// Control tipo vehículo para vista top-down (3D):
///   W = acelerar   S = frenar (nunca se detiene)   A / D = girar
/// El jugador siempre avanza a velocidad de crucero cuando no se toca W ni S.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class PlayerControler : MonoBehaviour
{
    [Header("Velocidad")]
    [Tooltip("Velocidad a la que avanza cuando no tocas W ni S")]
    public float cruiseSpeed = 6f;
    [Tooltip("Velocidad máxima al mantener W")]
    public float maxSpeed = 12f;
    [Tooltip("Velocidad mínima al mantener S (mayor que 0 para que nunca se detenga)")]
    public float minSpeed = 2f;
    [Tooltip("Qué tan rápido cambia la velocidad (unidades/segundo²)")]
    public float acceleration = 8f;

    [Header("Giro")]
    [Tooltip("Velocidad de giro con A / D en grados por segundo")]
    public float handling = 120f;

    private Rigidbody rb;
    private float currentSpeed;
    private float throttleInput;   // W / S
    private float turnInput;       // A / D

    [SerializeField] private GameObject PauseLabel;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();

        // Top-down: se mueve sobre un plano, solo gira sobre el eje Y
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        currentSpeed = cruiseSpeed;
    }

    private void OnValidate()
    {
        // Mantiene los valores coherentes: min <= crucero <= max
        minSpeed = Mathf.Max(0.1f, minSpeed);
        maxSpeed = Mathf.Max(minSpeed, maxSpeed);
        cruiseSpeed = Mathf.Clamp(cruiseSpeed, minSpeed, maxSpeed);
    }

    private void Update()
    {
        throttleInput = Input.GetAxis("Vertical");     // W = +1, S = -1
        turnInput = Input.GetAxis("Horizontal");       // D = +1, A = -1

        if (Input.GetKey(KeyCode.Escape))
        {
            Time.timeScale = 0;
            PauseLabel.SetActive(true);
        }
    }



    private void FixedUpdate()
    {
        // Velocidad objetivo según la tecla: W -> máx, S -> mín, nada -> crucero
        float targetSpeed = cruiseSpeed;
        if (throttleInput > 0.1f) targetSpeed = maxSpeed;
        else if (throttleInput < -0.1f) targetSpeed = minSpeed;

        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, acceleration * Time.fixedDeltaTime);

        // Giro sobre el eje Y
        Quaternion turn = Quaternion.Euler(0f, turnInput * handling * Time.fixedDeltaTime, 0f);
        rb.MoveRotation(rb.rotation * turn);
        rb.angularVelocity = Vector3.zero;   // evita que los choques lo hagan girar solo

        // Avanza siempre hacia adelante
        Vector3 velocity = transform.forward * currentSpeed;
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = velocity;
#else
        rb.velocity = velocity;
#endif
    }


}
