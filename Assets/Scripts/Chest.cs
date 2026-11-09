using UnityEngine;

public class Chest : MonoBehaviour
{
    [SerializeField] private float energyAmount = 30f;
    [SerializeField] private int healAmount = 1;

    public float EnergyAmount => energyAmount;
    public int HealAmount => healAmount;
}
