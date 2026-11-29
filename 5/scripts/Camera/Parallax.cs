using UnityEngine;

// Виконується після CameraFollow.LateUpdate.
[DefaultExecutionOrder(100)]
public class Parallax : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)] private float parallaxSpeed = 0.5f;
    [SerializeField] private Camera _camera;
    private Transform cameraTransform;
    private Transform[] layers;
    private float backgroundSize;
    private float viewZone;
    private int leftIndex;
    private int rightIndex;
    private float lastCameraX;

    private void Start()
    {
        if (_camera == null) _camera = Camera.main;
        if (_camera == null || !_camera.orthographic || transform.childCount == 0)
        { Debug.LogError("Parallax: потрібні ортографічна камера і дочірній спрайт.", this); enabled = false; return; }
        cameraTransform = _camera.transform;
        lastCameraX = cameraTransform.position.x;
        Transform center = transform.GetChild(0);
        SpriteRenderer sr = center.GetComponent<SpriteRenderer>();
        viewZone = _camera.orthographicSize * _camera.aspect;
        if (sr == null || sr.sprite == null || sr.bounds.size.x < viewZone * 2f)
        { Debug.LogError("Parallax: ширина спрайта повинна покривати видиму ширину камери.", this); enabled = false; return; }
        backgroundSize = sr.bounds.size.x;
        // Враховуємо можливе зміщення pivot картинки.
        float shift = cameraTransform.position.x - sr.bounds.center.x;
        center.position += Vector3.right * shift;
        GameObject left = Instantiate(center.gameObject, center.position + Vector3.left * backgroundSize, center.rotation, transform);
        left.name = center.name + "_Left";
        GameObject right = Instantiate(center.gameObject, center.position + Vector3.right * backgroundSize, center.rotation, transform);
        right.name = center.name + "_Right";
        layers = new[] { left.transform, center, right.transform };
        leftIndex = 0; rightIndex = 2;
    }

    private void LateUpdate()
    {
        if (cameraTransform == null || layers == null) return;
        float deltaX = cameraTransform.position.x - lastCameraX;
        transform.position += Vector3.right * deltaX * parallaxSpeed;
        lastCameraX = cameraTransform.position.x;
        viewZone = _camera.orthographicSize * _camera.aspect;
        // Один великий перенос для телепортацій, потім циклічне перенесення крайніх копій.
        float middleX = (layers[leftIndex].position.x + layers[rightIndex].position.x) * 0.5f;
        float periods = Mathf.Floor((cameraTransform.position.x - middleX) / backgroundSize);
        if (Mathf.Abs(periods) > 1f) transform.position += Vector3.right * periods * backgroundSize;
        while (cameraTransform.position.x + viewZone > layers[rightIndex].position.x + backgroundSize * 0.5f) ScrollRight();
        while (cameraTransform.position.x - viewZone < layers[leftIndex].position.x - backgroundSize * 0.5f) ScrollLeft();
    }
    private void ScrollRight()
    {
        Vector3 pos = layers[leftIndex].position;
        pos.x = layers[rightIndex].position.x + backgroundSize;
        layers[leftIndex].position = pos;
        rightIndex = leftIndex;
        leftIndex = (leftIndex + 1) % layers.Length;
    }
    private void ScrollLeft()
    {
        Vector3 pos = layers[rightIndex].position;
        pos.x = layers[leftIndex].position.x - backgroundSize;
        layers[rightIndex].position = pos;
        leftIndex = rightIndex;
        rightIndex = (rightIndex + layers.Length - 1) % layers.Length;
    }
}
