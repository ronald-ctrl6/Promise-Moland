using System.Collections.Generic;   // Dictionary
using UnityEngine;
using UnityEngine.Tilemaps;

public class GridManager : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Tilemap groundMap;
    [SerializeField] private TileBase dirtTile;
    [SerializeField] private TileBase hardRockTile;
    [SerializeField] private TileBase gemRockTile;

    [Header("Mapa infinito")]
    [SerializeField] private int width = 14;
    [SerializeField] private int lookaheadRows = 24;  // filas generadas bajo Richard
    [SerializeField] private int keepAboveRows = 24;  // filas conservadas sobre él
    [SerializeField] private int safeRows = 3;        // superficie: solo tierra

    [Header("Semilla")]
    [SerializeField] private bool randomSeed = true;
    [SerializeField] private int seed = 12345;
    private float noiseOffsetX, noiseOffsetY;

    [Header("Generación de Cuevas (ruido Perlin)")]
    [SerializeField] private float caveScale = 0.15f;
    [SerializeField, Range(0f, 1f)] private float caveThreshold = 0.70f;

    [Header("Dificultad")]
    [SerializeField] private float gemChance = 0.05f;
    [SerializeField] private float hardRockChanceStart = 0.05f;
    [SerializeField] private float hardRockChanceEnd = 0.40f;
    [SerializeField] private int rampDepth = 100; // metros hasta llegar al máximo

    [Header("Cofres")]
    [SerializeField] private Chest chestPrefab;
    [SerializeField] private Transform chestParent;       // opcional, solo para ordenar
    [SerializeField, Range(0f, 0.2f)] private float chestChance = 0.03f;

    [Header("Serpientes")]
    [SerializeField] private Snake snakePrefab;
    [SerializeField] private Transform snakeParent;       // opcional, solo para ordenar
    [SerializeField] private PlayerController player;
    [SerializeField, Range(0f, 0.3f)] private float snakeChanceStart = 0.04f;
    [SerializeField, Range(0f, 0.3f)] private float snakeChanceEnd = 0.15f;
    [SerializeField] private int snakeMinDepth = 8;

    private int nextRow;     // próxima profundidad por generar
    private int oldestRow;   // profundidad más alta que todavía existe
    private readonly Dictionary<Vector3Int, Chest> 
        chests = new Dictionary<Vector3Int, Chest>();
    public Tilemap Ground => groundMap;
    public int Width => width;


    // ==========================
    // GENERACION DE ALEATORIEDAD
    // ==========================

    // Awake: Generacion del mapa antes de que cualquier Start() lo consulte

    private void Awake()
    {
        if (randomSeed)
        { 
            seed = Random.Range(0, 100000); // Generacion de un numero aleatorio del 0 al 100 000
        }

        var rng = new System.Random(seed); // Valor rng asociado a la semilla

        noiseOffsetX = rng.Next(0, 10000);
        noiseOffsetY = rng.Next(0, 10000);

        UpdateStreaming(0);   // genera las filas iniciales
    }

    // =================================================
    // Funcion que se llama cuando el personaje se mueve
    // =================================================
    public void OnPlayerMoved(Vector3Int cell) { UpdateStreaming(-cell.y); }

    // =============================================
    // Funcion de actualizar filas: Borrar o generar
    // =============================================
    private void UpdateStreaming(int depth)
    {
        // Generar hacia abajo, una fila a la vez
        while (nextRow <= depth + lookaheadRows)
        {
            GenerateRow(nextRow++);
        }

        // Optimizacion: Borrar lo que quedó muy arriba, una fila a la vez
        while (oldestRow < depth - keepAboveRows)
        {
            ClearRow(oldestRow++);
        }
    }

    // ========================
    // Funcion de generar filas
    // ========================
    // Se genera una fila completa de ancho 'width' (cantidad de celdas) a la profundidad de 'depth'.
    // Decide que hay en cada celda y coloca el Tile en el Tilemap con una llamada.
    private void GenerateRow(int depth)
    {
        int y = -depth;

        var rng = new System.Random((seed * 73856093) ^ (depth * 19349663));

        float depth01 = Mathf.Clamp01((float)depth / rampDepth);
        float hardChance = Mathf.Lerp(hardRockChanceStart, hardRockChanceEnd, depth01);
        float snakeChance = Mathf.Lerp(snakeChanceStart, snakeChanceEnd, depth01);

        var tiles = new TileBase[width];
        for (int x = 0; x < width; x++)
        {
            TileBase tile = null;                     // null = aire

            if (depth < safeRows)
            {
                tile = dirtTile;
            }
            else if (IsCave(x, depth))
            {
                float c = (float)rng.NextDouble();

                if (c < chestChance)
                {
                    // Solo si hay suelo justo debajo (la fila siguiente, depth + 1)
                    if (IsSolid(x, depth + 1)) SpawnChest(x, y);
                }
                else if (depth >= snakeMinDepth && c < chestChance + snakeChance)
                {
                    SpawnSnake(x, y, depth01);
                }
            }
            else
            {
                float r = (float)rng.NextDouble();
                if (r < gemChance) tile = gemRockTile;
                else if (r < gemChance + hardChance) tile = hardRockTile;
                else tile = dirtTile;
            }

            tiles[x] = tile;
        }

        groundMap.SetTilesBlock(new BoundsInt(0, y, 0, width, 1, 1), tiles);
    }


    // =============================
    // Funcion para limpiar una fila
    // =============================
    private void ClearRow(int depth)
    {
        groundMap.SetTilesBlock(new BoundsInt(0, -depth, 0, width, 1, 1),
                                new TileBase[width]);

        for (int x = 0; x < width; x++)
        {
            var cell = new Vector3Int(x, -depth, 0);
            if (chests.TryGetValue(cell, out Chest c))
            {
                Destroy(c.gameObject);
                chests.Remove(cell);
            }
        }
    }

    private bool IsCave(int x, int depth)
    {
        float n = Mathf.PerlinNoise((x + noiseOffsetX) * caveScale,
                                    (depth + noiseOffsetY) * caveScale);
        return n > caveThreshold;
    }

    public Vector3 CellToWorldCenter(Vector3Int cell)
    {
        return groundMap.GetCellCenterWorld(cell);
    }

    public bool HasBlock(Vector3Int cell)
    {
        return groundMap.HasTile(cell);
    }

    public void ClearCell(Vector3Int cell)
    {
        groundMap.SetTile(cell, null);
    }

    public bool InBounds(Vector3Int cell)
    {
        return cell.x >= 0 && cell.x < width
            && cell.y <= 0 && -cell.y >= oldestRow;
    }

    public BlockType GetBlockType(Vector3Int cell)
    {
        TileBase t = groundMap.GetTile(cell);
        if (t == null) return BlockType.None;
        if (t == hardRockTile) return BlockType.HardRock;
        if (t == gemRockTile) return BlockType.GemRock;
        return BlockType.Dirt;
    }
    private void SpawnChest(int x, int y)
    {
        if (chestPrefab == null) return;

        var cell = new Vector3Int(x, y, 0);
        Vector3 pos = groundMap.GetCellCenterWorld(cell);
        chests[cell] = Instantiate(chestPrefab, pos, Quaternion.identity, chestParent);
    }

    // Devuelve el cofre de esa celda (y lo quita del registro), o null si no hay
    public Chest TakeChestAt(Vector3Int cell)
    {
        if (!chests.TryGetValue(cell, out Chest chest)) return null;

        chests.Remove(cell);
        return chest;
    }

    private void SpawnSnake(int x, int y, float depth01)
    {
        if (snakePrefab == null) return;

        if (player == null)
        {
            Debug.LogWarning("GridManager: asigna el campo Player para que existan serpientes.");
            return;
        }

        var cell = new Vector3Int(x, y, 0);
        Vector3 pos = groundMap.GetCellCenterWorld(cell);
        Snake s = Instantiate(snakePrefab, pos, Quaternion.identity, snakeParent);
        s.Init(this, player, cell, depth01);
    }

    // ¿Se puede caminar por esta celda? Dentro de los límites, ya generada y sin bloque
    public bool IsOpen(Vector3Int cell)
    {
        return InBounds(cell) && -cell.y < nextRow && !groundMap.HasTile(cell);
    }

    private bool IsSolid(int x, int depth)
    {
        return depth < safeRows || !IsCave(x, depth);
    }
}
