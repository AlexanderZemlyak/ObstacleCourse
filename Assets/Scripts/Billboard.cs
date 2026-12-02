using UnityEngine;

/// <summary>
/// Билборд: разворачивает World Space панель лицом к камере игрока.
/// Панель остаётся неподвижной в мире — к камере она не крепится,
/// меняется только её поворот.
/// </summary>
public class Billboard : MonoBehaviour
{
    [Tooltip("Камера, к которой поворачиваться. Если пусто — Camera.main")]
    public Transform target;

    [Tooltip("Поворачивать только вокруг оси Y (панель остаётся вертикальной)")]
    public bool onlyY = true;

    void Start()
    {
        if (target == null && Camera.main != null)
            target = Camera.main.transform;
    }

    void LateUpdate()
    {
        if (target == null)
            return;

        // Читаемая сторона канваса — это -forward, поэтому «спиной» к камере:
        // forward смотрит от камеры в панель.
        Vector3 awayFromCamera = transform.position - target.position;
        if (onlyY)
            awayFromCamera.y = 0f;

        if (awayFromCamera.sqrMagnitude < 0.0001f)
            return;

        transform.rotation = Quaternion.LookRotation(awayFromCamera, Vector3.up);
    }
}
