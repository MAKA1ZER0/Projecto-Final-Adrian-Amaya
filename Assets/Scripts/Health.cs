using TMPro;
using UnityEngine;

/// <summary>
/// Vidas del jugador. Ponlo en el objeto con tag Player.
/// Al llegar a 0 vidas activa el canvas de Game Over y detiene el juego.
/// </summary>
public class Health : MonoBehaviour
{
    [Header("Vidas")]
    public int maxLives = 3;

    [Header("UI")]
    [Tooltip("Opcional: texto que muestra las vidas, ej. 3/3")]
    public TMP_Text livesText;
    [Tooltip("Canvas o panel de Game Over (debe empezar desactivado o se desactiva solo).")]
    public GameObject gameOverCanvas;

    public int CurrentLives { get; private set; }
    public bool IsDead { get { return CurrentLives <= 0; } }

    private void Start()
    {
        Time.timeScale = 1f;   // por si la escena se reinició desde un Game Over
        CurrentLives = maxLives;

        if (gameOverCanvas != null) gameOverCanvas.SetActive(false);
        UpdateUI();
    }

    public void TakeDamage(int amount = 1)
    {
        if (IsDead) return;

        CurrentLives = Mathf.Max(0, CurrentLives - amount);
        UpdateUI();

        if (CurrentLives <= 0) GameOver();
    }

    private void GameOver()
    {
        if (gameOverCanvas != null) gameOverCanvas.SetActive(true);
        Time.timeScale = 0f;
    }

    private void UpdateUI()
    {
        if (livesText != null) livesText.text = CurrentLives + "/" + maxLives;
    }
}