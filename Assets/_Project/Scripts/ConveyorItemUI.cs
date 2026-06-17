using UnityEngine;
using UnityEngine.EventSystems;
// UI version of conveyor item (moves inside a RectTransform)
public class ConveyorItemUI : MonoBehaviour, IDragHandler, IEndDragHandler
{
    private Ingredient ingredient;
    private RectTransform rect;
    private Vector3 velocity; // for smooth movement
    private UnityEngine.UI.Image image;

    public RectTransform Rect => rect;
    private bool isDragging = false;

    private void Awake()
    {
        rect = transform as RectTransform;
    }
    public void Initialize(Ingredient ingredient, RectTransform rt)
    {
        this.ingredient = ingredient;
        rect = rt;
        image = GetComponent<UnityEngine.UI.Image>();
    }

    public void Move(float distancePixels)
    {
        if (rect == null) return;
        if (isDragging) return; // Don't move if currently being dragged
        rect.anchoredPosition += new Vector2(distancePixels, 0f);
    }

    public Ingredient GetIngredient() => ingredient;

    public void OnDrag(PointerEventData eventData)
    {
        isDragging = true;
        if(RectTransformUtility.ScreenPointToWorldPointInRectangle(rect, eventData.position, eventData.pressEventCamera, out var globalMousePos))
        {
            rect.position = Vector3.SmoothDamp(rect.position, globalMousePos, ref velocity, 0.05f);
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        isDragging = false;
    }
}
