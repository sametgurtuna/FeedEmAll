using UnityEngine;
using TMPro;
using DG.Tweening;

public class DamagePopup : MonoBehaviour
{
    private TextMeshPro textMesh;
    private Color textColor;

    private void Awake()
    {
        textMesh = GetComponent<TextMeshPro>();
    }

    public void Setup(int damageAmount)
    {
        textMesh.text = damageAmount.ToString();
        textColor = textMesh.color;

        // Yukarı süzülme
        transform.DOMoveY(transform.position.y + 1.5f, 0.8f).SetEase(Ease.OutCubic);
        // Büyüme (Punch)
        transform.DOScale(1.5f, 0.2f).From(1f).SetEase(Ease.OutBack);

        // Yok olma
        DOVirtual.Float(1, 0, 0.8f, (alpha) =>
        {
            textMesh.color = new Color(textColor.r, textColor.g, textColor.b, alpha);
        }).OnComplete(() => Destroy(gameObject));
    }
}