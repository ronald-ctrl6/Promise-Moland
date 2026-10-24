using UnityEngine;
using UnityEngine.Tilemaps;

public class GridManager : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Tilemap groundMap;
    [SerializeField] private TileBase dirtTile;
    [SerializeField] private TileBase hardRockTile;
    [SerializeField] private TileBase gemRockTile;

    [Header("Área de prueba")]
    [SerializeField] private int width = 14;
    [SerializeField] private int height = 20;

    public Tilemap Ground => groundMap;

    // Awake y no Start: así el mapa existe antes de que cualquier Start() lo consulte
    private void Awake()
    {
        FillTestArea();
    }

    private void FillTestArea()
    {
        // La profundidad crece hacia abajo, o sea Y negativa
        for (int y = 0; y > -height; y--)
        {
            for (int x = 0; x < width; x++)
            {
                TileBase tile = dirtTile;

                // Valor de número aleatorio para crear tiles aleatorios
                float r = Random.value; 
                if (r < 0.05f) tile = gemRockTile;
                else if (r < 0.15f) tile = hardRockTile;

                // Se van creando filas de tiles conforme se va bajando
                groundMap.SetTile(new Vector3Int(x, y, 0), tile);
            }
        }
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

    // Límites del área de prueba.
    public int Width => width;
    public bool InBounds(Vector3Int cell)
    {
        return cell.x >= 0 && cell.x < width && cell.y <= 0 && cell.y > -height;
    }

    public bool IsHardRock(Vector3Int cell)
    {
        return groundMap.GetTile(cell) == hardRockTile;
    }

}
