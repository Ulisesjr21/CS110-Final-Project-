using System.IO;
using ProjectHorizon;
using UnityEngine;

// Runs the match: title -> countdown -> fight -> round over -> ... -> match over.
public class GameManager : MonoBehaviour
{
    public Player p1, p2;
    public int roundsToWin = 3;

    enum State { Title, Countdown, Playing, RoundOver, MatchOver }
    State state;
    float timer;
    MatchRules match;
    JsonStore<ProgressData> progressStore;
    JsonStore<SettingsData> settingsStore;
    ProgressData progress;
    SettingsData settings;
    string progressMessage = "";
    string settingsMessage = "";
    GUIStyle buttonStyle;
    string roundMessage = "";

    readonly Vector2 spawn1 = new Vector2(-8f, 0f);
    readonly Vector2 spawn2 = new Vector2(8f, 0f);

    static readonly Color Cyan = new Color(0.1f, 0.9f, 1f);
    static readonly Color Magenta = new Color(1f, 0.2f, 0.75f);

    GUIStyle big, mid, small;

    void Start()
    {
        string directory = Application.persistentDataPath;
        progressStore = new JsonStore<ProgressData>(Path.Combine(directory, "progress.json"),
            ProgressData.Defaults, d => d.IsValid());
        settingsStore = new JsonStore<SettingsData>(Path.Combine(directory, "settings.json"),
            SettingsData.Defaults, d => d.IsValid());

        progress = progressStore.Load(out LoadStatus progressStatus);
        settings = settingsStore.Load(out LoadStatus settingsStatus);
        if (progressStatus == LoadStatus.Invalid)
            progressMessage = "Invalid progress file - using a fresh record";
        if (settingsStatus == LoadStatus.Invalid)
            settingsMessage = "Invalid settings file - using defaults";
        ApplySettings();
        match = new MatchRules(roundsToWin);
        Debug.Log("Project Horizon save folder: " + directory);
        p1.ResetPlayer(spawn1, Vector2.right);
        p2.ResetPlayer(spawn2, Vector2.left);
        state = State.Title;
    }

    void ApplySettings()
    {
        roundsToWin = settings.roundsToWin;
        CameraShake.Enabled = settings.ScreenShakeEnabled;
    }

    void ChangeSettings()
    {
        ApplySettings();
        bool saved = settingsStore.TrySave(settings);
        settingsMessage = saved ? "Settings saved" : "Settings could not be saved";
        if (!saved) Debug.LogWarning(settingsMessage);
        match = new MatchRules(roundsToWin);
    }

    void RecordMatchWinner()
    {
        progress.RecordWinner(match.Winner);
        bool saved = progressStore.TrySave(progress);
        progressMessage = saved ? "Match record saved" : "Match record could not be saved";
        if (!saved) Debug.LogWarning(progressMessage);
    }

    void NewMatch()
    {
        match = new MatchRules(roundsToWin);
        StartRound();
    }

    void ReturnToTitle()
    {
        Bullet.ClearAll();
        match = new MatchRules(roundsToWin);
        p1.ResetPlayer(spawn1, Vector2.right);
        p2.ResetPlayer(spawn2, Vector2.left);
        state = State.Title;
    }

    void StartRound()
    {
        Bullet.ClearAll();
        p1.ResetPlayer(spawn1, Vector2.right);
        p2.ResetPlayer(spawn2, Vector2.left);
        state = State.Countdown;
        timer = 3f;
    }

    void Update()
    {
        if (state == State.Title)
        {
            if (InputHelper.Pressed(KeyCode.Return) || InputHelper.Pressed(KeyCode.Space))
            {
                NewMatch();
            }
            return;
        }

        if (InputHelper.Pressed(KeyCode.Escape))
        {
            ReturnToTitle();
            return;
        }

        if (InputHelper.Pressed(KeyCode.R))
        {
            NewMatch();
            return;
        }

        switch (state)
        {
            case State.Countdown:
                timer -= Time.deltaTime;
                if (timer <= 0f)
                {
                    state = State.Playing;
                    p1.controlsEnabled = true;
                    p2.controlsEnabled = true;
                }
                break;

            case State.Playing:
                bool dead1 = p1.health <= 0;
                bool dead2 = p2.health <= 0;
                if (dead1 || dead2)
                {
                    RoundOutcome outcome = match.RecordRound(dead1, dead2);
                    if (outcome == RoundOutcome.Player1) roundMessage = p1.displayName + " wins the round";
                    else if (outcome == RoundOutcome.Player2) roundMessage = p2.displayName + " wins the round";
                    else roundMessage = "Draw";
                    if (match.IsComplete) RecordMatchWinner();

                    p1.controlsEnabled = false;
                    p2.controlsEnabled = false;
                    state = State.RoundOver;
                    timer = 2.5f;
                }
                break;

            case State.RoundOver:
                timer -= Time.deltaTime;
                if (timer <= 0f)
                {
                    if (match.IsComplete) state = State.MatchOver;
                    else StartRound();
                }
                break;
        }
    }

    // ---------------- HUD (IMGUI, so no Canvas setup needed) ----------------
    void OnGUI()
    {
        if (big == null)
        {
            big   = MakeStyle();
            mid   = MakeStyle();
            small = MakeStyle();
            buttonStyle = new GUIStyle(GUI.skin.button);
        }
        if (match == null) return;
        float w = Screen.width, h = Screen.height;
        buttonStyle.fontSize = Mathf.Max(12, (int)(h * 0.023f));
        big.fontSize = (int)(h * 0.13f);
        mid.fontSize = (int)(h * 0.05f);
        small.fontSize = (int)(h * 0.026f);

        DrawHud(w, h);

        switch (state)
        {
            case State.Title:
                Fill(new Rect(0, 0, w, h), new Color(0.02f, 0.03f, 0.07f, 0.72f));
                Label(new Rect(0, h * 0.10f, w, h * 0.17f), Spaced("PROJECT"), big, Color.white, TextAnchor.MiddleCenter, Magenta, 5f);
                Label(new Rect(0, h * 0.25f, w, h * 0.17f), Spaced("HORIZON"), big, Cyan, TextAnchor.MiddleCenter, Magenta, 5f);
                Label(new Rect(0, h * 0.41f, w, h * 0.06f), Spaced("LOCAL 1V1 ARENA COMBAT"), small, Color.white, TextAnchor.MiddleCenter);
                Label(new Rect(0, h * 0.48f, w, h * 0.045f), "PLAYER 1 - WASD + SPACE", small, Cyan, TextAnchor.MiddleCenter);
                Label(new Rect(0, h * 0.525f, w, h * 0.045f), "PLAYER 2 - ARROWS + RIGHT SHIFT", small, Magenta, TextAnchor.MiddleCenter);
                Label(new Rect(0, h * 0.585f, w, h * 0.05f),
                    "LIFETIME MATCH WINS   P1: " + progress.player1Wins + "   |   P2: " + progress.player2Wins,
                    small, Color.white, TextAnchor.MiddleCenter);

                if (GUI.Button(new Rect(w * 0.15f, h * 0.65f, w * 0.34f, h * 0.07f),
                    "Rounds to win: " + settings.roundsToWin, buttonStyle))
                {
                    settings.CycleRounds();
                    ChangeSettings();
                }
                if (GUI.Button(new Rect(w * 0.51f, h * 0.65f, w * 0.34f, h * 0.07f),
                    "Screen shake: " + (settings.ScreenShakeEnabled ? "ON" : "OFF"), buttonStyle))
                {
                    settings.ToggleShake();
                    ChangeSettings();
                }

                Label(new Rect(0, h * 0.76f, w, h * 0.07f), Spaced("PRESS ENTER TO LAUNCH"), mid, Color.white, TextAnchor.MiddleCenter);
                Label(new Rect(0, h * 0.86f, w, h * 0.045f), progressMessage, small, Color.yellow, TextAnchor.MiddleCenter);
                Label(new Rect(0, h * 0.91f, w, h * 0.045f), settingsMessage, small, Color.yellow, TextAnchor.MiddleCenter);
                break;

            case State.Countdown:
                Label(new Rect(0, h * 0.35f, w, h * 0.2f), Mathf.CeilToInt(timer).ToString(), big, Color.white, TextAnchor.MiddleCenter);
                break;

            case State.RoundOver:
                Label(new Rect(0, h * 0.40f, w, h * 0.12f), Spaced(roundMessage.ToUpper()), mid, Color.yellow, TextAnchor.MiddleCenter);
                break;

            case State.MatchOver:
                Player winner = match.Winner == RoundOutcome.Player1 ? p1 : p2;
                Label(new Rect(0, h * 0.38f, w, h * 0.12f), Spaced(winner.displayName.ToUpper() + " WINS"), mid, winner.color, TextAnchor.MiddleCenter);
                Label(new Rect(0, h * 0.48f, w, h * 0.06f), Spaced("R: PLAY AGAIN   ESC: TITLE"), small, Color.white, TextAnchor.MiddleCenter);
                Label(new Rect(0, h * 0.54f, w, h * 0.05f), progressMessage, small, Color.yellow, TextAnchor.MiddleCenter);
                break;
        }

        if (state != State.Title)
            Label(new Rect(0, h * 0.95f, w, h * 0.04f),
                  "R: RESTART     ESC: TITLE     FIRST TO " + roundsToWin + " WINS",
                  small, new Color(1, 1, 1, 0.35f), TextAnchor.MiddleCenter);
    }

    void DrawHud(float w, float h)
    {
        float pad = w * 0.025f, segW = w * 0.04f, segH = h * 0.016f, gap = w * 0.006f, barY = h * 0.065f;

        // names
        Label(new Rect(pad, h * 0.015f, w * 0.3f, h * 0.045f), Spaced(p1.displayName.ToUpper()), small, p1.color, TextAnchor.MiddleLeft);
        Label(new Rect(w - pad - w * 0.3f, h * 0.015f, w * 0.3f, h * 0.045f), Spaced(p2.displayName.ToUpper()), small, p2.color, TextAnchor.MiddleRight);

        // segmented health bars
        for (int i = 0; i < p1.maxHealth; i++)
        {
            Color c = i < p1.health ? p1.color : new Color(p1.color.r, p1.color.g, p1.color.b, 0.15f);
            Fill(new Rect(pad + i * (segW + gap), barY, segW, segH), c);
        }
        for (int i = 0; i < p2.maxHealth; i++)
        {
            Color c = i < p2.health ? p2.color : new Color(p2.color.r, p2.color.g, p2.color.b, 0.15f);
            Fill(new Rect(w - pad - segW - i * (segW + gap), barY, segW, segH), c);
        }

        // score
        Label(new Rect(w * 0.5f - w * 0.12f, h * 0.01f, w * 0.1f, h * 0.08f), match.Score1.ToString(), mid, p1.color, TextAnchor.MiddleRight);
        Label(new Rect(w * 0.5f - w * 0.02f, h * 0.01f, w * 0.04f, h * 0.08f), ":", mid, Color.white, TextAnchor.MiddleCenter);
        Label(new Rect(w * 0.5f + w * 0.02f, h * 0.01f, w * 0.1f, h * 0.08f), match.Score2.ToString(), mid, p2.color, TextAnchor.MiddleLeft);
    }

    // ---------------- helpers ----------------
    GUIStyle MakeStyle()
    {
        return new GUIStyle(GUI.skin.label)
        {
            fontStyle = FontStyle.Bold,
            wordWrap = false,
            clipping = TextClipping.Overflow
        };
    }

    static string Spaced(string s)
    {
        var sb = new System.Text.StringBuilder();
        foreach (char c in s)
        {
            if (c == ' ') sb.Append("   ");
            else { sb.Append(c); sb.Append(' '); }
        }
        return sb.ToString().TrimEnd();
    }

    void Fill(Rect r, Color c)
    {
        var old = GUI.color;
        GUI.color = c;
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = old;
    }

    void Label(Rect r, string text, GUIStyle style, Color c, TextAnchor anchor, Color? shadow = null, float offset = 2f)
    {
        style.alignment = anchor;
        style.normal.textColor = shadow.HasValue ? shadow.Value : new Color(0, 0, 0, 0.6f);
        GUI.Label(new Rect(r.x + offset, r.y + offset, r.width, r.height), text, style);
        style.normal.textColor = c;
        GUI.Label(r, text, style);
    }
}
