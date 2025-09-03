using UnityEngine;

public static class Ultilites
{
    public static Vector3 GetMousePos(Camera cam)
    {
        Vector3 mouseScreenPos = Input.mousePosition;
        mouseScreenPos.z = 0;
        return cam.ScreenToWorldPoint(mouseScreenPos);
    }

    public static Vector2 LookAtMouse(Transform obj, Camera cam)
    {
        Vector3 mousePos = GetMousePos(cam);
        mousePos.z = 0;

        Vector3 direction = mousePos - obj.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        obj.rotation = Quaternion.Euler(0, 0, angle - 90);
        return direction.normalized;
    }

    public static Vector2 LookAtTarget(Transform obj, Transform target)
    {

        Vector3 direction = target.position - obj.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        obj.rotation = Quaternion.Euler(0, 0, angle - 90);
        return direction.normalized;
    }

    public static Quaternion GetPlayerRotation(Transform player)
    {
        return Quaternion.Euler(0, 0, player.eulerAngles.z);
    }

    public static float GetDistanceFromCamera(Transform obj, Camera cam)
    {
        return Vector3.Distance(obj.position, cam.transform.position);
    }

    public static Vector3 GetRandomPosInScreen(Camera cam)
    {
        float randomX = Random.Range(0f, Screen.width);
        float randomY = Random.Range(0f, Screen.height);
        Vector2 randomScreenPos = new(randomX, randomY);
        return cam.ScreenToWorldPoint(randomScreenPos);
    }
    
    public static bool IsOutScreenCam(Transform obj, Camera cam)
    {
        Vector3 viewportPos = cam.WorldToViewportPoint(obj.position);
        return viewportPos.x < 0 || viewportPos.x > 1 ||
                      viewportPos.y < 0 || viewportPos.y > 1;
    }
}
