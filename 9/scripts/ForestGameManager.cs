using UnityEngine;

/// <summary>
/// Центральний контролер ігрового циклу: меню, таймер, збір кристалів,
/// пауза, перемога/поразка та керування введенням гравця.
/// Посилання на об'єкти сцени задаються через Inspector.
/// </summary>
[DefaultExecutionOrder(100)]
public class ForestGameManager : MonoBehaviour
{
    [Header("Умови гри")]
    [Tooltip("Скільки кристалів потрібно зібрати для перемоги.")]
    [SerializeField] private int targetCount = 10;
    [Tooltip("Тривалість раунду в хвилинах.")]
    [SerializeField] private float timeLimitMinutes = 1f;
    [Tooltip("Усі кристали сцени, які потрібно вмикати, вимикати та скидати між раундами.")]
    [SerializeField] private ForestCrystal[] crystals;
    [Tooltip("Компонент щита, який активується після збору кристала.")]
    [SerializeField] private ForestShield shield;

    [Header("Персонаж")]
    [Tooltip("Transform гравця: позиція та поворот зберігаються як точка перезапуску.")]
    [SerializeField] private Transform player;
    [Tooltip("CharacterController тимчасово вимикається під час телепортації гравця на старт.")]
    [SerializeField] private CharacterController characterController;
    [Tooltip("PlayerInput вмикається лише під час активної гри.")]
    [SerializeField] private UnityEngine.InputSystem.PlayerInput playerInput;
    [Tooltip("Компонент Starter Assets, через який очищаються натискання руху та огляду.")]
    [SerializeField] private StarterAssets.StarterAssetsInputs inputs;
    [Tooltip("Перемикач камер від першої та третьої особи.")]
    [SerializeField] private CameraModeSwitcher cameras;

    [Header("Canvas")]
    [Tooltip("Текст поточного рахунку.")]
    [SerializeField] private TMPro.TMP_Text counterText;
    [Tooltip("Текст таймера раунду.")]
    [SerializeField] private TMPro.TMP_Text timerText;
    [Tooltip("Підпис активного режиму камери.")]
    [SerializeField] private TMPro.TMP_Text cameraText;
    [Tooltip("Підпис стану тимчасового прискорення.")]
    [SerializeField] private TMPro.TMP_Text shieldText;
    [Tooltip("Панель стартового меню, паузи та результату раунду.")]
    [SerializeField] private GameObject menuPanel;
    [Tooltip("Заголовок панелі меню.")]
    [SerializeField] private TMPro.TMP_Text menuTitle;
    [Tooltip("Опис завдання або поточного результату.")]
    [SerializeField] private TMPro.TMP_Text menuDescription;
    [Tooltip("Підпис головної кнопки панелі.")]
    [SerializeField] private TMPro.TMP_Text menuButtonText;

    // Дія паузи створюється через нову Input System і спрацьовує на клавішу Esc.
    private UnityEngine.InputSystem.InputAction pauseAction;
    // Початкове положення використовується для повернення гравця на старт у новому раунді.
    private Vector3 spawnPosition;
    private Quaternion spawnRotation;

    // Стан ігрового циклу, який показується в Canvas.
    private int count;
    private float remaining;
    private bool running;
    private bool paused;
    private bool won;

    // Допоміжні значення для керування курсором та уникнення зайвого оновлення таймера.
    private bool looking;
    private int displayedSeconds = -1;

    /// <summary>Поточна кількість зібраних кристалів.</summary>
    public int CollectedCount => count;
    /// <summary>Повертає true лише під час активного раунду.</summary>
    public bool IsRunning => running;
    /// <summary>Показує результат останнього завершеного раунду.</summary>
    public bool HasWon => won;
    /// <summary>Залишок часу раунду в секундах.</summary>
    public float RemainingSeconds => remaining;

    /// <summary>
    /// Запам'ятовує стартову позицію гравця та створює дію клавіші паузи.
    /// </summary>
    private void Awake()
    {
        spawnPosition = player.position;
        spawnRotation = player.rotation;
        pauseAction = new UnityEngine.InputSystem.InputAction("Pause", binding: "<Keyboard>/escape");
        pauseAction.performed += OnPause;
    }

    /// <summary>Вмикає дію паузи, коли об'єкт менеджера активний.</summary>
    private void OnEnable() => pauseAction.Enable();

    /// <summary>
    /// Вимикає введення паузи та повертає курсор у вільний видимий стан.
    /// </summary>
    private void OnDisable()
    {
        pauseAction.Disable();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    /// <summary>Звільняє створену InputAction перед знищенням компонента.</summary>
    private void OnDestroy() => pauseAction.Dispose();

    /// <summary>
    /// Готує початкове меню: зупиняє керування, вимикає підбір кристалів
    /// і заповнює написи завдання.
    /// </summary>
    private void Start()
    {
        remaining = timeLimitMinutes * 60f;
        SetPlayerInput(false);
        foreach (var crystal in crystals) crystal.SetCollectable(false);
        menuPanel.SetActive(true);
        menuTitle.text = "ЛІСОВІ КРИСТАЛИ";
        menuDescription.text = string.Format("Знайди {0} кристалів за {1:0} секунд.\nКристал дає буст на 5 секунд.\n\nWASD — рух, Space — стрибок.\nМиша — огляд, V — зміна камери.\nEsc — пауза.", targetCount, timeLimitMinutes * 60f);
        menuButtonText.text = "ПОЧАТИ";
        RefreshHUD();
    }

    /// <summary>
    /// Обробляє головну кнопку меню: запускає новий раунд або продовжує паузу.
    /// </summary>
    public void MainButton()
    {
        if (paused) ResumeGame();
        else StartGame();
    }

    /// <summary>
    /// Починає або перезапускає раунд: повертає гравця на старт,
    /// відновлює кристали та щит, скидає рахунок і вмикає керування.
    /// </summary>
    public void StartGame()
    {
        // Спершу зупиняємо введення, аби натискання не вплинуло на телепортацію.
        SetPlayerInput(false);
        // CharacterController вимикається на час переміщення, щоб фізика не перезаписала позицію.
        characterController.enabled = false;
        player.SetPositionAndRotation(spawnPosition, spawnRotation);
        characterController.enabled = true;
        foreach (var crystal in crystals) crystal.ResetCrystal();
        shield.ResetShield();
        count = 0;
        remaining = timeLimitMinutes * 60f;
        displayedSeconds = -1;
        running = true;
        paused = false;
        won = false;
        cameras.SetThirdPerson();
        menuPanel.SetActive(false);
        SetPlayerInput(true);
        RefreshHUD();
    }

    /// <summary>
    /// Збільшує рахунок після збору кристала та завершує раунд при досягненні цілі.
    /// </summary>
    public void CrystalCollected()
    {
        if (!running || remaining <= 0f) return;
        count++;
        RefreshHUD();
        if (count >= targetCount) FinishGame(true);
    }

    /// <summary>
    /// Відраховує час, оновлює стан курсора та підписи HUD.
    /// Керування ігровим персонажем при цьому залишається у Starter Assets.
    /// </summary>
    private void Update()
    {
        if (running)
        {
            remaining = Mathf.Max(0f, remaining - Time.deltaTime);
            if (remaining <= 0f) FinishGame(false);
        }
        looking = running;
        Cursor.lockState = looking ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !looking;
        if (!looking) inputs.LookInput(Vector2.zero);
        int seconds = Mathf.CeilToInt(remaining);
        if (displayedSeconds != seconds)
        {
            displayedSeconds = seconds;
            timerText.SetText("Час: {0:00}:{1:00}", (float)(seconds / 60), (float)(seconds % 60));
        }
        cameraText.text = cameras.IsFirstPerson ? "Камера: 1-ша особа" : "Камера: 3-тя особа";
        shieldText.text = shield.IsActive ? "Буст: активний" : "Буст: вимкнений";
    }

    /// <summary>Оновлює лічильник і таймер після зміни стану раунду.</summary>
    private void RefreshHUD()
    {
        counterText.SetText("Кристали: {0} / {1}", (float)count, (float)targetCount);
        int seconds = Mathf.CeilToInt(remaining);
        timerText.SetText("Час: {0:00}:{1:00}", (float)(seconds / 60), (float)(seconds % 60));
    }

    /// <summary>Callback нової Input System для клавіші Esc.</summary>
    private void OnPause(UnityEngine.InputSystem.InputAction.CallbackContext context)
    {
        if (paused) ResumeGame();
        else PauseGame();
    }

    /// <summary>
    /// Призупиняє таймер і підбір предметів, вимикає введення та показує меню паузи.
    /// </summary>
    public void PauseGame()
    {
        if (!running) return;
        paused = true;
        running = false;
        foreach (var crystal in crystals) crystal.SetCollectable(false);
        SetPlayerInput(false);
        menuPanel.SetActive(true);
        menuTitle.text = "ПАУЗА";
        menuDescription.text = "Таймер зупинено.\nПродовжити — кнопка нижче або Esc.";
        menuButtonText.text = "ПРОДОВЖИТИ";
    }

    /// <summary>Повертає активний раунд після паузи.</summary>
    public void ResumeGame()
    {
        if (!paused) return;
        paused = false;
        running = true;
        foreach (var crystal in crystals) crystal.SetCollectable(true);
        menuPanel.SetActive(false);
        SetPlayerInput(true);
    }

    /// <summary>
    /// Завершує раунд, блокує керування та показує повідомлення про перемогу чи поразку.
    /// </summary>
    /// <param name="victory">True, якщо гравець зібрав потрібну кількість кристалів.</param>
    private void FinishGame(bool victory)
    {
        running = false;
        won = victory;
        foreach (var crystal in crystals) crystal.SetCollectable(false);
        SetPlayerInput(false);
        menuPanel.SetActive(true);
        menuTitle.text = victory ? "ПЕРЕМОГА!" : "ЧАС ВИЙШОВ";
        menuDescription.text = victory
            ? $"Знайдено всі {targetCount} кристалів!"
            : $"Знайдено {count} з {targetCount} кристалів.\nСпробуй ще раз.";
        menuButtonText.text = "ГРАТИ ЗНОВУ";
    }

    /// <summary>
    /// Вмикає або вимикає PlayerInput і очищає збережені значення руху.
    /// Очищення не дає гравцеві продовжити рух після меню чи паузи.
    /// </summary>
    /// <param name="enabledInput">Чи потрібно дозволити введення гравця.</param>
    private void SetPlayerInput(bool enabledInput)
    {
        if (enabledInput) playerInput.ActivateInput();
        else playerInput.DeactivateInput();
        inputs.MoveInput(Vector2.zero);
        inputs.LookInput(Vector2.zero);
        inputs.JumpInput(false);
        inputs.SprintInput(false);
        looking = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
