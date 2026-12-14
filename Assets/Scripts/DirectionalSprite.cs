using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class DirectionalSprite : MonoBehaviour
{
    [Tooltip("Hacia dónde mira el dibujo original: 0 = derecha, 90 = arriba, 180 = izquierda, 270 = abajo")]
    [SerializeField] private float baseAngle = 0f;

    [Tooltip("Al mirar a la izquierda, hace un espejo del sprite")]
    [SerializeField] private bool keepUpright = true;

    private SpriteRenderer sr;

    public void Face(Vector3Int dir)
    {
        if (dir == Vector3Int.zero) { return; }

        if (sr == null)
        {
            sr = GetComponent<SpriteRenderer>();
        }

        // Converción de la dirección en un ángulo: 0 derecha, 90 arriba, 180 izquierda, -90 abajo
        float facing = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        // Calcular cuánto hay que girar el dibujo original, entre -180 y 180
        float rot = Mathf.DeltaAngle(baseAngle, facing);

        bool flip = false;
        if (keepUpright && Mathf.Abs(rot) > 90f)
        {
            rot += rot > 0f ? -180f : 180f;
            flip = true;
        }

        sr.flipX = flip;
        transform.rotation = Quaternion.Euler(0f, 0f, rot);
    }

}
