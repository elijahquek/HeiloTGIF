using TMPro;
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(TMP_Text))]
public class TextVertexAlphaBlink : MonoBehaviour
{
    [SerializeField] private TMP_Text targetText;
    [SerializeField][Min(0.01f)] private float blinkSpeed = 1.5f;
    [SerializeField][Range(0f, 1f)] private float minAlpha = 0f;
    [SerializeField][Range(0f, 1f)] private float maxAlpha = 1f;
    [SerializeField] private bool playOnEnable = true;
    [SerializeField] private bool useUnscaledTime = true;
    [SerializeField] private bool restoreFullAlphaOnDisable = true;

    private float phase;
    private bool isPlaying;

    private void Reset()
    {
        targetText = GetComponent<TMP_Text>();
    }

    private void Awake()
    {
        if (targetText == null)
            targetText = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        if (playOnEnable)
            isPlaying = true;

        if (targetText != null)
            targetText.ForceMeshUpdate();
    }

    private void OnDisable()
    {
        if (restoreFullAlphaOnDisable)
            SetVertexAlpha(1f);
    }

    private void Update()
    {
        if (!isPlaying || targetText == null)
            return;

        float deltaTime = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
        phase += deltaTime * blinkSpeed * Mathf.PI * 2f;

        float wave01 = 0.5f + 0.5f * Mathf.Sin(phase);
        float alpha = Mathf.Lerp(minAlpha, maxAlpha, wave01);

        SetVertexAlpha(alpha);
    }

    public void Play()
    {
        isPlaying = true;
    }

    public void Stop(bool snapToMaxAlpha = false)
    {
        isPlaying = false;
        if (snapToMaxAlpha)
            SetVertexAlpha(maxAlpha);
    }

    public void SetSpeed(float newSpeed)
    {
        blinkSpeed = Mathf.Max(0.01f, newSpeed);
    }

    private void SetVertexAlpha(float alpha01)
    {
        if (targetText == null)
            return;

        if (targetText.havePropertiesChanged)
            targetText.ForceMeshUpdate();

        TMP_TextInfo textInfo = targetText.textInfo;
        byte alpha = (byte)Mathf.Clamp(Mathf.RoundToInt(alpha01 * 255f), 0, 255);

        for (int materialIndex = 0; materialIndex < textInfo.meshInfo.Length; materialIndex++)
        {
            Color32[] vertexColors = textInfo.meshInfo[materialIndex].colors32;
            if (vertexColors == null || vertexColors.Length == 0)
                continue;

            for (int vertexIndex = 0; vertexIndex < vertexColors.Length; vertexIndex++)
            {
                vertexColors[vertexIndex].a = alpha;
            }
        }

        targetText.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
    }
}
