using UnityEngine;

public class PongEvent : MonoBehaviour
{
    // Якщо true, об’єкт є бонусом швидкості.
    // Якщо false, об’єкт є перешкодою.
    public bool isSpeedBonus;

    // Множник швидкості м’яча після активації бонусу.
    public float speedMultiplier = 1.25f;
}