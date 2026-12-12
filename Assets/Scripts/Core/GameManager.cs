using UnityEngine;

public enum GameState { Menu, Playing, GameOver }

public class GameManager : MonoBehaviour
{
    // instancia global (singleton simple)
    public static GameManager I;

    // paneles de UI controlados por el estado
    [Header("Panels")]
    [SerializeField] private GameObject panelMenu;
    [SerializeField] private GameObject panelGame;
    [SerializeField] private GameObject panelGameOver;

    // referencias a sistemas del juego
    [Header("Refs")]
    [SerializeField] private CurrencySystem currency;
    [SerializeField] private WaveController waves;
    [SerializeField] private GridController grid; 

    // GameManager.cs (campos nuevos)
    [SerializeField] private GameObject panelLevelComplete;
    [SerializeField] private GameObject panelLeaderboard;
    [SerializeField] private GameObject panelAddScore;
    [SerializeField] private ScoreSystem score; // referencia al ScoreSystem

    // estado actual del juego
    public GameState State { get; private set; } = GameState.Menu;

    private void Awake()
    {
        if (I != null) { Destroy(gameObject); return; }
        I = this;
        // configuración de orientación y FPS para móvil
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        Screen.autorotateToLandscapeLeft = true;
        Screen.autorotateToLandscapeRight = true;
        Screen.autorotateToPortrait = false;
        Screen.autorotateToPortraitUpsideDown = false;
        Application.targetFrameRate = 60;

        SetState(GameState.Menu);
    }

    // inicio de partida: limpiar campo y preparar sistemas
    public void StartGame()
    {
        HardResetPlayfield();
        HideOverlays();                 // <- asegúrate de ocultar cualquier overlay previo
        SetState(GameState.Playing);
        currency.ResetAll();
        score?.ResetAll();              // ← reinicia puntaje
        waves.ResetAll();
        waves.Begin();
    }

    // Nuevos métodos de estado:
    public void SetLevelComplete()      // llamado al ganar
    {
        SetState(GameState.GameOver);   // seguimos pausando fuera de Playing
        if (panelLevelComplete) panelLevelComplete.SetActive(true);
        if (panelGameOver) panelGameOver.SetActive(false);
        if (panelLeaderboard) panelLeaderboard.SetActive(false);
        if (panelAddScore) panelAddScore.SetActive(false);
    }

    // Sobrescribe SetGameOver (derrota):
    public void SetGameOver()
    {
        if (State == GameState.GameOver) return;
        SetState(GameState.GameOver);
        if (panelGameOver) panelGameOver.SetActive(true);
        if (panelLevelComplete) panelLevelComplete.SetActive(false);
        if (panelLeaderboard) panelLeaderboard.SetActive(false);
        if (panelAddScore) panelAddScore.SetActive(false);
    }

    public void OpenLeaderboard()
    {
        if (panelLeaderboard) panelLeaderboard.SetActive(true);
        if (panelAddScore) panelAddScore.SetActive(false);
        if (panelGameOver) panelGameOver.SetActive(false);
        if (panelLevelComplete) panelLevelComplete.SetActive(false);
        Time.timeScale = 0f;
    }

    public void OpenAddScore()
    {
        if (panelAddScore) panelAddScore.SetActive(true);
        if (panelLeaderboard) panelLeaderboard.SetActive(false);
        if (panelGameOver) panelGameOver.SetActive(false);
        if (panelLevelComplete) panelLevelComplete.SetActive(false);
        Time.timeScale = 0f;
    }

    public void BackToMenu()
    {
        // volver al menú con reinicio completo del campo
        HardResetPlayfield();
        HideOverlays();                 // <- oculta GameOver/Complete/Leaderboard/AddScore
        SetState(GameState.Menu);
    }

    private void HardResetPlayfield()
    {
        // destruir entidades dinámicas activas
        foreach (var e in FindObjectsOfType<Enemy>()) Destroy(e.gameObject);
        foreach (var p in FindObjectsOfType<Plant>()) Destroy(p.gameObject);
        foreach (var pr in FindObjectsOfType<Projectile>()) Destroy(pr.gameObject);
        foreach (var rp in FindObjectsOfType<ResourcePickup>()) Destroy(rp.gameObject);
        ResourcePickup.ClearPool();
        // limpiar pool de proyectiles
        Projectile.ClearPool();

        // Limpia la grilla
        grid?.ClearOccupied();

        // asegurar que la lista global de enemigos quede vacía
        Enemy.All.Clear();
    }

    // --- mínimo necesario para cerrar overlays residuales ---
    private void HideOverlays()
    {
        if (panelGameOver)      panelGameOver.SetActive(false);
        if (panelLevelComplete) panelLevelComplete.SetActive(false);
        if (panelLeaderboard)   panelLeaderboard.SetActive(false);
        if (panelAddScore)      panelAddScore.SetActive(false);
    }

    private void SetState(GameState s)
    {
        State = s;
        if (panelMenu) panelMenu.SetActive(s == GameState.Menu);
        if (panelGame) panelGame.SetActive(s == GameState.Playing);
        if (panelGameOver) panelGameOver.SetActive(s == GameState.GameOver);
        Time.timeScale = (s == GameState.Playing) ? 1f : 0f;
    }
}
