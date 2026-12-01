using UnityEngine;

public class PointToPointMovement : MonoBehaviour
{
    [Header("Настройки движения")]
    public Vector2 pointA; // Первая точка (локальные координаты относительно старта)
    public Vector2 pointB; // Вторая точка
    public float speed = 2f;

    private Vector2 startPosition;
    private Vector2 targetPosition;

    void Start()
    {
        // Запоминаем стартовую позицию, чтобы точки задавались относительно неё
        startPosition = transform.position;

        // Если точки не заданы в инспекторе, зададим дефолтные значения
        if (pointA == Vector2.zero && pointB == Vector2.zero)
        {
            pointA = startPosition + new Vector2(-2f, 0f);
            pointB = startPosition + new Vector2(2f, 0f);
        }
        else
        {
            pointA += startPosition;
            pointB += startPosition;
        }

        targetPosition = pointB;
    }

    void Update()
    {
        // Плавно двигаем блок к текущей цели
        transform.position = Vector2.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

        // Если дошли до цели, меняем цель на противоположную
        if (Vector2.Distance(transform.position, targetPosition) < 0.05f)
        {
            targetPosition = (targetPosition == pointA) ? pointB : pointA;
        }
    }
}