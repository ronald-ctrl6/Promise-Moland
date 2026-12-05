using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState { Playing, GameOver }

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Energía")]
    [SerializeField] private float maxEnergy = 100f;

    [Header("Costos de energía")]
    [SerializeField] private float dirtCost = 1f;
    [SerializeField] private float hardRockCost = 3f;
    [SerializeField] private float moveCost = 0.25f;

    [Header("Puntos")]
    [SerializeField] private int pointsPerMeter = 10;
    [SerializeField] private int pointsPerGem = 50;

    [Header("Vida")]
    [SerializeField] private int maxHealth = 5;
    [SerializeField] private float invulnerableSeconds = 1.2f;

    public GameState State { get; private set; } = GameState.Playing;
    public float Energy { get; private set; }
    public int MaxDepth { get; private set; }
    public int GemCount { get; private set; }
    public int Health { get; private set; }
    public int MaxHealth => maxHealth;
    public int Score => MaxDepth * pointsPerMeter + GemCount * pointsPerGem;
    public float DirtCost => dirtCost;
    public float HardRockCost => hardRockCost;
    public float MoveCost => moveCost;
    private float invulnerableUntil;
    public bool IsInvulnerable => Time.time < invulnerableUntil;

    private GUIStyle style;

    private void Awake()
    {
        Instance = this;
        Energy = maxEnergy;
        Health = maxHealth;
    }

    private void Update()
    {
        if (State == GameState.GameOver)
        {
            if (Input.GetKeyDown(KeyCode.R))
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    // Método de consumo de energía
    public void SpendEnergy(float amount)
    {
        if (State != GameState.Playing) return;

        Energy = Mathf.Max(0f, Energy - amount);
        if (Energy <= 0f) State = GameState.GameOver;
    }

    // Método para agregar energía
    public void AddEnergy(float amount)
    {
        if (State != GameState.Playing) return;
        Energy = Mathf.Min(maxEnergy, Energy + amount);
    }

    // Método para coleccionar gemas
    public void AddGem() { GemCount++; }

    // Método para almacenar profundidad
    public void ReportDepth(int depth)
    {
        if (depth > MaxDepth) MaxDepth = depth;
    }

    // Método para recibir daño
    public void TakeDamage(int amount)
    {
        if (State != GameState.Playing) return;
        if (IsInvulnerable) return;                 // acaba de recibir un golpe

        Health = Mathf.Max(0, Health - amount);

        if (Health <= 0) State = GameState.GameOver;
        else invulnerableUntil = Time.time + invulnerableSeconds;
    }

    // Método para curarse
    public void Heal(int amount)
    {
        if (State != GameState.Playing) return;
        Health = Mathf.Min(maxHealth, Health + amount);
    }

    // ============
    // HUD temporal
    // ============

    // Solo para determinar si las funciones de puntaje, vida, etc, están funcionando adecuadamente
    private void OnGUI()
    {
        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label) { fontSize = 28 };
            style.normal.textColor = Color.white;
        }

        GUI.Label(new Rect(20, 20, 600, 40),
                  $"Energía: {Energy:0} / {maxEnergy:0}", style);
        GUI.Label(new Rect(20, 60, 600, 40),
                  $"Vida: {Health} / {maxHealth}", style);
        GUI.Label(new Rect(20, 100, 600, 40),
                  $"Profundidad: {MaxDepth} m", style);
        GUI.Label(new Rect(20, 140, 600, 40), $"Puntos: {Score}", style);

        if (State == GameState.GameOver)
            GUI.Label(new Rect(20, 200, 800, 40),
                      "DERROTA - pulsa R para reiniciar", style);
    }
}
