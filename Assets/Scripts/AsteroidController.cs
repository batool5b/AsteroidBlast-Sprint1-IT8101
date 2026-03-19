using UnityEngine;
using System;

public class AsteroidController : BoundedEntity
{
    [SerializeField] private int size;
    [SerializeField] private float forcePower;
    [SerializeField] private float angularPower;


    public int Size => size;

    public event Action<AsteroidController> OnAsteroidDid;
    private void Start()
    {
        rb.AddForce(UnityEngine.Random.insideUnitCircle * rb.mass * forcePower, ForceMode2D.Impulse);
        rb.angularVelocity = UnityEngine.Random.Range(-angularPower, angularPower);
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        loseHealth();
    }

    protected override void onDie()
    {
        OnAsteroidDid?.Invoke(this);
        Destroy(gameObject);
    }

    protected override void LateUpdate()
    {
        base.LateUpdate();
    }
}
