using UnityEngine;
using UnityEngine.InputSystem;

public class CameraSwitcher : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Camera overviewCamera;
    private bool overviewActive;

    private void Start()
    {
        SetCamera(false);
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.cKey.wasPressedThisFrame)
            SetCamera(!overviewActive);
    }

    private void SetCamera(bool useOverview)
    {
        overviewActive = useOverview;
        if (playerCamera != null) playerCamera.enabled = !useOverview;
        if (overviewCamera != null) overviewCamera.enabled = useOverview;

        AudioListener playerListener = playerCamera != null ? playerCamera.GetComponent<AudioListener>() : null;
        AudioListener overviewListener = overviewCamera != null ? overviewCamera.GetComponent<AudioListener>() : null;
        if (playerListener != null) playerListener.enabled = !useOverview;
        if (overviewListener != null) overviewListener.enabled = useOverview;
    }
}
