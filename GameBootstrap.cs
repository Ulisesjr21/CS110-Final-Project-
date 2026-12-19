using UnityEngine;

// Builds the ENTIRE game when you press Play - camera, arena, walls, players, manager.
// No scene setup needed: just put the scripts in Assets and press Play.
public static class GameBootstrap
{
    const float HalfW = 10f, HalfH = 6f;   // arena half-size

    static readonly Color Cyan    = new Color(0.1f, 0.9f, 1f);
    static readonly Color Magenta = new Color(1f, 0.2f, 0.75f);
    static readonly Color Panel   = new Color(0.03f, 0.04f, 0.09f);
    static readonly Color Dark    = new Color(0.06f, 0.08f, 0.15f);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        Physics2D.gravity = Vector2.zero;
        SetupCamera();
        BuildArena();

        Player p1 = MakePlayer("Player 1", Cyan,
            KeyCode.W, KeyCode.S, KeyCode.A, KeyCode.D, KeyCode.Space);
        Player p2 = MakePlayer("Player 2", Magenta,
            KeyCode.UpArrow, KeyCode.DownArrow, KeyCode.LeftArrow, KeyCode.RightArrow, KeyCode.RightShift);

        var gm = new GameObject("GameManager").AddComponent<GameManager>();
        gm.p1 = p1;
        gm.p2 = p2;
    }

    static void SetupCamera()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            var go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            cam = go.AddComponent<Camera>();
        }
        cam.orthographic = true;
        cam.orthographicSize = 7f;
        cam.transform.position = new Vector3(0, 0, -10);
        cam.transform.rotation = Quaternion.identity;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.01f, 0.015f, 0.04f);
        if (cam.GetComponent<CameraShake>() == null) cam.gameObject.AddComponent<CameraShake>();
    }

    static void BuildArena()
    {
        // floor panel
        Box("Floor", Vector2.zero, new Vector2(HalfW * 2, HalfH * 2), Panel, -10, false);

        // faint "horizon" sun in the middle
        var sun = new GameObject("HorizonSun");
        sun.transform.localScale = Vector3.one * 5f;
        var ssr = sun.AddComponent<SpriteRenderer>();
        ssr.sprite = SpriteFactory.Glow();
        ssr.color = new Color(Magenta.r, Magenta.g, Magenta.b, 0.10f);
        ssr.sortingOrder = -9;

        // grid lines
        Color grid = new Color(Cyan.r, Cyan.g, Cyan.b, 0.07f);
        for (int x = -(int)HalfW; x <= (int)HalfW; x++)
            Box("GridV", new Vector2(x, 0), new Vector2(0.03f, HalfH * 2), grid, -8, false);
        for (int y = -(int)HalfH; y <= (int)HalfH; y++)
            Box("GridH", new Vector2(0, y), new Vector2(HalfW * 2, 0.03f), grid, -8, false);

        // spawn pads
        SpawnPad(new Vector2(-8f, 0f), Cyan);
        SpawnPad(new Vector2( 8f, 0f), Magenta);

        // outer walls (dark) + neon border lines on the inside edge
        float t = 1f;
        Box("WallTop",    new Vector2(0,  HalfH + t / 2), new Vector2(HalfW * 2 + t * 2, t), Dark, 0, true);
        Box("WallBottom", new Vector2(0, -HalfH - t / 2), new Vector2(HalfW * 2 + t * 2, t), Dark, 0, true);
        Box("WallLeft",   new Vector2(-HalfW - t / 2, 0), new Vector2(t, HalfH * 2), Dark, 0, true);
        Box("WallRight",  new Vector2( HalfW + t / 2, 0), new Vector2(t, HalfH * 2), Dark, 0, true);

        EdgeLine(new Vector2(0,  HalfH), new Vector2(HalfW * 2, 0.1f), Cyan);
        EdgeLine(new Vector2(0, -HalfH), new Vector2(HalfW * 2, 0.1f), Cyan);
        EdgeLine(new Vector2(-HalfW, 0), new Vector2(0.1f, HalfH * 2), Magenta);
        EdgeLine(new Vector2( HalfW, 0), new Vector2(0.1f, HalfH * 2), Magenta);

        // cover blocks with neon outlines
        NeonBlock("CoverTop",    new Vector2(0,  3f),  new Vector2(1.2f, 2.4f), Magenta);
        NeonBlock("CoverBottom", new Vector2(0, -3f),  new Vector2(1.2f, 2.4f), Magenta);
        NeonBlock("CoverL",      new Vector2(-4f, 0f), new Vector2(1.2f, 1.2f), Cyan);
        NeonBlock("CoverR",      new Vector2( 4f, 0f), new Vector2(1.2f, 1.2f), Cyan);
    }

    static void SpawnPad(Vector2 pos, Color c)
    {
        var glow = new GameObject("SpawnPad");
        glow.transform.position = pos;
        glow.transform.localScale = Vector3.one * 3.5f;
        var sr = glow.AddComponent<SpriteRenderer>();
        sr.sprite = SpriteFactory.Glow();
        sr.color = new Color(c.r, c.g, c.b, 0.22f);
        sr.sortingOrder = -7;
    }

    static void EdgeLine(Vector2 pos, Vector2 size, Color c)
    {
        Box("EdgeGlow", pos, size + new Vector2(size.x > size.y ? 0 : 0.35f, size.x > size.y ? 0.35f : 0), new Color(c.r, c.g, c.b, 0.18f), 1, false);
        Box("Edge", pos, size, c, 2, false);
    }

    static void NeonBlock(string name, Vector2 pos, Vector2 size, Color neon)
    {
        Box(name + "Glow", pos, size + Vector2.one * 0.55f, new Color(neon.r, neon.g, neon.b, 0.16f), -2, false);
        Box(name + "Edge", pos, size + Vector2.one * 0.1f, neon, -1, false);
        Box(name, pos, size, Dark, 0, true);
    }

    static GameObject Box(string name, Vector2 pos, Vector2 size, Color color, int order, bool solid)
    {
        var go = new GameObject(name);
        go.transform.position = pos;
        go.transform.localScale = new Vector3(size.x, size.y, 1);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = SpriteFactory.Square();
        sr.color = color;
        sr.sortingOrder = order;
        if (solid) go.AddComponent<BoxCollider2D>();
        return go;
    }

    static Player MakePlayer(string name, Color color, KeyCode up, KeyCode down, KeyCode left, KeyCode right, KeyCode fire)
    {
        var go = new GameObject(name);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = SpriteFactory.Circle();
        sr.color = color;
        sr.sortingOrder = 5;

        var rb = go.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        var col = go.AddComponent<CircleCollider2D>();
        col.radius = 0.5f;

        var tr = go.AddComponent<TrailRenderer>();
        SpriteFactory.StyleTrail(tr, color, 0.3f, 0.4f);

        // glow aura
        var aura = new GameObject("Aura");
        aura.transform.SetParent(go.transform, false);
        aura.transform.localScale = Vector3.one * 2.6f;
        var asr = aura.AddComponent<SpriteRenderer>();
        asr.sprite = SpriteFactory.Glow();
        asr.color = new Color(color.r, color.g, color.b, 0.4f);
        asr.sortingOrder = 4;

        // dark core (gives a sci-fi "reactor" look)
        var core = new GameObject("Core");
        core.transform.SetParent(go.transform, false);
        core.transform.localScale = Vector3.one * 0.5f;
        var csr = core.AddComponent<SpriteRenderer>();
        csr.sprite = SpriteFactory.Circle();
        csr.color = new Color(0.04f, 0.06f, 0.12f);
        csr.sortingOrder = 6;

        // gun barrel (rotates to show facing direction)
        var pivot = new GameObject("Pivot").transform;
        pivot.SetParent(go.transform, false);
        var barrel = new GameObject("Barrel");
        barrel.transform.SetParent(pivot, false);
        barrel.transform.localPosition = new Vector3(0.55f, 0, 0);
        barrel.transform.localScale = new Vector3(0.6f, 0.18f, 1);
        var bsr = barrel.AddComponent<SpriteRenderer>();
        bsr.sprite = SpriteFactory.Square();
        bsr.color = Color.Lerp(color, Color.white, 0.7f);
        bsr.sortingOrder = 6;

        // health bar above head
        var bg = new GameObject("BarBG");
        bg.transform.SetParent(go.transform, false);
        bg.transform.localPosition = new Vector3(0, 0.85f, 0);
        bg.transform.localScale = new Vector3(1.04f, 0.16f, 1);
        var bgr = bg.AddComponent<SpriteRenderer>();
        bgr.sprite = SpriteFactory.Square();
        bgr.color = new Color(0, 0, 0, 0.7f);
        bgr.sortingOrder = 7;

        var fill = new GameObject("BarFill");
        fill.transform.SetParent(go.transform, false);
        var fr = fill.AddComponent<SpriteRenderer>();
        fr.sprite = SpriteFactory.Square();
        fr.color = color;
        fr.sortingOrder = 8;

        var p = go.AddComponent<Player>();
        p.displayName = name;
        p.color = color;
        p.up = up; p.down = down; p.left = left; p.right = right; p.fire = fire;
        p.Setup(pivot, fill.transform);
        return p;
    }
}

// Generates simple sprites in code so no art assets are needed.
public static class SpriteFactory
{
    static Sprite square, circle, glow;
    static Material trailMat;

    public static Sprite Square()
    {
        if (square != null) return square;
        var tex = new Texture2D(4, 4);
        var px = new Color[16];
        for (int i = 0; i < px.Length; i++) px[i] = Color.white;
        tex.SetPixels(px);
        tex.filterMode = FilterMode.Point;
        tex.Apply();
        square = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);   // 1 world unit
        return square;
    }

    public static Sprite Circle()
    {
        if (circle != null) return circle;
        const int n = 64;
        var tex = new Texture2D(n, n);
        float r = n / 2f;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r));
                tex.SetPixel(x, y, d <= r - 1 ? Color.white : new Color(1, 1, 1, 0));
            }
        tex.filterMode = FilterMode.Bilinear;
        tex.Apply();
        circle = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
        return circle;
    }

    // Soft radial gradient used for all the neon glow effects
    public static Sprite Glow()
    {
        if (glow != null) return glow;
        const int n = 64;
        var tex = new Texture2D(n, n);
        float r = n / 2f;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(r, r)) / r;
                float a = Mathf.Clamp01(1f - d);
                a = a * a;
                tex.SetPixel(x, y, new Color(1, 1, 1, a));
            }
        tex.filterMode = FilterMode.Bilinear;
        tex.Apply();
        glow = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
        return glow;
    }

    public static void StyleTrail(TrailRenderer t, Color c, float time, float width)
    {
        if (trailMat == null)
        {
            var shader = Shader.Find("Sprites/Default");
            if (shader != null) trailMat = new Material(shader);
        }
        if (trailMat != null) t.material = trailMat;
        t.time = time;
        t.widthMultiplier = width;
        t.widthCurve = AnimationCurve.Linear(0, 1, 1, 0);
        t.sortingOrder = 3;

        var g = new Gradient();
        g.SetKeys(
            new[] { new GradientColorKey(c, 0f), new GradientColorKey(c, 1f) },
            new[] { new GradientAlphaKey(0.7f, 0f), new GradientAlphaKey(0f, 1f) });
        t.colorGradient = g;
    }
}

// Unity 6 renamed Rigidbody2D.velocity -> linearVelocity; this works on both.
public static class PhysicsCompat
{
    public static void SetVelocity(Rigidbody2D rb, Vector2 v)
    {
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = v;
#else
        rb.velocity = v;
#endif
    }
}
