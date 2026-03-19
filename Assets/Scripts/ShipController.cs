using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class ShipController : BoundedEntity
{

    private float forwardInput;
    private float turnInput;
    [Header("Movement Settings")]
    [SerializeField] private float maxSpeed;
    [SerializeField] private float turnSpeed;
    [SerializeField] private float moveSpeed;
    [SerializeField] private float stopPower;
    [Header("Shooting Settings")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float fireDelay;
    [SerializeField] private bool isFiring;
    [SerializeField] private float fireCount;
    [SerializeField] private SoundEffectHandler fireSoundEffect;

    [SerializeField] private bool isDied;

    void Start()
    {
     
    }

    void OnMove(InputValue value)
    {
        Vector2 moveInputDirection = value.Get<Vector2>();
        turnInput = moveInputDirection.x;
        forwardInput = moveInputDirection.y;
    }

    void OnAttack(InputValue value)
    {
        //isFiring = value.isPressed;
    }

    public int targetFrameRate = 60;
    protected override void LateUpdate()
    {
        if (isDied)
        {
            return;
        }
     
        rb.rotation -= ((turnInput * (turnSpeed * 10f)) * Time.deltaTime);
        if (forwardInput > 0)
        {
            rb.AddRelativeForce(Vector2.up * (forwardInput * moveSpeed * 100f) * Time.deltaTime);
        }
        else if (forwardInput < 0)
        {
            rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, Vector2.zero, stopPower * Time.deltaTime);
        }

        if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }

        base.LateUpdate();

        //if (isFiring)
        //{
        //    TrySpawnBullet();
        //} else {
        //    fireCount = fireDelay;
        //}
    }

    void TrySpawnBullet()
    {
        fireCount += Time.deltaTime;
        if (fireCount > fireDelay)
        {
            fireCount = 0;
            GameObject bullet = Instantiate(bulletPrefab);
            bullet.transform.position = transform.position + transform.up * 0.3f;
            bullet.transform.up = transform.up;

            if (fireSoundEffect != null)
                fireSoundEffect.Play();

        }
    }

    void Update()
    {
        isFiring = GetComponent<PlayerInput>().actions["Attack"].IsPressed();

        if (isFiring)
        {
            fireCount += Time.deltaTime;
            if (fireCount >= fireDelay)
            {
                TrySpawnBullet();
                fireCount = 0;
            }
        }
        else
        {
            fireCount = fireDelay;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent<AsteroidController>(out AsteroidController asteroid))
        {
            loseHealth();
        }
    }


    protected override void onDie()
    {
        isDied = true;

        // Safety check for singleton
        if (GameEvent.Instance != null)
            GameEvent.Instance.PlayerDied();

        if (spriteRenderer != null)
            spriteRenderer.enabled = false;

        if (col != null)
            col.enabled = false;

        if (rb != null)
            rb.simulated = false;

        StartCoroutine(RespawnPlayer());
    }

    private IEnumerator RespawnPlayer()
    {
        yield return new WaitForSeconds(0.5f);

        rb.position = Vector3.zero;
        rb.linearVelocity = Vector2.zero;
        rb.transform.position = Vector3.zero;

        if (spriteRenderer != null)
            spriteRenderer.enabled = true;

        yield return new WaitForSeconds(0.5f);

        isDied = false;
        rb.simulated = true;

        yield return new WaitForSeconds(2f);

        transform.rotation = Quaternion.identity;

        if (col != null)
            col.enabled = true;
    }
}
