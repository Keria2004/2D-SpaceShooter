using UnityEngine;

public class SelfDestroyByTime : MonoBehaviour
{
    [Range(0.5f, 5f)] public float lifeTime;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }
}
