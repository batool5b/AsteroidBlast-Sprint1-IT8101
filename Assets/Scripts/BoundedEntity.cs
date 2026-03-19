using UnityEngine;

public class BoundedEntity : MonoBehaviour
{
    protected Rigidbody2D rb;
    // movement area
    [Header("Movement Bounds")]
    [SerializeField] protected Rect bounds;

    [Header("Health")]
    [SerializeField] protected int health;
    [SerializeField] protected int maxHealth = 1;

    [Header("Components")]
    [SerializeField] protected SpriteRenderer spriteRenderer;
    [SerializeField] protected Collider2D col;

    void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
        if (col == null)
            col = GetComponent<Collider2D>();

        if (rb == null) Debug.LogError($"{name}: Rigidbody2D missing!");
        if (spriteRenderer == null) Debug.LogError($"{name}: SpriteRenderer missing!");
        if (col == null) Debug.LogError($"{name}: Collider2D missing!");
    }

    protected virtual void LateUpdate()
    {
        if (!bounds.Contains(transform.position))
        {
            Vector2 position = transform.position;
            if (position.x < bounds.xMin)
            {
                position.x = bounds.xMax;
            }
            if (position.x > bounds.xMax)
            {
                position.x = bounds.xMin;
            }
            if (position.y < bounds.yMin)
            {
                position.y = bounds.yMax;
            }
            if (position.y > bounds.yMax)
            {
                position.y = bounds.yMin;
            }
            rb.position = position;
        }

    }

    protected virtual void OnEnable()
    {
        resetHealth();
    }

    protected void loseHealth()
    {
        health--;

        if (health <= 0)
        {
            onDie();
        }
    }

    protected void resetHealth()
    {
        health = maxHealth;
    }

    protected virtual void onDie()
    {
    }
}
