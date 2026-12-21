using UnityEngine;

namespace PakistanStreetRacing
{
    /// <summary>Keeps the landscape HUD inside Android display cutouts and system safe areas.</summary>
    [RequireComponent(typeof(RectTransform))]
    public sealed class SafeAreaFitter : MonoBehaviour
    {
        private RectTransform rectTransform;
        private Rect lastSafeArea;
        private int lastWidth;
        private int lastHeight;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            ApplySafeArea(true);
        }

        private void Update()
        {
            if (Screen.width == lastWidth && Screen.height == lastHeight && Screen.safeArea == lastSafeArea)
                return;
            ApplySafeArea(false);
        }

        private void ApplySafeArea(bool force)
        {
            if (rectTransform == null) rectTransform = GetComponent<RectTransform>();
            Rect safe = Screen.safeArea;
            if (!force && safe == lastSafeArea && Screen.width == lastWidth && Screen.height == lastHeight)
                return;

            lastSafeArea = safe;
            lastWidth = Screen.width;
            lastHeight = Screen.height;
            if (lastWidth <= 0 || lastHeight <= 0) return;

            Vector2 min = safe.min;
            Vector2 max = safe.max;
            min.x = Mathf.Clamp01(min.x / lastWidth);
            min.y = Mathf.Clamp01(min.y / lastHeight);
            max.x = Mathf.Clamp01(max.x / lastWidth);
            max.y = Mathf.Clamp01(max.y / lastHeight);

            // A transient zero-sized safe area can occur during Android orientation changes.
            if (max.x <= min.x || max.y <= min.y)
            {
                rectTransform.anchorMin = Vector2.zero;
                rectTransform.anchorMax = Vector2.one;
            }
            else
            {
                rectTransform.anchorMin = min;
                rectTransform.anchorMax = max;
            }
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;
        }
    }
}