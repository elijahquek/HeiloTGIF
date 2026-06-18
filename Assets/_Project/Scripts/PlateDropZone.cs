using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class PlateDropZone : MonoBehaviour, IDropHandler
{
    private Image plateImage;
    [SerializeField] private Color highlightColor = new Color(1f, 1f, 1f, 0.75f);
    private Color originalColor;

    private void Awake()
    {
        if (plateImage == null)
            plateImage = GetComponent<Image>();

        if (plateImage != null)
            originalColor = plateImage.color;
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null)
            return;

        ConveyorItemUI droppedItem = eventData.pointerDrag.GetComponent<ConveyorItemUI>();
        if (droppedItem == null)
            return;

        TryAcceptDrop(droppedItem);
    }

    public bool TryAcceptDrop(ConveyorItemUI droppedItem)
    {
        if (droppedItem == null)
            return false;

        Ingredient ingredient = droppedItem.GetIngredient();
        if (ingredient == null || GameManager.Instance == null)
            return false;

        bool accepted = GameManager.Instance.TryAddIngredient(ingredient);
        if (!accepted)
        {
            Debug.Log($"Dropped ingredient {ingredient.name} was not accepted by the active recipe.");
            Destroy(droppedItem.gameObject);
            return false;
        }

        Destroy(droppedItem.gameObject);

        return true;
    }

    public void Highlight(bool enabled)
    {
        if (plateImage == null)
            return;

        plateImage.color = enabled ? highlightColor : originalColor;
    }
}
