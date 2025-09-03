using UnityEngine;

public class MoveByMousePos : MonoBehaviour
{
    public float speed = 5f;
    private Vector3 mousePos;

    void OnValidate()
    {
        if (speed < 0f) speed = 0f;
    }

    void Update()
    {
        GetMousePos();
        MovingByMousePos();        
    }

    void GetMousePos()
    {
        mousePos = Ultilites.GetMousePos(Camera.main);
        mousePos.z = 0;     
    }


    void MovingByMousePos()
    {
        Vector3 newPos = Vector3.Lerp(transform.position, mousePos, speed * Time.deltaTime);
        transform.position = newPos;       
    }

}
