using UnityEngine;

// Tiny spark that flies outward and fades. Used for impacts, muzzle flashes and explosions.
public class FxParticle : MonoBehaviour
{
    Vector2 vel;
    float life, maxLife, size;
    SpriteRenderer sr;
    Color color;

    public static void Burst(Vector2 pos, Color color, int count, float speed = 6f, float size = 0.18f, float life = 0.5f)
    {
        for (int i = 0; i < count; i++)
        {
            var go = new GameObject("Spark");
            go.transform.position = pos;
            go.transform.rotation = Quaternion.Euler(0, 0, Random.Range(0f, 360f));

            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = SpriteFactory.Square();
            sr.color = color;
            sr.sortingOrder = 9;

            var p = go.AddComponent<FxParticle>();
            p.sr = sr;
            p.color = color;
            p.vel = Random.insideUnitCircle.normalized * Random.Range(0.3f, 1f) * speed;
            p.maxLife = p.life = life * Random.Range(0.6f, 1.2f);
            p.size = size * Random.Range(0.6f, 1.4f);
        }
    }

    void Update()
    {
        life -= Time.deltaTime;
        if (life <= 0f) { Destroy(gameObject); return; }

        transform.position += (Vector3)(vel * Time.deltaTime);
        vel *= Mathf.Max(0f, 1f - 3f * Time.deltaTime);

        float t = life / maxLife;
        sr.color = new Color(color.r, color.g, color.b, t);
        transform.localScale = Vector3.one * size * t;
    }
}
