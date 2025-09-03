using UnityEngine;

public class SelfDestroyByDistance : MonoBehaviour
{

    void FixedUpdate()
    {
        if (Ultilites.IsOutScreenCam(this.transform, Camera.main))
        {
            OnDeath();
        }
    }

    protected virtual void OnDeath()
    {
        Destroy(gameObject);
    }
}
