using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MoveByKeyCode : MonoBehaviour
{
    [Header("Config")]
    public float speed = 5f;
    private Vector2 direction;

    [Header("References")]
    [SerializeField] Rigidbody2D rb;

    void OnValidate()
    {
        if (speed < 0f) speed = 0f;
    }
    
    void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        direction = new Vector2(Input.GetAxisRaw("Horizontal"),
        Input.GetAxisRaw("Vertical")).normalized;
    }

    void FixedUpdate()
    {
        rb.velocity = direction * speed;
    }

   
}
