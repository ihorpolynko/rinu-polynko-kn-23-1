using UnityEngine;

/// <summary>
/// Передає подію з Animation Clip від об'єкта Animator до компонента сови.
/// Скрипт розміщується на тому самому об'єкті, що й Animator моделі.
/// </summary>
public class OwlAnimationEventRelay : MonoBehaviour
{
    /// <summary>
    /// Створює кристал у кадрі заклинання, коли Animation Clip викликає цю подію.
    /// Компонент керування совою може бути розташований на батьківському об'єкті.
    /// </summary>
    public void ReleaseCrystal()
    {
        OwlController owlController = GetComponentInParent<OwlController>();

        if (owlController != null)
        {
            owlController.ReleaseCrystal();
        }
    }
}
