using UnityEngine;

/// <summary>
/// Перемикає огляд одного персонажа між першою та третьою особою.
/// Обидві Cinemachine Camera стежать за PlayerCameraRoot, а реальна Main Camera
/// з Cinemachine Brain показує ракурс камери з більшим пріоритетом.
/// Цей скрипт не керує рухом персонажа і не створює додаткового гравця.
/// </summary>
public class CameraModeSwitcher : MonoBehaviour
{
    // Посилання призначаються в Inspector: камера позаду персонажа та камера на рівні очей.
    [SerializeField] private Unity.Cinemachine.CinemachineCamera thirdPersonCamera;
    [SerializeField] private Unity.Cinemachine.CinemachineCamera firstPersonCamera;

    // Усі Renderer тіла. У першій особі ховаємо тільки графіку, а не весь PlayerArmature.
    // CharacterController, Animator і скрипт руху мають продовжувати працювати.
    [SerializeField] private Renderer[] playerRenderers;
    private UnityEngine.InputSystem.InputAction switchAction;
    private bool isFirstPerson;

    // Створюємо дію нового Input System та підписуємо її на натискання V.
    // Callback дозволяє реагувати на подію без перевірки клавіші в кожному Update.
    private void Awake()
    {
        switchAction = new UnityEngine.InputSystem.InputAction("Camera mode", binding: "<Keyboard>/v");
        switchAction.performed += OnSwitch;
    }

    // Дія отримує введення лише поки компонент увімкнений.
    private void OnEnable() => switchAction.Enable();

    // Застосовуємо початковий стан камер і видимості моделі.
    private void Start() => ApplyCamera();
    private void OnDisable() => switchAction.Disable();

    // Звільняємо ресурси створеної InputAction при знищенні компонента.
    private void OnDestroy() => switchAction.Dispose();
    private void OnSwitch(UnityEngine.InputSystem.InputAction.CallbackContext context) => ToggleCamera();

    // Менеджер гри читає цю властивість для напису про поточну камеру в Canvas.
    public bool IsFirstPerson => isFirstPerson;

    // Публічні методи можна призначити кнопкам через Button.onClick в Inspector.
    public void SetFirstPerson() => SetCameraMode(true);
    public void SetThirdPerson() => SetCameraMode(false);

    /// <summary>Зберігає вибраний режим і відразу застосовує його до камер та моделі.</summary>
    public void SetCameraMode(bool firstPerson)
    {
        isFirstPerson = firstPerson;
        ApplyCamera();
    }

    // Змінюємо true на false або навпаки; використовується клавішею V.
    public void ToggleCamera() => SetCameraMode(!isFirstPerson);

    private void ApplyCamera()
    {
        // Активний ракурс має Priority = 10, інший = 0.
        // Cinemachine Brain сам обирає камеру з більшим пріоритетом.
        thirdPersonCamera.Priority = isFirstPerson ? 0 : 10;
        firstPersonCamera.Priority = isFirstPerson ? 10 : 0;

        // Якщо камера всередині голови, тіло не повинно закривати огляд.
        // При поверненні до третьої особи знову показуємо всі частини моделі.
        foreach (Renderer r in playerRenderers)
            if (r != null) r.enabled = !isFirstPerson;
    }
}
