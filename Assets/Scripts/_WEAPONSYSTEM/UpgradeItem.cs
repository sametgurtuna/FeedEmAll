using UnityEngine;

[CreateAssetMenu(fileName = "UpgradeItem", menuName = "Game/Upgrade Item")]
public class UpgradeItem : ScriptableObject
{
    public enum UpgradeType
    {
        Damage,
        Radius,
        AttackCooldown,
        Range,
        WeaponLevel
    }


    public string upgradeName;
    public UpgradeType upgradeType;
    public int level = 1; // <-- Bunu ekledik
    public float value;   // damage +5, cooldown -0.1, range +1, radius +0.5 vs.
}
