using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(DirectionalSprite), typeof(Animator))]
public class Snake : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float slowStepTime = 0.6f;   // duración del paso en la superficie
    [SerializeField] private float fastStepTime = 0.3f;   // duración del paso en lo más profundo
    [SerializeField] private float pauseTime = 0.15f;     // pausa entre pasos
    [SerializeField, Range(0f, 1f)] private float turnChance = 0.25f;

    [Header("Daño")]
    [SerializeField] private int damage = 1;
    [SerializeField] private float hitRadius = 0.6f;

    [Header("Activación")]
    [SerializeField] private int activeRows = 16;

    private static readonly Vector3Int[] Directions =
    {
        Vector3Int.up, Vector3Int.down, Vector3Int.left, Vector3Int.right
    };

    private readonly List<Vector3Int> options = new List<Vector3Int>(4);

    private GridManager grid;
    private PlayerController player;
    private Vector3Int cell;
    private Vector3Int dir;
    private float stepTime;

    private DirectionalSprite visual;
    private Animator anim;
    private static readonly int WalkingHash = Animator.StringToHash("Walking");

    // GridManager lo llama justo después de crear la serpiente
    public void Init(GridManager g, PlayerController p, Vector3Int startCell, float difficulty01)
    {
        grid = g;
        player = p;
        cell = startCell;
        dir = Directions[Random.Range(0, Directions.Length)];
        stepTime = Mathf.Lerp(slowStepTime, fastStepTime, difficulty01);
    }

    private void Start()
    {
        StartCoroutine(Patrol());
    }

    private void Update()
    {
        GameManager gm = GameManager.Instance;
        if (gm.State != GameState.Playing) return;

        Vector2 delta = transform.position - player.transform.position;
        if (delta.sqrMagnitude <= hitRadius * hitRadius)
            gm.TakeDamage(damage);
    }
    private void Awake()
    {
        visual = GetComponent<DirectionalSprite>();
        anim = GetComponent<Animator>();
    }

    private IEnumerator Patrol()
    {
        while (true)
        {
            // Su fila fue borrada: se destruye
            if (!grid.InBounds(cell))
            {
                Destroy(gameObject);
                yield break;
            }

            bool active = GameManager.Instance.State == GameState.Playing
                       && Mathf.Abs(cell.y - player.CurrentCell.y) <= activeRows;

            if (!active)
            {
                anim.SetBool(WalkingHash, false);
                yield return new WaitForSeconds(0.25f);
                continue;
            }

            if (PickDirection())
            {
                visual.Face(dir);
                anim.SetBool(WalkingHash, true);
                cell += dir;
                yield return MoveTo(grid.CellToWorldCenter(cell));
            }

            anim.SetBool(WalkingHash, false);
            yield return new WaitForSeconds(pauseTime);
        }
    }

    // Elige hacia dónde ir. Devuelve false si está encerrada
    private bool PickDirection()
    {
        // La mayoría de las veces sigue recto
        if (Random.value > turnChance && grid.IsOpen(cell + dir)) return true;

        Vector3Int back = dir * -1;

        options.Clear();
        foreach (Vector3Int d in Directions)
        {
            if (d == back) continue;                        // sin media vuelta, si hay otra opción
            if (grid.IsOpen(cell + d)) options.Add(d);
        }

        if (options.Count == 0)
        {
            if (!grid.IsOpen(cell + back)) return false;    // encerrada
            dir = back;                                     // callejón sin salida: da la vuelta
            return true;
        }

        dir = options[Random.Range(0, options.Count)];
        return true;
    }

    private IEnumerator MoveTo(Vector3 end)
    {
        Vector3 start = transform.position;
        float elapsed = 0f;

        while (elapsed < stepTime)
        {
            elapsed += Time.deltaTime;
            transform.position = Vector3.Lerp(start, end, elapsed / stepTime);
            yield return null;
        }
        transform.position = end;
    }
}
