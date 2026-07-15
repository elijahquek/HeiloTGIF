using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class PlateDropZone : MonoBehaviour, IDropHandler
{
    private Image plateImage;
    [SerializeField] private Color highlightColor = new Color(1f, 1f, 1f, 0.75f);
    private Color originalColor;

    [SerializeField] private GameObject poofPrefab;
    [SerializeField] private RectTransform potRect;
    [SerializeField] private GameObject starPrefab;

    private Canvas parentCanvas;

    private void Awake()
    {
        if (plateImage == null)
            plateImage = GetComponent<Image>();

        if (plateImage != null)
            originalColor = plateImage.color;

        parentCanvas = GetComponentInParent<Canvas>();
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
            GameManager.Instance.AddTimePenalty(5f);
            StartCoroutine(GameManager.Instance.AddTimePenaltyCoroutine());
            GameManager.Instance.OnTimePenaltyAdded.Invoke();
            if (AudioManager.Instance != null) AudioManager.Instance.PlayWrong();
            Destroy(droppedItem.gameObject);
            SpawnPoofEffect(droppedItem);
            return false;
        }

        Destroy(droppedItem.gameObject);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayCorrect();
        PlaySuccessEffects();

        return true;
    }

    public void Highlight(bool enabled)
    {
        if (plateImage == null)
            return;

        plateImage.color = enabled ? highlightColor : originalColor;
    }

    private void SpawnPoofEffect(ConveyorItemUI droppedItem)
    {
        GameObject poofEffect = Instantiate(poofPrefab);
        RectTransform poofRT = poofEffect.GetComponent<RectTransform>();
        Canvas effectCanvas = poofEffect.GetComponent<Canvas>();

        if (poofEffect.GetComponent<LayoutElement>() == null)
            poofEffect.AddComponent<LayoutElement>().ignoreLayout = true; // Ensure it doesn't affect layout
        poofEffect.GetComponent<RectTransform>().position = droppedItem.Rect.position;

        if (parentCanvas != null)
        {
            poofEffect.transform.SetParent(parentCanvas.transform, false);
            poofEffect.transform.SetAsLastSibling();

            if (effectCanvas == null)
                effectCanvas = poofEffect.AddComponent<Canvas>();

            effectCanvas.overrideSorting = true;
            effectCanvas.sortingOrder = 1000;

            if (poofRT != null)
            {
                RectTransform canvasRect = parentCanvas.GetComponent<RectTransform>();
                Camera cam = parentCanvas.worldCamera != null ? parentCanvas.worldCamera : Camera.main;
                Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(cam, droppedItem.Rect.position);
                RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPoint, cam, out Vector2 localPoint);
                poofRT.anchoredPosition = localPoint;
                poofRT.localScale = Vector3.one * 2f;
                if (poofRT.sizeDelta.sqrMagnitude < 10000f)
                    poofRT.sizeDelta = new Vector2(160f, 160f);
                else
                    poofRT.sizeDelta *= 1.8f;
            }
        }
        else
        {
            if (effectCanvas == null)
                effectCanvas = poofEffect.AddComponent<Canvas>();

            effectCanvas.overrideSorting = true;
            effectCanvas.sortingOrder = 1000;
            poofEffect.transform.position = droppedItem.Rect.position;

            if (poofRT != null)
                poofRT.localScale = Vector3.one * 15f;
        }
    }

    private void PlaySuccessEffects()
    {
        Transform effectParent = GetEffectParent();
        if (effectParent == null)
            return;

        SpawnUIEffect(starPrefab, effectParent, GetPotCenterPosition());
    }

    private Transform GetEffectParent()
    {
        if (potRect != null && potRect.parent != null)
            return potRect.parent;

        return transform.parent != null ? transform.parent : transform;
    }

    private Vector3 GetPotCenterPosition()
    {
        RectTransform temp = potRect != null ? potRect : GetComponent<RectTransform>();
        return temp.TransformPoint(temp.rect.center);
    }

    private void SpawnUIEffect(GameObject effectPrefab, Transform effectParent, Vector3 worldPosition)
    {
        if (effectPrefab == null || effectParent == null)
            return;

        GameObject effectInstance = Instantiate(effectPrefab, effectParent, false);
        RectTransform effectRect = effectInstance.GetComponent<RectTransform>();
        RectTransform parentRect = effectParent as RectTransform;

        if (effectRect != null && parentRect != null)
        {
            Camera cam = parentCanvas != null && parentCanvas.worldCamera != null ? parentCanvas.worldCamera : Camera.main;
            Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(cam, worldPosition);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, screenPoint, cam, out Vector2 localPoint);
            effectRect.anchoredPosition = localPoint;
        }
        else
        {
            effectInstance.transform.position = worldPosition;
        }
    }
}
