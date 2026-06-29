using UnityEngine;

/// <summary>
/// Gently rocks a UI RectTransform back and forth around the Z axis.
/// Attach directly to the title sprite GameObject.
/// </summary>
public class TitleSway : MonoBehaviour
{
    [SerializeField] private float angle = 4f;       // Max degrees of tilt either side
    [SerializeField] private float speed = 0.8f;     // Oscillations per second
    [SerializeField] private float phaseOffset = 0f; // Shift the start phase if needed

    private RectTransform _rt;
    private Quaternion _baseRotation;

    private void Awake()
    {
        _rt = GetComponent<RectTransform>();
        _baseRotation = _rt.localRotation;
    }

    private void Update()
    {
        float tilt = Mathf.Sin((Time.time * speed + phaseOffset) * Mathf.PI * 2f) * angle;
        _rt.localRotation = _baseRotation * Quaternion.Euler(0f, 0f, tilt);
    }
}
