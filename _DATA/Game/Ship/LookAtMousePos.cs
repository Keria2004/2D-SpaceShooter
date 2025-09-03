using UnityEngine;

public class LookAtMousePos : MonoBehaviour
{
    public Vector3 mousePos;

    void Update()
    {
        LookAt();
    }

    void LookAt()
    {
        mousePos = Ultilites.GetMousePos(Camera.main);
        mousePos.z = 0; 

        Ultilites.LookAtMouse(transform, Camera.main);
    }
}
