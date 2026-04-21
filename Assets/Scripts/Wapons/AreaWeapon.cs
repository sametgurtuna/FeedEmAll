using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class AreaWeapon : MonoBehaviour
{
    [Header("Weapon Setup")]
    public WeaponItem weaponData; // ScriptableObject referansı

    [Header("Runtime Editable Stats")]
    [SerializeField] private int damage;
    [SerializeField] private float radius;

    private SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (weaponData == null)
        {
            Debug.LogError("WeaponItem not assigned on AreaWeapon!");
            return;
        }

        // Base değerleri ScriptableObject'ten al
        damage = weaponData.damage;
        radius = weaponData.radius;

        UpdateVisual();
    }

    void Update()
    {
        // Runtime veya Inspector değişikliklerini anlık uygula
        UpdateVisual();
    }

    public void UpdateVisual()
    {
        float diameter = radius * 2f;
        transform.localScale = new Vector3(diameter, diameter, 1f);
    }

    public void DealDamage()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, radius);
        foreach (var hit in hits)
        {
            if (hit.CompareTag("Enemy"))
            {
                hit.GetComponent<EnemyHealth>()?.TakeDamage(damage);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, radius);
    }

    // Inspector veya runtime için getter/setter
    public void SetDamage(int value) => damage = value;
    public void SetRadius(float value) => radius = value;
    public int GetDamage() => damage;
    public float GetRadius() => radius;
}
