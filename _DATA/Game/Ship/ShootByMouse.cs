using UnityEngine;

public class ShootByMouse : MonoBehaviour
{
    [Header("References")]
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] Transform bulletPos;

    [Header("Config")]
    [SerializeField] float shootRate = 0.5f;
    float shootRateTimer;

    private void OnValidate()
    {
        if (bulletPrefab == null)
        {
            Debug.LogError($"Bullet Prefab is not assigned in {gameObject.name}");
        }

        if (bulletPos == null)
        {
            Debug.LogError($"Bullet Position is not assigned in {gameObject.name}");
            if (transform.childCount > 1)
                bulletPos = transform.GetChild(1);
            return;
        }
    }

    void Update()
    {
        ShootingByMouse();
    }

    void ShootingByMouse()
    {
        if (Input.GetMouseButton(0) && shootRateTimer <= 0f)
        {
            Quaternion playerRot = Ultilites.GetPlayerRotation(transform);
            var bullet = Instantiate(bulletPrefab, bulletPos.position, playerRot);

            if (bullet.TryGetComponent<MoveAtStart>(out var moveAtStart))
            {
                moveAtStart.SetDirection(bullet.transform.up);
            }


            shootRateTimer = shootRate;
        }

        if (shootRateTimer > 0f)
        {
            shootRateTimer -= Time.deltaTime;
        }
    }
    

 
}
