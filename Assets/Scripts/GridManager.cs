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

    private float noiseOffsetX, noiseOffsetY;
    private int nextRow;     // próxima profundidad por generar
    private int oldestRow;   // profundidad más alta que todavía existe
    private readonly Dictionary<Vector3Int, Chest> 
        chests = new Dictionary<Vector3Int, Chest>();
    public Tilemap Ground => groundMap;
    public int Width => width;

    // Awake y no Start: así el mapa existe antes de que cualquier Start() lo consulte
    private void Awake()
    {
        if (randomSeed) seed = Random.Range(0, 100000);
        Debug.Log($"Semilla del mapa: {seed}");

        var rng = new System.Random(seed);
        noiseOffsetX = rng.Next(0, 10000);
        noiseOffsetY = rng.Next(0, 10000);

        UpdateStreaming(0);   // genera las filas iniciales
    }

    // PlayerController lo llama al terminar cada movimiento
    public void OnPlayerMoved(Vector3Int cell)
    {
        UpdateStreaming(-cell.y);
    }

    private void UpdateStreaming(int depth)
    {
        // Generar hacia abajo, una fila a la vez
        while (nextRow <= depth + lookaheadRows)
            GenerateRow(nextRow++);

        // Borrar lo que quedó muy arriba, una fila a la vez
        while (oldestRow < depth - keepAboveRows)
            ClearRow(oldestRow++);
    }

    private void GenerateRow(int depth)
    {
        int y = -depth;

        var rng = new System.Random((seed * 73856093) ^ (depth * 19349663));

        float depth01 = Mathf.Clamp01((float)depth / rampDepth);
        float hardChance = Mathf.Lerp(hardRockChanceStart,
                                      hardRockChanceEnd, depth01);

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
                // Celda de aire: puede tener un cofre
                if ((float)rng.NextDouble() < chestChance) SpawnChest(x, y);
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
}
