using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float smooth = 8f;
    [SerializeField] private float xCenter = 7f;      // centro de las columnas 0-13
    [SerializeField] private float yOffset = -3f;     // Richard queda en el tercio superior
    [SerializeField] private float maxY = -6f;        // no subir más de la posición inicial

    private void LateUpdate()
    {
        float desiredY = Mathf.Min(target.position.y + yOffset, maxY);
        Vector3 p = transform.position;
        p.x = xCenter;
        p.y = Mathf.Lerp(p.y, desiredY, smooth * Time.deltaTime);
        transform.position = p;
    }
}