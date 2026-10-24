using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private GridManager grid;
    [SerializeField] private Vector3Int startCell = new Vector3Int(7, 0, 0);

    public Vector3Int CurrentCell { get; private set; }

    private void Start()
    {
        CurrentCell = startCell;
        grid.ClearCell(startCell); // túnel inicial donde aparece Richard
        transform.position = grid.CellToWorldCenter(CurrentCell);
    }
}
