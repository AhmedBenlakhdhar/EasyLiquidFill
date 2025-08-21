using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
public class LiquidAnimator : MonoBehaviour
{
    [SerializeField, Range(0, 1)] private float fill = 1f;
    [SerializeField, Range(-90, 90)] private float angleX = 30f;
    [SerializeField, Range(-90, 90)] private float angleZ = 0f;
    [SerializeField] private RectTransform liquid;
    [SerializeField] private Image fillImage;
    [SerializeField] private Image surfaceImage;
    [SerializeField] private Image surfaceMask;
    [SerializeField] private RectTransform fillMasked;
    [SerializeField] private RectTransform surfaceMasked;

    private RectTransform rt;
    private Rect fillRect;
    private float radius;
    private Image fillMaskedImage;
    private Image surfaceMaskedImage;
    private Color surfaceColor;

    void Start()
    {
        rt = transform as RectTransform;
        fillMaskedImage = fillMasked.GetComponent<Image>();
        surfaceMaskedImage = surfaceMasked.GetComponent<Image>();
    }

    void Update()
    {
        Rect rect = rt.rect;
        rect.size = Vector2.one * rt.rect.size.x;

        fillRect = fillImage.rectTransform.rect;
        radius = fillRect.width * 0.5f;

        // --- surface geometry (use real fill) ---
        float theta = angleX * Mathf.Deg2Rad;
        float clipped = Mathf.Clamp01(1f - Mathf.Pow(2f * fill - 1f, 2f));
        float width = 2f * radius * Mathf.Sqrt(clipped);
        float height = width * Mathf.Sin(theta);
        float yPos = (fill - 0.5f) * fillRect.height * Mathf.Cos(theta);

        if (angleX >= 0f)
        {
            surfaceImage.gameObject.SetActive(true);
            surfaceMask.gameObject.SetActive(false);

            surfaceImage.rectTransform.sizeDelta = new Vector2(width, height);
            surfaceImage.rectTransform.anchoredPosition = new Vector2(0f, yPos);
        }
        else
        {
            surfaceImage.gameObject.SetActive(false);
            surfaceMask.gameObject.SetActive(true);

            surfaceMask.rectTransform.sizeDelta = new Vector2(width, Mathf.Abs(height));
            surfaceMask.rectTransform.anchoredPosition = new Vector2(0f, yPos);
        }

        // --- corrected fillAmount mapping (preserves center, shrinks with cos) ---
        float s = Mathf.Cos(theta);                       // span factor (1 → 0)
        float low = 0.5f - 0.5f * s;
        float high = 0.5f + 0.5f * s;

        float fillAmount;
        const float EPS = 1e-6f;
        if (s <= EPS)
        {
            // nearly top-down: step at 0.5
            if (fill < 0.5f) fillAmount = 0f;
            else if (fill > 0.5f) fillAmount = 1f;
            else fillAmount = 0.5f;
        }
        else
        {
            if (fill <= low) fillAmount = 0f;
            else if (fill >= high) fillAmount = 1f;
            else fillAmount = (fill - low) / (high - low); // normalized
        }

        fillImage.fillAmount = fillAmount;
        liquid.rotation = Quaternion.Euler(0f, 0f, angleZ);

        fillMasked.transform.rotation = transform.rotation;
        fillMasked.sizeDelta = rt.rect.size;
        surfaceMasked.position = transform.position;
        surfaceMasked.sizeDelta = rt.rect.size;

        var darkColor  = Color.Lerp(Color.black, surfaceColor, 0.9f);
        var lightColor = Color.Lerp(Color.white, surfaceColor, 0.9f);
        var t = (angleX + angleZ) / 90f * 4;
        surfaceImage.color = Color.Lerp(lightColor, darkColor, t);
    }

    public void SetFill(float value) => fill = Mathf.Clamp01(value);

    public void SetInclination(float angleX, float angleZ)
    {
        this.angleX = Mathf.Clamp(angleX, -90f, 90f);
        this.angleZ = Mathf.Clamp(angleZ, -90f, 90f);
    }

    public void SetFillColor(Color color)
    {
        fillMaskedImage.color = color;
        surfaceMaskedImage.color = color;
    }
    public void SetSurfaceColor(Color color) => surfaceColor = color;
}
