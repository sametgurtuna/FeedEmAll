using UnityEngine;

[CreateAssetMenu(fileName = "NewWeapon", menuName = "Weapon/Item")]
public class WeaponItem : ScriptableObject
{
    public string weaponName;
    public WeaponType weaponType; // Ranged, Melee vs.

    [Header("Base Stats")]
    public int damage = 1;
    public float attackCooldown = 1f;
    public float range = 5f;
    public float projectileSpeed = 10f;

    [Header("Area Stats")]
    public float radius = 2f; // Sadece Area silahları için

    [Header("Shotgun / Multishot Settings")]
    public int projectileCount = 1; // 1 ise Tabanca, 5 ise Shotgun
    public float spreadAngle = 0f;  // 0 ise düz, 30 ise geniş açı

    [Header("Leveling")]
    public int weaponLevel = 1;

    [Header("Visuals")]
    public GameObject projectilePrefab;
    public GameObject visualPrefab;
}