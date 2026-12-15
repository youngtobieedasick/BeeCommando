using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState { Playing, GameOver, Won }

/// <summary>Quản lý điểm, mạng, đợt, trạng thái thắng/thua và HUD (vẽ bằng OnGUI).</summary>
public class GameManager : MonoBehaviour
{
    public const float GroundTop = -3f;

    public static GameManager Instance { get; private set; }

    public int startLives = 3;

    public GameState State { get; private set; }
    public bool IsPlaying { get { return State == GameState.Playing; } }
    public int Score { get; private set; }
    public int Lives { get; private set; }
    public int Wave { get; private set; }
    public int TotalWaves { get; set; }

    string banner;
    float bannerUntil;
    GUIStyle left, right, center;

    void Awake()
    {
        Instance = this;
        State = GameState.Playing;
        Lives = startLives;
        TotalWaves = 5;
        EnemyBee.AliveCount = 0;
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (!IsPlaying && GameInput.RestartDown)
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void AddScore(int s) { Score += s; }
    public void AddLife() { Lives++; }
    public void SetWave(int w) { Wave = w; }

    public bool LoseLife()
    {
        Lives--;
        if (Lives <= 0)
        {
            Lives = 0;
            State = GameState.GameOver;
            return false;
        }
        return true;
    }

    public void Win()
    {
        if (State != GameState.Playing) return;
        State = GameState.Won;
        AddScore(5000);
    }

    public void ShowBanner(string text, float seconds)
    {
        banner = text;
        bannerUntil = Time.time + seconds;
    }

    // ------------------------------------------------------------- HUD
    static string WeaponName(WeaponType t)
    {
        switch (t)
        {
            case WeaponType.Rapid:  return "Liên thanh";
            case WeaponType.Spread: return "Súng tản";
            default:                return "Súng thường";
        }
    }

    void Draw(Rect r, string text, GUIStyle style, Color color)
    {
        Color old = style.normal.textColor;
        style.normal.textColor = Color.black;
        GUI.Label(new Rect(r.x + 2, r.y + 2, r.width, r.height), text, style);
        style.normal.textColor = color;
        GUI.Label(r, text, style);
        style.normal.textColor = old;
    }

    void OnGUI()
    {
        if (left == null)
        {
            left = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.UpperLeft };
            right = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.UpperRight };
            center = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        }

        int fs = Mathf.Max(16, Screen.height / 30);
        left.fontSize = fs;
        right.fontSize = fs;
        center.fontSize = fs * 2;

        PlayerController p = PlayerController.Instance;
        int hp = p != null ? p.Health : 0;
        string weapon = p != null ? WeaponName(p.weapon) + "  Lv" + p.weaponLevel : "-";

        float w = Screen.width;
        Draw(new Rect(16, 10, w, fs * 1.6f),
             "ĐIỂM " + Score + "    MẠNG " + Lives + "    MÁU " + hp, left, Color.white);
        Draw(new Rect(16, 10 + fs * 1.5f, w, fs * 1.6f),
             "SÚNG: " + weapon, left, new Color(1f, 0.9f, 0.4f));
        Draw(new Rect(0, 10, w - 16, fs * 1.6f),
             "ĐỢT " + Wave + "/" + TotalWaves, right, Color.white);

        if (IsPlaying && Time.time < bannerUntil && !string.IsNullOrEmpty(banner))
            Draw(new Rect(0, Screen.height * 0.25f, w, fs * 3f), banner, center, new Color(1f, 0.85f, 0.2f));

        if (State == GameState.GameOver)
        {
            Draw(new Rect(0, Screen.height * 0.3f, w, fs * 3f), "THUA CUỘC", center, new Color(1f, 0.3f, 0.3f));
            Draw(new Rect(0, Screen.height * 0.3f + fs * 3f, w, fs * 2f),
                 "Điểm: " + Score + "   -   Nhấn R để chơi lại", Centered(fs), Color.white);
        }
        else if (State == GameState.Won)
        {
            Draw(new Rect(0, Screen.height * 0.3f, w, fs * 3f), "CHIẾN THẮNG!", center, new Color(0.4f, 1f, 0.5f));
            Draw(new Rect(0, Screen.height * 0.3f + fs * 3f, w, fs * 2f),
                 "Điểm: " + Score + "   -   Nhấn R để chơi lại", Centered(fs), Color.white);
        }
    }

    GUIStyle smallCenter;
    GUIStyle Centered(int fs)
    {
        if (smallCenter == null)
            smallCenter = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        smallCenter.fontSize = fs;
        return smallCenter;
    }
}
