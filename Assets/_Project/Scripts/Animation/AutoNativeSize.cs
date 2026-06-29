using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class AutoNativeSize : MonoBehaviour
{
    [SerializeField] private float sizeMultiplier = 0.5f;

    private Image image;
    private Sprite lastSprite;

    void Awake()
    {
        image = GetComponent<Image>();
    }

    void LateUpdate()
    {
        if (image.sprite != lastSprite)
        {
            lastSprite = image.sprite;

            image.SetNativeSize();

            RectTransform rt = image.rectTransform;
            rt.sizeDelta *= sizeMultiplier;
        }
    }
}
