using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public static readonly List<Bullet> All = new List<Bullet>();

    public Player owner;
    public int damage = 1;
    Color color;
    float life = 3f;

    public static Bullet Spawn(Vector2 pos, Vector2 dir, float speed, Player owner, Color color)
    {
        var go = new GameObject("Bullet");
        go.transform.position = pos;
        go.transform.localScale = Vector3.one * 0.28f;

        // bright core
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = SpriteFactory.Circle();
        sr.color = Color.Lerp(color, Color.white, 0.6f);
        sr.sortingOrder = 4;

        // glow halo
        var halo = new GameObject("Glow");
        halo.transform.SetParent(go.transform, false);
        halo.transform.localScale = Vector3.one * 3.2f;
        var hsr = halo.AddComponent<SpriteRenderer>();
        hsr.sprite = SpriteFactory.Glow();
        hsr.color = new Color(color.r, color.g, color.b, 0.7f);
        hsr.sortingOrder = 3;

        // light trail
        var tr = go.AddComponent<TrailRenderer>();
        SpriteFactory.StyleTrail(tr, color, 0.18f, 0.22f);

        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        PhysicsCompat.SetVelocity(rb, dir.normalized * speed);

        var col = go.AddComponent<CircleCollider2D>();
        col.radius = 0.5f;
        col.isTrigger = true;

        var b = go.AddComponent<Bullet>();
        b.owner = owner;
        b.color = color;
        return b;
    }

    void OnEnable()  { All.Add(this); }
    void OnDisable() { All.Remove(this); }

    void Update()
    {
        life -= Time.deltaTime;
        if (life <= 0f) Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.isTrigger) return;                 // ignore other bullets

        var p = other.GetComponent<Player>();
        if (p != null)
        {
            if (p == owner) return;                  // can't shoot yourself
            p.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        FxParticle.Burst(transform.position, color, 6, 3.5f, 0.12f, 0.3f);   // hit a wall / cover
        Destroy(gameObject);
    }

    public static void ClearAll()
    {
        for (int i = All.Count - 1; i >= 0; i--)
            if (All[i] != null) Destroy(All[i].gameObject);
        All.Clear();
    }
}
