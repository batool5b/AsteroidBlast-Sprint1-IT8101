using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float forceSpeed;
    private float currentLifeTime;
    [SerializeField] private float maximumLifeTime;

    void Update()
    {
        transform.position += (transform.up * forceSpeed) * Time.deltaTime;
        currentLifeTime += Time.deltaTime;
        if (currentLifeTime > maximumLifeTime)
        {
            Destroy(gameObject);
        }
    }
}
