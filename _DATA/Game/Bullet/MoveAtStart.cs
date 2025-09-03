using UnityEngine;

public class MoveAtStart : MonoBehaviour
{
    public float speed = 10f;
    public Vector2 direction = Vector2.up;

    void OnValidate()
    {
        if (speed < 0f) speed = 0f;
    }

    void Update()
    {
        MovingAtStart();
    }

    void MovingAtStart()
    {
        // Dùng Space.World để di chuyển theo hướng thế giới
        transform.Translate(speed * Time.deltaTime * direction, Space.World);
    }

    public void SetDirection(Vector2 newDirection)
    {
        direction = newDirection;
    }

    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
    }


}
