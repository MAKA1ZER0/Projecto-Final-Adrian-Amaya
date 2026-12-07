using UnityEngine;

/// <summary>
/// Repite un plane de fondo en una cuadrícula alrededor de la cámara para que
/// siempre haya fondo a donde ella vaya. Va en un GameObject vacío (no en el plane).
/// </summary>
public class Background : MonoBehaviour
{
    public enum Orientation { TopDown_XZ, Side_XY }

    [Header("Fondo")]
    [Tooltip("El plane (o quad) que se usa de fondo. Se clona para rellenar los alrededores.")]
    public GameObject backgroundPlane;
    [Tooltip("TopDown_XZ: plane acostado (cámara mirando hacia abajo). Side_XY: quad de pie (juego 2D lateral).")]
    public Orientation orientation = Orientation.TopDown_XZ;
    [Tooltip("1 = cuadrícula de 3x3, 2 = 5x5... Súbelo si la cámara llega a ver espacio vacío en los bordes.")]
    [Range(1, 4)] public int radius = 1;

    [Header("Cámara")]
    [Tooltip("Si se deja vacío usa la cámara con tag MainCamera.")]
    public Transform cameraTransform;

    private Transform[,] tiles;
    private Vector3 origin;
    private Vector2 tileSize;
    private Vector2Int lastCell = new Vector2Int(int.MaxValue, int.MaxValue);

    private void Start()
    {
        if (backgroundPlane == null)
        {
            Debug.LogError("InfiniteBackground: asigna el plane de fondo.");
            enabled = false;
            return;
        }

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        if (cameraTransform == null)
        {
            Debug.LogError("InfiniteBackground: no hay cámara. Asígnala o ponle el tag MainCamera.");
            enabled = false;
            return;
        }

        // El tamaño de cada baldosa sale del tamaño real del plane en el mundo
        Renderer rend = backgroundPlane.GetComponentInChildren<Renderer>();
        if (rend == null)
        {
            Debug.LogError("InfiniteBackground: el plane no tiene Renderer.");
            enabled = false;
            return;
        }

        Vector3 size = rend.bounds.size;
        tileSize = orientation == Orientation.TopDown_XZ
            ? new Vector2(size.x, size.z)
            : new Vector2(size.x, size.y);

        if (tileSize.x < 0.01f || tileSize.y < 0.01f)
        {
            Debug.LogError("InfiniteBackground: el plane tiene tamaño 0 en los ejes elegidos. Revisa 'Orientation'.");
            enabled = false;
            return;
        }

        origin = backgroundPlane.transform.position;
        CreateTiles();
    }

    private void CreateTiles()
    {
        int n = radius * 2 + 1;
        tiles = new Transform[n, n];
        Transform parent = backgroundPlane.transform.parent;   // mismo padre = misma escala en el mundo

        for (int x = 0; x < n; x++)
        {
            for (int y = 0; y < n; y++)
            {
                if (x == radius && y == radius)
                {
                    tiles[x, y] = backgroundPlane.transform;   // el original es la baldosa central
                    continue;
                }

                GameObject clone = Instantiate(
                    backgroundPlane,
                    backgroundPlane.transform.position,
                    backgroundPlane.transform.rotation,
                    parent);
                clone.name = backgroundPlane.name + "_Tile";
                tiles[x, y] = clone.transform;
            }
        }
    }

    // LateUpdate: corre después de que la cámara ya se movió en este frame
    private void LateUpdate()
    {
        Vector3 cam = cameraTransform.position;
        bool topDown = orientation == Orientation.TopDown_XZ;

        Vector2 camPos = topDown ? new Vector2(cam.x, cam.z) : new Vector2(cam.x, cam.y);
        Vector2 originPos = topDown ? new Vector2(origin.x, origin.z) : new Vector2(origin.x, origin.y);

        // En qué celda de la cuadrícula está la cámara ahora
        Vector2Int cell = new Vector2Int(
            Mathf.RoundToInt((camPos.x - originPos.x) / tileSize.x),
            Mathf.RoundToInt((camPos.y - originPos.y) / tileSize.y));

        // Solo se reposicionan las baldosas cuando la cámara cambia de celda
        if (cell == lastCell) return;
        lastCell = cell;

        int n = radius * 2 + 1;
        for (int x = 0; x < n; x++)
        {
            for (int y = 0; y < n; y++)
            {
                float px = originPos.x + (cell.x + (x - radius)) * tileSize.x;
                float py = originPos.y + (cell.y + (y - radius)) * tileSize.y;

                Vector3 pos = origin;
                if (topDown) { pos.x = px; pos.z = py; }
                else { pos.x = px; pos.y = py; }

                tiles[x, y].position = pos;
            }
        }
    }
}
