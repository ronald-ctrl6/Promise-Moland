using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState { Playing, GameOver }

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Energía")]
    [SerializeField] private float maxEnergy = 100f;
    [SerializeField] private float drainPerSecond = 1f;

    [Header("Costos de energía")]
    [SerializeField] private float dirtCost = 1f;
    [SerializeField] private float hardRockCost = 3f;
    [SerializeField] private float moveCost = 0.25f;

    [Header("Puntos")]
    [SerializeField] private int pointsPerMeter = 10;
    [SerializeField] private int pointsPerGem = 50;

    public GameState State { get; private set; } = GameState.Playing;
    public float Energy { get; private set; }
    public int MaxDepth { get; private set; }
    public int GemCount { get; private set; }
    public int Score => MaxDepth * pointsPerMeter + GemCount * pointsPerGem;

    public float DirtCost => dirtCost;
    public float HardRockCost => hardRockCost;
    public float MoveCost => moveCost;

    private GUIStyle style;

    private void Awake()
    {
        Instance = this;
        Energy = maxEnergy;
    }

    private void Update()
    {
        if (State == GameState.GameOver)
        {
            if (Input.GetKeyDown(KeyCode.R))
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        SpendEnergy(drainPerSecond * Time.deltaTime);
    }

    public void SpendEnergy(float amount)
    {
        if (State != GameState.Playing) return;

        Energy = Mathf.Max(0f, Energy - amount);
        if (Energy <= 0f) State = GameState.GameOver;
    }

    public void AddEnergy(float amount)
    {
        Energy = Mathf.Min(maxEnergy, Energy + amount);
    }

    public void AddGem() { GemCount++; }

    public void ReportDepth(int depth)
    {
        if (depth > MaxDepth) MaxDepth = depth;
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

        GUI.Label(new Rect(20, 20, 600, 40), $"Energía: {Energy:0} / {maxEnergy:0}", style);
        GUI.Label(new Rect(20, 60, 600, 40), $"Profundidad: {MaxDepth} m", style);
        GUI.Label(new Rect(20, 100, 600, 40), $"Puntos: {Score}", style);

        if (State == GameState.GameOver)
            GUI.Label(new Rect(20, 160, 800, 40), "DERROTA - pulsa R para reiniciar", style);
    }
}
