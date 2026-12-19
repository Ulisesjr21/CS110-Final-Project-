using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Stats")]
    public float speed = 6f;
    public float fireCooldown = 0.3f;
    public float bulletSpeed = 15f;
    public int maxHealth = 5;

    [Header("Set by GameBootstrap")]
    public string displayName = "Player";
    public Color color = Color.white;
    public KeyCode up, down, left, right, fire;

    [HideInInspector] public int health;
    [HideInInspector] public bool controlsEnabled;

    Rigidbody2D rb;
    SpriteRenderer sr;
    TrailRenderer trail;
    Transform pivot, barFill;
    Vector2 move;
    Vector2 facing = Vector2.right;
    float nextFire;
    float flashTimer;

    public void Setup(Transform pivotT, Transform barFillT)
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        trail = GetComponent<TrailRenderer>();
        pivot = pivotT;
        barFill = barFillT;
    }

    public void ResetPlayer(Vector2 pos, Vector2 face)
    {
        gameObject.SetActive(true);
        health = maxHealth;
        transform.position = pos;
        rb.position = pos;
        PhysicsCompat.SetVelocity(rb, Vector2.zero);
        facing = face;
        controlsEnabled = false;
        nextFire = 0f;
        flashTimer = 0f;
        sr.color = color;
        if (trail != null) trail.Clear();
        UpdateVisuals();
    }

    void Update()
    {
        move = Vector2.zero;
        if (controlsEnabled)
        {
            if (InputHelper.Held(up))    move.y += 1;
            if (InputHelper.Held(down))  move.y -= 1;
            if (InputHelper.Held(right)) move.x += 1;
            if (InputHelper.Held(left))  move.x -= 1;
            move = move.normalized;
            if (move != Vector2.zero) facing = move;     // face the way you move

            if (InputHelper.Held(fire) && Time.time >= nextFire)
            {
                nextFire = Time.time + fireCooldown;
                Shoot();
            }
        }

        if (flashTimer > 0f)
        {
            flashTimer -= Time.deltaTime;
            sr.color = flashTimer > 0f ? Color.white : color;
        }

        UpdateVisuals();
    }

    void FixedUpdate()
    {
        PhysicsCompat.SetVelocity(rb, move * speed);
    }

    void Shoot()
    {
        Vector2 spawn = (Vector2)transform.position + facing.normalized * 0.8f;
        Bullet.Spawn(spawn, facing, bulletSpeed, this, color);
        FxParticle.Burst(spawn, color, 4, 3f, 0.1f, 0.2f);   // muzzle flash
    }

    public void TakeDamage(int dmg)
    {
        if (health <= 0) return;
        health -= dmg;
        flashTimer = 0.1f;

        if (health <= 0)
        {
            health = 0;
            controlsEnabled = false;
            FxParticle.Burst(transform.position, color, 45, 9f, 0.25f, 0.8f);   // explosion
            CameraShake.Shake(0.4f);
            gameObject.SetActive(false);
        }
        else
        {
            FxParticle.Burst(transform.position, color, 12, 5f, 0.15f, 0.4f);
            CameraShake.Shake(0.12f);
        }
    }

    void UpdateVisuals()
    {
        float angle = Mathf.Atan2(facing.y, facing.x) * Mathf.Rad2Deg;
        pivot.rotation = Quaternion.Euler(0, 0, angle);

        float ratio = Mathf.Clamp01((float)health / maxHealth);
        barFill.localScale = new Vector3(ratio, 0.12f, 1f);
        barFill.localPosition = new Vector3(-0.5f + ratio * 0.5f, 0.85f, 0f);
    }
}
