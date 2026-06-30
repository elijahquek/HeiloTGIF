using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
// UI version of conveyor item (moves inside a RectTransform)
public class ConveyorItemUI : MonoBehaviour, IDragHandler, IEndDragHandler
{
    private Ingredient ingredient;
    private RectTransform rect;
    private Vector3 velocity; // for smooth movement
    private UnityEngine.UI.Image image;
    private CanvasGroup canvasGroup;
    [SerializeField]
    private Canvas parentCanvas;

    public RectTransform Rect => rect;
    private bool isDragging = false;
    private GameObject poofPrefab;

    private void Awake()
    {
        rect = transform as RectTransform;
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        parentCanvas = GetComponentInParent<Canvas>();
    }
    public void Initialize(Ingredient ingredient, RectTransform rt)
    {
        this.ingredient = ingredient;
        rect = rt;
        image = GetComponent<UnityEngine.UI.Image>();
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        poofPrefab = Resources.Load<GameObject>("Prefabs/PoofEffect_Img");
    }

    public void Move(float distancePixels)
    {
        if (rect == null) return;
        if (isDragging) return; // Don't move if currently being dragged
        rect.anchoredPosition -= new Vector2(distancePixels, 0f);
    }

    public Ingredient GetIngredient() => ingredient;

    public void OnDrag(PointerEventData eventData)
    {
        if (canvasGroup != null)
            canvasGroup.blocksRaycasts = false;

        isDragging = true;
        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(rect, eventData.position, eventData.pressEventCamera, out var globalMousePos))
        {
            rect.position = Vector3.SmoothDamp(rect.position, globalMousePos, ref velocity, 0.05f);
            ClampToScreen();
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        isDragging = false;
        if (canvasGroup != null)
            canvasGroup.blocksRaycasts = true;

        ClampToScreen();

        if (eventData == null)
            return;

        PlateDropZone dropZone = FindPlateDropZone(eventData.position, eventData.pressEventCamera);
        if (dropZone != null)
        {
            bool accepted = dropZone.TryAcceptDrop(this);
            if (accepted)
            {
                Destroy(gameObject);
            }
        }
        else
        {
            SpawnPoofEffect();
            // If not dropped on a valid drop zone, you can implement logic to return it to the conveyor belt or destroy it
            Destroy(gameObject);
        }
    }

    private void SpawnPoofEffect()
    {
        GameObject poofEffect = Instantiate(poofPrefab);
        RectTransform poofRT = poofEffect.GetComponent<RectTransform>();
        Canvas effectCanvas = poofEffect.GetComponent<Canvas>();

        if(poofEffect.GetComponent<LayoutElement>() == null)
            poofEffect.AddComponent<LayoutElement>().ignoreLayout = true; // Ensure it doesn't affect layout
        poofEffect.GetComponent<RectTransform>().position = rect.position;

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
                Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(cam, rect.position);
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
            poofEffect.transform.position = rect.position;

            if (poofRT != null)
                poofRT.localScale = Vector3.one * 15f;
        }
    }

    private PlateDropZone FindPlateDropZone(Vector2 screenPosition, Camera eventCamera)
    {
        PlateDropZone[] zones = FindObjectsOfType<PlateDropZone>();
        foreach (PlateDropZone zone in zones)
        {
            RectTransform zoneRect = zone.GetComponent<RectTransform>();
            if (zoneRect == null)
                continue;

            if (RectTransformUtility.RectangleContainsScreenPoint(zoneRect, screenPosition, eventCamera))
                return zone;
        }

        return null;
    }

    private void ClampToScreen()
    {
        if (rect == null || parentCanvas == null || parentCanvas.renderMode == RenderMode.WorldSpace)
            return;

        RectTransform canvasRect = parentCanvas.GetComponent<RectTransform>();
        if (canvasRect == null)
            return;

        Vector3[] canvasCorners = new Vector3[4];
        canvasRect.GetWorldCorners(canvasCorners);

        Vector3[] itemCorners = new Vector3[4];
        rect.GetWorldCorners(itemCorners);

        Vector3 position = rect.position;

        float offsetX = 0f;
        float offsetY = 0f;

        if (itemCorners[0].x < canvasCorners[0].x)
            offsetX = canvasCorners[0].x - itemCorners[0].x;
        else if (itemCorners[2].x > canvasCorners[2].x)
            offsetX = canvasCorners[2].x - itemCorners[2].x;

        if (itemCorners[0].y < canvasCorners[0].y)
            offsetY = canvasCorners[0].y - itemCorners[0].y;
        else if (itemCorners[2].y > canvasCorners[2].y)
            offsetY = canvasCorners[2].y - itemCorners[2].y;

        if (offsetX != 0f || offsetY != 0f)
            rect.position = position + new Vector3(offsetX, offsetY, 0f);
    }
}
