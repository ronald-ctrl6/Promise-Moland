using System.Collections;
using UnityEngine;


[RequireComponent(typeof(DirectionalSprite), typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private GridManager grid;
    [SerializeField] private Vector3Int startCell = new Vector3Int(7, 0, 0); // Celda de inicio

    [Header("Tiempos (segundos)")]
    [SerializeField] private float moveTime = 0.12f;
    [SerializeField] private float digTime = 0.15f;
    [SerializeField] private float hardRockMultiplier = 2f; // placeholder: la roca dura tarda el doble

    public Vector3Int CurrentCell { get; private set; }
    private bool busy;

    private SpriteRenderer sprite;
    private DirectionalSprite visual;
    private Animator anim;

    private static readonly int WalkingHash = Animator.StringToHash("Walking");
    private static readonly int DiggingHash = Animator.StringToHash("Digging");

    private void Start()
    {
        CurrentCell = startCell;
        grid.ClearCell(startCell);
        transform.position = grid.CellToWorldCenter(CurrentCell);
    }

    private void Update()
    {
        if (sprite != null)
            sprite.enabled = !GameManager.Instance.IsInvulnerable || Time.time % 0.2f < 0.1f;

        if (GameManager.Instance.State != GameState.Playing) return;
        if (busy) return;

        Vector3Int dir = ReadDirection();
        if (dir == Vector3Int.zero) 
        {
            anim.SetBool(WalkingHash, false);
            return; 
        }

        StartCoroutine(TryMove(dir));
    }

    private Vector3Int ReadDirection()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        // Un solo eje a la vez; si pulsas ambos gana el horizontal
        if (h != 0) return new Vector3Int((int)Mathf.Sign(h), 0, 0);
        if (v != 0) return new Vector3Int(0, (int)Mathf.Sign(v), 0);
        return Vector3Int.zero;
    }

    private IEnumerator TryMove(Vector3Int dir)
    {
        visual.Face(dir);

        Vector3Int target = CurrentCell + dir;
        if (!grid.InBounds(target)) yield break;

        GameManager gm = GameManager.Instance;
        AudioManager audio = AudioManager.Instance;
        busy = true;

        BlockType type = grid.GetBlockType(target);
        if (type != BlockType.None)
        {
            float wait = (type == BlockType.HardRock) ? digTime * hardRockMultiplier : digTime;

            anim.SetBool(DiggingHash, true);
            yield return new WaitForSeconds(wait);
            anim.SetBool(DiggingHash, false);

            // La energía pudo agotarse mientras picaba
            if (gm.State != GameState.Playing) { busy = false; yield break; }

            gm.SpendEnergy(type == BlockType.HardRock ? gm.HardRockCost : gm.DirtCost);
            if (type == BlockType.GemRock) gm.AddGem();

            grid.ClearCell(target);
            // Sonidos de excavación
            if (audio != null && gm.State == GameState.Playing)
            {
                if (type == BlockType.Dirt)
                    audio.PlaySound(audio.digDirt, 0.08f);

                else if (type == BlockType.HardRock)
                    audio.PlaySound(audio.breakRock);

                else if (type == BlockType.GemRock)
                    audio.PlaySound(audio.collectGem);
            }
        }
        else
        {
            gm.ReportDepth(-target.y);
        }

        anim.SetBool(WalkingHash, true);
        gm.SpendEnergy(gm.MoveCost);
       
        yield return MoveTo(grid.CellToWorldCenter(target));


        CurrentCell = target;
        gm.ReportDepth(-CurrentCell.y);
        grid.OnPlayerMoved(CurrentCell);

        Chest chest = grid.TakeChestAt(CurrentCell);
        if (chest != null)
        {
            gm.AddEnergy(chest.EnergyAmount);
            gm.Heal(chest.HealAmount);
            // Sonido al recoger un cofre
            if (audio != null && gm.State == GameState.Playing)
                audio.PlaySound(audio.openChest);
            Destroy(chest.gameObject);
        }

        busy = false;
    }

    private IEnumerator MoveTo(Vector3 end)
    {
        Vector3 start = transform.position;
        float elapsed = 0f;

        while (elapsed < moveTime)
        {
            elapsed += Time.deltaTime;
            transform.position = Vector3.Lerp(start, end, elapsed / moveTime);
            yield return null;
        }
        transform.position = end;
    }

    // Parpadeo del sprite despyés de recibir daño
    private void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
        visual = GetComponent<DirectionalSprite>();
        anim = GetComponent<Animator>();
    }
}
