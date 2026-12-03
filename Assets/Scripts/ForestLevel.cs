using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[DisallowMultipleComponent]
public sealed class ForestLevel : MonoBehaviour
{
    private const string ScenePath = "Assets/Scenes/Fase1_Floresta.unity";
    private const string SelectionPath = "Assets/Scenes/CharacterSelection.unity";
    private const string MenuPath = "Assets/Scenes/MainMenu.unity";
    private const int StartingLives = 3;
    private const int PointsPerCoin = 100;
    private const int PointsPerEnemy = 200;
    private const float StompBounce = 5.8f;
    private const float StompTolerance = 0.05f;
    private const float RespawnProtection = 0.65f;

    private const float ResultButtonSpacing = 62f;
    private static readonly Rect NextButton = new Rect(28f, 119f, 364f, 48f);
    private static readonly Vector2 PauseSize = new Vector2(460, 388);
    private static readonly Rect ContinueButton = new Rect(28, 108, 404, 48);
    private static readonly Rect RestartButton = new Rect(28, 170, 404, 48);
    private static readonly Rect OptionsButton = new Rect(28, 232, 404, 48);
    private static readonly Rect PauseMenuButton = new Rect(28, 294, 404, 48);
    private static AttemptStart? nextAttempt;

    private enum AttemptState { Playing, Completed, GameOver }

    private readonly struct AttemptStart
    {
        public readonly PlayerController Character;
        public readonly int Lives;
        public readonly int Score;

        public AttemptStart(PlayerController character, int lives, int score)
        {
            Character = character;
            Lives = lives;
            Score = score;
        }
    }

    [SerializeField] private string stageTitle = "Floresta Encantada";
    [SerializeField] private int phaseNumber = 1;
    [SerializeField] private string nextScenePath;
    [SerializeField] private string victoryTitle;
    [SerializeField] private Vector2 horizontalCameraBounds = new Vector2(-9f, 51f);
    [SerializeField] private PlayerController defaultPlayer;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Camera followCamera;
    [SerializeField] private BoxCollider2D finishZone;
    [SerializeField] private BoxCollider2D[] coins = new BoxCollider2D[0];
    [SerializeField] private BoxCollider2D[] lavaZones = new BoxCollider2D[0];

    private AttemptStart attemptStart;
    private PlayerController player;
    private Rigidbody2D playerBody;
    private Collider2D playerCollider;
    private Vector3 cameraVelocity;
    private AttemptState state;
    private int lives;
    private int coinsCollected;
    private int enemiesDefeated;
    private float protectionEnds;
    private float previousFeetY;
    private bool wasFalling;
    private bool leavingResult;
    private bool paused;
    private bool showingOptions;
    private readonly AudioOptions audioOptions = new AudioOptions();

    internal bool IsPlaying => isActiveAndEnabled && state == AttemptState.Playing && !paused && !leavingResult;
    private int Score => attemptStart.Score + coinsCollected * PointsPerCoin + enemiesDefeated * PointsPerEnemy;
    private bool CanAdvance => state == AttemptState.Completed && !string.IsNullOrEmpty(nextScenePath);
    private bool Victory => state == AttemptState.Completed && !string.IsNullOrEmpty(victoryTitle);
    private float ExtraResultHeight => Victory ? 2 * ResultButtonSpacing : (CanAdvance ? ResultButtonSpacing : 0f);
    private Vector2 CompletionSize => new Vector2(420f, 260f + ExtraResultHeight);
    private Rect ReplayButton => new Rect(NextButton.x, NextButton.y + (CanAdvance || Victory ? ResultButtonSpacing : 0), NextButton.width, NextButton.height);
    private Rect SelectionButton => new Rect(NextButton.x, ReplayButton.y + ResultButtonSpacing, NextButton.width, NextButton.height);
    private Rect VictoryMenuButton => new Rect(NextButton.x, SelectionButton.y + ResultButtonSpacing, NextButton.width, NextButton.height);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSelection()
    {
        nextAttempt = null;
        Time.timeScale = 1;
    }

    public static bool LoadFor(PlayerController selectedPlayer)
    {
        return LoadScene(ScenePath, new AttemptStart(selectedPlayer, StartingLives, 0));
    }

    internal static bool OpenSelection() => LoadScene(SelectionPath);
    internal static bool OpenMenu() => LoadScene(MenuPath);

    private static bool LoadScene(string path, AttemptStart? start = null)
    {
        int buildIndex = SceneUtility.GetBuildIndexByScenePath(path);
        if (buildIndex < 0)
        {
            Debug.LogError($"Adicione a cena {path} à lista de cenas do perfil de build.");
            return false;
        }

        nextAttempt = start;
        Time.timeScale = 1;
        SceneManager.LoadScene(buildIndex, LoadSceneMode.Single);
        return true;
    }

    private void Awake()
    {
        attemptStart = nextAttempt ?? new AttemptStart(defaultPlayer, StartingLives, 0);
        nextAttempt = null;
        if (attemptStart.Character == null)
        {
            attemptStart = new AttemptStart(defaultPlayer, attemptStart.Lives, attemptStart.Score);
        }

        lives = attemptStart.Lives;
        if (attemptStart.Character == null || spawnPoint == null || followCamera == null || finishZone == null)
        {
            Debug.LogError($"Configure o personagem, o ponto inicial, a câmera e a chegada de {stageTitle}.", this);
            enabled = false;
            return;
        }

        player = Instantiate(attemptStart.Character, spawnPoint.position, spawnPoint.rotation, spawnPoint);
        player.name = attemptStart.Character.name;
        playerBody = player.GetComponent<Rigidbody2D>();
        playerCollider = player.GetComponent<BoxCollider2D>();
        SnapCamera();
    }

    private void OnDisable()
    {
        audioOptions.Finish();
        if (paused) Time.timeScale = 1;
    }

    private void FixedUpdate()
    {
        if (IsPlaying)
        {
            previousFeetY = playerCollider.bounds.min.y;
            wasFalling = playerBody.linearVelocity.y < 0f;
        }
    }

    private void Update()
    {
        Mouse mouse = Mouse.current;
        if (leavingResult) return;
        bool clicked = mouse != null && mouse.leftButton.wasPressedThisFrame;
        if (state == AttemptState.Playing)
        {
            UpdatePause(clicked);
            return;
        }

        if (!clicked)
        {
            return;
        }

        Vector2 pointer = CompletionPointer();
        if (CanAdvance && NextButton.Contains(pointer))
        {
            leavingResult = LoadScene(nextScenePath, new AttemptStart(attemptStart.Character, lives, Score));
        }
        else if (Victory && NextButton.Contains(pointer))
        {
            leavingResult = LoadFor(attemptStart.Character);
        }
        else if (ReplayButton.Contains(pointer))
        {
            leavingResult = LoadScene(gameObject.scene.path, attemptStart);
        }
        else if (SelectionButton.Contains(pointer))
        {
            leavingResult = OpenSelection();
        }
        else if (Victory && VictoryMenuButton.Contains(pointer))
        {
            leavingResult = OpenMenu();
        }
    }

    private void UpdatePause(bool clicked)
    {
        Keyboard keyboard = Keyboard.current;
        bool escape = keyboard != null && keyboard.escapeKey.wasPressedThisFrame;
        if (showingOptions)
        {
            Vector2 point = PixelUi.Pointer(AudioOptions.Size);
            audioOptions.Update(point);
            if (escape || (clicked && AudioOptions.Back.Contains(point)))
            {
                audioOptions.Finish();
                showingOptions = false;
            }
            return;
        }

        if (escape)
        {
            SetPaused(!paused);
            return;
        }

        if (!paused || !clicked) return;
        Vector2 pointer = PixelUi.Pointer(PauseSize);
        if (ContinueButton.Contains(pointer)) SetPaused(false);
        else if (RestartButton.Contains(pointer)) leavingResult = LoadScene(gameObject.scene.path, attemptStart);
        else if (OptionsButton.Contains(pointer)) showingOptions = true;
        else if (PauseMenuButton.Contains(pointer)) leavingResult = OpenMenu();
    }

    private void SetPaused(bool value)
    {
        paused = value;
        Time.timeScale = value ? 0 : 1;
        player.enabled = !value;
    }

    private void LateUpdate()
    {
        if (!IsPlaying)
        {
            return;
        }

        CollectCoins();
        if (PlayerTouches(finishZone))
        {
            FinishAttempt(AttemptState.Completed);
            return;
        }

        if (playerBody.position.y < -7f || TouchesLava())
        {
            LoseLife();
            return;
        }

        followCamera.transform.position = Vector3.SmoothDamp(
            followCamera.transform.position, CameraTarget(), ref cameraVelocity, 0.17f);
    }

    private void CollectCoins()
    {
        foreach (BoxCollider2D coin in coins)
        {
            if (coin != null && coin.isActiveAndEnabled && PlayerTouches(coin))
            {
                coin.gameObject.SetActive(false);
                coinsCollected++;
                AudioManager.Current?.PlayCoin();
                if (coin.TryGetComponent(out ForestCoin visuals))
                {
                    StartCoroutine(visuals.PlayPickup());
                }
            }
        }
    }

    private bool PlayerTouches(Collider2D zone)
    {
        ColliderDistance2D contact = zone.Distance(playerCollider);
        return contact.isValid && contact.distance <= 0f;
    }

    private bool TouchesLava()
    {
        foreach (BoxCollider2D zone in lavaZones)
        {
            if (zone != null && zone.isActiveAndEnabled && PlayerTouches(zone))
            {
                return true;
            }
        }

        return false;
    }

    internal void HandleEnemyContact(ForestEnemy enemy, Collider2D other)
    {
        if (!IsPlaying || other != playerCollider || !enemy.CanHit || Time.time < protectionEnds)
        {
            return;
        }

        Vector2 velocity = playerBody.linearVelocity;
        float enemyTop = enemy.Top;
        bool descending = velocity.y < 0f || (velocity.y == 0f && wasFalling);
        bool crossedTop = previousFeetY >= enemyTop - StompTolerance
            && playerCollider.bounds.min.y <= enemyTop + StompTolerance;
        if (descending && crossedTop && playerCollider.bounds.center.y > enemyTop)
        {
            enemy.Defeat();
            enemiesDefeated++;
            playerBody.linearVelocity = new Vector2(velocity.x, StompBounce);
            AudioManager.Current?.PlayEnemyDefeated();
            return;
        }

        LoseLife();
    }

    private void LoseLife()
    {
        lives--;
        if (lives == 0)
        {
            FinishAttempt(AttemptState.GameOver);
            return;
        }

        AudioManager.Current?.PlayLifeLost();
        protectionEnds = Time.time + RespawnProtection;
        playerBody.position = spawnPoint.position;
        StopPlayerBody();
        SnapCamera();
    }

    private void FinishAttempt(AttemptState result)
    {
        state = result;
        player.enabled = false;
        StopPlayerBody();
        playerBody.constraints = RigidbodyConstraints2D.FreezeAll;
        AudioManager.Current?.PlayResult(result == AttemptState.Completed);
    }

    private void StopPlayerBody()
    {
        playerBody.linearVelocity = Vector2.zero;
        playerBody.angularVelocity = 0f;
    }

    private void SnapCamera()
    {
        cameraVelocity = Vector3.zero;
        followCamera.transform.position = CameraTarget();
    }

    private Vector3 CameraTarget()
    {
        float halfWidth = followCamera.orthographicSize * followCamera.aspect;
        float x = Mathf.Clamp(playerBody.position.x + 2f, horizontalCameraBounds.x + halfWidth, horizontalCameraBounds.y - halfWidth);
        float y = Mathf.Clamp(playerBody.position.y + 1.65f, 1.1f, 3.7f);
        return new Vector3(x, y, followCamera.transform.position.z);
    }

    private void OnGUI()
    {
        if (Event.current.type != EventType.Repaint || leavingResult) return;
        if (state != AttemptState.Playing)
        {
            DrawCompletion();
            return;
        }

        DrawHud();
        if (!paused) return;
        PixelUi.Shade();
        if (showingOptions)
        {
            audioOptions.Draw();
            return;
        }

        Matrix4x4 old = PixelUi.Begin(PauseSize);
        Vector2 pointer = PixelUi.Pointer(PauseSize);
        PixelUi.Frame(new Rect(Vector2.zero, PauseSize), PixelUi.Mint);
        PixelUi.Label(new Rect(28, 25, 404, 44), "Pausa", 34, PixelUi.Ink, true);
        PixelUi.Label(new Rect(28, 70, 404, 25), stageTitle, 17, PixelUi.Muted);
        PixelUi.Button(ContinueButton, "Continuar", pointer, true);
        PixelUi.Button(RestartButton, "Reiniciar fase", pointer);
        PixelUi.Button(OptionsButton, "Configura\u00e7\u00f5es", pointer);
        PixelUi.Button(PauseMenuButton, "Menu principal", pointer);
        GUI.matrix = old;
    }

    private void DrawHud()
    {
        float scale = Mathf.Min(1f, Screen.width / 404f);
        Matrix4x4 old = GUI.matrix;
        GUI.matrix = Matrix4x4.TRS(new Vector3(16, 16, 0), Quaternion.identity, new Vector3(scale, scale, 1));
        DrawBadge(new Rect(0, 0, 221, 34), stageTitle, PixelUi.Mint);
        DrawBadge(new Rect(0, 41, 128, 34), $"Moedas {coinsCollected}/{coins.Length}", PixelUi.Gold);
        DrawBadge(new Rect(134, 41, 126, 34), $"Pontos {Score}", PixelUi.Mint);
        DrawBadge(new Rect(266, 41, 94, 34), $"Vidas {lives}", new Color32(250, 143, 141, 255));
        GUI.matrix = old;
    }

    private static void DrawBadge(Rect rect, string label, Color accent)
    {
        PixelUi.Fill(rect, PixelUi.Night);
        PixelUi.Fill(new Rect(rect.x, rect.y, 4, rect.height), accent);
        PixelUi.Label(new Rect(rect.x + 12, rect.y, rect.width - 15, rect.height), label, 17, PixelUi.Ink, true);
    }

    private void DrawCompletion()
    {
        PixelUi.Shade();
        Matrix4x4 old = PixelUi.Begin(CompletionSize);
        Color accent = state == AttemptState.GameOver ? new Color32(250, 143, 141, 255) : PixelUi.Gold;
        PixelUi.Frame(new Rect(Vector2.zero, CompletionSize), accent);
        string title = state == AttemptState.GameOver ? "Game Over" : Victory ? victoryTitle : $"Fase {phaseNumber} conclu\u00edda!";
        PixelUi.Label(new Rect(20, 23, 380, 42), title, 30, PixelUi.Ink, true, TextAnchor.MiddleCenter);
        string summary = $"Moedas {coinsCollected}/{coins.Length}     \u2022     Pontos {Score}";
        if (Victory) summary += $"     \u2022     Vidas {lives}";
        PixelUi.Label(new Rect(20, 69, 380, 28), summary, 17, PixelUi.Muted, align: TextAnchor.MiddleCenter);

        Vector2 pointer = CompletionPointer();
        if (CanAdvance || Victory)
            PixelUi.Button(NextButton, Victory ? "Nova campanha" : "Pr\u00f3xima fase", pointer, true);
        PixelUi.Button(ReplayButton, "Jogar novamente", pointer, !CanAdvance && !Victory);
        PixelUi.Button(SelectionButton, "Escolher personagem", pointer);
        if (Victory) PixelUi.Button(VictoryMenuButton, "Menu principal", pointer);
        GUI.matrix = old;
    }

    private Vector2 CompletionPointer() => PixelUi.Pointer(CompletionSize);
}
