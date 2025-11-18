using System;
using UnityEngine;

[CreateAssetMenu(fileName = "New Health Potion Data", menuName = "Game Data/HealthPotion")]
public class HealthPotion : ItemData
{
    [SerializeField, Range(1, 100)]
    private int effectValue;

    public static Action<int> OnHealthPotionDrink;

    public override void UseItem()
    {
        base.UseItem();
        OnHealthPotionDrink?.Invoke(effectValue);
    }
}
